// Batch-mode Android build for Kabaddi: Tamil Nadu Cup.
// Run from the command line (see tools/build_all.sh); it is not used in the game itself.
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BuildScript
{
    const string ScenePath = "Assets/Scenes/Main.unity";
    const string OutputPath = "Builds/Android/KabaddiTNCup.apk";

    // Invoked as: Unity -batchmode -quit -executeMethod BuildScript.BuildAndroid
    public static void BuildAndroid()
    {
        EnsureScene();

        PlayerSettings.companyName = "KabaddiTNCup";
        PlayerSettings.productName = "Kabaddi: Tamil Nadu Cup";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kabaddi.tncup");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildType = AndroidBuildType.Release;

        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log("BUILD RESULT: " + summary.result + " size=" + summary.totalSize + " errors=" + summary.totalErrors);

        // A failed build must exit non-zero so the loop script knows to retry.
        EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    // The game starts itself on load (Game.Boot), so one empty scene is enough.
    static void EnsureScene()
    {
        if (File.Exists(ScenePath)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }
}
