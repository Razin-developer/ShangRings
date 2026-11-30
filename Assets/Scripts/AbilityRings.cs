using UnityEngine;

/// <summary>Ring effects for the abilities: a dash leaves a trail of ring gates, flight adds soft ring waves under the hero (the orbit rings themselves spin as the halo).</summary>
public class AbilityRings : MonoBehaviour
{
    const int Gates = 12;
    const float GateLife = 0.5f, BurstLife = 0.38f;

    class Gate { public SpriteRenderer sr; public Vector2 pos, dir; public float born = -99f; }

    readonly Gate[] gates = new Gate[Gates];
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
        pulseA.enabled = pulseB.enabled = on;
        if (!on) return;
        float blink = 1f;
        if (mode == 0 && (Abilities.Landing || Abilities.FlyLeft < 1f)) blink = 0.55f + 0.45f * Mathf.Sin(Time.time * 22f);
        Color c = Main(2);
        Vector2 centre = p + Vector2.down * 0.2f * GS.S;
        for (int j = 0; j < 2; j++)
        {
            var r = j == 0 ? pulseA : pulseB;
            float ph = (Time.time * 1.2f + j * 0.5f) % 1f;
            float s = Mathf.Lerp(0.8f, 2.2f, ph) * GS.S;
            r.transform.position = centre;
            r.transform.localScale = new Vector3(s, s * 0.4f, 1f);
            r.color = Alpha(c, (1f - ph) * 0.5f * blink);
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
