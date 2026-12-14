using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Jackpot
{
    public static class JackpotBuild
    {
        private const string Destination = "Build/WebGL";
        private const string Scene = "Assets/Scenes/Jackpot.unity";

        [MenuItem("Jackpot/Build WebGL")]
        public static void BuildWeb()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new BuildFailedException("Install Web Build Support for this Unity Editor.");

            PlayerSettings.productName = "Jackpot Arcade";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 760;
            PlayerSettings.WebGL.template = "PROJECT:Jackpot";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

            Directory.CreateDirectory(Destination);
            BuildReport result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Scene },
                locationPathName = Destination,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });
            if (result.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Web build failed: {result.summary.result}");

            Debug.Log($"Web build ready at {Path.GetFullPath(Destination)}");
        }
    }
}
