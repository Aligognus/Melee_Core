using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private bool isInvulnerable = false;
    [SerializeField] private float invulnerabilityDuration = 0.5f;

    [Header("Damage UI")]
    [SerializeField] private GameObject damagePopupPrefab; // پری‌فب پاپ‌آپی که ساختیم
    [SerializeField] private Vector3 popupOffset = new Vector3(0f, 2f, 0f); // ارتفاع اسپاون متن

    public event Action OnTakeDamage;
    public event Action OnDie;
    public event Action<int> OnHealthChanged;
    public event Action<Vector3, float> OnKnockbackReceived;

    // پراپرتی‌های عمومی
    public bool IsParrying { get; set; }
    public bool IsDead => currentHealth <= 0;
    public float HealthPercentage => (float)currentHealth / maxHealth;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private float invulnerabilityTimer;

    // کش کردن Colliderها برای زمان مرگ (بهینه‌سازی)
    private Collider[] cachedColliders;
    private LootSpawner lootSpawner;

    private void Awake()
    {
        currentHealth = maxHealth;
        cachedColliders = GetComponents<Collider>();
    }

    private void Start()
    {
        lootSpawner = GetComponent<LootSpawner>();
    }

    private void Update()
    {
        // مدیریت تایمر شکست‌ناپذیری
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
            isInvulnerable = true;
        }
        else
        {
            isInvulnerable = false;
        }
    }

    public void TakeDamage(int damage, Vector3 knockbackDirection, float knockbackForce)
    {
        // ---- DEBUG: فقط برای رفع باگ از آن استفاده کنید، در نسخه نهایی کامنت کنید ----
        Debug.Log($"[Health] TakeDamage: {damage} damage to {gameObject.name} at frame {Time.frameCount}");

        if (IsDead || isInvulnerable)
            return;

        // اعمال آسیب
        currentHealth = Mathf.Max(0, currentHealth - damage);

        // اسپاون کردن عدد آسیب بالای سر کاراکتر
        if (damagePopupPrefab != null)
        {
            GameObject popupObj = Instantiate(damagePopupPrefab, transform.position + popupOffset, Quaternion.identity);
            if (popupObj.TryGetComponent<DamagePopup>(out DamagePopup popup))
            {
                // در اینجا می‌توانید شانس کریتیکال بودن را هم بفرستید (فعلاً فالس می‌فرستیم)
                popup.Setup(damage, false);
            }
        }

        // فعال‌سازی زمان شکست‌ناپذیری (i-frames)
        if (invulnerabilityDuration > 0f)
        {
            invulnerabilityTimer = invulnerabilityDuration;
            isInvulnerable = true;
        }

        // ایونت‌های عمومی
        OnTakeDamage?.Invoke();
        OnHealthChanged?.Invoke(currentHealth);

        // اعمال ناک‌بک در صورت زنده بودن و وجود نیرو
        if (!IsDead && knockbackForce > 0f && knockbackDirection != Vector3.zero)
        {
            OnKnockbackReceived?.Invoke(knockbackDirection, knockbackForce);
        }

        // بررسی مرگ
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        int previousHealth = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        if (currentHealth != previousHealth)
            OnHealthChanged?.Invoke(currentHealth);
    }

    public void SetInvulnerable(bool invulnerable, float duration = 0f)
    {
        isInvulnerable = invulnerable;
        if (duration > 0f)
            invulnerabilityTimer = duration;
    }

    private void Die()
    {
        currentHealth = 0;
        OnDie?.Invoke();

        // تولید لوت‌های پنهان درون جسد
        if (lootSpawner != null)
        {
            lootSpawner.GenerateJasadLoot();
        }

        // دادن XP به پلیر
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && player.TryGetComponent<PlayerLevelSystem>(out PlayerLevelSystem levelSystem))
        {
            levelSystem.AddXP(50);
        }

        // ۱. غیرفعال کردن کلایدرهای فیزیکی اصلی برای اینکه پلیر از درون جسد رد شود
        foreach (Collider col in cachedColliders)
        {
            // اگر کلایدر از نوع کراکتر کنترلر بود، کلاً غیرفعال بماند تا ارور ندهد
            if (col is CharacterController)
            {
                col.enabled = false;
            }
            else
            {
                // بقیه کلایدرها (مثل کپسول یا باکس معمولی) را غیرفعال یا تریکر کن
                col.isTrigger = true;
            }
        }

        // ۲. بیدار کردن لایه‌ی اینتراکت جسد
        if (TryGetComponent<BodyLooter>(out BodyLooter looter))
        {
            looter.enabled = true; // اسکریپت لوت جسد فعال شود
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isInvulnerable = false;
        invulnerabilityTimer = 0f;
        OnHealthChanged?.Invoke(currentHealth);

        // فعال‌سازی دوباره‌ی Colliderها برای احیای احتمالی
        foreach (Collider col in cachedColliders)
        {
            col.enabled = true;
        }
    }

    public void SetMaxHealth(int newMaxHealth, bool healToMax = false)
    {
        maxHealth = newMaxHealth;
        if (healToMax)
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth);
        }
    }
}
