#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class BuildTools
{
    // GameScene must stay first: it holds the world, the menu screens load on top of it.
    static readonly string[] ScenePaths =
    {
        "Assets/Scenes/GameScene.unity",
        "Assets/Scenes/SplashScene.unity", "Assets/Scenes/LoadingScene.unity", "Assets/Scenes/LoginScene.unity",
        "Assets/Scenes/HomeScene.unity", "Assets/Scenes/LeaderboardScene.unity",
        "Assets/Scenes/SettingsScene.unity", "Assets/Scenes/CoopLobbyScene.unity"
    };

    [MenuItem("SHANG-RINGS/1. Add scenes to Build Settings")]
    public static void AddScene()
    {
        var list = new EditorBuildSettingsScene[ScenePaths.Length];
        for (int i = 0; i < list.Length; i++) list[i] = new EditorBuildSettingsScene(ScenePaths[i], true);
        EditorBuildSettings.scenes = list;
        Debug.Log("[Build] " + list.Length + " scenes are in Build Settings.");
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
            scenes = ScenePaths,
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
