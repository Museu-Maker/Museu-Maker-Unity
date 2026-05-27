using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;


public class BuildAll
{

    [MenuItem("Build/Build Windows + Android + WebGL")]
    public static void BuildWindowsAndAndroidAndWebGL()
    {
        string[] scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);

        // Android

        BuildPlayerOptions android = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/Android/Museu Maker.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
         
        BuildPipeline.BuildPlayer(android);

        // Windows

        BuildPlayerOptions windows = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/Windows/Museu Maker.exe", 
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(windows);

        // Web

        BuildPlayerOptions web = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/WebGL/Museu Maker",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(web);
    }

    [MenuItem("Build/Build Windows ")]
    public static void BuildWindows()
    {
        string[] scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);

        // Windows

        BuildPlayerOptions windows = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/Windows/Museu Maker.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(windows);
    }

    [MenuItem("Build/Build Android")]
    public static void BuildAndroid()
    {
        string[] scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);

        // Android

        BuildPlayerOptions android = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/Android/Museu Maker.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(android);
    }

    [MenuItem("Build/Build WebGL")]
    public static void BuildWebGL()
    {
        string[] scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);

        // Web

        BuildPlayerOptions web = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/WebGL/Museu Maker",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(web);
    }



}