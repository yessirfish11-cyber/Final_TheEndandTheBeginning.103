using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class Inventory : MonoBehaviour
{
    [Header("Inventory")]
    public ItemSO EMPTY_ITEM;
    public Transform slotPrefab;
    public Transform InventoryPanel;
    protected GridLayoutGroup gridLayoutGroup;

    public int slotAmount = 30;
    public InventorySlot[] inventorySlots;

    [Header("Inventory")]
    public RectTransform miniCanvas;
    [SerializeField] protected InventorySlot rightClickSlot;

    void Awake()
    {
        gridLayoutGroup = InventoryPanel.GetComponent<GridLayoutGroup>();
        CreateInventorySlots();
    }

    public void MakeThisToTopPlater(bool toTop)
    {
        transform.GetComponent<Canvas>().sortingOrder = toTop ? 1 : -1;
    }
    public virtual void AddItem(ItemSO item, int amount)
    {
        if (inventorySlots == null || inventorySlots.Length == 0)
        {
            Debug.LogWarning("InventorySlots not initialized yet. Calling CreateInventorySlots().");
            CreateInventorySlots();
        }

        InventorySlot slot = IsEmptySlotLeft(item);
        if(slot == null)
        {
            DropItem(item, amount);
            return;
        }
        slot.MergeThisSlot(item, amount);
        
    }

    public void UseItem(InventorySlot inventorySlot)
    {
        Player player = GameManager._instance.player;
        if (player == null)
        {
            Debug.LogError("Player object is missing from GameManager. Cannot use item.");
            OnFinishMiniCanvas();
            return;
        }

        ItemSO item = inventorySlot.item;
        if (item.gamePrefab == null)
        {
            Debug.LogError($"Item '{item.itemName}' has no gamePrefab assigned. Cannot use.");
            OnFinishMiniCanvas();
            return;
        }

        GameObject itemGameObject = Instantiate(item.gamePrefab);

        ItemObject itemObjectComponent = itemGameObject.GetComponent<ItemObject>();

        if (itemObjectComponent != null)
        {
            itemObjectComponent.UseItem(player);
        }
        else
        {
            Debug.LogError($"Prefab missing ItemObject/PotionObject component: {item.itemName}");
            Destroy(itemGameObject);
        }

        OnFinishMiniCanvas();
    }

    public void DropItem()
    {
        ItemSpawner.Instance.SpawnItem(rightClickSlot.item, rightClickSlot.stack);
        DestroyItem();
    }
    public void DropItem(ItemSO item, int amount)
    {
        ItemSpawner.Instance.SpawnItem(item, amount);
    }

    public void DestroyItem()
    {
        rightClickSlot.SetThislot(EMPTY_ITEM, 0);
        OnFinishMiniCanvas();
    }

    public void RemoveItem(InventorySlot slot)
    {
        slot.SetThislot(EMPTY_ITEM, 0);
    }

    public void SortItem(bool Ascending = true)
    {
        SetLayoutControlChild(true);

        List<InventorySlot> slotHaveItem = new List<InventorySlot>();
        foreach (InventorySlot slot in inventorySlots)
        {
            if(slot.item != EMPTY_ITEM)
                slotHaveItem.Add(slot);
        }

        var sortArray = Ascending ?
            slotHaveItem.OrderBy(Slot => Slot.item.name). ToArray() :
            slotHaveItem.OrderByDescending(Slot => Slot.item.name). ToArray();

        foreach (InventorySlot slot in inventorySlots)
        {
            Destroy(slot.gameObject);
        }

        CreateInventorySlots();

        foreach(InventorySlot slot in sortArray)
        {
            AddItem(slot.item, slot.stack);
        }
    }

    public virtual void CreateInventorySlots()
    {
        inventorySlots = new InventorySlot[slotAmount];
        for(int i = 0; i < slotAmount; i++)
        {
            Transform slot = Instantiate(slotPrefab, InventoryPanel);
            InventorySlot invSlot = slot.GetComponent<InventorySlot>();

            inventorySlots[i] = invSlot;
            invSlot.inventory = this;
            invSlot.SetThislot(EMPTY_ITEM, 0);
        }
    }

    public InventorySlot IsEmptySlotLeft(ItemSO itemChecker = null, InventorySlot itemSlot = null)
    {
        InventorySlot firstEmptySlot = null;
        foreach (InventorySlot slot in inventorySlots)
        {
            if(slot == itemSlot)
                continue;

            if (itemChecker == EMPTY_ITEM && slot.item == EMPTY_ITEM)
            {
                return slot; 
            }

            if (slot.item == itemChecker)
                {
                    if(slot.stack < slot.item.maxStack)
                    {
                        return slot;
                    }
                }
            else if(slot.item == EMPTY_ITEM && firstEmptySlot == null)
                firstEmptySlot = slot;
        }
        return firstEmptySlot;
    }

    public void SetLayoutControlChild(bool isControlled)
    {
        gridLayoutGroup.enabled = isControlled;
    }


    public void SetRightClickSLot(InventorySlot slot)
    {
        rightClickSlot = slot;
    }

    public void OpenMiniCanvas(Vector2 clickPosition, InventorySlot slot)
    {
        rightClickSlot = slot;
        miniCanvas.position = clickPosition;
        miniCanvas.gameObject.SetActive(true);
    }

    public void OnFinishMiniCanvas()
    {
        rightClickSlot = null;
        miniCanvas.gameObject.SetActive(false);
    }

    public void SplitStackItem()
    {
        if (rightClickSlot == null || rightClickSlot.item == EMPTY_ITEM || rightClickSlot.stack <= 1)
        {
            OnFinishMiniCanvas();
            return;
        }

        InventorySlot targetSlot = IsEmptySlotLeft(EMPTY_ITEM, null);

        if (targetSlot == null)
        {
            Debug.Log("No empty slot available to split the item into.");
            OnFinishMiniCanvas();
            return;
        }

        int totalStack = rightClickSlot.stack;
        int amountToMove = Mathf.CeilToInt(totalStack / 2f);
        int amountToKeep = totalStack - amountToMove;

        rightClickSlot.stack = amountToKeep;
        rightClickSlot.CheckShowText();

        targetSlot.SetThislot(rightClickSlot.item, amountToMove);

        OnFinishMiniCanvas();
    }
}
