using System.Collections.Generic;
using UnityEngine;

public partial class GameUI : UIKit
{
    public enum Page { None, Splash, Loading, Story, Auth, Main, Leaderboard, Settings, Controls, Pause, GameOver, Coop }
    Page page = Page.Main;
    public static GameUI Instance;
    public static Page SettingsReturn = Page.Main;
    SceneFlow flow;

    float fps, fpsTimer; int fpsFrames;
    int lastRank = -1;
    float overAt = -1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (FindAnyObjectByType<GameUI>() == null) new GameObject("GameUI").AddComponent<GameUI>();
    }

    void Awake()
    {
        Instance = this;
        flow = gameObject.AddComponent<SceneFlow>();
        page = Page.Splash;
        GameState.OnReturnToMenu += () => { page = Page.Main; overAt = -1f; BeginFadeOut(); };
        GameState.OnRunStart += () => { page = Page.None; overAt = -1f; };
    }

    void Update()
    {
        FloatingText.Tick(Time.deltaTime);
        fpsFrames++; fpsTimer += Time.unscaledDeltaTime;
        if (fpsTimer >= 0.5f) { fps = fpsFrames / fpsTimer; fpsFrames = 0; fpsTimer = 0f; }

        if (page != lastPage) { lastPage = page; flow.Show(page); }
        UpdateFlow();
        CoopTick();
        if (InputHub.Pressed(KeyCode.M) && GUIUtility.keyboardControl == 0 && !Cinematic.Active) GameSettings.ToggleMute();
        if (page == Page.Auth && Net.State != AccountState.LoggedOut) AfterAuth();
        if (page == Page.Main && Net.State == AccountState.LoggedOut && GameState.Mode == GameMode.Menu) page = Page.Auth;

        if (GameState.Mode == GameMode.Playing)
        {
            if (GameState.Over)
            {
                if (overAt < 0f) { overAt = Time.unscaledTime; page = Page.None; }
                if (page != Page.GameOver && Time.unscaledTime - overAt > 1.1f) { page = Page.GameOver; lastRank = RankOfScore(GameState.Score); }
                return;
            }
            if (InputHub.Pressed(KeyCode.Tab))
            {
                if (page == Page.Controls) Resume();
                else if (page == Page.None) { GameState.SetPaused(true); page = Page.Controls; Sfx.PlayUI("ui_open"); }
            }
            else if (InputHub.Pressed(KeyCode.Escape))
            {
                if (page == Page.None) Pause();
                else if (page == Page.Pause || page == Page.Controls) Resume();
                else if (page == Page.Settings) { GameSettings.Save(); page = SettingsReturn; }
            }
        }
        else if (InputHub.Pressed(KeyCode.Escape))
        {
            if (page == Page.Settings) { GameSettings.Save(); page = SettingsReturn; }
            else if (page == Page.Leaderboard) page = Page.Main;
            else if (page == Page.Coop) LeaveCoopPage();
        }
    }

    void Pause() { GameState.SetPaused(true); page = Page.Pause; Sfx.PlayUI("ui_open"); }
    void Resume() { GameState.SetPaused(false); page = Page.None; Sfx.PlayUI("ui_close"); }

    int RankOfScore(int score)
    {
        var top = Leaderboard.Top(100);
        for (int i = 0; i < top.Count; i++) if (top[i].mine && top[i].score == score) return i + 1;
        return -1;
    }

    void OnGUI()
    {
        EnsureStyles();
        scale = Mathf.Min(Screen.height / 720f, Screen.width / 1000f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float W = Screen.width / scale, H = Screen.height / scale;

        if (GameState.Mode == GameMode.Playing) { DrawHud(W, H); }
        if (GameSettings.ShowFps)
            Text(new Rect(W - 160, H - 30, 150, 24), Mathf.RoundToInt(fps) + " FPS", small, Color.green, TextAnchor.MiddleRight);
        if (GameState.Over && overAt >= 0f) DrawDeathFade(W, H);

        if (page != Page.None && !flow.Ready) Rect(new Rect(0, 0, W, H), new Color(0.02f, 0.01f, 0.05f, 1f));   // while a screen scene loads
        switch (page)
        {
            case Page.Controls: DrawControls(W, H); break;
            case Page.Pause: DrawPause(W, H); break;
            case Page.GameOver: DrawGameOver(W, H); break;
        }
        if (page == Page.Main || page == Page.Coop) DrawInviteToast(W, H);
        DrawTransit(W, H);
    }

    void DrawHud(float W, float H)
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            foreach (var it in FloatingText.Items)
            {
                Vector3 sp = cam.WorldToScreenPoint(new Vector3(it.pos.x, it.pos.y + it.age * 0.8f, 0f));
                if (sp.z < 0f) continue;
                float a = 1f - Mathf.Clamp01((it.age / it.life - 0.6f) / 0.4f);
                var c = it.color; c.a = a;
                Text(new Rect(sp.x / scale - 160, (Screen.height - sp.y) / scale - 12, 320, 24), it.text, label, c, TextAnchor.MiddleCenter, it.size);
            }
        }

        // hearts (pixel hearts, empty ones are dark)
        var oc = GUI.color;
        for (int i = 0; i < GameState.PlayerMaxHp; i++)
        {
            GUI.color = i < GameState.PlayerHp ? new Color(0.95f, 0.18f, 0.25f) : new Color(0.28f, 0.2f, 0.24f);
            GUI.DrawTexture(new Rect(18 + i * 38, 14, 36, 32), heartTex);
        }
        GUI.color = oc;

        int t = Mathf.FloorToInt(GameState.RunTime);
        Text(new Rect(W / 2 - 150, 12, 300, 30), string.Format("{0:00}:{1:00}", t / 60, t % 60), label, Color.white, TextAnchor.MiddleCenter, 22);
        Text(new Rect(W - 320, 14, 300, 26), "SCORE " + GameState.Score, label, Gold, TextAnchor.MiddleRight, 16);
        Text(new Rect(W - 320, 40, 300, 22), "KILLS " + GameState.Kills, small, Color.white, TextAnchor.MiddleRight);
        {
            bool nb = GameState.Score > Leaderboard.Best && Leaderboard.Best > 0;
            Text(new Rect(W - 330, 60, 216, 20), nb ? "NEW BEST!" : "BEST " + Leaderboard.Best, small, nb ? Gold : new Color(1, 1, 1, 0.65f), TextAnchor.MiddleRight);
        }

        if (page == Page.None && !GameState.Over && Button(new Rect(W - 104, 68, 90, 28), "MENU", btnSmall)) Pause();
        if (page == Page.None && !GameState.Over && Button(new Rect(W - 104, 100, 90, 28), GameSettings.Muted ? "UNMUTE" : "MUTE", btnSmall)) GameSettings.ToggleMute();

        // rings (the real ring sprite)
        int ready = TenRing.ReadyCount;
        Text(new Rect(18, H - 96, 420, 20), "RINGS " + ready + "/" + TenRing.Total, small, Gold);
        Texture2D ringTex = GameAssets.Texture("ring");
        for (int i = 0; i < TenRing.Total; i++)
        {
            var r = new Rect(18 + i * 30, H - 76, 28, 28);
            GUI.color = i < ready ? Color.white : new Color(0.3f, 0.26f, 0.2f, 0.7f);
            if (ringTex != null) GUI.DrawTexture(r, ringTex); else Rect(r, Gold);
        }
        GUI.color = oc;

        // volley meter
        float vk = 1f - Mathf.Clamp01(RingLauncher.VolleyLeft / RingLauncher.VolleyCooldown);
        bool vready = RingLauncher.VolleyReady;
        Text(new Rect(18, H - 44, 300, 18), vready ? "5-RING VOLLEY READY  [Q / RIGHT CLICK]" : (vk < 1f ? "VOLLEY RECHARGING" : "VOLLEY: NEED 5 RINGS"), small, vready ? Gold : new Color(1, 1, 1, 0.6f));
        Rect(new Rect(18, H - 24, 200, 8), new Color(0, 0, 0, 0.7f));
        Rect(new Rect(19, H - 23, 198 * vk, 6), vready ? Gold : new Color(0.8f, 0.45f, 0.1f));

        // guard meter
        {
            float gx = W - 300, gy = H - 130;
            string gl = Guard.Active ? "GUARDING" : (Guard.Ready ? (Guard.Left < Guard.MaxTime - 0.05f ? "GUARD RECHARGING" : "GUARD READY  [HOLD E]") : "GUARD COOLDOWN  " + Mathf.CeilToInt(Guard.CooldownLeft) + "s");
            Text(new Rect(gx, gy, 284, 18), gl, small, Guard.Ready ? new Color(0.6f, 0.9f, 1f) : new Color(1, 1, 1, 0.6f), TextAnchor.MiddleRight);
            Rect(new Rect(gx + 40, gy + 20, 244, 8), new Color(0, 0, 0, 0.7f));
            float gk = Guard.Ready ? Guard.Left / Guard.MaxTime : 1f - Guard.CooldownLeft / Mathf.Max(0.01f, Guard.CooldownTotal);
            Rect(new Rect(gx + 41, gy + 21, 242 * Mathf.Clamp01(gk), 6), Guard.Ready ? new Color(0.45f, 0.85f, 1f) : new Color(0.8f, 0.45f, 0.1f));
        }

        {
            float ax = W - 300;
            float dk = Abilities.DashCooldownLeft <= 0f ? 1f : 1f - Abilities.DashCooldownLeft / Abilities.DashCooldown;
            bool dr = Abilities.DashCooldownLeft <= 0f;
            Text(new Rect(ax, H - 166, 284, 18), Abilities.Dashing ? "DASHING" : (dr ? "RING DASH READY  [SHIFT]" : "RING DASH  " + Mathf.CeilToInt(Abilities.DashCooldownLeft) + "s"), small, dr ? Gold : new Color(1, 1, 1, 0.6f), TextAnchor.MiddleRight);
            Rect(new Rect(ax + 40, H - 146, 244, 8), new Color(0, 0, 0, 0.7f));
            Rect(new Rect(ax + 41, H - 145, 242 * Mathf.Clamp01(dk), 6), dr ? Gold : new Color(0.8f, 0.45f, 0.1f));

            bool fr = Abilities.FlyCooldownLeft <= 0f;
            string fl = Abilities.Flying ? "FLYING  " + Abilities.FlyLeft.ToString("0.0") + "s" : (Abilities.Landing ? "FIND CLEAR GROUND" : (fr ? "RING FLIGHT READY  [CTRL]" : "RING FLIGHT  " + Mathf.CeilToInt(Abilities.FlyCooldownLeft) + "s"));
            float fk = Abilities.Flying ? Abilities.FlyLeft / Abilities.FlyTime : (fr ? 1f : 1f - Abilities.FlyCooldownLeft / (Abilities.FlyTime + Abilities.FlyCooldown));
            Text(new Rect(ax, H - 202, 284, 18), fl, small, (fr || Abilities.Flying) ? new Color(0.7f, 0.92f, 1f) : new Color(1, 1, 1, 0.6f), TextAnchor.MiddleRight);
            Rect(new Rect(ax + 40, H - 182, 244, 8), new Color(0, 0, 0, 0.7f));
            Rect(new Rect(ax + 41, H - 181, 242 * Mathf.Clamp01(fk), 6), (fr || Abilities.Flying) ? new Color(0.6f, 0.88f, 1f) : new Color(0.8f, 0.45f, 0.1f));
        }

        // rune pillar teleport
        if (RunePillars.Total > 0)
        {
            var br = new Rect(W - 300, H - 84, 284, 60);
            if (RunePillars.Attuned == 0)
                Text(new Rect(br.x, br.y + 18, br.width, 24), "FIND A RUNE PILLAR TO ATTUNE IT", small, new Color(0.6f, 0.9f, 1f, 0.8f), TextAnchor.MiddleRight);
            else if (RunePillars.CooldownLeft > 0f)
            {
                Text(new Rect(br.x, br.y, br.width, 20), "RUNE TELEPORT  " + Mathf.CeilToInt(RunePillars.CooldownLeft) + "s", small, new Color(0.6f, 0.9f, 1f, 0.8f), TextAnchor.MiddleRight);
                Rect(new Rect(br.x + 40, br.y + 24, 244, 10), new Color(0, 0, 0, 0.7f));
                Rect(new Rect(br.x + 41, br.y + 25, 242 * (1f - RunePillars.CooldownLeft / RunePillars.Cooldown), 8), new Color(0.4f, 0.8f, 1f));
            }
            else if (Button(br, "RUNE TELEPORT READY [T]", btnSmall)) RunePillars.Teleport();
        }

        DrawChestHud(W, H);
        DrawDownHud(W, H);

        // exit direction
        if (PortalArrow.Distance > 0f)
            Text(new Rect(W / 2 - 300, H - 52, 600, 20), "EXIT PORTAL  " + Mathf.RoundToInt(PortalArrow.Distance) + "m", small, new Color(1f, 0.85f, 0.4f, 0.9f), TextAnchor.MiddleCenter);
        Text(new Rect(W / 2 - 330, H - 30, 660, 22), "WASD MOVE   CLICK THROW   Q VOLLEY   SHIFT DASH   CTRL FLY   TAB PAUSE", small, new Color(1, 1, 1, 0.5f), TextAnchor.MiddleCenter);

        if (World.NearPortal)
        {
            Text(new Rect(W / 2 - 250, H - 150, 500, 24), "LEAVING THROUGH THE PORTAL...", label, Gold, TextAnchor.MiddleCenter);
            Rect(new Rect(W / 2 - 150, H - 120, 300, 14), new Color(0, 0, 0, 0.7f));
            Rect(new Rect(W / 2 - 148, H - 118, 296 * Mathf.Clamp01(World.PortalProgress), 10), Gold);
        }
    }


    void DrawControls(float W, float H)
    {
        Dim(W, H, 0.7f);
        Rect r = Center(W, H, 680, 540);
        GUI.Box(r, "", box);
        Text(new Rect(r.x, r.y + 14, r.width, 40), "PAUSED - CONTROLS", title, Gold, TextAnchor.MiddleCenter, 22);
        string[,] rows = {
            { "W A S D / ARROWS", "MOVE" },
            { "LEFT CLICK / SPACE", "THROW ONE RING (HOLD TO REPEAT)" },
            { "RIGHT CLICK / Q", "5-RING VOLLEY (LONG COOLDOWN)" },
            { "HOLD E", "GUARD - BLOCKS HITS (5s METER, REFILLS WHEN RELEASED)" },
            { "T", "TELEPORT TO A RUNE PILLAR (15s)" },
            { "SHIFT", "RING DASH - QUICK UNTOUCHABLE RUSH (3.5s COOLDOWN)" },
            { "CTRL", "RING FLIGHT - FLY OVER OBSTACLES 4s (10s COOLDOWN)" },
            { "TAB / ESC", "CONTROLS / PAUSE MENU" },
            { "PORTAL / CHESTS", "WALK NEAR - NO CLICK NEEDED" },
        };
        for (int i = 0; i < rows.GetLength(0); i++)
        {
            Text(new Rect(r.x + 40, r.y + 72 + i * 38, 280, 30), rows[i, 0], label, Gold, TextAnchor.MiddleLeft, 11);
            Text(new Rect(r.x + 330, r.y + 72 + i * 38, 340, 30), rows[i, 1], small, Color.white);
        }
        Text(new Rect(r.x + 40, r.y + 350, r.width - 80, 40), "WALK NEAR A RUNE PILLAR ONCE TO ATTUNE IT. THE GOLDEN ARROW ALWAYS POINTS TO THE EXIT.", small, new Color(1, 1, 1, 0.6f));
        if (Button(new Rect(r.x + 60, r.y + r.height - 70, 260, 46), "RESUME")) Resume();
        if (Button(new Rect(r.x + r.width - 320, r.y + r.height - 70, 260, 46), "MAIN MENU")) GameState.ReturnToMenu(true);
    }

    void DrawPause(float W, float H)
    {
        Dim(W, H, 0.6f);
        Text(new Rect(0, 130, W, 60), "PAUSED", title, Gold, TextAnchor.MiddleCenter, 44);
        float bx = W / 2 - 170, by = 230;
        if (Button(new Rect(bx, by, 340, 52), "RESUME")) Resume();
        if (Button(new Rect(bx, by + 64, 340, 52), "SETTINGS")) OpenSettings(Page.Pause);
        if (Button(new Rect(bx, by + 128, 340, 52), "CONTROLS")) page = Page.Controls;
        if (Coop.InRun)
        {
            if (Button(new Rect(bx, by + 192, 340, 52), Coop.IsHost ? "END RUN FOR BOTH" : "LEAVE ROOM")) GameState.ReturnToMenu(true);
            return;
        }
        if (Button(new Rect(bx, by + 192, 340, 52), "RESTART RUN")) StartTransit("RESTARTING", () => { GameState.ReturnToMenu(true); GameState.StartRun(); });
        if (Button(new Rect(bx, by + 256, 340, 52), "MAIN MENU (SAVE SCORE)")) GameState.ReturnToMenu(true);
    }

    void DrawDeathFade(float W, float H)
    {
        float t = Time.unscaledTime - overAt;
        float a = Mathf.Clamp01(t / 1.2f);
        // red vignette creeping in from the edges
        for (int i = 0; i < 12; i++)
        {
            float e = i * 22f, al = a * 0.5f * (1f - i / 12f);
            Rect(new Rect(0, e, W, 22), new Color(0.45f, 0f, 0.03f, al));
            Rect(new Rect(0, H - e - 22, W, 22), new Color(0.45f, 0f, 0.03f, al));
            Rect(new Rect(e, 0, 22, H), new Color(0.45f, 0f, 0.03f, al * 0.8f));
            Rect(new Rect(W - e - 22, 0, 22, H), new Color(0.45f, 0f, 0.03f, al * 0.8f));
        }
        Rect(new Rect(0, 0, W, H), new Color(0.12f, 0f, 0.02f, a * 0.55f));
    }

    void DrawGameOver(float W, float H)
    {
        float t = Time.unscaledTime - overAt - 1.1f;
        float k = Mathf.Clamp01(t / 0.6f);
        float pop = 1f + (1f - k) * (1f - k) * 1.2f;
        var m = GUI.matrix;
        GUIUtility.ScaleAroundPivot(new Vector2(pop, pop), new Vector2(W / 2, 170));
        Text(new Rect(0, 130, W, 80), "YOU FELL", title, new Color(1f, 0.25f, 0.2f, k), TextAnchor.MiddleCenter, 60);
        GUI.matrix = m;
        float c = Mathf.Clamp01((t - 0.4f) / 1.2f);
        int t2 = Mathf.FloorToInt(GameState.RunTime);
        Text(new Rect(0, 230, W, 34), "SCORE " + Mathf.RoundToInt(GameState.Score * c), label, new Color(Gold.r, Gold.g, Gold.b, Mathf.Clamp01(t / 0.6f)), TextAnchor.MiddleCenter, 24);
        Text(new Rect(0, 272, W, 26), "KILLS " + Mathf.RoundToInt(GameState.Kills * c) + "    TIME " + string.Format("{0:00}:{1:00}", t2 / 60, t2 % 60), label, new Color(1, 1, 1, Mathf.Clamp01(t / 0.8f)), TextAnchor.MiddleCenter, 14);
        Text(new Rect(0, 300 - 0, W, 26), Leaderboard.LastWasBest ? "NEW PERSONAL BEST!" : "PERSONAL BEST " + Leaderboard.Best, label, Leaderboard.LastWasBest ? new Color(Gold.r, Gold.g, Gold.b, c) : new Color(1, 1, 1, 0.7f * c), TextAnchor.MiddleCenter, 16);
        if (lastRank > 0) Text(new Rect(0, 328, W, 26), "LEADERBOARD RANK #" + lastRank, label, new Color(0.5f, 1f, 0.5f, c), TextAnchor.MiddleCenter, 14);
        if (Net.State != AccountState.LoggedIn) Text(new Rect(0, 356, W, 22), "SAVED OFFLINE - SYNCS WHEN YOU LOG IN", small, new Color(1f, 0.7f, 0.3f, c), TextAnchor.MiddleCenter);
        if (t < 1.4f) return;
        float bx = W / 2 - 160, by = 396;
        if (Coop.InRun)
        {
            Text(new Rect(bx - 60, by - 6, 440, 22), "BOTH PLAYERS RETURN TO THE LOBBY", small, new Color(0.5f, 0.75f, 1f, c), TextAnchor.MiddleCenter);
            if (Button(new Rect(bx, by + 24, 320, 56), "BACK TO LOBBY")) GameState.ReturnToMenu(false);
            return;
        }
        if (Button(new Rect(bx, by, 320, 52), "TRY AGAIN")) StartTransit("ENTERING THE ARENA", GameState.StartRun);
        if (Button(new Rect(bx, by + 66, 320, 52), "MAIN MENU")) GameState.ReturnToMenu(false);
    }

    Page lastPage = (Page)(-1);
    float storyT;
    int storyIdx;
    bool storyStartsGame;
    GUIStyle wrap;
    int tPhase; float tStart; System.Action tAction; string tLabel = "";
    const float FadeIn = 0.25f, Hold = 0.7f, FadeOut = 0.4f;

    void StartTransit(string label, System.Action action)
    {
        if (tPhase != 0) return;
        tPhase = 1; tStart = Time.unscaledTime; tAction = action; tLabel = label;
    }

    void BeginFadeOut() { if (tPhase != 0) return; tPhase = 3; tStart = Time.unscaledTime; tAction = null; }

    public static void Go(Page p) { if (Instance != null) Instance.page = p; }
    public static void OpenSettings(Page back) { SettingsReturn = back; Go(Page.Settings); }
    public void Transit(string label, System.Action action) { StartTransit(label, action); }
    public void ShowStory() { StartStory(false); }

    public void LoadingDone()
    {
        Net.FetchBoard();
        if (Net.State == AccountState.LoggedOut) page = Page.Auth; else AfterAuth();
    }

    void AfterAuth()
    {
        if (!Flow.StorySeen()) StartStory(true);
        else page = Page.Main;
    }

    void StartStory(bool thenPlay) { storyStartsGame = thenPlay; storyIdx = 0; storyT = 0f; page = Page.Story; Cinematic.Begin(FinishStory); }

    void AdvanceStory()
    {
        if (storyT * 38f < Flow.StoryText[storyIdx].Length) { storyT = 999f; return; }
        storyIdx++; storyT = 0f;
        if (storyIdx >= Flow.StoryText.Length) FinishStory();
    }

    void FinishStory()
    {
        Flow.MarkStorySeen();
        if (storyStartsGame) StartTransit("ENTERING THE ARENA", GameState.StartRun);
        else page = Page.Main;
    }

    void UpdateFlow()
    {
        if (tPhase != 0)
        {
            float tt = Time.unscaledTime - tStart;
            if (tPhase == 1 && tt >= FadeIn)
            {
                tPhase = 2; tStart = Time.unscaledTime;
                if (tAction != null) { var a = tAction; tAction = null; a(); }
            }
            else if (tPhase == 2 && tt >= Hold) { tPhase = 3; tStart = Time.unscaledTime; }
            else if (tPhase == 3 && tt >= FadeOut) tPhase = 0;
        }
    }

    void DrawRingSprite(Rect r, float angle, Color tint)
    {
        Texture2D t = GameAssets.Texture("ring");
        var m = GUI.matrix; var o = GUI.color;
        GUIUtility.RotateAroundPivot(angle, r.center);
        GUI.color = tint;
        if (t != null) GUI.DrawTexture(r, t); else Rect(r, Gold);
        GUI.color = o; GUI.matrix = m;
    }

    void DrawFrame(string tex, int frames, int frame, Rect r, bool flip = false)
    {
        Texture2D t = GameAssets.Texture(tex);
        if (t == null) return;
        float w = 1f / frames;
        GUI.DrawTextureWithTexCoords(r, t, flip ? new Rect((frame + 1) * w, 0f, -w, 1f) : new Rect(frame * w, 0f, w, 1f));
    }

    void DrawTransit(float W, float H)
    {
        if (tPhase == 0) return;
        float tt = Time.unscaledTime - tStart;
        float a = tPhase == 1 ? Mathf.Clamp01(tt / FadeIn) : (tPhase == 2 ? 1f : 1f - Mathf.Clamp01(tt / FadeOut));
        Rect(new Rect(0, 0, W, H), new Color(0.02f, 0.01f, 0.04f, a));
        if (a > 0.5f && tPhase != 0 && tLabel.Length > 0)
        {
            float k = tPhase == 2 ? Mathf.Clamp01(tt / Hold) : (tPhase == 3 ? 1f : 0f);
            float al = Mathf.Clamp01((a - 0.5f) * 2f);
            DrawRingSprite(new Rect(W / 2 - 36, H / 2 - 120, 72, 72), Time.unscaledTime * 220f, new Color(1, 1, 1, al));
            Text(new Rect(0, H / 2 - 30, W, 36), tLabel, label, new Color(Gold.r, Gold.g, Gold.b, al), TextAnchor.MiddleCenter, 18);
            Rect(new Rect(W / 2 - 150, H / 2 + 20, 300, 12), new Color(0.3f, 0.22f, 0.1f, al));
            Rect(new Rect(W / 2 - 148, H / 2 + 22, 296 * k, 8), new Color(Gold.r, Gold.g, Gold.b, al));
            Text(new Rect(60, H / 2 + 60, W - 120, 24), Flow.Tips[Mathf.FloorToInt(Time.unscaledTime / 2.2f) % Flow.Tips.Length], small, new Color(1, 1, 1, 0.6f * al), TextAnchor.MiddleCenter);
        }
    }
}
