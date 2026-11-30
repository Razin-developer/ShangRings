using System.Collections.Generic;
using UnityEngine;

public class LoginScreen : ScreenPage
{
    string user = "", pass = "";

    void OnEnable() { user = Net.User; pass = ""; }

    protected override void Draw(float W, float H)
    {
        Dim(W, H, 0.55f);
        Text(new Rect(0, 60, W, 70), "SHANG-RINGS", title, Gold, TextAnchor.MiddleCenter, 48);
        Rect r = Center(W, H, 540, 400); r.y += 40;
        GUI.Box(r, "", box);
        Text(new Rect(r.x, r.y + 14, r.width, 34), "SIGN IN OR CREATE ACCOUNT", label, Color.white, TextAnchor.MiddleCenter, 14);
        Text(new Rect(r.x + 50, r.y + 70, 200, 24), "USERNAME", small, Color.gray);
        user = Clean(Field(new Rect(r.x + 50, r.y + 94, r.width - 100, 38), user, 16, false, "USERNAME"));
        Text(new Rect(r.x + 50, r.y + 146, 200, 24), "PASSWORD", small, Color.gray);
        pass = Field(new Rect(r.x + 50, r.y + 170, r.width - 100, 38), pass, 72, true, "PASSWORD");
        GUI.enabled = !Net.Busy;
        if (Button(new Rect(r.x + 50, r.y + 230, 205, 44), "LOGIN")) Net.Login(user, pass);
        if (Button(new Rect(r.x + 285, r.y + 230, 205, 44), "REGISTER")) Net.Register(user, pass);
        if (Button(new Rect(r.x + 50, r.y + 288, r.width - 100, 44), "PLAY OFFLINE")) Net.PlayOffline();
        GUI.enabled = true;
        Text(new Rect(r.x + 20, r.y + 340, r.width - 40, 24), Net.Message, small, Net.MessageIsError ? new Color(1f, 0.45f, 0.4f) : new Color(0.6f, 1f, 0.6f), TextAnchor.MiddleCenter);
        Text(new Rect(r.x + 20, r.y + 364, r.width - 40, 22), "NO E-MAIL NEEDED. OFFLINE SCORES SYNC WHEN YOU LOG IN.", small, new Color(1, 1, 1, 0.4f), TextAnchor.MiddleCenter);
    }
}
