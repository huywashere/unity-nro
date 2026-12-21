using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildWebGLTouch
{
    public static void Build()
    {
        BuildAt("Builds/WebGLTouch", BuildOptions.None);
    }

    public static void BuildDebug()
    {
        BuildAt("Builds/WebGLTouchDebug", BuildOptions.Development | BuildOptions.AllowDebugging);
    }

    public static void BuildMobileInput()
    {
        BuildAt("Builds/WebGLTouchMobileInput", BuildOptions.Development | BuildOptions.AllowDebugging);
    }

    private static void BuildAt(string outputPath, BuildOptions buildOptions)
    {
        var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
            .Select(scene => scene.path).ToArray();
        if (scenes.Length == 0) throw new InvalidOperationException("No enabled Unity scenes");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.WebGL,
            options = buildOptions
        };
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("WebGL build failed: " + report.summary.result);
        UnityEngine.Debug.Log("NRO2 WebGL touch build: " + report.summary.outputPath);
    }
}
