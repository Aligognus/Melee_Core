using UnityEngine;

public class EnemyCombatManager : MonoBehaviour
{
    // استفاده از پترن سینگلتون برای دسترسی راحت از همه جا
    public static EnemyCombatManager Instance { get; private set; }

    [Header("Combat Settings")]
    [Tooltip("حداکثر تعداد دشمنانی که همزمان می‌توانند حمله کنند")]
    [SerializeField] private int maxSimultaneousAttackers = 2;

    private int currentAttackers = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // دشمن این متد را صدا می‌زند تا اجازه حمله بگیرد
    public bool RequestAttackToken()
    {
        if (currentAttackers < maxSimultaneousAttackers)
        {
            currentAttackers++;
            return true; // اجازه داده شد
        }
        return false; // ظرفیت پر است، اجازه داده نشد
    }

    // وقتی حمله دشمن تمام شد، یا مرد، یا دمیج خورد، باید نشان را پس بدهد
    public void ReturnAttackToken()
    {
        currentAttackers--;
        if (currentAttackers < 0) currentAttackers = 0;
    }
}
