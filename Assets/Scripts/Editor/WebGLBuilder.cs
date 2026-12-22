using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SlotGame.Editor
{
    /// <summary>
    /// Produces the WebGL build in Build/WebGL, from the menu or from the command line with
    /// -executeMethod SlotGame.Editor.WebGLBuilder.Build
    /// </summary>
    public static class WebGLBuilder
    {
        private const string OutputPath = "Build/WebGL";

        [MenuItem("Slot Game/Build WebGL")]
        public static void Build()
        {
            // The fallback lets the compressed build run on servers that do not send a
            // Content-Encoding header, such as GitHub Pages or a simple local server.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = OutputPath,
                target = BuildTarget.WebGL
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException($"WebGL build failed with {report.summary.totalErrors} error(s).");
            }

            Debug.Log($"WebGL build finished: {OutputPath} ({report.summary.totalSize / 1048576f:F1} MB)");
        }
    }
}
