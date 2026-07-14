using UnityEngine;

[CreateAssetMenu(fileName = "ConsumableItem", menuName = "Inventory/Consumable Item")]
public class ConsumableItemData : ItemData
{
    [Header("Consumable Effects")]
    public int healthRestoreAmount = 20;
    public float staminaRestoreAmount = 25f;

    public override void UseItem(GameObject player)
    {
        // ۱. اعمال اثر روی سلامتی پلیر با استفاده از متد Heal شما
        if (healthRestoreAmount > 0)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healthRestoreAmount);
                Debug.Log($"[Consumable] {itemName} مصرف شد و {healthRestoreAmount} واحد خون پر کرد.");
            }
        }

        // ۲. اعمال اثر روی استقامت پلیر با استفاده از متد جدیدی که اضافه کردیم
        if (staminaRestoreAmount > 0f)
        {
            PlayerStamina playerStamina = player.GetComponent<PlayerStamina>();
            if (playerStamina != null)
            {
                playerStamina.RestoreStamina(staminaRestoreAmount);
                Debug.Log($"[Consumable] {itemName} مصرف شد و {staminaRestoreAmount} واحد استامینا پر کرد.");
            }
        }
    }
}