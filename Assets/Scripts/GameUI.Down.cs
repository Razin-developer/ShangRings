using UnityEngine;

public partial class GameUI
{
    void DrawDownHud(float W, float H)
    {
        if (!Coop.InRun || !CoopDown.Any || GameState.Over || page != Page.None) return;
        int me = Coop.IsGuest ? 1 : 0, other = 1 - me;
        bool meOut = CoopDown.State[me] != 0, otherOut = CoopDown.State[other] != 0;
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
        if (meOut) Rect(new Rect(0, 0, W, H), new Color(0.45f, 0f, 0f, 0.22f + 0.1f * pulse));
        int i = meOut ? me : other;                       // whose bar we are showing: yours first
        bool dead = CoopDown.State[i] == 2;
        Color mine = Coop.IsGuest ? new Color(0.45f, 0.75f, 1f) : new Color(1f, 0.85f, 0.35f);
        Rect(new Rect(0, H * 0.24f - 6, W, 92), new Color(0.1f, 0f, 0f, 0.6f));
        string head = meOut ? (dead ? "YOU ARE OUT" : "YOU ARE DOWN") : (dead ? "PARTNER IS OUT" : "PARTNER IS DOWN");
        Text(new Rect(0, H * 0.24f, W, 40), head, title, meOut ? new Color(1f, 0.4f, 0.35f) : mine, TextAnchor.MiddleCenter, 28);
        string sub = dead ? (meOut ? "WATCH YOUR PARTNER - THE RUN CONTINUES" : "THEY CANNOT BE REVIVED THIS RUN")
                          : (meOut ? "YOUR PARTNER CAN REVIVE YOU - STAY ALIVE" : "STAND NEXT TO THEM TO REVIVE  -  A HEAL ALSO WORKS");
        Text(new Rect(0, H * 0.24f + 40, W, 22), sub, label, Color.white, TextAnchor.MiddleCenter, 11);
        if (dead) return;
        Text(new Rect(0, H * 0.24f + 62, W, 20), "BLEEDS OUT IN " + Mathf.CeilToInt(CoopDown.Timer[i]) + "s", small, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleCenter);
        float bw = 260f, bx = W / 2 - bw / 2, by = H * 0.24f + 96;
        Rect(new Rect(bx - 2, by - 2, bw + 4, 14), new Color(0, 0, 0, 0.8f));
        Rect(new Rect(bx, by, bw * Mathf.Clamp01(CoopDown.Prog[i] / CoopDown.ReviveTime), 10), new Color(0.5f, 1f, 0.6f));
    }
}
