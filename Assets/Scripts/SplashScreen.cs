using System.Collections.Generic;
using UnityEngine;

public class SplashScreen : ScreenPage
{
    float start;

    void OnEnable() { start = Time.unscaledTime; }

    void Update()
    {
        float t = Time.unscaledTime - start;
        if (t > 5.0f || (t > 0.4f && (InputHub.MouseDown || InputHub.Pressed(KeyCode.Space) || InputHub.Pressed(KeyCode.Return)))) GameUI.Go(GameUI.Page.Loading);
    }

    protected override void Draw(float W, float H)
    {
        float t = Time.unscaledTime - start;
        Rect(new Rect(0, 0, W, H), Color.black);
        float a1 = Mathf.Clamp01(t / 0.5f) * (1f - Mathf.Clamp01((t - 2.3f) / 0.5f));
        Text(new Rect(0, H / 2 - 50, W, 60), "RAZIN", title, new Color(1f, 1f, 1f, a1), TextAnchor.MiddleCenter, 56);
        Text(new Rect(0, H / 2 + 14, W, 30), "PRESENTS", small, new Color(1f, 0.82f, 0.25f, a1 * Mathf.Clamp01((t - 0.7f) / 0.5f)), TextAnchor.MiddleCenter, 12);
        float a2 = Mathf.Clamp01((t - 2.9f) / 0.7f);
        if (a2 > 0f)
        {
            Text(new Rect(0, H / 2 - 60, W, 80), "SHANG-RINGS", title, new Color(Gold.r, Gold.g, Gold.b, a2), TextAnchor.MiddleCenter, 54);
            Text(new Rect(0, H / 2 + 20, W, 30), "THE RINGS", label, new Color(1f, 0.55f, 0.15f, a2), TextAnchor.MiddleCenter, 14);
        }
        Text(new Rect(0, H - 40, W, 22), "CLICK TO SKIP", small, new Color(1, 1, 1, 0.3f), TextAnchor.MiddleCenter);
    }
}
