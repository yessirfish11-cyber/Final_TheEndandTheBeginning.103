using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingInventory : Inventory
{
    [Header("Crafting")]
    public Inventory mainInventory;
    public OutputSlot outputSlot;

    [Header("Craft Recipe")]
    public CraftRecipe[] craftRecipes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gridLayoutGroup = InventoryPanel.GetComponent<GridLayoutGroup>();
        CreateInventorySlots();
    }



    public override void CreateInventorySlots()
    {
        foreach (Transform child in InventoryPanel)
        {
            Destroy(child.gameObject);
        }

        inventorySlots = new CraftingSlot[slotAmount];
        for (int i = 0; i < slotAmount; i++)
        {
            Transform slot = Instantiate(slotPrefab, InventoryPanel);
            CraftingSlot craSlot = slot.GetComponent<CraftingSlot>();

            inventorySlots[i] = craSlot;
            craSlot.inventory = mainInventory;
            craSlot.craftInventory = this;
            craSlot.ClearThisCraftSlot();
        }
    }

    public override void AddItem(ItemSO item, int amount)
    {
        Debug.Log("Cannot Use This On Craft Inventory");
    }

    public void UseCraftMaterials()
    {
        foreach(CraftingSlot cSlot in inventorySlots)
        {
            if(cSlot.item != EMPTY_ITEM)
            {
                cSlot.UseItem();
            }
        }

        CheckAllCraftRecipe();
    }
    public bool CheckItemRecipe(CraftRecipe craftRecipe)
    {
        bool matchesTheRecipe = true;
        for(int i = 0; i < inventorySlots.Length; i++)
        {
            if (craftRecipe.recipeItems[i] == null && inventorySlots[i].item == EMPTY_ITEM)
                continue;
            else
            {
                if (inventorySlots[i].item != craftRecipe.recipeItems[i])
                {
                    matchesTheRecipe = false;
                    break;
                }
            }
        }

        return matchesTheRecipe;
    }

    public void CheckAllCraftRecipe()
    {
        if(craftRecipes == null)
        {
            Debug.LogError("No recipes in array");
            return;
        }

        CraftRecipe currentRecipe = null;

        foreach(CraftRecipe craftRecipe in craftRecipes)
        {
            if (CheckItemRecipe(craftRecipe))
            {
                currentRecipe = craftRecipe;
                break;
            }
        }

        if (currentRecipe == null)
            outputSlot.ClearThisCraftSlot();
        else
            outputSlot.SetThislot(currentRecipe.outputItem, currentRecipe.outputStack);
    }
    public void ReturnAllToMainInventory()
    {
        foreach(CraftingSlot cSlot in inventorySlots)
        {
            if(cSlot.item != EMPTY_ITEM)
            {
                mainInventory.AddItem(cSlot.item, cSlot.stack);
                cSlot.ClearThisCraftSlot();
            }
        }
    }

    public void ReturnToMainInventory(ItemSO item, int amount)
    {
        mainInventory.AddItem(item, amount);
    }

    public void OnDisable()
    {
        ReturnAllToMainInventory();
        outputSlot.ClearThisCraftSlot();
    }

}
