using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ItchDeploy
{
    public static class ItchDeployer
    {
        const string ButlerPrefKey = "ItchDeploy.ButlerPath";
        const string MenuFile = "Assets/Editor/ItchDeploy/ItchDeployMenu.generated.cs";

        /// <summary>Per-machine override. Empty = auto-detect.</summary>
        public static string ButlerPath
        {
            get => EditorPrefs.GetString(ButlerPrefKey, "");
            set => EditorPrefs.SetString(ButlerPrefKey, value ?? "");
        }

        public static bool IsValidTarget(string t) =>
            Regex.IsMatch(t ?? "", @"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+:[A-Za-z0-9_.-]+$");

        // ---------- Entry points ----------

        /// <summary>Called by the generated menu items. Always asks for confirmation.</summary>
        public static void Deploy(string targetName)
        {
            var t = ItchDeploySettings.instance.targets.FirstOrDefault(x => x.name == targetName);
            if (t == null)
            {
                EditorUtility.DisplayDialog(
                    "Itch Deploy",
                    $"No target named '{targetName}'.",
                    "OK"
                );
                return;
            }
            Deploy(t);
        }

        public static void Deploy(ItchTarget t)
        {
            if (!IsValidTarget(t.itchTarget))
            {
                EditorUtility.DisplayDialog(
                    "Itch Deploy",
                    $"'{t.itchTarget}' is not a valid itch target.\nExpected: user/game:channel",
                    "OK"
                );
                return;
            }

            string switchNote =
                EditorUserBuildSettings.activeBuildTarget != t.BuildTarget
                    ? $"\n\nNote: Unity will switch the active platform to {t.BuildTarget}."
                    : "";

            bool ok = EditorUtility.DisplayDialog(
                $"Push '{t.name}' to itch.io?",
                $"Target:   {t.itchTarget}\n"
                    + $"Platform: {t.platform}{(t.developmentBuild ? " (development build)" : "")}\n"
                    + $"Version:  {PlayerSettings.bundleVersion}{switchNote}\n\n"
                    + "This will build and upload to itch.io.",
                "Build and push",
                "Cancel"
            );
            if (!ok)
                return;

            Run(t);
        }

        /// <summary>
        /// Batch mode: Unity -batchmode -quit -executeMethod ItchDeploy.ItchDeployer.DeployFromCommandLine -itchTarget "playtest"
        /// Passing -itchTarget counts as the explicit confirmation.
        /// </summary>
        public static void DeployFromCommandLine()
        {
            string name = GetArg("-itchTarget");
            var t = ItchDeploySettings.instance.targets.FirstOrDefault(x => x.name == name);
            if (t == null)
            {
                Debug.LogError($"[ItchDeploy] Missing or unknown -itchTarget '{name}'.");
                EditorApplication.Exit(1);
                return;
            }
            EditorApplication.Exit(Run(t) ? 0 : 1);
        }

        // ---------- Build + push ----------

        static bool Run(ItchTarget t)
        {
            PrepareOutput(t, out string buildPath, out string pushPath);

            var prevCompression = PlayerSettings.WebGL.compressionFormat;
            var prevBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                // itch can't send custom Content-Encoding headers -> no Brotli/Gzip
                if (t.platform == ItchPlatform.WebGL)
                    PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                if (t.platform == ItchPlatform.Android)
                    EditorUserBuildSettings.buildAppBundle = false; // itch wants an .apk

                var opts = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettingsScene.GetActiveSceneList(
                        EditorBuildSettings.scenes
                    ),
                    locationPathName = buildPath,
                    target = t.BuildTarget,
                    options = t.developmentBuild ? BuildOptions.Development : BuildOptions.None,
                };

                var report = BuildPipeline.BuildPlayer(opts);
                if (report.summary.result != BuildResult.Succeeded)
                {
                    Debug.LogError($"[ItchDeploy] Build failed ({report.summary.result}).");
                    return false;
                }
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = prevCompression;
                EditorUserBuildSettings.buildAppBundle = prevBundle;
            }

            bool pushed = Push(pushPath, t.itchTarget, PlayerSettings.bundleVersion);
            if (pushed)
                Debug.Log($"[ItchDeploy] Pushed '{t.name}' to {t.itchTarget}.");
            return pushed;
        }

        static void PrepareOutput(ItchTarget t, out string buildPath, out string pushPath)
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string root = Path.Combine(projectRoot, "Builds", "ItchDeploy", SafeFileName(t.name));
            string product = SafeFileName(PlayerSettings.productName);

            switch (t.platform)
            {
                case ItchPlatform.Windows64:
                    buildPath = Path.Combine(root, product + ".exe");
                    pushPath = root;
                    break;
                case ItchPlatform.MacOS:
                    buildPath = Path.Combine(root, product + ".app");
                    pushPath = root;
                    break;
                case ItchPlatform.Linux64:
                    buildPath = Path.Combine(root, product + ".x86_64");
                    pushPath = root;
                    break;
                case ItchPlatform.Android:
                    buildPath = Path.Combine(root, product + ".apk");
                    pushPath = buildPath;
                    break;
                default:
                    buildPath = root;
                    pushPath = root;
                    break; // WebGL
            }

            if (Directory.Exists(root))
                Directory.Delete(root, true); // no stale files
            Directory.CreateDirectory(root);
        }

        static bool Push(string path, string target, string version)
        {
            var psi = new ProcessStartInfo
            {
                FileName = ResolveButler(),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            psi.ArgumentList.Add("push");
            psi.ArgumentList.Add(path);
            psi.ArgumentList.Add(target);
            if (!string.IsNullOrEmpty(version))
            {
                psi.ArgumentList.Add("--userversion");
                psi.ArgumentList.Add(version);
            }

            Process p;
            try
            {
                p = Process.Start(psi);
            }
            catch (Win32Exception e)
            {
                Debug.LogError(
                    $"[ItchDeploy] Could not start butler ('{psi.FileName}'): {e.Message}\n"
                        + "Set the butler path in Tools > Itch Deploy > Settings, or add butler to your PATH."
                );
                return false;
            }

            using (p)
            {
                var output = new StringBuilder();
                void Handle(string line)
                {
                    if (string.IsNullOrEmpty(line))
                        return;
                    lock (output)
                        output.AppendLine(line);
                    Debug.Log(line);
                }
                p.OutputDataReceived += (_, e) => Handle(e.Data);
                p.ErrorDataReceived += (_, e) => Handle(e.Data);
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();

                var sw = Stopwatch.StartNew();
                try
                {
                    while (!p.WaitForExit(200))
                        EditorUtility.DisplayProgressBar(
                            "Itch Deploy",
                            $"Pushing to itch.io... {sw.Elapsed:mm\\:ss}",
                            0.5f
                        );
                }
                finally
                {
                    EditorUtility.ClearProgressBar();
                }

                p.WaitForExit(); // flush async output
                if (p.ExitCode == 0)
                    return true;

                string all;
                lock (output)
                    all = output.ToString();
                if (all.Contains("still processing"))
                    Debug.LogWarning(
                        $"[ItchDeploy] itch is still processing the previous build on '{target}'. "
                            + "Your earlier push probably succeeded. Wait a few minutes (check the itch dashboard or "
                            + $"`butler status {target}`), then push again."
                    );
                else
                    Debug.LogError(
                        $"[ItchDeploy] butler exited with code {p.ExitCode}. (Run 'butler login' once if you haven't.)"
                    );
                return false;
            }
        }

        static string ResolveButler()
        {
            if (!string.IsNullOrWhiteSpace(ButlerPath))
                return ButlerPath;
#if UNITY_EDITOR_OSX
            // Unity launched from the Hub doesn't inherit your shell PATH.
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            foreach (
                var c in new[]
                {
                    Path.Combine(home, "bin", "butler"),
                    "/opt/homebrew/bin/butler",
                    "/usr/local/bin/butler",
                }
            )
                if (File.Exists(c))
                    return c;
#endif
            return "butler"; // resolved via PATH
        }

        // ---------- Menu generation ----------

        public static bool IsMenuUpToDate()
        {
            string expected = BuildMenuSource();
            if (expected == null)
                return !File.Exists(MenuFile);
            return File.Exists(MenuFile) && File.ReadAllText(MenuFile) == expected;
        }

        public static void GenerateMenu()
        {
            string src = BuildMenuSource();
            if (src == null)
            {
                if (File.Exists(MenuFile))
                    AssetDatabase.DeleteAsset(MenuFile);
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(MenuFile));
            File.WriteAllText(MenuFile, src);
            AssetDatabase.ImportAsset(MenuFile);
        }

        static string BuildMenuSource()
        {
            var targets = ItchDeploySettings.instance.targets;
            if (targets.Count == 0)
                return null;

            var sb = new StringBuilder();
            sb.AppendLine(
                "// <auto-generated> by Itch Deploy (Tools > Itch Deploy > Settings). Do not edit."
            );
            sb.AppendLine("using UnityEditor;");
            sb.AppendLine("internal static class ItchDeployMenu");
            sb.AppendLine("{");
            for (int i = 0; i < targets.Count; i++)
            {
                string label = Regex.Replace(targets[i].name ?? "", @"[\\/""%#&_]", "-");
                string literal = (targets[i].name ?? "")
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"");
                sb.AppendLine(
                    $"    [MenuItem(\"Tools/Itch Deploy/Deploy ({label})\", false, {100 + i})]"
                );
                sb.AppendLine(
                    $"    private static void Deploy{i}() => ItchDeploy.ItchDeployer.Deploy(\"{literal}\");"
                );
            }
            sb.AppendLine("}");
            return sb.ToString();
        }

        // ---------- Helpers ----------

        static string SafeFileName(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                s = s.Replace(c, '_');
            return string.IsNullOrWhiteSpace(s) ? "build" : s.Trim();
        }

        static string GetArg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name)
                    return args[i + 1];
            return null;
        }
    }
}
