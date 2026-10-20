using System;
using System.Collections.Generic;
using UnityEditor;

namespace ItchDeploy
{
    public enum ItchPlatform
    {
        WebGL,
        Windows64,
        MacOS,
        Linux64,
        Android,
    }

    [Serializable]
    public class ItchTarget
    {
        public string name = "playtest";
        public string itchTarget = "user/game:html5"; // user/game:channel
        public ItchPlatform platform = ItchPlatform.WebGL;
        public bool developmentBuild;

        public BuildTarget BuildTarget =>
            platform switch
            {
                ItchPlatform.WebGL => BuildTarget.WebGL,
                ItchPlatform.Windows64 => BuildTarget.StandaloneWindows64,
                ItchPlatform.MacOS => BuildTarget.StandaloneOSX,
                ItchPlatform.Linux64 => BuildTarget.StandaloneLinux64,
                ItchPlatform.Android => BuildTarget.Android,
                _ => BuildTarget.WebGL,
            };
    }

    [FilePath("ProjectSettings/ItchDeploySettings.asset", FilePathAttribute.Location.ProjectFolder)]
    public class ItchDeploySettings : ScriptableSingleton<ItchDeploySettings>
    {
        public List<ItchTarget> targets = new List<ItchTarget>();

        public void SaveSettings() => Save(true);
    }
}
