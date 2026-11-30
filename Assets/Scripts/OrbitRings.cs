using UnityEngine;

public class OrbitRings : MonoBehaviour
{
    const int Total = 10;
    public int ready = Total;
    public System.Func<bool> flying;          // true while the owner is flying: the rings spin as a halo under the feet
    float phase;
    Transform owner; SpriteRenderer ownerSr;
    SpriteRenderer[] v = new SpriteRenderer[Total], g = new SpriteRenderer[Total];

    public static OrbitRings Attach(Transform owner, bool blue)
    {
        var go = new GameObject(blue ? "BlueOrbit" : "GoldOrbit");
        go.transform.SetParent(owner, false);
        var o = go.AddComponent<OrbitRings>();
        o.owner = owner;
        o.ownerSr = owner.GetComponentInChildren<SpriteRenderer>();
        Sprite spr = blue ? CoopArt.BlueRingSprite : CoopArt.GoldRingSprite;
        Color glow = blue ? new Color(0.35f, 0.7f, 1f, 0.35f) : new Color(1f, 0.8f, 0.3f, 0.35f);
        for (int i = 0; i < Total; i++)
        {
            var a = new GameObject("R" + i); a.transform.SetParent(go.transform, false);
            o.v[i] = a.AddComponent<SpriteRenderer>(); o.v[i].sprite = spr;
            var b = new GameObject("G"); b.transform.SetParent(a.transform, false);
            o.g[i] = b.AddComponent<SpriteRenderer>(); o.g[i].sprite = GameAssets.Glow; o.g[i].color = glow;
            b.transform.localScale = Vector3.one * 1.8f;
        }
        return o;
    }

    void LateUpdate()
    {
        if (owner == null) return;
        bool show = GameState.Mode == GameMode.Playing;
        bool fly = flying != null && flying();
        phase += Time.deltaTime * (fly ? 5f : 1.8f);
        Vector2 anchor = fly ? (Vector2)owner.position + Vector2.down * 0.1f * GS.S : (Vector2)owner.position + new Vector2(0f, 0.45f) * GS.S;
        int layerId = ownerSr != null ? ownerSr.sortingLayerID : SortingLayer.NameToID(GameState.ActorLayer);
        int ord = ownerSr != null ? ownerSr.sortingOrder : 2;
        for (int i = 0; i < Total; i++)
        {
            bool on = show && i < ready;
            v[i].enabled = on; g[i].enabled = on;
            if (!on) continue;
            float a = phase + i * (Mathf.PI * 2f / Total);
            float sn = Mathf.Sin(a), cs = Mathf.Cos(a);
            bool back = sn > 0f;
            v[i].transform.position = anchor + new Vector2(cs * (fly ? 0.8f : 0.62f), sn * (fly ? 0.3f : 0.22f)) * GS.S;
            float depth = 0.5f - 0.5f * sn;
            float s = Mathf.Lerp(0.2f, 0.32f, depth) * GS.S;
            float flip = 0.25f + 0.75f * Mathf.Abs(Mathf.Cos(Time.time * 3f + i));
            v[i].transform.localScale = new Vector3(s * flip, s, 1f);
            v[i].transform.localRotation = Quaternion.Euler(0f, 0f, sn * 18f);
            v[i].color = back ? new Color(0.7f, 0.7f, 0.7f, 1f) : Color.white;
            v[i].sortingLayerID = g[i].sortingLayerID = layerId;
            v[i].sortingOrder = back ? ord - 1 : ord + 1; g[i].sortingOrder = v[i].sortingOrder - 1;
        }
    }
}
