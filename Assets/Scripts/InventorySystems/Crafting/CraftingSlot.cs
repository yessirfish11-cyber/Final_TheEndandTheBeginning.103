using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.EventSystems;

public class CraftingSlot : InventorySlot
{
    [Header("Craft Inventory")]
    public CraftingInventory craftInventory;

    private void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        siblingIndex = transform.GetSiblingIndex();
        CheckShowText();
    }

    public void ClearThisCraftSlot()
    {
        SetThislot(craftInventory.EMPTY_ITEM, 0);
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        transform.SetAsLastSibling();

        craftInventory.SetLayoutControlChild(false);
        inventory.MakeThisToTopPlater(false);
    }

    public override void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            InventorySlot slot = eventData.pointerDrag.GetComponent<InventorySlot>();
            if (slot != null)
            {
                if (slot.item == item)
                {
                    MergeThisSlot(slot);
                }
                else
                {
                    SwapSlot(slot);
                }

                craftInventory.CheckAllCraftRecipe();
            }

        }
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (icon == inventory.EMPTY_ITEM)
                return;

            craftInventory.ReturnToMainInventory(item, stack);
            ClearThisCraftSlot();
            craftInventory.CheckAllCraftRecipe();
        }

    }

    public override void UseItem()
    {
        stack = Mathf.Clamp(stack - 1, 0, item.maxStack);
        if (stack == 0)
            ClearThisCraftSlot();
        else
            CheckShowText();
    }
}
