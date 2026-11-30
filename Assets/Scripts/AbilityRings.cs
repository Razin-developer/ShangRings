using UnityEngine;

/// <summary>Ring effects for the abilities: a dash leaves a trail of ring gates, flight spins a halo of rings under the hero.</summary>
public class AbilityRings : MonoBehaviour
{
    const int Gates = 12, Halo = 8;
    const float GateLife = 0.5f, BurstLife = 0.38f;

    class Gate { public SpriteRenderer sr; public Vector2 pos, dir; public float born = -99f; }

    readonly Gate[] gates = new Gate[Gates];
    readonly SpriteRenderer[] halo = new SpriteRenderer[Halo], haloGlow = new SpriteRenderer[Halo];
    SpriteRenderer pulseA, pulseB, burst;
    Transform owner; SpriteRenderer ownerSr; System.Func<int> state;
    int mode, prev, nextGate;                 // mode: 0 = this player, 1 = remote guest (blue), 2 = remote host (gold)
    Vector2 lastPos, dir = Vector2.down, burstPos;
    float gateT, burstAt = -99f, burstSize; Color burstCol;

    /// <summary>Skill flags from the network (1 = dash, 2 = flight) to 0 none / 1 dash / 2 flight.</summary>
    public static int FromSkill(int s) { return (s & 2) != 0 ? 2 : ((s & 1) != 0 ? 1 : 0); }

    public static AbilityRings Attach(Transform owner, int mode, System.Func<int> state)
    {
        var go = new GameObject("AbilityRings");
        var a = go.AddComponent<AbilityRings>();
        a.owner = owner; a.mode = mode; a.state = state;
        a.ownerSr = owner.GetComponentInChildren<SpriteRenderer>();
        a.lastPos = owner.position;
        Sprite ring = GameAssets.Single("ring");
        for (int i = 0; i < Gates; i++) a.gates[i] = new Gate { sr = Make(go.transform, ring) };
        for (int i = 0; i < Halo; i++) { a.halo[i] = Make(go.transform, ring); a.haloGlow[i] = Make(go.transform, GameAssets.Glow); }
        a.pulseA = Make(go.transform, ring); a.pulseB = Make(go.transform, ring); a.burst = Make(go.transform, ring);
        return a;
    }

    static SpriteRenderer Make(Transform parent, Sprite s)
    {
        var g = new GameObject("fx");
        g.transform.SetParent(parent, false);
        var r = g.AddComponent<SpriteRenderer>();
        r.sprite = s; r.enabled = false;
        return r;
    }

    bool Blue { get { return mode == 1 || (mode == 0 && Coop.IsGuest); } }

    Color Main(int st)
    {
        if (Blue) return st == 2 ? new Color(0.65f, 0.9f, 1f) : new Color(0.45f, 0.75f, 1f);
        return st == 2 ? new Color(1f, 0.93f, 0.6f) : new Color(1f, 0.82f, 0.25f);
    }

    static Color Alpha(Color c, float a) { c.a = a; return c; }

    void Burst(Vector2 at, Color c, float size) { burstAt = Time.time; burstPos = at; burstCol = c; burstSize = size; }

    void LateUpdate()
    {
        if (owner == null) { Destroy(gameObject); return; }
        int st = state != null ? state() : 0;
        if (GameState.Mode != GameMode.Playing || GameState.Over) st = 0;
        Vector2 p = owner.position;
        Vector2 mv = p - lastPos; lastPos = p;
        if (mv.sqrMagnitude > 1e-5f) dir = Vector2.Lerp(dir, mv.normalized, 0.6f).normalized;
        if (mode == 0 && st == 1) dir = Abilities.DashDir;

        if (st != prev)
        {
            if (st == 1) Burst(p, Main(1), 1.6f);
            else if (st == 2) Burst(p, Main(2), 2.4f);
            else if (prev == 2) Burst(p, Main(2), 1.4f);       // landing
            prev = st;
        }

        int layer = ownerSr != null ? ownerSr.sortingLayerID : SortingLayer.NameToID(GameState.ActorLayer);
        int ord = ownerSr != null ? ownerSr.sortingOrder : 2;
        DrawGates(st, p, layer, ord);
        DrawHalo(st, p, layer, ord);
        DrawBurst(layer, ord);
    }

