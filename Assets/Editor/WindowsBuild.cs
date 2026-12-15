using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class WindowsBuild
{
    [MenuItem("Tools/Build Windows x64")]
    public static void BuildWindows()
    {
        string projectRoot = Directory.GetParent(UnityEngine.Application.dataPath).FullName;
        string outputDirectory = Path.Combine(projectRoot, "Builds", "Windows");
        Directory.CreateDirectory(outputDirectory);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = GetEnabledScenes(),
            locationPathName = Path.Combine(outputDirectory, "The Last Rebellion.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            UnityEngine.Debug.Log("Windows build completed: " + options.locationPathName);
            EditorApplication.Exit(0);
        }
        else
        {
            UnityEngine.Debug.LogError("Windows build failed: " + report.summary.result);
            EditorApplication.Exit(1);
        }
    }

    private static string[] GetEnabledScenes()
    {
        var scenes = EditorBuildSettings.scenes;
        var enabled = new System.Collections.Generic.List<string>();
        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (scene.enabled)
                enabled.Add(scene.path);
        }
        return enabled.ToArray();
    }
}
