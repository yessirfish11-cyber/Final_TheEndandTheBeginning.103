using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OutputSlot : CraftingSlot
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        siblingIndex = transform.GetSiblingIndex();
        CheckShowText();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        return;
    }

    public override void OnDrag(PointerEventData eventData)
    {
        return;
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        return;
    }

    public override void OnDrop(PointerEventData eventData)
    {
        return;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (icon == inventory.EMPTY_ITEM)
                return;

            inventory.AddItem(item, stack);
            craftInventory.UseCraftMaterials();
        }

    }

    public override void SetThislot(ItemSO newItem, int amount)
    {
        item = newItem;
        icon.sprite = newItem.icon;

        int ItemAmount = amount;

        int intInthisSlot = Mathf.Clamp(ItemAmount, 0, newItem.maxStack);
        stack = intInthisSlot;

        CheckShowText();

    }
}
