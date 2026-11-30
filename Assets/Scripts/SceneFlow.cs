using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Opens the scene that belongs to the current menu page on top of GameScene and closes the old one.
/// If a scene is not in the build, the same screen script is created on a plain object instead.
/// </summary>
public class SceneFlow : MonoBehaviour
{
    class Entry
    {
        public string scene; public Type screen;
        public AsyncOperation op; public GameObject fallback; public bool opened, closing;
    }

    readonly Dictionary<GameUI.Page, Entry> map = new Dictionary<GameUI.Page, Entry>();
    GameUI.Page wanted = GameUI.Page.None;

    void Awake()
    {
        Add(GameUI.Page.Splash, "SplashScene", typeof(SplashScreen));
        Add(GameUI.Page.Loading, "LoadingScene", typeof(LoadingScreen));
        Add(GameUI.Page.Auth, "LoginScene", typeof(LoginScreen));
        Add(GameUI.Page.Main, "HomeScene", typeof(HomeScreen));
        Add(GameUI.Page.Leaderboard, "LeaderboardScene", typeof(LeaderboardScreen));
        Add(GameUI.Page.Settings, "SettingsScene", typeof(SettingsScreen));
        Add(GameUI.Page.Coop, "CoopLobbyScene", typeof(CoopLobbyScreen));
    }

    void Add(GameUI.Page p, string scene, Type screen) { map[p] = new Entry { scene = scene, screen = screen }; }

    public void Show(GameUI.Page p) { wanted = p; }

    /// <summary>True once the screen for the current page is up (or the page has none).</summary>
    public bool Ready
    {
        get
        {
            Entry e;
            if (!map.TryGetValue(wanted, out e)) return true;
            if (e.fallback != null) return true;
            return e.opened && e.op != null && e.op.isDone;
        }
    }

    void Update()
    {
        foreach (var kv in map)
        {
            Entry e = kv.Value;
            if (kv.Key == wanted) { if (!e.opened && !e.closing) Open(e); }
            else if (e.opened) Close(e);
            if (e.closing && e.op != null && e.op.isDone) { e.closing = false; e.op = null; }
        }
    }

    void Open(Entry e)
    {
        e.opened = true;
        if (Application.CanStreamedLevelBeLoaded(e.scene)) e.op = SceneManager.LoadSceneAsync(e.scene, LoadSceneMode.Additive);
        else { e.fallback = new GameObject(e.scene); e.fallback.AddComponent(e.screen); }
    }

    void Close(Entry e)
    {
        if (e.fallback != null) { Destroy(e.fallback); e.fallback = null; e.opened = false; return; }
        if (e.op == null || !e.op.isDone) return;          // still loading: close it next frame
        e.opened = false; e.closing = true;
        e.op = SceneManager.UnloadSceneAsync(e.scene);
    }
}
