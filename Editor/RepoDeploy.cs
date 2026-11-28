using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using Debug = UnityEngine.Debug;

public static class RepoDeploy
{
    const string RepoPathPreferenceKey = "RepoDeploy.RepoPath";
    const string TargetSubfolder = "";
    static readonly string[] BuildOutputNames = { "index.html", "Build", "TemplateData" };

    [MenuItem("Tools/Repo Deploy/Set Repo Folder...")]
    static void SetRepoFolder()
    {
        string selectedFolder = EditorUtility.OpenFolderPanel(
            "Select the deploy repo",
            EditorPrefs.GetString(RepoPathPreferenceKey, ""),
            ""
        );
        if (!string.IsNullOrEmpty(selectedFolder))
            EditorPrefs.SetString(RepoPathPreferenceKey, selectedFolder);
    }

    [MenuItem("Tools/Repo Deploy/Deploy to Repo")]
    static void Deploy()
    {
        string repoPath = EditorPrefs.GetString(RepoPathPreferenceKey, "");
        if (!Directory.Exists(Path.Combine(repoPath, ".git")))
        {
            EditorUtility.DisplayDialog(
                "Repo Deploy",
                "No valid git repo set. Use Tools > Repo Deploy > Set Repo Folder.",
                "OK"
            );
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Deploy to repo?",
            $"Repo:    {repoPath}\nVersion: {PlayerSettings.bundleVersion}\n\nThis will build WebGL, commit and push.",
            "Build and push",
            "Cancel"
        );
        if (!confirmed)
            return;

        string projectRoot = Path.GetDirectoryName(UnityEngine.Application.dataPath);
        string buildPath = Path.Combine(projectRoot, "Builds", "RepoDeploy");
        if (Directory.Exists(buildPath))
            Directory.Delete(buildPath, true);
        Directory.CreateDirectory(buildPath);

        var buildOptions = new BuildPlayerOptions
        {
            scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
            locationPathName = buildPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        var report = BuildPipeline.BuildPlayer(buildOptions);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[RepoDeploy] Build failed ({report.summary.result}).");
            return;
        }

        string destinationPath = Path.Combine(repoPath, TargetSubfolder);
        Directory.CreateDirectory(destinationPath);
        foreach (string outputName in BuildOutputNames)
        {
            string sourceEntry = Path.Combine(buildPath, outputName);
            string destinationEntry = Path.Combine(destinationPath, outputName);
            if (Directory.Exists(destinationEntry))
                Directory.Delete(destinationEntry, true);
            if (File.Exists(destinationEntry))
                File.Delete(destinationEntry);

            if (Directory.Exists(sourceEntry))
                CopyDirectory(sourceEntry, destinationEntry);
            else if (File.Exists(sourceEntry))
                File.Copy(sourceEntry, destinationEntry);
        }

        PushToRepo(repoPath);
    }

    static void PushToRepo(string repoPath)
    {
        try
        {
            EditorUtility.DisplayProgressBar("Repo Deploy", "Committing and pushing...", 0.5f);

            if (!RunGit(repoPath, out _, "add", "-A"))
                return;

            RunGit(repoPath, out string statusOutput, "status", "--porcelain");
            if (string.IsNullOrWhiteSpace(statusOutput))
            {
                Debug.Log("[RepoDeploy] Nothing changed, nothing to push.");
                return;
            }

            string commitMessage =
                $"Build {PlayerSettings.bundleVersion} {DateTime.Now:yyyy-MM-dd HH:mm}";
            if (!RunGit(repoPath, out _, "commit", "-m", commitMessage))
                return;
            if (!RunGit(repoPath, out _, "push"))
                return;

            Debug.Log($"[RepoDeploy] Pushed '{commitMessage}'.");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    static bool RunGit(string workingDirectory, out string output, params string[] arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "git",
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        foreach (string argument in arguments)
            startInfo.ArgumentList.Add(argument);

        using (var process = Process.Start(startInfo))
        {
            var errorBuilder = new StringBuilder();
            process.ErrorDataReceived += (_, eventArgs) => errorBuilder.AppendLine(eventArgs.Data);
            process.BeginErrorReadLine();
            output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
                Debug.LogError(
                    $"[RepoDeploy] git {string.Join(" ", arguments)} failed:\n{errorBuilder}{output}"
                );
            return process.ExitCode == 0;
        }
    }

    static void CopyDirectory(string sourceDirectory, string destinationDirectory)
    {
        Directory.CreateDirectory(destinationDirectory);
        foreach (string filePath in Directory.GetFiles(sourceDirectory))
            File.Copy(filePath, Path.Combine(destinationDirectory, Path.GetFileName(filePath)));
        foreach (string subdirectoryPath in Directory.GetDirectories(sourceDirectory))
            CopyDirectory(
                subdirectoryPath,
                Path.Combine(destinationDirectory, Path.GetFileName(subdirectoryPath))
            );
    }
}
