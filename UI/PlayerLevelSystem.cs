using System;
using UnityEngine;

public class PlayerLevelSystem : MonoBehaviour
{
    [Header("Level Settings")]
    public int CurrentLevel = 1;
    public int CurrentXP = 0;
    public int XPToNextLevel = 100;

    [Header("Scaling Factor")]
    [SerializeField] private float xpMultiplier = 1.2f; // هر لول چقدر XP بیشتری برای آپدیت می‌خواهد

    // ایونتی برای خبر دادن به UI یا سیستم‌های دیگر (مثل افکت لول آپ)
    public event Action<int, int, int> OnXPChanged; // (CurrentXP, XPToNextLevel, CurrentLevel)
    public event Action<int> OnLevelUp;

    private void Start()
    {
        // مقداردهی اولیه به UI در شروع بازی
        OnXPChanged?.Invoke(CurrentXP, XPToNextLevel, CurrentLevel);
    }

    // متدی برای اضافه کردن XP (مثلاً موقع کشتن دشمن یا اتمام کوئست)
    public void AddXP(int amount)
    {
        if (amount <= 0) return;

        CurrentXP += amount;
        Debug.Log($"<color=green>[XP +{amount}]</color> مقدار کل: {CurrentXP}/{XPToNextLevel}");

        // بررسی اینکه آیا لول آپ شده‌ایم یا خیر (حلقه برای زمانی که XP بسیار زیادی یکجا گرفته شود)
        while (CurrentXP >= XPToNextLevel)
        {
            LevelUp();
        }

        // ارسال مقادیر جدید به رویداد UI
        OnXPChanged?.Invoke(CurrentXP, XPToNextLevel, CurrentLevel);
    }

    private void LevelUp()
    {
        CurrentXP -= XPToNextLevel; // نگه داشتن باقی‌مانده XP
        CurrentLevel++;

        // فرمول افزایش سختی لول بعدی (تصاعدی مثل بازی‌های حرفه‌ای)
        XPToNextLevel = Mathf.RoundToInt(XPToNextLevel * xpMultiplier);

        Debug.Log($"<color=gold>★ LEVEL UP! ★</color> شما به لول {CurrentLevel} رسیدید!");

        OnLevelUp?.Invoke(CurrentLevel);

        // اینجا می‌توانید کارهایی مثل پر کردن کامل خون (Heal) پلیر بعد از لول‌آپ را انجام دهید:
        if (TryGetComponent<Health>(out Health playerHealth))
        {
            playerHealth.ResetHealth();
        }
    }
}