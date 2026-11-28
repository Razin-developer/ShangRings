#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class BuildTools
{
    const string ScenePath = "Assets/Scenes/GameScene.unity";

    [MenuItem("SHANG-RINGS/1. Add GameScene to Build Settings")]
    public static void AddScene()
    {
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        Debug.Log("[Build] GameScene is now in Build Settings.");
    }

    [MenuItem("SHANG-RINGS/2. Build WebGL zip for itch.io")]
    public static void BuildWebGL()
    {
        AddScene();
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.runInBackground = false;

        string stamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string dir = Path.GetFullPath("Builds/WebGL");
        try { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
        catch (System.Exception e)
        {
            dir = Path.GetFullPath("Builds/WebGL_" + stamp);
            Debug.LogWarning("[Build] Builds/WebGL is in use (" + e.Message + "). Building into " + dir + " instead.");
        }
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = dir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.LogError("[Build] WebGL build failed. Is the WebGL Build Support module installed (Unity Hub > Installs > Add modules)?");
            return;
        }
        string zip = Path.GetFullPath("Builds/ShangRings-itch.zip");
        try { if (File.Exists(zip)) File.Delete(zip); }
        catch (System.Exception) { zip = Path.GetFullPath("Builds/ShangRings-itch_" + stamp + ".zip"); }
        System.IO.Compression.ZipFile.CreateFromDirectory(dir, zip, System.IO.Compression.CompressionLevel.Optimal, false);
        Debug.Log("[Build] Upload this to itch.io (kind of project: HTML): " + zip);
        EditorUtility.RevealInFinder(zip);
    }
}
#endif
