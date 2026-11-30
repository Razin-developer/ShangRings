using UnityEngine;

/// <summary>Shared IMGUI look: fonts, button styles and drawing helpers used by every menu screen.</summary>
public abstract class UIKit : MonoBehaviour
{
    protected GUIStyle label, title, btn, btnSmall, small, box, field;
    protected Texture2D white, heartTex;
    protected float scale = 1f;

    protected static readonly Color Gold = new Color(1f, 0.82f, 0.25f);
    protected static readonly Color Panel = new Color(0.05f, 0.04f, 0.08f, 0.92f);

    protected void EnsureStyles()
    {
        if (label != null) return;
        white = Texture2D.whiteTexture;
        Font f = GameAssets.PixelFont;
        label = new GUIStyle(GUI.skin.label) { font = f, fontSize = 12, normal = { textColor = Color.white }, alignment = TextAnchor.MiddleLeft, wordWrap = false };
        small = new GUIStyle(label) { fontSize = 9, normal = { textColor = new Color(0.8f, 0.8f, 0.85f) } };
        title = new GUIStyle(label) { fontSize = 40, alignment = TextAnchor.MiddleCenter, normal = { textColor = Gold } };
        btn = new GUIStyle(GUI.skin.button) { font = f, fontSize = 14, alignment = TextAnchor.MiddleCenter };
        btn.normal.background = MakeTex(new Color(0.16f, 0.12f, 0.2f, 1f)); btn.normal.textColor = Color.white;
        btn.hover.background = MakeTex(new Color(0.45f, 0.3f, 0.1f, 1f)); btn.hover.textColor = Gold;
        btn.active.background = MakeTex(new Color(0.7f, 0.45f, 0.1f, 1f)); btn.active.textColor = Color.white;
        btnSmall = new GUIStyle(btn) { fontSize = 10 };
        box = new GUIStyle(GUI.skin.box);
        box.normal.background = MakeTex(Panel);
        field = new GUIStyle(GUI.skin.textField) { font = f, fontSize = 14, alignment = TextAnchor.MiddleLeft };
        heartTex = MakeHeart();
    }

    protected static Texture2D MakeTex(Color c)
    {
        var t = new Texture2D(1, 1) { filterMode = FilterMode.Point };
        t.SetPixel(0, 0, c); t.Apply();
        return t;
    }

    protected static Texture2D MakeHeart()
    {
        string[] rows = { ".##.##.", "#######", "#######", ".#####.", "..###..", "...#..." };
        var t = new Texture2D(9, 8, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        for (int y = 0; y < 8; y++) for (int x = 0; x < 9; x++) t.SetPixel(x, y, Color.clear);
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
            {
                if (rows[r][c] != '#') continue;
                int px = c + 1, py = 6 - r;
                for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++)
                    if (t.GetPixel(px + dx, py + dy).a < 0.5f) t.SetPixel(px + dx, py + dy, new Color(0.15f, 0.04f, 0.06f));
            }
        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
                if (rows[r][c] == '#') t.SetPixel(c + 1, 6 - r, Color.white);   // tinted by GUI.color
        t.SetPixel(2, 5, new Color(1f, 0.8f, 0.85f)); t.SetPixel(2, 4, new Color(1f, 0.8f, 0.85f));
        t.Apply();
        return t;
    }

    protected void Rect(Rect r, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, white); GUI.color = o; }

    protected void Text(Rect r, string s, GUIStyle st, Color c, TextAnchor a = TextAnchor.MiddleLeft, int size = 0)
    {
        var oc = st.normal.textColor; var oa = st.alignment; var os = st.fontSize;
        st.alignment = a; if (size > 0) st.fontSize = size;
        var hv = st.hover.textColor; var ac = st.active.textColor;
        int fs = st.fontSize;
        if (fs >= 15)
        {
            float off = fs >= 28 ? 2f : 1f;
            st.normal.textColor = new Color(0, 0, 0, 0.8f * c.a); NoHover(st);
            GUI.Label(new Rect(r.x + off, r.y + off, r.width, r.height), s, st);
        }
        st.normal.textColor = c; NoHover(st);
        GUI.Label(r, s, st);
        st.normal.textColor = oc; st.alignment = oa; st.fontSize = os; st.hover.textColor = hv; st.active.textColor = ac;
    }

    protected void NoHover(GUIStyle st)
    {
        if (st == null) return;
        Color n = st.normal.textColor;
        st.hover.textColor = n; st.active.textColor = n; st.focused.textColor = n;
        st.onNormal.textColor = n; st.onHover.textColor = n; st.onActive.textColor = n; st.onFocused.textColor = n;
    }

    protected bool Button(Rect r, string s, GUIStyle st = null)
    {
        bool click = GUI.Button(r, s, st ?? btn);
        if (click) Sfx.PlayUI("click");
        return click;
    }

    protected string Field(Rect r, string val, int max, bool secret, string title)
    {
        if (!WebBridge.IsMobileWeb)
            return secret ? GUI.PasswordField(r, val, '*', max, field) : GUI.TextField(r, val, max, field);
        string shown = secret ? new string('*', val.Length) : val;
        if (GUI.Button(r, shown.Length == 0 ? "TAP TO TYPE" : shown, field))
        {
            string res = WebBridge.Prompt(title, val);
            if (res != null) val = res.Length > max ? res.Substring(0, max) : res;
        }
        return val;
    }

    protected void Dim(float W, float H, float a) { Rect(new Rect(0, 0, W, H), new Color(0.02f, 0.01f, 0.05f, a)); }
    protected Rect Center(float W, float H, float w, float h) { return new Rect((W - w) / 2, (H - h) / 2, w, h); }

    protected static string Clean(string s)
    {
        var sb = new System.Text.StringBuilder();
        foreach (char c in s) if (char.IsLetterOrDigit(c) && c < 128 || c == '_') sb.Append(c);
        return sb.ToString();
    }
}
