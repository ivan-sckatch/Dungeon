using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private PlayerAnim playerAnim;

    private Rigidbody2D rb;
    private Vector2 input;

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = Mathf.Max(0f, value);
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Update()
    {
        // Input System: WASD + стрелки
        Vector2 v = Vector2.zero;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v.x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v.y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v.y += 1f;
        }

        if (v.sqrMagnitude > 1f) v.Normalize();
        input = v;

        if (playerAnim != null)
            playerAnim.SetMove(input);
    }

    private void FixedUpdate()
    {
        // Если у тебя Rigidbody2D в Unity 2023/2024, обычно это velocity.
        // Но у тебя используется linearVelocity — оставляю как есть.
        rb.linearVelocity = input * moveSpeed;
    }
}
public class PlayerAnim : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private SpriteRenderer sr;

    private Vector2 lastMove = Vector2.down;

    public void SetMove(Vector2 move)
    {
        float speed = move.sqrMagnitude;

        if (speed > 0.0001f)
            lastMove = move.normalized;

        anim.SetFloat("MoveX", lastMove.x);
        anim.SetFloat("MoveY", lastMove.y);
        anim.SetFloat("Speed", speed);

        // Флип для лево/право из одного side-спрайта
        if (Mathf.Abs(lastMove.x) > Mathf.Abs(lastMove.y))
            sr.flipX = lastMove.x < 0;
    }
}
