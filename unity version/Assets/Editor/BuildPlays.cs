using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class BuildPlays
{
    static string Arg(string n, string d) { var a = System.Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == n) return a[i + 1]; return d; }
    static void SetupScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camGo = new GameObject("Main Camera"); camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>(); camGo.AddComponent<AudioListener>();
        var mgr = new GameObject("PlaysGame"); var game = mgr.AddComponent<PlaysGame>(); game.cam = cam;
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
    }
    public static void Screenshot()
    {
        SetupScene();
        var mgr = Object.FindFirstObjectByType<PlaysGame>();
        string pose = Arg("-pose", "menu"); if (pose == "ch1") mgr.DebugPose(1); else if (pose == "ch2") mgr.DebugPose(2); else mgr.ScreenshotPose();
        var cam = Camera.main; cam.aspect = 16f / 9f;
        var canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas) { canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 0.6f; }
        Canvas.ForceUpdateCanvases();
        var rt = new RenderTexture(1600, 900, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply();
        string path = Arg("-shotPath", "/home/hatch/workspace/your_files/playstime-unity-screenshot.png");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Debug.Log("SCREENSHOT SAVED " + path);
    }
    public static void ExportAndroid()
    {
        SetupScene();
        PlayerSettings.companyName = "HoppyHopsy21"; PlayerSettings.productName = "PlaysTime";
        PlayerSettings.bundleVersion = "1.0"; PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.hoppyhopsy21.playstimeunity");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.Mono2x);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
        PlayerSettings.Android.optimizedFramePacing = false;
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
        string outDir = Arg("-exportPath", "/var/tmp/PlaysGradle");
        var opts = new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Main.unity" }, locationPathName = outDir, target = BuildTarget.Android, options = BuildOptions.None };
        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("EXPORT RESULT: " + report.summary.result + " size=" + report.summary.totalSize + " errors=" + report.summary.totalErrors);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
