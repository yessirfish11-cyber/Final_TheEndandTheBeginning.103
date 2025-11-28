using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LootDropPoint : MonoBehaviour
{
    [System.Serializable]
    public class ItemDrop
    {
        public GameObject itemPrefab; 
        [Range(0f, 100f)]
        public float dropPercentage = 50f;
    }

    [Header("Item Configuration (Independent Chances)")]
    public List<ItemDrop> possibleDrops = new List<ItemDrop>(); 

    [Header("Spawn Timing")]
    public float spawnInterval = 5f; 
    public bool isSpawning = true;

    // --------------------------------------------------------------------------------------------------------------------------------

    void Start()
    {
        if (isSpawning)
        {
            StartCoroutine(SpawnLootRoutine());
        }
    }

    IEnumerator SpawnLootRoutine()
    {
        while (isSpawning)
        {
            yield return new WaitForSeconds(spawnInterval); 
            SpawnLoot();
        }
    }

    public void SpawnLoot()
    {
        if (possibleDrops.Count == 0)
        {
            return;
        }

        foreach (var drop in possibleDrops)
        {
            float randomRoll = Random.Range(0f, 100f);

            if (randomRoll <= drop.dropPercentage)
            {
                if (drop.itemPrefab != null)
                {
                    Instantiate(drop.itemPrefab, transform.position, Quaternion.identity);
                    Debug.Log($"Dropped: {drop.itemPrefab.name} ({drop.dropPercentage}%) at {transform.position}", gameObject);
                }
            }
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }
}
