using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("Stamina Settings")]
    [SerializeField] private float _regenRate = 25f; // مقدار پر شدن در هر ثانیه
    [SerializeField] private float _regenDelay = 1.2f; // تاخیر قبل از شروع پر شدن


    public float MaxStamina = 100f;
    public float CurrentStamina { get; private set; }

    private float _timeSinceLastConsumption;

    // ایونتی برای آپدیت کردن UI (ارسال مقدار بین 0 تا 1 برای اسلایدر)
    public event Action<float> OnStaminaChanged;

    private void Start()
    {
        CurrentStamina = MaxStamina;
        _timeSinceLastConsumption = _regenDelay; // تا در ابتدای بازی استامینا پر بماند
    }

    private void Update()
    {
        // اگر استامینا پر نیست، تایمر ریکاوری را فعال کن
        if (CurrentStamina < MaxStamina)
        {
            _timeSinceLastConsumption += Time.deltaTime;

            // اگر زمان تاخیر تمام شد، شروع به پر کردن کن
            if (_timeSinceLastConsumption >= _regenDelay)
            {
                CurrentStamina += _regenRate * Time.deltaTime;
                CurrentStamina = Mathf.Min(CurrentStamina, MaxStamina); // جلوگیری از بیشتر شدن از 100

                // خبر دادن به UI که استامینا در حال پر شدن است
                OnStaminaChanged?.Invoke(CurrentStamina);
            }
        }
    }

    // متدی که استیت‌های حمله آن را صدا می‌زنند
    public bool TryConsumeStamina(float amount)
    {
        if (CurrentStamina >= amount)
        {
            CurrentStamina -= amount;
            _timeSinceLastConsumption = 0f; // ریست کردن تاخیر ریکاوری

            // خبر دادن به UI که استامینا کم شد
            OnStaminaChanged?.Invoke(CurrentStamina);

            return true; // مصرف موفقیت آمیز بود
        }

        return false; // استامینا کافی نیست
    }

    // متد جدید برای پر کردن استامینا با استفاده از معجون
    public void RestoreStamina(float amount)
    {
        if (CurrentStamina >= MaxStamina) return;

        CurrentStamina += amount;
        CurrentStamina = Mathf.Min(CurrentStamina, MaxStamina); // جلوگیری از سرریز شدن

        // خبر دادن به UI که مقدار استامینا تغییر کرده است
        OnStaminaChanged?.Invoke(CurrentStamina);
    }
}
