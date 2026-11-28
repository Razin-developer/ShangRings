using System.Globalization;
using UnityEngine;

public static class CoopDown
{
    public const float Bleed = 25f, ReviveTime = 3f, ReviveRange = 2f;
    public const int ReviveHearts = 2;
    public static readonly int[] State = new int[2];
    public static readonly float[] Timer = new float[2], Prog = new float[2];
    public static int GuestHp = 5;

    public static bool HostOut { get { return State[0] != 0; } }
    public static bool GuestOut { get { return State[1] != 0; } }
    public static bool Any { get { return State[0] != 0 || State[1] != 0; } }
    static int Me { get { return Coop.IsHost ? 0 : 1; } }
    public static int MeState { get { return Coop.InRun ? State[Me] : 0; } }
    public static int PartnerState { get { return Coop.InRun ? State[1 - Me] : 0; } }
    public static bool MeDown { get { return MeState != 0; } }
    public static int MyHp { get { return Coop.IsGuest ? GuestHp : GameState.PlayerHp; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Clear(); }
    public static void Clear() { State[0] = State[1] = 0; Timer[0] = Timer[1] = Prog[0] = Prog[1] = 0f; GuestHp = Mathf.Max(1, GameState.PlayerMaxHp); }

    public static void HurtGuest(int amount)
    {
        if (State[1] != 0) return;
        GuestHp = Mathf.Max(0, GuestHp - amount);
        if (GuestHp <= 0) OnZero(false);
    }

    public static void Heal(bool guest, int n)
    {
        if (guest) { if (State[1] == 2) return; GuestHp = Mathf.Min(GameState.PlayerMaxHp, GuestHp + n); if (GuestHp > 0) State[1] = 0; }
        else { if (State[0] == 2) return; GameState.Heal(n); if (GameState.PlayerHp > 0) State[0] = 0; }
    }

    public static void OnZero(bool hostBody)
    {
        if (!Coop.HasAvatar) { GameState.GameOver(); return; }
        int i = hostBody ? 0 : 1;
        if (State[i] != 0) return;
        State[i] = 1; Timer[i] = Bleed; Prog[i] = 0f;
        if (hostBody) GameState.PlayerHp = 0;
        BoostDirector.Announce("DOWN!", (hostBody ? "THE HOST" : "THE GUEST") + " IS DOWN - REVIVE THEM", new Color(1f, 0.35f, 0.3f), 3f);
        CheckEnd();
    }

    static void CheckEnd() { if (State[0] != 0 && State[1] != 0) GameState.GameOver(); }

    public static void Tick(float dt, Vector2 hostPos, Vector2 guestPos)
    {
        if (!Any) return;
        if (!Coop.HasAvatar) { if (State[0] != 0) GameState.GameOver(); else Clear(); return; }
        if (State[0] == 1 && GameState.PlayerHp > 0) State[0] = 0;
        if (State[1] == 1 && GuestHp > 0) State[1] = 0;
        float r = ReviveRange * GS.S;
        bool near = (hostPos - guestPos).sqrMagnitude < r * r;
        for (int i = 0; i < 2; i++)
        {
            if (State[i] != 1) continue;
            Timer[i] -= dt;
            if (Timer[i] <= 0f) { State[i] = 2; BoostDirector.Announce("LOST", (i == 0 ? "THE HOST" : "THE GUEST") + " BLED OUT", new Color(1f, 0.3f, 0.25f), 3f); CheckEnd(); continue; }
            if (State[1 - i] == 0 && near) Prog[i] += dt; else Prog[i] = Mathf.Max(0f, Prog[i] - dt * 2f);
            if (Prog[i] >= ReviveTime) Revive(i, i == 0 ? hostPos : guestPos);
        }
    }

    static void Revive(int i, Vector2 at)
    {
        State[i] = 0; Prog[i] = 0f;
        if (i == 0) GameState.PlayerHp = Mathf.Min(GameState.PlayerMaxHp, ReviveHearts); else GuestHp = Mathf.Min(GameState.PlayerMaxHp, ReviveHearts);
        Vfx.Burst(at + Vector2.up * 0.4f, new Color(0.5f, 1f, 0.6f), 30, 5f, 0.16f, 0.7f);
        Vfx.Shockwave(at + Vector2.up * 0.4f, new Color(0.5f, 1f, 0.6f), 3f, 0.5f);
        Sfx.Play("portal", 0.8f, 1.5f);
        if (i == 0) { var p = GameObject.FindWithTag("Player"); var ph = p != null ? p.GetComponent<PlayerHealth>() : null; if (ph != null) ph.Invuln(2f); }
        else Coop.ReviveAvatarInvuln();
        BoostDirector.Announce("REVIVED!", "BACK IN THE FIGHT", new Color(0.5f, 1f, 0.6f), 2.5f);
    }

    static string F(float v) { return v.ToString("0.#", CultureInfo.InvariantCulture); }

    public static string Snap() { return State[0] + "," + State[1] + "," + F(Timer[0]) + "," + F(Timer[1]) + "," + F(Prog[0]) + "," + F(Prog[1]) + "," + RewardChest.Claimed; }

    public static void Apply(string s)
    {
        string[] a = s.Split(',');
        if (a.Length < 7) return;
        var ci = CultureInfo.InvariantCulture; var st = NumberStyles.Float;
        int.TryParse(a[0], out State[0]); int.TryParse(a[1], out State[1]);
        float.TryParse(a[2], st, ci, out Timer[0]); float.TryParse(a[3], st, ci, out Timer[1]);
        float.TryParse(a[4], st, ci, out Prog[0]); float.TryParse(a[5], st, ci, out Prog[1]);
        int c; if (int.TryParse(a[6], out c)) RewardChest.Claimed = c;
    }
}
