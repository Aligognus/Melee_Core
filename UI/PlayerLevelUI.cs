using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerLevelUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerLevelSystem playerLevelSystem; // رفرنس به سیستم لول پلیر

    [Header("UI Elements")]
    [SerializeField] private Slider xpSlider;                 // نوار پیشرفت XP
    [SerializeField] private TextMeshProUGUI levelText;       // متن نمایش لول (مثلاً LVL 5)
    [SerializeField] private TextMeshProUGUI xpText;          // متن عددی (مثلاً 450 / 1000)

    [Header("Level Up Popup (Optional)")]
    [SerializeField] private GameObject levelUpNotification;  // بنری که موقع لول آپ ظاهر می‌شود
    [SerializeField] private float notificationDuration = 3f;

    private void OnEnable()
    {
        if (playerLevelSystem != null)
        {
            // سابسکرایب کردن (اتصال) به رویدادهای سیستم لول
            playerLevelSystem.OnXPChanged += UpdateXPUI;
            playerLevelSystem.OnLevelUp += ShowLevelUpNotification;
        }

        if (levelUpNotification != null) levelUpNotification.SetActive(false);
    }

    private void OnDisable()
    {
        if (playerLevelSystem != null)
        {
            // قطع اتصال برای جلوگیری از باگ‌های مموری لیکی
            playerLevelSystem.OnXPChanged -= UpdateXPUI;
            playerLevelSystem.OnLevelUp -= ShowLevelUpNotification;
        }
    }

    // این متد هر زمان که بازیکن XP بگیرد خودکار صدا زده می‌شود
    private void UpdateXPUI(int currentXP, int xpToNextLevel, int currentLevel)
    {
        if (xpSlider != null)
        {
            // تنظیم مقادیر اسلایدر
            xpSlider.maxValue = xpToNextLevel;
            xpSlider.value = currentXP;
        }

        if (levelText != null)
        {
            levelText.text = "LVL " + currentLevel;
        }

        if (xpText != null)
        {
            xpText.text = $"{currentXP} / {xpToNextLevel} XP";
        }
    }

    // این متد فقط موقع لول‌آپ شدن اجرا می‌شود
    private void ShowLevelUpNotification(int newLevel)
    {
        if (levelUpNotification != null)
        {
            levelUpNotification.SetActive(true);

            // اگر متنی داخل بنر لول آپ داری آپدیتش کن
            TextMeshProUGUI notifText = levelUpNotification.GetComponentInChildren<TextMeshProUGUI>();
            if (notifText != null)
            {
                notifText.text = "LEVEL UP! REACHED LEVEL " + newLevel;
            }

            // خاموش کردن بنر بعد از چند ثانیه
            CancelInvoke(nameof(HideNotification));
            Invoke(nameof(HideNotification), notificationDuration);
        }
    }

    private void HideNotification()
    {
        if (levelUpNotification != null) levelUpNotification.SetActive(false);
    }
}