    void DrawGates(int st, Vector2 p, int layer, int ord)
    {
        if (st == 1)
        {
            gateT -= Time.deltaTime;
            if (gateT <= 0f)
            {
                gateT = 0.02f;
                var n = gates[nextGate]; nextGate = (nextGate + 1) % Gates;
                n.pos = p + Vector2.up * 0.4f * GS.S; n.dir = dir; n.born = Time.time;
            }
        }
        Color c = Main(1);
        for (int i = 0; i < Gates; i++)
        {
            var g = gates[i];
            float k = (Time.time - g.born) / GateLife;
            if (k >= 1f || k < 0f) { g.sr.enabled = false; continue; }
            g.sr.enabled = true;
            g.sr.transform.position = g.pos;
            g.sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(g.dir.y, g.dir.x) * Mathf.Rad2Deg);
            g.sr.transform.localScale = new Vector3(Mathf.Lerp(0.16f, 0.3f, k), Mathf.Lerp(0.55f, 0.95f, k), 1f) * GS.S;
            g.sr.color = Alpha(c, (1f - k) * 0.95f);
            g.sr.sortingLayerID = layer; g.sr.sortingOrder = ord - 1;
        }
    }

    void DrawHalo(int st, Vector2 p, int layer, int ord)
    {
        bool on = st == 2;
        float blink = 1f;
        if (on && mode == 0 && (Abilities.Landing || Abilities.FlyLeft < 1f)) blink = 0.55f + 0.45f * Mathf.Sin(Time.time * 22f);
        pulseA.enabled = pulseB.enabled = on;
        for (int i = 0; i < Halo; i++) halo[i].enabled = haloGlow[i].enabled = on;
        if (!on) return;

        Color c = Main(2);
        Vector2 centre = p + Vector2.down * 0.1f * GS.S;
        for (int i = 0; i < Halo; i++)
        {
            float a = Time.time * 5f + i * (Mathf.PI * 2f / Halo);
            float sn = Mathf.Sin(a), cs = Mathf.Cos(a);
            bool back = sn > 0f;
            Vector2 at = centre + new Vector2(cs * 0.8f, sn * 0.3f) * GS.S;
            float s = Mathf.Lerp(0.22f, 0.34f, 0.5f - 0.5f * sn) * GS.S;
            float flip = 0.3f + 0.7f * Mathf.Abs(Mathf.Cos(Time.time * 4f + i));
            halo[i].transform.position = at;
            halo[i].transform.localScale = new Vector3(s * flip, s, 1f);
            halo[i].color = Alpha(back ? c * 0.8f : c, blink);
            halo[i].sortingLayerID = layer; halo[i].sortingOrder = back ? ord - 2 : ord + 1;
            haloGlow[i].transform.position = at;
            haloGlow[i].transform.localScale = Vector3.one * s * 1.9f;
            haloGlow[i].color = Alpha(c, 0.3f * blink);
            haloGlow[i].sortingLayerID = layer; haloGlow[i].sortingOrder = halo[i].sortingOrder - 1;
        }
        for (int j = 0; j < 2; j++)
        {
            var r = j == 0 ? pulseA : pulseB;
            float ph = (Time.time * 1.2f + j * 0.5f) % 1f;
            float s = Mathf.Lerp(0.8f, 2.2f, ph) * GS.S;
            r.transform.position = centre + Vector2.down * 0.1f * GS.S;
            r.transform.localScale = new Vector3(s, s * 0.4f, 1f);
            r.color = Alpha(c, (1f - ph) * 0.6f * blink);
            r.sortingLayerID = layer; r.sortingOrder = ord - 3;
        }
    }

    void DrawBurst(int layer, int ord)
    {
        float k = (Time.time - burstAt) / BurstLife;
        if (k >= 1f || k < 0f) { burst.enabled = false; return; }
        burst.enabled = true;
        float e = 1f - (1f - k) * (1f - k);
        float s = Mathf.Lerp(0.4f, burstSize, e) * GS.S;
        burst.transform.position = burstPos + Vector2.down * 0.1f * GS.S;
        burst.transform.localScale = new Vector3(s, s * 0.6f, 1f);
        burst.color = Alpha(burstCol, (1f - k) * 0.9f);
        burst.sortingLayerID = layer; burst.sortingOrder = ord - 3;
    }
}
