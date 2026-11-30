using UnityEngine;

/// <summary>A full menu screen. It lives in its own scene and draws itself with IMGUI.</summary>
public abstract class ScreenPage : UIKit
{
    protected abstract void Draw(float W, float H);

    void OnGUI()
    {
        GUI.depth = 1;     // GameUI (toasts, fades) stays in front
        EnsureStyles();
        scale = Mathf.Min(Screen.height / 720f, Screen.width / 1000f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        Draw(Screen.width / scale, Screen.height / scale);
    }
}
