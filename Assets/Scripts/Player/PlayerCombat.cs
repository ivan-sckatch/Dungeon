using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float attackCooldown = 0.35f;
    [SerializeField] private float attackRadius = 1.2f;
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Aim")]
    [SerializeField] private bool aimByMouseOnClick = true;
    [SerializeField] private float forwardOffset = 0.6f;

    [Header("FX")]
    [SerializeField] private GameObject slashFxPrefab;
    [SerializeField] private Color normalSlashColor = Color.white;
    [SerializeField] private Color damageBuffSlashColor = Color.black;

    private float cooldown;
    private Vector2 lastMoveDir = Vector2.right;
    private Transform tr;

    private PlayerStats stats;
    private bool damageBuffActive;

    public float Damage
    {
        get => attackDamage;
        set => attackDamage = Mathf.Max(0f, value);
    }

    private void Awake()
    {
        tr = transform;

        stats = GetComponent<PlayerStats>();
        if (stats != null)
        {
            damageBuffActive = stats.IsDamageBuffActive;
            stats.OnDamageBuffStateChanged += OnDamageBuffChanged;
        }
    }

    private void OnDestroy()
    {
        if (stats != null)
            stats.OnDamageBuffStateChanged -= OnDamageBuffChanged;
    }

    private void OnDamageBuffChanged(bool active)
    {
        damageBuffActive = active;
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;

        // направление по движению (для Space)
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 0.01f) lastMoveDir = input.normalized;

        bool spacePressed = Input.GetKeyDown(KeyCode.Space);
        bool mousePressed = Input.GetMouseButtonDown(0);

        if (!spacePressed && !mousePressed) return;
        if (cooldown > 0f) return;

        cooldown = attackCooldown;

        Vector2 dir = lastMoveDir;

        // ЛКМ задаёт направление по клику
        if (aimByMouseOnClick && mousePressed)
        {
            var cam = Camera.main;
            if (cam != null)
            {
                Vector3 mw = cam.ScreenToWorldPoint(Input.mousePosition);
                Vector2 d = (Vector2)mw - (Vector2)tr.position;
                if (d.sqrMagnitude > 0.0001f)
                    dir = d.normalized;
            }
        }

        DoAttack(dir);
    }

    private void DoAttack(Vector2 dir)
    {
        Vector2 center = (Vector2)tr.position + dir * forwardOffset;

        // FX удара
        if (slashFxPrefab != null)
        {
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            var fxGo = Instantiate(slashFxPrefab, center, Quaternion.Euler(0f, 0f, ang));

            // Красим через SimpleFx (если есть)
            var fx = fxGo.GetComponent<SimpleFx>();
            if (fx != null)
            {
                fx.SetTint(damageBuffActive ? damageBuffSlashColor : normalSlashColor);
            }
            else
            {
                // Запасной вариант — красим первый найденный SpriteRenderer
                var sr = fxGo.GetComponentInChildren<SpriteRenderer>(true);
                if (sr != null)
                    sr.color = damageBuffActive ? damageBuffSlashColor : normalSlashColor;
            }
        }

        StopAllCoroutines();
        StartCoroutine(PunchScale());

        // Урон врагам
        var hits = Physics2D.OverlapCircleAll(center, attackRadius, enemyLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            var enemyHealth = hits[i].GetComponent<Health>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(attackDamage);
        }
    }

    private IEnumerator PunchScale()
    {
        Vector3 baseScale = tr.localScale;
        tr.localScale = baseScale * 1.08f;
        yield return new WaitForSeconds(0.06f);
        tr.localScale = baseScale;
    }
}
