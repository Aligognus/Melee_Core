using UnityEngine;
using DuloGames.UI;

public class EnemyHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health enemyHealth;
    [SerializeField] private UIProgressBar healthBar;

    [Header("Follow Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 2.2f, 0f); // ارتفاع نوار نسبت به مرکز دشمن

    private Transform mainCameraTransform;
    private Transform enemyTransform;

    private void Start()
    {
        if (Camera.main != null) mainCameraTransform = Camera.main.transform;

        if (enemyHealth == null) enemyHealth = GetComponentInParent<Health>();
        if (healthBar == null) healthBar = GetComponentInChildren<UIProgressBar>();

        if (enemyHealth != null)
        {
            enemyTransform = enemyHealth.transform;

            // جادوی اصلی: کانواس را از پدرش جدا می‌کنیم تا مستقل شود
            transform.SetParent(null);

            UpdateHealthUI(enemyHealth.CurrentHealth);
        }
    }

    private void OnEnable()
    {
        if (enemyHealth != null) enemyHealth.OnHealthChanged += UpdateHealthUI;
    }

    private void OnDisable()
    {
        if (enemyHealth != null) enemyHealth.OnHealthChanged -= UpdateHealthUI;
    }

    private void LateUpdate()
    {
        // اگر دشمن از بین رفت، نوار را هم حذف کن
        if (enemyTransform == null)
        {
            Destroy(gameObject);
            return;
        }

        // ۱. تعقیب موقعیت مکانیکی دشمن با احتساب ارتفاع (Offset)
        transform.position = enemyTransform.position + offset;

        // ۲. حفظ زاویه تخت رو به دوربین (بدون تاثیر گرفتن از چرخش دشمن)
        if (mainCameraTransform != null)
        {
            transform.rotation = mainCameraTransform.rotation;
        }
    }

    private void UpdateHealthUI(int currentHealth)
    {
        if (healthBar == null) return;

        float healthPercentage = (float)currentHealth / enemyHealth.MaxHealth;
        healthBar.fillAmount = healthPercentage;

        // اگر دشمن مرد، نوار سلامتی را غیب کن
        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}