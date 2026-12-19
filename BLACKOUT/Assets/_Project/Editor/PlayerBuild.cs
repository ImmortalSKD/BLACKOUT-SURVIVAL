using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Blackout.EditorTools
{
    public static class PlayerBuild
    {
        public static void Windows() => Build(BuildTarget.StandaloneWindows64,"Windows/BLACKOUT.exe");
        public static void Android() => Build(BuildTarget.Android,"Android/BLACKOUT.apk");
        public static void ExportAndroid()
        {
            bool original = EditorUserBuildSettings.exportAsGoogleAndroidProject;
            try
            {
                EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
                Build(BuildTarget.Android,"GradleExport");
            }
            finally { EditorUserBuildSettings.exportAsGoogleAndroidProject = original; }
        }
        private static void Build(BuildTarget platform,string name)
        {
            string path=Path.GetFullPath(Path.Combine("Builds",name));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray();
            if (scenes.Length!=4 || !scenes[3].EndsWith("Industrial.unity") || !scenes[0].EndsWith("Boot.unity")) throw new Exception("Verify Boot and scene order");
            var result = BuildPipeline.BuildPlayer(scenes,path,platform,BuildOptions.None);
            if (result.summary.result != BuildResult.Succeeded) throw new Exception("Build failed for "+platform);
            UnityEngine.Debug.Log($"ASTRA built {platform} {result.summary.totalSize} bytes, {result.summary.totalWarnings} warnings.");
        }
    }
}
