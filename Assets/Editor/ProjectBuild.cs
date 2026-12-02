using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CoreEscape
{
    public static class ProjectBuild
    {
        private const BuildTarget Target = BuildTarget.StandaloneWindows64;

        [MenuItem("Tools/CORE ESCAPE/Build Windows Desktop")]
        public static void Desktop() => Build("Desktop", "CoreEscape", "MainMenu", "Gameplay", "Results", "NetworkDemo");

        [MenuItem("Tools/CORE ESCAPE/Build Windows XR")]
        public static void Xr() => Build("XR", "CoreEscapeXR", "XRDemo");

        public static void All()
        {
            Desktop();
            Xr();
        }

        private static void Build(string folder, string executable, params string[] scenes)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, Target))
                throw new BuildFailedException("Модуль Windows Standalone отсутствует.");

            var options = new BuildPlayerOptions
            {
                locationPathName = Path.Combine("Builds", folder, executable + ".exe"),
                scenes = Array.ConvertAll(scenes, scene => "Assets/Scenes/" + scene + ".unity"),
                target = Target,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };
            foreach (string scene in options.scenes)
            {
                if (!File.Exists(scene))
                    throw new BuildFailedException("Пропущена сцена: " + scene);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(options.locationPathName));
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
            if (summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"{folder}: {summary.result}, ошибок: {summary.totalErrors}");
            Debug.Log($"CORE ESCAPE: {folder} build succeeded at {options.locationPathName} ({summary.totalSize} bytes).");
        }
    }
}
