using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHp = 100f;
    [SerializeField] private float currentHp = 100f;

    public float MaxHp => maxHp;
    public float CurrentHp => currentHp;
    public bool IsDead => currentHp <= 0f;

    public event Action<float, float> OnHealthChanged; // (current, max)
    public event Action OnDied;
    public event Action<float> OnDamaged; // amount


    private void Awake()
    {
        currentHp = Mathf.Clamp(currentHp, 0f, maxHp);
        Notify();
    }

    public void SetMaxHp(float newMax, bool healToFull = true)
    {
        maxHp = Mathf.Max(1f, newMax);
        if (healToFull) currentHp = maxHp;
        currentHp = Mathf.Clamp(currentHp, 0f, maxHp);
        Notify();
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        if (amount <= 0f) return;
        currentHp = Mathf.Min(maxHp, currentHp + amount);
        Notify();
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        if (amount <= 0f) return;

        currentHp = Mathf.Max(0f, currentHp - amount);

        OnDamaged?.Invoke(amount);
        Notify();

        if (currentHp <= 0f)
            OnDied?.Invoke();
    }
        

    private void Notify()
    {
        OnHealthChanged?.Invoke(currentHp, maxHp);
    }
}
