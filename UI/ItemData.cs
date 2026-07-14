using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Inventory/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public int itemID;
    public Sprite icon;
    public ItemType itemType;
    public bool isStackable;
    public int maxStackSize;
    public GameObject prefab;
    public bool groupedPrefab;
    public string description;

    // متد پایه‌ای برای استفاده از آیتم
    public virtual void UseItem(GameObject player)
    {
        // این متد در کلاس‌های فرزند مثل معجون یا سلاح بازنویسی (Override) می‌شود
        Debug.Log($"آیتم {itemName} استفاده شد، اما عملکرد خاصی برای آن تعریف نشده است.");
    }
}
