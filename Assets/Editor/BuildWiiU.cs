using System.Linq;
using UnityEditor;
using UnityEngine;

public static class BuildWiiU
{
    public static void Build()
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        Debug.Log("[BuildWiiU] scenes: " + scenes.Length);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = @"C:\Users\linka\Downloads\UnityWiiU\build",
            target = BuildTarget.WiiU,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(options);
        RetailPostBuild.Restore(options.locationPathName);
    }
}
