using System;
using UnityEngine;

public class BossHealth : MonoBehaviour, IBossDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 1000;
    [SerializeField] private int currentHealth;

    [Header("Poise (Stagger) Settings")]
    [SerializeField] private float maxPoise = 100f;
    [SerializeField] private float currentPoise;

    [Header("Phase Settings")]
    [SerializeField, Range(0f, 1f)] private float phaseTwoThreshold = 0.5f; // ۵۰٪ جان
    private bool isInPhaseTwo = false;

    // ایونت‌های مخصوص باس
    public event Action<int> OnHealthChanged;
    public event Action OnTakeDamage;
    public event Action OnDie;
    public event Action OnPoiseBroken;     // وقتی باس گیج می‌شود
    public event Action OnPhaseTwoStarted; // وقتی باس وارد فاز دو می‌شود

    public bool IsDead => currentHealth <= 0;
    public float HealthPercentage => (float)currentHealth / maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentPoise = maxPoise;
    }

    // پیاده‌سازی اینترفیس باس
    public void TakeBossDamage(int healthDamage, float poiseDamage, Vector3 knockbackDirection, float knockbackForce)
    {
        if (IsDead) return;

        // ۱. کم کردن جان
        currentHealth = Mathf.Max(0, currentHealth - healthDamage);
        OnHealthChanged?.Invoke(currentHealth);
        OnTakeDamage?.Invoke();

        Debug.Log($"Boss took {healthDamage} Damage. HP: {currentHealth}/{maxHealth}");

        // بررسی مرگ
        if (currentHealth <= 0)
        {
            Die();
            return; // اگر مرد، دیگر نیازی به بررسی مقاومت یا فاز دوم نیست
        }

        // ۲. بررسی تغییر فاز (Phase 2)
        if (!isInPhaseTwo && HealthPercentage <= phaseTwoThreshold)
        {
            isInPhaseTwo = true;
            OnPhaseTwoStarted?.Invoke();
            return; // اگر وارد فاز دو شد (مثلاً نعره می‌کشد)، دیگر نباید گیج شود
        }

        // ۳. کم کردن مقاومت (Poise)
        currentPoise -= poiseDamage;
        Debug.Log($"Boss Poise: {currentPoise}/{maxPoise}");

        if (currentPoise <= 0)
        {
            currentPoise = 0;
            OnPoiseBroken?.Invoke(); // ارسال پیام به استیت ماشین برای رفتن به حالت Impact
        }
    }

    // متدی که استیت ماشین باس پس از تمام شدن حالت گیجی آن را صدا می‌زند
    public void ResetPoise()
    {
        currentPoise = maxPoise;
        Debug.Log("Boss Poise Reset!");
    }

    private void Die()
    {
        currentHealth = 0;
        OnDie?.Invoke();

        // اصلاحیه: پیدا کردن تمام کلایدرها حتی در استخوان‌ها و زیرمجموعه‌ها
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider collider in colliders)
        {
            collider.enabled = false;
        }

        Debug.Log("BOSS DEFEATED!");
    }
}
