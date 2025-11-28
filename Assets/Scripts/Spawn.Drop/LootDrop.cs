using UnityEngine;

[System.Serializable]
public class LootDrop
{
    public ItemSO item;
    [Range(0, 1)]
    public float dropChance = 1f;
    public int dropAmount = 4;
}
