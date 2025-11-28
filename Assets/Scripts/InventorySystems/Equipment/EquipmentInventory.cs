using UnityEngine;
using System.Collections.Generic;
using static ItemSO;

public class EquipmentInventory : MonoBehaviour
{
    [Header("References")]
    public Inventory playerInventory;
    public ItemSO EMPTY_ITEM;

    [Header("Player Reference")]
    public Player player;

    [Header("Equipment Slots")]
    
    public EquipmentSlot headSlot;
    public EquipmentSlot bodySlot;
    public EquipmentSlot legsSlot;
    public EquipmentSlot weaponSlot;
    public EquipmentSlot shieldSlot;

    private Dictionary<EquipmentType, EquipmentSlot> equipmentSlots;

    void Start()
    {
        EquipmentSlot[] allSlots = GetComponentsInChildren<EquipmentSlot>();
        foreach (var slot in allSlots)
        {
            slot.inventory = playerInventory;
            slot.equipmentInventory = this; 
            slot.SetThislot(EMPTY_ITEM, 0); 
        }

        equipmentSlots = new Dictionary<EquipmentType, EquipmentSlot>
        {
            
            { EquipmentType.Head, headSlot },
            { EquipmentType.Body, bodySlot },
            { EquipmentType.Legs, legsSlot },
            { EquipmentType.Weapon, weaponSlot },
            { EquipmentType.Shield, shieldSlot }
        };

        if (weaponSlot.allowedType != EquipmentType.Weapon) Debug.LogError("Weapon Slot ตั้งค่า allowedType ไม่ถูกต้อง!");
    }


    public void Equip(InventorySlot fromSlot, EquipmentSlot toSlot)
    {
        if (fromSlot.item.itemType != ItemType.Equipment || fromSlot.item.equipmentType != toSlot.allowedType)
        {
            Debug.LogWarning("พยายามสวมใส่ไอเทมที่ไม่ถูกต้อง!");
            return;
        }

        ItemSO currentlyEquippedItem = toSlot.item;
        int currentlyEquippedStack = toSlot.stack;


        if (currentlyEquippedItem != EMPTY_ITEM)
        {

            player.UnequipModel(currentlyEquippedItem.equipmentType);
            playerInventory.AddItem(currentlyEquippedItem, currentlyEquippedStack);
        }

        toSlot.SetThislot(fromSlot.item, fromSlot.stack);
        playerInventory.RemoveItem(fromSlot);

        if (toSlot.item.itemType == ItemSO.ItemType.Equipment && toSlot.item.gamePrefab != null)
        {
            GameObject modelGO = Instantiate(toSlot.item.gamePrefab);
            ItemObject newModel = modelGO.GetComponent<ItemObject>();

            if (newModel != null)
            {
                player.EquipModel(toSlot.item, newModel);
            }
            else
            {
                Debug.LogError($"Prefab ของ {toSlot.item.itemName} ไม่มี Component ItemObject หรือคลาสที่สืบทอด!");
                Destroy(modelGO);
            }
        }

        Debug.Log($"สวมใส่ {toSlot.item.itemName} ในช่อง {toSlot.allowedType} สำเร็จ");
    }

   
        public void Unequip(EquipmentSlot equipmentSlot)
    {
        if (equipmentSlot.item == EMPTY_ITEM)
        {
            return;
        }

        ItemSO itemToUnequip = equipmentSlot.item;
        int stackToUnequip = equipmentSlot.stack;
        player.UnequipModel(itemToUnequip.equipmentType);

        equipmentSlot.SetThislot(EMPTY_ITEM, 0);
        playerInventory.AddItem(itemToUnequip, stackToUnequip);

        Debug.Log($"ถอดอุปกรณ์ {itemToUnequip.itemName} ออกจากช่อง {equipmentSlot.allowedType} สำเร็จ");
    }
}
