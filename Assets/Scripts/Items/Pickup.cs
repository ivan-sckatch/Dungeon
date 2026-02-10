using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum PickupType { Heal, SpeedBuff, DamageBuff }

    [Header("Type")]
    [SerializeField] private PickupType type = PickupType.Heal;

    [Header("Values")]
    [SerializeField] private float healAmount = 30f;

    [SerializeField] private float speedAdd = 2f;
    [SerializeField] private float speedDuration = 8f;

    [SerializeField] private float damageAdd = 15f;
    [SerializeField] private float damageDuration = 8f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var stats = other.GetComponent<PlayerStats>();
        if (stats == null) return;

        switch (type)
        {
            case PickupType.Heal:
                stats.Heal(healAmount);
                break;

            case PickupType.SpeedBuff:
                stats.AddSpeedBuff(speedAdd, speedDuration);
                break;

            case PickupType.DamageBuff:
                stats.AddDamageBuff(damageAdd, damageDuration);
                break;
        }

        Destroy(gameObject);
    }
}
