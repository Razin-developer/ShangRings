using System.Collections.Generic;
using UnityEngine;

public class SettingsScreen : ScreenPage
{
    static readonly string[] SettingsTabs = { "PROFILE", "SOUND", "VISUALS", "PERFORMANCE", "ACCOUNT" };
    int settingsTab;
    string serverField;

    void OnEnable() { serverField = Net.BaseUrl; }

    protected override void Draw(float W, float H)
    {
        Dim(W, H, 0.75f);
        Rect r = Center(W, H, 800, 560);
        GUI.Box(r, "", box);
        Text(new Rect(r.x, r.y + 12, r.width, 40), "SETTINGS", title, Gold, TextAnchor.MiddleCenter, 26);

        float tw = (r.width - 40) / SettingsTabs.Length;
        for (int i = 0; i < SettingsTabs.Length; i++)
        {
            var tr = new Rect(r.x + 20 + i * tw, r.y + 62, tw - 6, 38);
            if (i == settingsTab) Rect(new Rect(tr.x - 2, tr.y - 2, tr.width + 4, tr.height + 4), Gold);
            if (Button(tr, SettingsTabs[i], btnSmall)) settingsTab = i;
        }

        float x = r.x + 50, y = r.y + 124, w = r.width - 100;
        switch (settingsTab)
        {
            case 0: DrawProfile(x, y, w); break;
            case 1:
                GameSettings.Master = Slider(x, y, w, "MASTER", GameSettings.Master); y += 56;
                GameSettings.SfxVol = Slider(x, y, w, "EFFECTS", GameSettings.SfxVol); y += 56;
                GameSettings.MusicVol = Slider(x, y, w, "MUSIC", GameSettings.MusicVol);
                break;
            case 2:
                GameSettings.ParticleDensity = Stepper(x, y, w, "PARTICLES", GameSettings.DensityNames, GameSettings.ParticleDensity); y += 50;
                GameSettings.ScreenShake = Toggle(x, y, w, "SCREEN SHAKE", GameSettings.ScreenShake); y += 50;
                GameSettings.DamageNumbers = Toggle(x, y, w, "DAMAGE NUMBERS", GameSettings.DamageNumbers); y += 50;
                GameSettings.Fullscreen = Toggle(x, y, w, "FULLSCREEN", GameSettings.Fullscreen);
                break;
            case 3:
                string[] fp = new string[GameSettings.FpsOptions.Length];
                for (int i = 0; i < fp.Length; i++) fp[i] = GameSettings.FpsOptions[i] < 0 ? "UNLIMITED" : GameSettings.FpsOptions[i] + " FPS";
                GameSettings.FpsIndex = Stepper(x, y, w, "FPS LIMIT", fp, GameSettings.FpsIndex); y += 50;
                GameSettings.VSync = Toggle(x, y, w, "VSYNC", GameSettings.VSync); y += 50;
                GameSettings.ShowFps = Toggle(x, y, w, "SHOW FPS", GameSettings.ShowFps); y += 50;
                var qn = QualitySettings.names;
                string[] qs = new string[qn.Length + 1];
                qs[0] = "DEFAULT";
                for (int i = 0; i < qn.Length; i++) qs[i + 1] = qn[i].ToUpper();
                GameSettings.Quality = Stepper(x, y, w, "QUALITY", qs, GameSettings.Quality + 1) - 1;
                break;
            case 4: DrawAccount(x, y, w); break;
        }

        if (GUI.changed) { GameSettings.Apply(); MusicPlayer.Refresh(); GUI.changed = false; }

        if (Button(new Rect(r.x + r.width / 2 - 100, r.y + r.height - 66, 200, 46), "BACK"))
        {
            GameSettings.Save();
            if (serverField != null && serverField != Net.BaseUrl) Net.SetServer(serverField);
            GameUI.Go(GameUI.SettingsReturn);
        }
    }

