using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemSpawner : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float spawnInterval = 12f;
    [SerializeField] private int maxItemsOnScene = 3;

    [Header("Room Area (center/size)")]
    [SerializeField] private Vector2 roomCenter = Vector2.zero;
    [SerializeField] private Vector2 roomSize = new Vector2(16f, 8f);

    [Header("Pickups")]
    [SerializeField] private GameObject[] pickupPrefabs;

    private float timer;

    private void Start()
    {
        timer = spawnInterval;
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name != "Game") return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = spawnInterval;
            TrySpawn();
        }
    }

    private void TrySpawn()
    {
        if (pickupPrefabs == null || pickupPrefabs.Length == 0) return;

        int current = FindObjectsByType<Pickup>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
        if (current >= maxItemsOnScene) return;

        Vector2 pos = GetRandomPointInRoom();
        var prefab = pickupPrefabs[Random.Range(0, pickupPrefabs.Length)];
        Instantiate(prefab, pos, Quaternion.identity);
    }

    private Vector2 GetRandomPointInRoom()
    {
        float x = Random.Range(roomCenter.x - roomSize.x / 2f, roomCenter.x + roomSize.x / 2f);
        float y = Random.Range(roomCenter.y - roomSize.y / 2f, roomCenter.y + roomSize.y / 2f);
        return new Vector2(x, y);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(roomCenter, roomSize);
    }
}
