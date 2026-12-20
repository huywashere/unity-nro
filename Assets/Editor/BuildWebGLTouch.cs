using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildWebGLTouch
{
    public static void Build()
    {
        var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
            .Select(scene => scene.path).ToArray();
        if (scenes.Length == 0) throw new InvalidOperationException("No enabled Unity scenes");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/WebGLTouch",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("WebGL build failed: " + report.summary.result);
        UnityEngine.Debug.Log("NRO2 WebGL touch build: " + report.summary.outputPath);
    }
}
