using UnityEngine;

[CreateAssetMenu(fileName = "New Potion Item", menuName = "Item/Potion Item", order = 5)]
public class PotionItemSO : ItemSO
{
    [Header("Potion Detail")]
    public int healAmount = 20;
}
