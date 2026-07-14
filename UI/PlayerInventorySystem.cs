using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventorySystem : MonoBehaviour
{
    public InventorySystem inventorySystem;
    public PlayerInput playerInput;
    public InputAction dropAction;
    public InputAction inventoryAction;
    public ItemData itemDrop;
    [SerializeField] InventoryPanelManager inventoryPanelManager;

    private void Start()
    {
        dropAction = playerInput.actions["Drop"];
        inventoryAction = playerInput.actions["Inventory"];
        inventoryPanelManager.SetPanelVisibilty(false);
        inventorySystem.playerInventorySystem = this;
    }

    private void Update()
    {
        if (dropAction.WasPressedThisFrame())
        {
            DropItem(itemDrop, 5);
        }

        if (inventoryAction.WasPressedThisFrame())
        {
            OpenCloseInventory();
        }
    }

    public void OpenCloseInventory()
    {
        inventoryPanelManager.TogglePanelVisibilty();

        // استفاده از پیش‌پردازنده‌ها برای جلوگیری از تداخل در خروجی موبایل
#if UNITY_STANDALONE || UNITY_EDITOR
        // بررسی مستقیم وضعیت آلفا از روی پنل مدیریتی
        bool isOpen = inventoryPanelManager.GetComponent<CanvasGroup>().alpha == 1;
        if (isOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
#endif
    }

    public int PickUpItem(ItemData itemData, int quantity)
    {
        if (!inventorySystem.IsFull() || itemData.isStackable)
        {
            return inventorySystem.AddItem(itemData, quantity);
        }

        return quantity;
    }

    public void DropItemsFromSlot(int slotNumber)
    {
        inventorySystem.RemoveItemsFromSlots(slotNumber);
    }

    public void DropItem(ItemData itemData, int quantity)
    {
        int couldntBeDropped = inventorySystem.RemoveItem(itemData, quantity);
        int numberDropped = quantity - couldntBeDropped;

        if (numberDropped > 0)
        {
            if (itemData.groupedPrefab)
            {
                Instantiate(itemData.prefab,
                    GetDropPosition(), Quaternion.identity).GetComponent<ItemPickup>().quantity = numberDropped;
            }
            else
            {
                Vector3 location = GetDropPosition();

                for (int i = 0; i < numberDropped; ++i)
                {
                    Instantiate(itemData.prefab, GetDropPosition(), Quaternion.identity);
                }
            }
        }
    }

    public Vector3 GetDropPosition()
    {
        Vector3 playerPosition = transform.position;
        Vector3 forwardDirection = transform.forward;
        float dropDistance = 2f;
        return playerPosition + forwardDirection * dropDistance;
    }

}
