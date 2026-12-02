using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using Debug = UnityEngine.Debug;

public static class RepoDeploy
{
    const string DeployFolderPreferenceKey = "RepoDeploy.DeployFolder";
    static readonly string[] BuildOutputNames = { "index.html", "Build", "TemplateData" };

    [MenuItem("Tools/Repo Deploy/Set Deploy Folder...")]
    static void SetDeployFolder()
    {
        string selectedFolder = EditorUtility.OpenFolderPanel(
            "Select the deploy folder (anywhere inside a git repo)",
            EditorPrefs.GetString(DeployFolderPreferenceKey, ""),
            ""
        );
        if (string.IsNullOrEmpty(selectedFolder))
            return;

        if (FindRepoRoot(selectedFolder) == null)
        {
            EditorUtility.DisplayDialog(
                "Repo Deploy",
                "The selected folder is not inside a git repo.",
                "OK"
            );
            return;
        }

        EditorPrefs.SetString(DeployFolderPreferenceKey, selectedFolder);
    }

    [MenuItem("Tools/Repo Deploy/Deploy to Repo")]
    static void Deploy()
    {
        string deployFolder = EditorPrefs.GetString(DeployFolderPreferenceKey, "");
        string repoRoot = Directory.Exists(deployFolder) ? FindRepoRoot(deployFolder) : null;
        if (repoRoot == null)
        {
            EditorUtility.DisplayDialog(
                "Repo Deploy",
                "No valid deploy folder set. Use Tools > Repo Deploy > Set Deploy Folder.",
                "OK"
            );
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Deploy to repo?",
            $"Repo:    {repoRoot}\nFolder:  {deployFolder}\nVersion: {PlayerSettings.bundleVersion}\n\nThis will build WebGL, commit and push.",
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

        foreach (string outputName in BuildOutputNames)
        {
            string sourceEntry = Path.Combine(buildPath, outputName);
            string destinationEntry = Path.Combine(deployFolder, outputName);
            if (Directory.Exists(destinationEntry))
                Directory.Delete(destinationEntry, true);
            if (File.Exists(destinationEntry))
                File.Delete(destinationEntry);

            if (Directory.Exists(sourceEntry))
                CopyDirectory(sourceEntry, destinationEntry);
            else if (File.Exists(sourceEntry))
                File.Copy(sourceEntry, destinationEntry);
        }

        PushToRepo(repoRoot, deployFolder);
    }

    static string FindRepoRoot(string folderPath)
    {
        var directory = new DirectoryInfo(folderPath);
        while (directory != null)
        {
            string gitPath = Path.Combine(directory.FullName, ".git");
            if (Directory.Exists(gitPath) || File.Exists(gitPath))
                return directory.FullName;
            directory = directory.Parent;
        }
        return null;
    }

    static void PushToRepo(string repoRoot, string deployFolder)
    {
        try
        {
            EditorUtility.DisplayProgressBar("Repo Deploy", "Committing and pushing...", 0.5f);

            string relativeDeployPath = Path.GetRelativePath(repoRoot, deployFolder)
                .Replace('\\', '/');

            if (!RunGit(repoRoot, out _, "add", "-A", "--", relativeDeployPath))
                return;

            RunGit(
                repoRoot,
                out string statusOutput,
                "status",
                "--porcelain",
                "--",
                relativeDeployPath
            );
            if (string.IsNullOrWhiteSpace(statusOutput))
            {
                Debug.Log("[RepoDeploy] Nothing changed, nothing to push.");
                return;
            }

            string commitMessage =
                $"Build {PlayerSettings.bundleVersion} {DateTime.Now:yyyy-MM-dd HH:mm}";
            if (!RunGit(repoRoot, out _, "commit", "-m", commitMessage))
                return;
            if (!RunGit(repoRoot, out _, "push"))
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
