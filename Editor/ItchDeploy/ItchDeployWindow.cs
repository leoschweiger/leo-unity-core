using UnityEditor;
using UnityEngine;

namespace ItchDeploy
{
    public class ItchDeployWindow : EditorWindow
    {
        Vector2 scroll;
        bool menuStale;

        [MenuItem("Tools/Itch Deploy/Settings...", false, 0)]
        public static void Open() => GetWindow<ItchDeployWindow>("Itch Deploy");

        [MenuItem("Tools/Itch Deploy/Add Target...", false, 1)]
        public static void AddTargetMenu()
        {
            var w = GetWindow<ItchDeployWindow>("Itch Deploy");
            w.AddTarget();
        }

        void OnEnable() => menuStale = !ItchDeployer.IsMenuUpToDate();

        void AddTarget()
        {
            var s = ItchDeploySettings.instance;
            s.targets.Add(new ItchTarget { name = $"target {s.targets.Count + 1}" });
            s.SaveSettings();
            menuStale = true;
            Repaint();
        }

        void OnGUI()
        {
            var s = ItchDeploySettings.instance;
            bool changed = false;
            int remove = -1;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("Targets", EditorStyles.boldLabel);

            if (s.targets.Count == 0)
                EditorGUILayout.HelpBox(
                    "No targets yet. Click 'Add Target' to create one.",
                    MessageType.Info
                );

            for (int i = 0; i < s.targets.Count; i++)
            {
                var t = s.targets[i];
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUI.BeginChangeCheck();
                    t.name = EditorGUILayout.TextField("Menu name", t.name);
                    t.itchTarget = EditorGUILayout.TextField("itch target", t.itchTarget);
                    t.platform = (ItchPlatform)EditorGUILayout.EnumPopup("Platform", t.platform);
                    t.developmentBuild = EditorGUILayout.Toggle(
                        "Development build",
                        t.developmentBuild
                    );
                    if (EditorGUI.EndChangeCheck())
                        changed = true;

                    if (!ItchDeployer.IsValidTarget(t.itchTarget))
                        EditorGUILayout.HelpBox(
                            "Expected format: user/game:channel",
                            MessageType.Warning
                        );

                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (GUILayout.Button("Deploy...")) // always shows a confirmation dialog
                        {
                            var target = t;
                            EditorApplication.delayCall += () => ItchDeployer.Deploy(target);
                        }
                        if (GUILayout.Button("Remove", GUILayout.Width(70)))
                            remove = i;
                    }
                }
            }

            if (remove >= 0)
            {
                s.targets.RemoveAt(remove);
                changed = true;
            }

            if (GUILayout.Button("Add Target"))
            {
                AddTarget();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Butler (this machine only)", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                ItchDeployer.ButlerPath = EditorGUILayout.TextField(
                    new GUIContent(
                        "Path",
                        "Leave empty to auto-detect (~/bin, Homebrew, or PATH)."
                    ),
                    ItchDeployer.ButlerPath
                );
                if (GUILayout.Button("...", GUILayout.Width(30)))
                {
                    string p = EditorUtility.OpenFilePanel("Locate butler", "", "");
                    if (!string.IsNullOrEmpty(p))
                        ItchDeployer.ButlerPath = p;
                }
            }

            EditorGUILayout.Space();
            if (menuStale)
                EditorGUILayout.HelpBox(
                    "The Tools > Itch Deploy menu is out of date.",
                    MessageType.Warning
                );
            using (new EditorGUI.DisabledScope(!menuStale))
            {
                if (GUILayout.Button("Apply menu changes (recompiles)"))
                {
                    ItchDeployer.GenerateMenu();
                    menuStale = false;
                }
            }
            EditorGUILayout.EndScrollView();

            if (changed)
            {
                s.SaveSettings();
                menuStale = !ItchDeployer.IsMenuUpToDate();
            }
        }
    }
}
