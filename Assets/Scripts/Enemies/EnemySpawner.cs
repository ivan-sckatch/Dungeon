using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;

    private readonly List<Transform> spawnPoints = new List<Transform>();

    private void Awake()
    {
        RebuildSpawnPoints();
    }

    private GameObject FindSpawnersRootEvenIfInactive()
    {
        // Ищет по имени даже если объект выключен
        var allTransforms = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var t in allTransforms)
        {
            if (t != null && t.name == "Spawners")
                return t.gameObject;
        }
        return null;
    }

    private void RebuildSpawnPoints()
    {
        spawnPoints.Clear();

        var root = FindSpawnersRootEvenIfInactive();
        if (root == null)
        {
            Debug.LogWarning("[EnemySpawner] Object 'Spawners' not found (even inactive).");
            return;
        }

        foreach (Transform child in root.transform)
        {
            if (child != null) spawnPoints.Add(child);
        }
    }

    private void CleanupDestroyed()
    {
        for (int i = spawnPoints.Count - 1; i >= 0; i--)
        {
            if (spawnPoints[i] == null) spawnPoints.RemoveAt(i);
        }
    }

    public GameObject SpawnOne()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("[EnemySpawner] Enemy Prefab not assigned.");
            return null;
        }

        CleanupDestroyed();

        if (spawnPoints.Count == 0)
        {
            RebuildSpawnPoints();
            CleanupDestroyed();
        }

        if (spawnPoints.Count == 0)
        {
            Debug.LogError("[EnemySpawner] No valid spawn points found (check object 'Spawners' and its children).");
            return null;
        }

        var p = spawnPoints[Random.Range(0, spawnPoints.Count)];
        if (p == null) return null;

        return Instantiate(enemyPrefab, p.position, Quaternion.identity);
    }
}
    