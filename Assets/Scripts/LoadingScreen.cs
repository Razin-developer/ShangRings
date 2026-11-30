using System.Collections.Generic;
using UnityEngine;

public class LoadingScreen : ScreenPage
{
    float start, shown;
    bool done;

    void OnEnable()
    {
        start = Time.unscaledTime; shown = 0f; done = false;
        StartCoroutine(Flow.Preload());
    }

    void Update()
    {
        shown = Mathf.MoveTowards(shown, Flow.Progress, Time.unscaledDeltaTime * 0.9f);
        if (!done && Flow.Loaded && shown >= 0.999f && Time.unscaledTime - start > 1.4f) { done = true; GameUI.Instance.LoadingDone(); }
    }

    protected override void Draw(float W, float H)
    {
        float t = Time.unscaledTime - start;
        Rect(new Rect(0, 0, W, H), new Color(0.03f, 0.02f, 0.06f, 1f));
        Text(new Rect(0, H / 2 - 60, W, 50), "LOADING", title, Gold, TextAnchor.MiddleCenter, 34);
        Rect(new Rect(W / 2 - 252, H / 2 + 6, 504, 22), new Color(0.3f, 0.22f, 0.1f));
        Rect(new Rect(W / 2 - 250, H / 2 + 8, 500, 18), new Color(0.05f, 0.04f, 0.08f));
        Rect(new Rect(W / 2 - 250, H / 2 + 8, 500 * shown, 18), Gold);
        Text(new Rect(0, H / 2 + 36, W, 24), (Flow.Loaded ? "READY" : "LOADING " + Flow.Step) + "  " + Mathf.RoundToInt(shown * 100f) + "%", small, Color.white, TextAnchor.MiddleCenter);
        Text(new Rect(60, H - 90, W - 120, 24), Flow.Tips[Mathf.FloorToInt(t / 2.6f) % Flow.Tips.Length], small, new Color(1f, 1f, 1f, 0.6f), TextAnchor.MiddleCenter);
    }
}
