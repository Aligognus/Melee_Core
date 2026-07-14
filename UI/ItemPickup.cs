using UnityEngine;

// ارث‌بری از IInteractable برای هماهنگی با سیستم اینتراکت پلیر شما
public class ItemPickup : MonoBehaviour, IInteractable
{
    public ItemData itemData;
    public int quantity = 1;

    [Header("Realistic Drop Settings")]
    [SerializeField] private float lifetimeAfterDrop = 30f; // آیتم بعد از ۳۰ ثانیه اگر برداشته نشد حذف شود تا بازی سنگین نشود

    private void Start()
    {
        // فعال کردن کلایدر برای برخورد با زمین و رادار پلیر
        if (TryGetComponent<Collider>(out Collider col))
        {
            // مطمئن شو که کلایدر اصلی مایه دردسر فیزیکی نشود، اما اگر کلایدر دوم (Trigger) داری آن را روشن بگذارد
            col.isTrigger = true;
        }

        // نابودی خودکار آیتم بعد از مدتی طولانی در صورت عدم برداشتن
        Destroy(gameObject, lifetimeAfterDrop);
    }

    // این همان متدی است که وقتی پلیر دکمه اینتراکت را کنار آیتم روی زمین بزند اجرا می‌شود
    public void Interact()
    {
        if (itemData == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerInventorySystem playerInventory = player.GetComponent<PlayerInventorySystem>();
            if (playerInventory != null)
            {
                Debug.Log($"<color=green>[Looting Ground Item]</color> برداشتن {itemData.itemName} x{quantity}");

                // اضافه کردن به اینونتوری
                int remaining = playerInventory.PickUpItem(itemData, quantity);

                // قطع ارتباط دستی با اینتراکتور پلیر برای امنیت UI
                PlayerInteraction playerInteraction = player.GetComponent<PlayerInteraction>();
                if (playerInteraction != null) playerInteraction.ForceClearInteractable(this);

                // اگر تمام تعداد برداشته شد، شیء را از روی زمین حذف کن
                if (remaining <= 0)
                {
                    Destroy(gameObject);
                }
                else
                {
                    quantity = remaining; // آپدیت تعداد باقی‌مانده روی زمین
                }
            }
        }
    }
}