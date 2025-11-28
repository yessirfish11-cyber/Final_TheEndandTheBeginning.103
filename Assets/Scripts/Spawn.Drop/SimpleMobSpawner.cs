using System.Collections.Generic;
using UnityEngine;

public class SimpleMobSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("Prefab ของ Mob ที่จะให้เกิด")]
    public GameObject[] mobPrefabs;

    [Tooltip("จำนวน Mob สูงสุดที่ Spawner นี้สามารถมีได้ในฉาก")]
    public int maxMobs = 3;

    [Tooltip("ระยะเวลาเป็นวินาทีระหว่างการเกิดแต่ละครั้ง")]
    public float spawnCooldown = 10f;

    private float spawnTimer;

    private List<GameObject> spawnedMobs = new List<GameObject>();

    void Start()
    {
        spawnTimer = spawnCooldown;
    }

    void Update()
    {
        HandleSpawning();
    }

    private void HandleSpawning()
    {
        CleanupDeadMobs();

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0 && spawnedMobs.Count < maxMobs)
        {
            SpawnMob();
            spawnTimer = spawnCooldown; 
        }
    }

    private void SpawnMob()
    {
        if (mobPrefabs == null || mobPrefabs.Length == 0)
        {
            Debug.LogError("Mob Prefabs array is empty or not assigned in the Spawner!");
            return;
        }

        int randomIndex = Random.Range(0, mobPrefabs.Length);
        GameObject mobToSpawn = mobPrefabs[randomIndex];

        if (mobToSpawn == null)
        {
            Debug.LogWarning($"The selected slot in the Mob Prefabs array (Index {randomIndex}) is empty.");
            return;
        }
           GameObject newMob = Instantiate(mobToSpawn, transform.position, Quaternion.identity);

        spawnedMobs.Add(newMob);
    }

    private void CleanupDeadMobs()
    {
        for (int i = spawnedMobs.Count - 1; i >= 0; i--)
        {
            if (spawnedMobs[i] == null)
            {
                spawnedMobs.RemoveAt(i);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
