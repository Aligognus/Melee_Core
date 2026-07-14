using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public InventorySystem inventorySystem;
    public ItemData item;
    public ItemData item1;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            inventorySystem.AddItem(item, 1);
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            inventorySystem.AddItem(item1, 1);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            inventorySystem.RemoveItem(item, 1);
        }
    }

}
