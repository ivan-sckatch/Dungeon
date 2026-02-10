using UnityEngine;
using UnityEngine.SceneManagement;

public class WaveManager : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float waveInterval = 10f;

    [Header("Counts")]
    [SerializeField] private int baseEnemiesPerWave = 3;
    [SerializeField] private int addEnemiesPerWave = 1;

    [Header("Scaling per wave")]
    [SerializeField] private float hpMultiplierPerWave = 1.10f;
    [SerializeField] private float dmgMultiplierPerWave = 1.08f;
    [SerializeField] private float speedMultiplierPerWave = 1.02f;

    private EnemySpawner spawner;
    private float timer;
    private int waveIndex;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name != "Game") return;

        spawner = FindFirstObjectByType<EnemySpawner>(FindObjectsInactive.Include);
        if (spawner == null)
        {
            Debug.LogError("[WaveManager] EnemySpawner not found in Game scene.");
            enabled = false;
            return;
        }

        waveIndex = 0;
        timer = waveInterval;

        SpawnWave();
    }

    private void Update()
    {
        //  Àﬁ◊≈¬Œ≈: ÌÂ ÒÔ‡‚ÌËÏ ‚ÌÂ Game
        if (SceneManager.GetActiveScene().name != "Game") return;

        if (spawner == null)
        {
            spawner = FindFirstObjectByType<EnemySpawner>(FindObjectsInactive.Include);
            if (spawner == null) return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = waveInterval;
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        waveIndex++;

        int count = baseEnemiesPerWave + (waveIndex - 1) * addEnemiesPerWave;

        float hpMult = Mathf.Pow(hpMultiplierPerWave, waveIndex - 1);
        float dmgMult = Mathf.Pow(dmgMultiplierPerWave, waveIndex - 1);
        float speedMult = Mathf.Pow(speedMultiplierPerWave, waveIndex - 1);

        for (int i = 0; i < count; i++)
        {
            var enemyObj = spawner.SpawnOne();
            if (enemyObj == null) continue;

            var fsm = enemyObj.GetComponent<EnemyFSM>();
            if (fsm != null)
                fsm.ApplyWaveScaling(waveIndex, hpMult, dmgMult, speedMult);
        }

        Debug.Log($"[WaveManager] Wave {waveIndex} spawned: {count} enemies.");
    }
}
