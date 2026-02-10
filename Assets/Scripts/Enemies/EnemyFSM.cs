using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyFSM : MonoBehaviour
{
    public enum State { Idle, Follow, Attack, Dead }

    [Header("Stats")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float contactDamagePerTick = 5f;
    [SerializeField] private float damageTickInterval = 0.5f;
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private GameObject deathFxPrefab;


    [Header("Refs")]
    [SerializeField] private Health myHealth;

    private Rigidbody2D rb;
    private Transform player;
    private Health playerHealth;
    private State state = State.Idle;

    private float damageTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (myHealth == null) myHealth = GetComponent<Health>();
    }

    private void Start()
    {
        var pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null)
        {
            player = pObj.transform;
            playerHealth = pObj.GetComponent<Health>();
        }

        if (myHealth != null)
            myHealth.OnDied += Die;

        state = State.Follow;
    }

    private void Update()
    {
        if (state == State.Dead) return;
        if (player == null || playerHealth == null || playerHealth.IsDead) { rb.linearVelocity = Vector2.zero; return; }

        float dist = Vector2.Distance(transform.position, player.position);
        state = dist <= attackRange ? State.Attack : State.Follow;

        if (state == State.Attack)
        {
            damageTimer -= Time.deltaTime;
            if (damageTimer <= 0f)
            {
                damageTimer = damageTickInterval;
                playerHealth.TakeDamage(contactDamagePerTick);
            }
        }
        else
        {
            damageTimer = 0f; // reset so first tick happens quickly on next attack
        }
    }

    private void FixedUpdate()
    {
        if (state == State.Dead) return;
        if (player == null) { rb.linearVelocity = Vector2.zero; return; }

        if (state == State.Follow)
        {
            Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
            rb.linearVelocity = dir * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Die()
    {
        state = State.Dead;
        rb.linearVelocity = Vector2.zero;

        if (deathFxPrefab != null)
            Instantiate(deathFxPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }


    private void OnDestroy()
    {
        if (myHealth != null)
            myHealth.OnDied -= Die;
    }

    // Позволяет WaveManager усиливать врага
    public void ApplyWaveScaling(int waveIndex, float hpMult, float dmgMult, float speedMult)
    {
        moveSpeed *= speedMult;
        contactDamagePerTick *= dmgMult;

        if (myHealth != null)
        {
            float newMax = myHealth.MaxHp * hpMult;
            myHealth.SetMaxHp(newMax, healToFull: true);
        }
    }
}
