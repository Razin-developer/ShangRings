using System.Collections.Generic;
using UnityEngine;

public class HomeScreen : ScreenPage
{
    protected override void Draw(float W, float H)
    {
        Dim(W, H, 0.35f);
        Text(new Rect(0, 70, W, 70), "SHANG-RINGS", title, Gold, TextAnchor.MiddleCenter, 54);
        Text(new Rect(0, 135, W, 30), "THE RINGS  -  ENDLESS", label, new Color(1f, 0.55f, 0.15f), TextAnchor.MiddleCenter, 14);
        Text(new Rect(0, 170, W, 26), "BEST SCORE  " + Leaderboard.Best, label, Gold, TextAnchor.MiddleCenter, 16);
        if (Button(new Rect(W - 130, 16, 110, 34), GameSettings.Muted ? "UNMUTE (M)" : "MUTE (M)", btnSmall)) GameSettings.ToggleMute();

        float bx = W / 2 - 160, by = 240;
        if (Button(new Rect(bx, by, 320, 54), "PLAY")) GameUI.Instance.Transit("ENTERING THE ARENA", GameState.StartRun);
        if (Button(new Rect(bx, by + 68, 320, 54), "LEADERBOARD")) { GameUI.Go(GameUI.Page.Leaderboard); Net.FetchBoard(); }
        if (Button(new Rect(bx, by + 136, 320, 54), "CO-OP  (2 PLAYERS)")) { GameUI.Go(GameUI.Page.Coop); Coop.Connect(); }
        if (Button(new Rect(bx, by + 204, 320, 54), "SETTINGS")) { GameUI.OpenSettings(GameUI.Page.Main); }
#if !UNITY_WEBGL
        if (Button(new Rect(bx, by + 272, 320, 54), "QUIT"))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
#endif
        string who = Net.State == AccountState.LoggedIn ? "SIGNED IN AS " + Net.User.ToUpper() : "OFFLINE MODE";
        Text(new Rect(20, H - 56, 500, 22), who, small, Net.State == AccountState.LoggedIn ? GameSettings.Avatar : new Color(1f, 0.7f, 0.3f));
        if (Net.PendingCount > 0) Text(new Rect(20, H - 34, 500, 22), Net.PendingCount + " SCORE(S) WAITING TO SYNC", small, new Color(1, 1, 1, 0.5f));
        if (Button(new Rect(W - 380, H - 60, 170, 38), "STORY", btnSmall)) GameUI.Instance.ShowStory();
        if (Button(new Rect(W - 570, H - 60, 170, 38), Tutorial.Done ? "TUTORIAL" : "TUTORIAL  *", btnSmall)) GameUI.Instance.Transit("PRACTICE ARENA", Tutorial.Begin);
        if (Button(new Rect(W - 190, H - 60, 170, 38), Net.State == AccountState.LoggedIn ? "LOG OUT" : "SIGN IN", btnSmall))
        { Net.Logout(); GameUI.Go(GameUI.Page.Auth); }
    }
}
