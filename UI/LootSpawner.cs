using System.Collections.Generic;
using UnityEngine;

public class LootSpawner : MonoBehaviour
{
    // کلاس ساختار آیتم برای نمایش راحت در اینسپکتور یونیتی
    [System.Serializable]
    public class LootItem
    {
        public ItemData itemData;       // اسکریپتبل آبجکت آیتم
        public int minQuantity = 1;     // حداقل تعداد دراپ
        public int maxQuantity = 1;     // حداکثر تعداد دراپ
        [Range(0f, 100f)] public float dropChance; // شانس دراپ بین 0 تا 100 درصد
    }

    [Header("Loot Settings")]
    [SerializeField] private List<LootItem> lootTable = new List<LootItem>();

    // ساختاری برای ذخیره لوت‌های نهایی تولید شده در جسد
    [System.Serializable]
    public class GeneratedLoot
    {
        public ItemData itemData;
        public int quantity;

        public GeneratedLoot(ItemData data, int qty)
        {
            itemData = data;
            quantity = qty;
        }
    }

    // لیستی از آیتم‌های واقعی که دشمن بعد از مرگ همراه خود دارد و پلیر می‌تواند لوت کند
    public List<GeneratedLoot> DroppedLoot { get; private set; } = new List<GeneratedLoot>();

    // متغیری برای اینکه مطمئن شویم لوت‌ها فقط یک‌بار هنگام مرگ محاسبه می‌شوند
    private bool _lootGenerated = false;

    /// <summary>
    /// این متد را در متد Die() دشمن صدا بزن تا لوت‌های جسد بدون اسپاون شدن گرافیکی، مشخص شوند.
    /// </summary>
    public void GenerateJasadLoot()
    {
        if (_lootGenerated) return;

        DroppedLoot.Clear();

        foreach (LootItem loot in lootTable)
        {
            if (loot.itemData == null) continue;

            // بررسی شانس دراپ آیتم به صورت رندوم
            float randomRoll = Random.Range(0f, 100f);
            if (randomRoll <= loot.dropChance)
            {
                int finalQuantity = Random.Range(loot.minQuantity, loot.maxQuantity + 1);

                // ذخیره آیتم در لیست دارایی‌های پنهان جسد
                DroppedLoot.Add(new GeneratedLoot(loot.itemData, finalQuantity));
                Debug.Log($"[Loot System] آیتم {loot.itemData.itemName} به تعداد {finalQuantity} در جسد {gameObject.name} ذخیره شد.");
            }
        }

        _lootGenerated = true;
    }

    /// <summary>
    /// متدی برای بررسی اینکه آیا جسد اصلاً آیتمی برای برداشتن دارد یا خیر
    /// </summary>
    public bool HasLoot()
    {
        return DroppedLoot.Count > 0;
    }

    /// <summary>
    /// خالی کردن لیست لوت‌ها پس از اینکه بازیکن جسد را به طور کامل خالی کرد
    /// </summary>
    public void ClearLoot()
    {
        DroppedLoot.Clear();
    }
}