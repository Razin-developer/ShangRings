using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    Rigidbody2D rb;
    Animator anim;
    Vector2 input;
    Vector2 knock;

    public void Push(Vector2 v) { knock = v; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogError("[PlayerMovement] No GameObject tagged 'Player' in the scene.");
            return;
        }
        if (player.GetComponent<PlayerMovement>() == null)
            player.AddComponent<PlayerMovement>();
    }

    void Awake()
    {
        anim = GetComponent<Animator>();
        transform.localScale = new Vector3(1.25f, GS.S, 1f);

        var cainos = GetComponent<Cainos.PixelArtTopDown_Basic.TopDownCharacterController>();
        if (cainos != null) cainos.enabled = false;

        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Update()
    {
        input = GameState.Active && !CoopDown.MeDown ? InputHub.Move() : Vector2.zero;

        if (anim != null)
        {
            int dir = -1;
            if (input.x < 0) dir = 3; else if (input.x > 0) dir = 2;
            if (input.y > 0) dir = 1; else if (input.y < 0) dir = 0;
            if (dir >= 0) anim.SetInteger("Direction", dir);
            anim.SetBool("IsMoving", input.sqrMagnitude > 0f);
        }
    }

    void FixedUpdate()
    {
        knock = Vector2.Lerp(knock, Vector2.zero, 10f * Time.fixedDeltaTime);
        if (Abilities.Dashing) rb.linearVelocity = Abilities.DashDir * Abilities.DashSpeed * GS.S;
        else rb.linearVelocity = (input.normalized * speed * Boosts.Move * Coop.GuestMoveMul * (Guard.Active ? Guard.MoveMul : 1f) * (Abilities.Flying ? Abilities.FlySpeedMul : 1f) + knock) * GS.S;

        if (Arena.Instance != null)
        {
            Vector2 p = Arena.Instance.Clamp(rb.position, 0.4f);
            if (p != rb.position) rb.position = p;
        }
    }
}
