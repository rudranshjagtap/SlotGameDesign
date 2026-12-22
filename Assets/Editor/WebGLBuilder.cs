using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SlotMachine.EditorTools
{
    /// <summary>Builds the game to Build/WebGL from the menu or the command line.</summary>
    public static class WebGLBuilder
    {
        private const string OutputPath = "Build/WebGL";

        [MenuItem("Slot Machine/Build WebGL")]
        public static void Build()
        {
            // The fallback lets the compressed build run on any web server without special headers.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;

            BuildReport report = BuildPipeline.BuildPlayer(
                EditorBuildSettings.scenes, OutputPath, BuildTarget.WebGL, BuildOptions.None);

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException("WebGL build failed, see the console for details.");
            }

            Debug.Log($"WebGL build written to {OutputPath}");
        }
    }
}
