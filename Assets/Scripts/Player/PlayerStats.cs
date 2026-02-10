using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerCombat))]
public class PlayerStats : MonoBehaviour
{
    [Header("Base")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float baseDamage = 20f;

    public bool IsDamageBuffActive { get; private set; }
    public System.Action<bool> OnDamageBuffStateChanged;

    private PlayerController controller;
    private PlayerCombat combat;

    private Coroutine speedRoutine;
    private Coroutine damageRoutine;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        combat = GetComponent<PlayerCombat>();

        ApplyBase();
    }

    private void ApplyBase()
    {
        controller.MoveSpeed = baseMoveSpeed;
        combat.Damage = baseDamage;
    }

    public void Heal(float amount)
    {
        var hp = GetComponent<Health>();
        if (hp != null) hp.Heal(amount);
    }

    public void AddSpeedBuff(float addSpeed, float duration)
    {
        if (speedRoutine != null) StopCoroutine(speedRoutine);
        speedRoutine = StartCoroutine(SpeedBuffRoutine(addSpeed, duration));
    }

    public void AddDamageBuff(float addDamage, float duration)
    {
        if (damageRoutine != null) StopCoroutine(damageRoutine);
        damageRoutine = StartCoroutine(DamageBuffRoutine(addDamage, duration));
    }

    private IEnumerator SpeedBuffRoutine(float addSpeed, float duration)
    {
        controller.MoveSpeed = baseMoveSpeed + addSpeed;
        yield return new WaitForSeconds(duration);
        controller.MoveSpeed = baseMoveSpeed;
        speedRoutine = null;
    }

    private IEnumerator DamageBuffRoutine(float addDamage, float duration)
    {
        IsDamageBuffActive = true;
        OnDamageBuffStateChanged?.Invoke(true);

        combat.Damage = baseDamage + addDamage;
        yield return new WaitForSeconds(duration);
        combat.Damage = baseDamage;

        IsDamageBuffActive = false;
        OnDamageBuffStateChanged?.Invoke(false);

        damageRoutine = null;
    }
}
