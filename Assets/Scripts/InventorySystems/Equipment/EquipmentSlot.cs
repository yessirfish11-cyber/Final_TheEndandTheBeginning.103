using UnityEngine;
using UnityEngine.EventSystems;
using static ItemSO;


public class EquipmentSlot : InventorySlot
{
    [Header("Equipment Slot Detail")]
    public EquipmentType allowedType;

    public EquipmentInventory equipmentInventory;

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (item == inventory.EMPTY_ITEM)
        {
            base.OnBeginDrag(eventData);
        }
    }

    public override void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            InventorySlot draggedSlot = eventData.pointerDrag.GetComponent<InventorySlot>();

            if (draggedSlot != null)
            {
                ItemSO incomingItem = draggedSlot.item;

                if (incomingItem.itemType == ItemType.Equipment && incomingItem.equipmentType == allowedType)
                {

                    equipmentInventory.Equip(draggedSlot, this);
                    return;
                }
                else
                {
                    return;
                }
            }
        }
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        bool droppedOnNonSlot = eventData.pointerCurrentRaycast.gameObject == null ||
                                eventData.pointerCurrentRaycast.gameObject.GetComponent<InventorySlot>() == null;

        if (droppedOnNonSlot)
        {

            if (item != equipmentInventory.EMPTY_ITEM)
            {
                equipmentInventory.Unequip(this);
            }
        }
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (item == inventory.EMPTY_ITEM)
                return;
            equipmentInventory.Unequip(this);
            //inventory.SetRightClickSLot(this);
            //inventory.OpenMiniCanvas(eventData.position);
        }
    }
    public override void UseItem()
    {
        equipmentInventory.Unequip(this);
    }
}
