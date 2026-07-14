using UnityEngine;

[CreateAssetMenu(fileName = "CombatData", menuName = "Combat Data/Create a new Attack")]
public class CombatData : ScriptableObject
{
    [field: SerializeField] public string AnimationName { get; private set; }
    [field: SerializeField] public float TransitionDuration { get; private set; } = 0.1f;
    [field: SerializeField] public int ComboStateIndex { get; private set; } = -1;
    [field: SerializeField] public float ComboAttackTime { get; private set; } = 0.7f;
    [field: SerializeField] public float ForceTime { get; private set; } = 0.3f;
    [field: SerializeField] public float Force { get; private set; } = 5f;
    [field: SerializeField] public int Damage { get; private set; } = 10;
    [field: SerializeField] public float Knockback { get; private set; } = 2f;
    // زمان شروع دمیج دادن شمشیر (مثلاً 0.2 یعنی وقتی 20 درصد انیمیشن پخش شد)
    [field: SerializeField] public float HitboxStartTime { get; private set; } = 0.15f;

    // زمان پایان دمیج دادن شمشیر (مثلاً 0.4 یعنی وقتی 40 درصد انیمیشن پخش شد)
    [field: SerializeField] public float HitboxEndTime { get; private set; } = 0.35f;

    // 🌟 متغیر جدید برای کش کردن هش انیمیشن (بهینه‌سازی موبایل)
    public int AnimationHash { get; private set; }

    private void OnEnable()
    {
        // وقتی این ScriptableObject لود می‌شود، استرینگ را به عدد تبدیل و ذخیره می‌کند
        if (!string.IsNullOrEmpty(AnimationName))
        {
            AnimationHash = Animator.StringToHash(AnimationName);
        }
    }
}
