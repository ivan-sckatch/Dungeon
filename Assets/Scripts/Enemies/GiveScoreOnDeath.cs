using UnityEngine;

[RequireComponent(typeof(Health))]
public class GiveScoreOnDeath : MonoBehaviour
{
    [SerializeField] private int scoreOnKill = 1;

    private Health hp;

    private void Awake()
    {
        hp = GetComponent<Health>();
        hp.OnDied += OnDied;
    }

    private void OnDied()
    {
        if (GameManager.I != null)
            GameManager.I.AddKillScore(scoreOnKill);
    }

    private void OnDestroy()
    {
        if (hp != null) hp.OnDied -= OnDied;
    }
}