    void DrawProfile(float x, float y, float w)
    {
        Text(new Rect(x, y, 200, 30), "COSTUME", label, Color.white);
        string[] names = GameSettings.CostumeNames;
        for (int i = 0; i < names.Length; i++)
        {
            var cr = new Rect(x + i * 230, y + 34, 210, 250);
            bool sel = i == GameSettings.Costume;
            Rect(new Rect(cr.x - 3, cr.y - 3, cr.width + 6, cr.height + 6), sel ? Gold : new Color(0.3f, 0.25f, 0.3f));
            Rect(cr, new Color(0.1f, 0.09f, 0.14f));
            Texture2D tex = GameAssets.Texture("player_s" + (i == 0 ? "" : i.ToString()));
            if (tex != null)
            {
                float bob = Mathf.Sin(Time.unscaledTime * 3f + i) * 3f;
                GUI.DrawTextureWithTexCoords(new Rect(cr.x + 35, cr.y + 10 + bob, 140, 154), tex, new Rect(0f, 0f, 1f / 6f, 1f));
            }
            Text(new Rect(cr.x, cr.y + 176, cr.width, 24), names[i], small, sel ? Gold : Color.white, TextAnchor.MiddleCenter);
            if (Button(new Rect(cr.x + 25, cr.y + 204, cr.width - 50, 34), sel ? "EQUIPPED" : "EQUIP", btnSmall)) { GameSettings.Costume = i; GameSettings.Save(); }
        }
        for (int v = 0; v < Suits.Variants; v++)
        {
            var sw = new Rect(x + 450 + v * 58, y + 298, 50, 34);
            bool vs = v == GameSettings.Variant;
            Rect(new Rect(sw.x - 3, sw.y - 3, sw.width + 6, sw.height + 6), vs ? Gold : new Color(0.3f, 0.25f, 0.3f));
            Rect(sw, Suits.VariantTint[v] == Color.white ? new Color(0.9f, 0.85f, 0.7f) : Suits.VariantTint[v]);
            if (GUI.Button(sw, GUIContent.none, GUIStyle.none)) { GameSettings.Variant = v; GameSettings.Save(); Sfx.PlayUI("click"); }
        }
        Text(new Rect(x + 430, y + 336, 260, 18), "SUIT COLOUR", small, Color.white, TextAnchor.MiddleCenter);
        Text(new Rect(x, y + 300, 200, 30), "NAME", label, Color.white);
        if (Net.State == AccountState.LoggedIn) Text(new Rect(x + 120, y + 300, 400, 30), Net.User.ToUpper(), label, Gold);
        else GameSettings.ProfileName = Clean(Field(new Rect(x + 120, y + 298, 300, 34), GameSettings.ProfileName, 12, false, "PROFILE NAME")).ToUpper();
    }

    void DrawAccount(float x, float y, float w)
    {
        string st = Net.State == AccountState.LoggedIn ? "SIGNED IN AS " + Net.User.ToUpper() : (Net.State == AccountState.Offline ? "OFFLINE MODE" : "NOT SIGNED IN");
        Text(new Rect(x, y, w, 30), st, label, Net.State == AccountState.LoggedIn ? Gold : new Color(1f, 0.7f, 0.3f));
        Text(new Rect(x, y + 36, w, 24), "SCORES WAITING TO SYNC: " + Net.PendingCount, small, Color.white);
        if (Button(new Rect(x, y + 90, 220, 42), "SYNC NOW", btnSmall)) { Net.SyncNow(); Net.FetchBoard(); Net.FetchMine(); }
        if (GameState.Mode == GameMode.Menu && Button(new Rect(x + 240, y + 90, 220, 42), Net.State == AccountState.LoggedIn ? "LOG OUT" : "SIGN IN", btnSmall))
        { Net.Logout(); GameUI.Go(GameUI.Page.Auth); }
        Text(new Rect(x, y + 148, w, 24), Net.Message, small, Net.MessageIsError ? new Color(1f, 0.45f, 0.4f) : new Color(0.6f, 1f, 0.6f));
    }

    float Slider(float x, float y, float w, string name, float v)
    {
        Text(new Rect(x, y, 200, 30), name, label, Color.white);
        v = GUI.HorizontalSlider(new Rect(x + 220, y + 10, w - 330, 20), v, 0f, 1f);
        Text(new Rect(x + w - 90, y, 90, 30), Mathf.RoundToInt(v * 100) + "%", label, Gold, TextAnchor.MiddleRight);
        return v;
    }

    bool Toggle(float x, float y, float w, string name, bool v)
    {
        Text(new Rect(x, y, 300, 34), name, label, Color.white);
        if (Button(new Rect(x + 220, y, 150, 34), v ? "ON" : "OFF")) { v = !v; GUI.changed = true; }
        return v;
    }

    int Stepper(float x, float y, float w, string name, string[] opts, int idx)
    {
        idx = Mathf.Clamp(idx, 0, opts.Length - 1);
        Text(new Rect(x, y, 300, 34), name, label, Color.white);
        if (Button(new Rect(x + 220, y, 40, 34), "<")) { idx = (idx - 1 + opts.Length) % opts.Length; GUI.changed = true; }
        Text(new Rect(x + 266, y, 200, 34), opts[idx], label, Gold, TextAnchor.MiddleCenter);
        if (Button(new Rect(x + 472, y, 40, 34), ">")) { idx = (idx + 1) % opts.Length; GUI.changed = true; }
        return idx;
    }
}
