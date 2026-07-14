using UnityEngine;
using DuloGames.UI;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health playerHealth; // اسکریپت Health روی بازیکن
    [SerializeField] private UIProgressBar healthBar; // کامپوننت UIProgressBar از asset

    [Header("Settings")]
    [SerializeField] private bool showHealthNumbers = true; // اگر می‌خوای عدد سلامت رو نشون بدی
    [SerializeField] private TMPro.TextMeshProUGUI healthText; // اختیاری: متن عدد سلامت

    private void OnEnable()
    {
        // اگر از قبل پیدا شده، به ایونت گوش بده
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthUI;
            UpdateHealthUI(playerHealth.CurrentHealth);
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthUI;
        }
    }

    private void Start()
    {
        // کد پیدا کردن کامپوننت‌ها (بدون خطِ اتصال به ایونت)
        if (healthBar == null) healthBar = GetComponent<UIProgressBar>();

        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerHealth = player.GetComponent<Health>();
        }

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthUI;
            UpdateHealthUI(playerHealth.CurrentHealth);
        }
    }

    private void OnDestroy()
    {
        // حتماً event رو unsubscribe کن
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthUI;
        }
    }

    private void UpdateHealthUI(int currentHealth)
    {
        if (playerHealth == null || healthBar == null) return;

        // محاسبه درصد سلامت (بین 0 تا 1)
        float healthPercentage = (float)currentHealth / playerHealth.MaxHealth;

        // آپدیت health bar
        healthBar.fillAmount = healthPercentage;

        // اگر می‌خوای عدد سلامت رو هم نشون بدی
        if (showHealthNumbers && healthText != null)
        {
            healthText.text = $"{currentHealth}/{playerHealth.MaxHealth}";
        }
    }
}
