using UnityEngine;

public partial class GameUI
{
    void CoopTick()
    {
        if (Coop.PendingStart && tPhase == 0 && GameState.Mode == GameMode.Menu)
        {
            Coop.PendingStart = false;
            StartTransit("CO-OP RUN", Coop.BeginRun);
        }
        if (Coop.WantLobby && page == Page.Main && GameState.Mode == GameMode.Menu) { page = Page.Coop; Coop.WantLobby = false; }
        else if (Coop.WantLobby && GameState.Mode == GameMode.Menu && page != Page.Main && page != Page.Coop) Coop.WantLobby = false;
    }

    public void LeaveCoopPage()
    {
        if (Coop.InRoom) Coop.Cmd("leave");
        page = Page.Main;
    }

    static string SuitName(int suit)
    {
        return Suits.VariantNames[Suits.VariantOf(suit)] + " " + GameSettings.CostumeNames[Suits.CostumeOf(suit)];
    }

    void DrawInviteToast(float W, float H)
    {
        if (Coop.InviteUntil <= Time.unscaledTime || Coop.InviteFrom.Length == 0) return;
        var r = new Rect(W / 2 - 300, 14, 600, 64);
        GUI.Box(r, "", box);
        Rect(new Rect(r.x, r.y, 6, r.height), new Color(0.35f, 0.7f, 1f));
        Text(new Rect(r.x + 20, r.y + 8, 380, 48), Coop.InviteFrom.ToUpper() + " INVITES YOU TO CO-OP", label, Color.white, TextAnchor.MiddleLeft, 13);
        if (Button(new Rect(r.x + 410, r.y + 14, 100, 36), "JOIN", btnSmall)) { Coop.AcceptInvite(); page = Page.Coop; }
        if (Button(new Rect(r.x + 520, r.y + 14, 62, 36), "X", btnSmall)) Coop.InviteUntil = 0f;
    }

}
