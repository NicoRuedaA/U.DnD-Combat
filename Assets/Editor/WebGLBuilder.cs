using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebGLBuilder
{
    private const string OutputPath = "Builds/WebGL";

    [MenuItem("Build/Build WebGL (Portfolio)", false, 100)]
    public static void Build()
    {
        string[] scenes = { "Assets/Scenes/Pruebas/Hex mov/Hex.unity" };

        Directory.CreateDirectory(OutputPath);

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        Debug.Log($"[WebGLBuilder] Starting WebGL build for U.DnD-Combat to '{OutputPath}'...");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"<color=green>[WebGLBuilder] Build succeeded! Size: {summary.totalSize / (1024f * 1024f):F2} MB, Time: {summary.totalTime.TotalSeconds:F1}s</color>");
        }
        else
        {
            Debug.LogError($"[WebGLBuilder] Build failed with result: {summary.result} ({summary.totalErrors} errors)");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
