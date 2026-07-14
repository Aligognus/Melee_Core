using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public List<InventorySlot> slots = new List<InventorySlot>();
    public int maxSlots = 20;
    public PlayerInventorySystem playerInventorySystem;

    public int AddItem(ItemData itemData, int quantity)
    {
        if (quantity <= 0) return 0;

        int remainingItems = quantity;

        if (itemData.isStackable)
        {
            foreach (InventorySlot slot in slots)
            {
                if (slot.itemData == itemData)
                {
                    int spaceInStack = itemData.maxStackSize - slot.Quantity;

                    if (spaceInStack > 0)
                    {
                        int itemsToAdd = Mathf.Min(remainingItems, spaceInStack);
                        slot.Quantity += itemsToAdd;
                        remainingItems -= itemsToAdd;

                        if (remainingItems <= 0) return 0;
                    }
                }
            }
        }

        while (remainingItems > 0 && slots.Count < maxSlots)
        {
            int itemsToAdd = Mathf.Min(remainingItems, itemData.isStackable ? itemData.maxStackSize : 1);
            slots.Add(new InventorySlot(itemData, itemsToAdd));
            remainingItems -= itemsToAdd;
        }

        return remainingItems;
    }

    public int RemoveItem(ItemData itemData, int quantity, bool removePartial = true)
    {
        int remainingItems = quantity;
        List<InventorySlot> slotsWithItem = slots.Where(slots => slots.itemData == itemData).ToList();

        int totalAvailableItems = slotsWithItem.Sum(s => s.Quantity);
        if (remainingItems > totalAvailableItems && !removePartial) return quantity;

        foreach (var slot in slotsWithItem)
        {
            if (remainingItems <= 0) break;

            if (slot.Quantity < remainingItems)
            {

                remainingItems -= slot.Quantity;
                slot.ClearSlot();
                slots.Remove(slot);
            }
            else
            {
                slot.Quantity -= remainingItems;
                remainingItems = 0;
            }
        }

        return remainingItems;
    }

    // ۱. این متد فقط و فقط آیتم را مصرف/حذف میکند (بدون هیچ دراپ فیزیکی روی زمین)
    public int RemoveItemFromSlot(InventorySlot slot, int quantity)
    {
        if (slot.Quantity >= quantity)
        {
            slot.Quantity -= quantity;

            if (slot.Quantity == 0)
            {
                slot.ClearSlot();
                slots.Remove(slot);
            }
            return 0;
        }
        else
        {
            int remainingQuantity = quantity - slot.Quantity;
            slot.ClearSlot();
            slots.Remove(slot);

            return remainingQuantity;
        }
    }

    // ۲. این متد جدید را برای دکمه‌های دکمه Drop استفاده میکنیم (هم کم میکند هم روی زمین میریزد)
    public int DropItemFromSlot(InventorySlot slot, int quantity)
    {
        if (slot.Quantity >= quantity)
        {
            // ابتدا اسپاون فیزیکی روی زمین با همان متد بدون باگی که قبلا نوشتیم
            DropItem(slot.itemData, quantity);

            // سپس کاهش تعداد در اینونتوری
            slot.Quantity -= quantity;

            if (slot.Quantity == 0)
            {
                slot.ClearSlot();
                slots.Remove(slot);
            }
            return 0;
        }
        else
        {
            int remainingQuantity = quantity - slot.Quantity;
            DropItem(slot.itemData, slot.Quantity);
            slot.ClearSlot();
            slots.Remove(slot);

            return remainingQuantity;
        }
    }

    public void DropItem(ItemData itemData, int numberDropped)
    {
        if (numberDropped <= 0) return;

        if (itemData.groupedPrefab)
        {
            // ۱. اسپاون کردن پرفب دسته‌ای روی زمین
            GameObject droppedObj = Instantiate(itemData.prefab, playerInventorySystem.GetDropPosition(), Quaternion.identity);

            if (droppedObj.TryGetComponent<ItemPickup>(out ItemPickup pickup))
            {
                pickup.itemData = itemData;
                pickup.quantity = numberDropped;
            }
        }
        else
        {
            // ۲. اگر آیتم‌ها جدا جدا اسپاون می‌شوند
            for (int i = 0; i < numberDropped; ++i)
            {
                GameObject droppedObj = Instantiate(itemData.prefab, playerInventorySystem.GetDropPosition(), Quaternion.identity);

                if (droppedObj.TryGetComponent<ItemPickup>(out ItemPickup pickup))
                {
                    pickup.itemData = itemData;
                    pickup.quantity = 1;
                }
            }
        }
    }

    public void RemoveItemsFromSlots(int slotNumber)
    {
        slots.RemoveAt(slotNumber);
    }

    public bool IsFull()
    {
        return slots.Count >= maxSlots;
    }

    public void ClearInventory()
    {
        slots.Clear();
    }

}
