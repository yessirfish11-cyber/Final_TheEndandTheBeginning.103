using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Item", menuName = "Item/New Item", order = 4)]
public class ItemSO : ScriptableObject
{
    public Sprite icon;
    public string itemName;
    public int maxStack = 99;

    public GameObject gamePrefab;

    [Header("Item Type")]
    public ItemType itemType = ItemType.General;

    [Tooltip("ใช้เมื่อ itemType เป็น Equipment เท่านั้น")]
    public EquipmentType equipmentType = EquipmentType.None;
    
    public enum ItemType
    {
        General,
        Potion,
        Equipment
    }

    public enum EquipmentType
    {
        None,
        Weapon,
        Head,
        Body,
        Legs,
        Shield,
    }
}