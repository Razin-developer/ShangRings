using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CameraRig : MonoBehaviour
{
    static CameraRig instance;
    public static bool NavalCam;
    static float zoomTarget = 1f, zoomCur = 1f;
    float baseLerp = 1f;
    public static void SetZoom(float z, bool smooth) { zoomTarget = z; if (!smooth) zoomCur = z; }
    public static void Snap() { if (instance != null) instance.SnapToPlayer(); }
    Cainos.PixelArtTopDown_Basic.CameraFollow follow;
    Vector3 baseOffset = new Vector3(0f, 0f, -10f);
    Vector3 shakeOffset;
    float shakeAmp, shakeLeft, shakeTotal;
    Transform player;
    bool wasMenu = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { instance = null; NavalCam = false; zoomTarget = zoomCur = 1f; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<CameraRig>() == null) cam.gameObject.AddComponent<CameraRig>();
    }

    public static void Shake(float amplitude, float seconds)
    {
        if (instance == null || !GameSettings.ScreenShake) return;
        float current = instance.shakeAmp * (instance.shakeLeft / Mathf.Max(0.01f, instance.shakeTotal));
        if (amplitude < current) return;
        instance.shakeAmp = amplitude; instance.shakeLeft = instance.shakeTotal = seconds;
    }

    float baseSize;
    Camera camRef;

    void FitAspect()
    {
        if (camRef == null) camRef = GetComponent<Camera>();
        if (camRef == null || !camRef.orthographic || baseSize <= 0f) return;
        float need = 8f * GS.S / Mathf.Max(0.3f, camRef.aspect);
        camRef.orthographicSize = Mathf.Max(baseSize, need) * zoomCur;
    }

    void Awake()
    {
        instance = this;
        var cam = GetComponent<Camera>();
        if (cam != null && cam.orthographic) { cam.orthographicSize *= GS.S; baseSize = cam.orthographicSize; }
        if (cam != null) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.06f, 0.05f, 0.1f, 1f); }
        follow = GetComponent<Cainos.PixelArtTopDown_Basic.CameraFollow>();
        if (follow != null) baseLerp = follow.lerpSpeed;
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        if (player != null) baseOffset = transform.position - player.position;
        GameState.OnRunStart += SnapToPlayer;
    }

    void OnDestroy() { GameState.OnRunStart -= SnapToPlayer; if (instance == this) instance = null; }

    void SnapToPlayer()
    {
        if (player == null) return;
        transform.position = player.position + baseOffset;
        shakeOffset = Vector3.zero; shakeLeft = 0f;
    }

    void Update()
    {
        if (follow != null) follow.lerpSpeed = NavalCam ? 6f : baseLerp;
        zoomCur = Mathf.MoveTowards(zoomCur, zoomTarget, Time.unscaledDeltaTime * 2.5f);
        transform.position -= shakeOffset;
        shakeOffset = Vector3.zero;

        if (GameState.Mode == GameMode.Menu)
        {
            if (follow != null) follow.enabled = false;
            float t = Time.unscaledTime;
            Vector2 mc = new Vector2(2f, 4f), me = new Vector2(14f, 17f);   // the arena's centre and half-size
            Vector3 center = new Vector3(mc.x + Mathf.Cos(t * 0.13f) * me.x * 0.28f, mc.y + Mathf.Sin(t * 0.09f) * me.y * 0.35f, baseOffset.z);
            transform.position = Vector3.Lerp(transform.position, center, 1.5f * Time.unscaledDeltaTime);
            wasMenu = true;
        }
        else if (wasMenu)
        {
            wasMenu = false;
            if (follow != null) follow.enabled = true;
        }
    }

    void LateUpdate()
    {
        FitAspect();
        if (GameState.Mode != GameMode.Playing || shakeLeft <= 0f) return;
        shakeLeft -= Time.deltaTime;
        float k = Mathf.Clamp01(shakeLeft / Mathf.Max(0.01f, shakeTotal));
        Vector2 r = Random.insideUnitCircle * shakeAmp * k;
        shakeOffset = new Vector3(r.x, r.y, 0f);
        transform.position += shakeOffset;
    }
}
