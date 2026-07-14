using System.Collections.Generic;
using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    [Header("Blade & Hit Settings")]
    public Transform[] bladePoints;                   // نقاط تیغه (معمولاً دو نقطه: سر و ته)
    public LayerMask hittableLayers;                  // لایه‌های قابل برخورد
    public float radius = 0.2f;                       // شعاع اسفرکست
    public float poiseDamage = 20f;                   // آسیب به مقاومت باس‌ها

    [Header("Default Damage Values")]
    [SerializeField] private int defaultDamage = 10;
    [SerializeField] private float defaultKnockback = 5f;

    [Header("Visual Effects")]
    [SerializeField] private TrailRenderer weaponTrail;   // تریل شمشیر (اختیاری)

    // مقادیر خصوصی حمله
    private int baseDamage;
    private float knockbackForce;
    private bool attacking;

    // سیستم برخورد بدون تکرار (رفع باگ دوبار آسیب)
    private HashSet<GameObject> hitTargets = new HashSet<GameObject>();      // GameObjectهای آسیب‌دیده در این حمله
    private HashSet<GameObject> hitThisFrame = new HashSet<GameObject>();    // GameObjectهای برخورد کرده در این فریم (امنیت مضاعف)

    // آرایه‌های بهینه‌سازی شده برای Raycast غیرآلکیتیو
    private Vector3[] lastPositions;
    private RaycastHit[] hitResults = new RaycastHit[10];   // سایز ثابت برای جلوگیری از GC Alloc
    private Transform attackerTransform;                    // ریشه‌ی مهاجم (برای جلوگیری از خودزنی)

    private void Awake()
    {
        baseDamage = defaultDamage;
        knockbackForce = defaultKnockback;

        if (bladePoints == null || bladePoints.Length == 0)
            bladePoints = new Transform[] { transform };   // اگر دستی تنظیم نشده بود، خود شیء را بگیر

        lastPositions = new Vector3[bladePoints.Length];
        attackerTransform = transform.root;                 // root = بالاترین والد (کاراکتر)
    }

    private void LateUpdate()
    {
        if (!attacking) return;

        // پاک‌سازی لیست برخوردهای این فریم
        hitThisFrame.Clear();

        // برای هر نقطه‌ی تیغه، حرکت از فریم قبل را بررسی کن
        for (int i = 0; i < bladePoints.Length; i++)
        {
            Transform bladePoint = bladePoints[i];
            if (bladePoint == null) continue;

            Vector3 current = bladePoint.position;
            Vector3 previous = lastPositions[i];
            Vector3 direction = current - previous;
            float distance = direction.magnitude;

            if (distance > 0.001f)   // حرکت جزئی نادیده گرفته شود
            {
                // استفاده از SpherCast غیرآلکیتیو (بدون زباله‌سازی)
                int hitsCount = Physics.SphereCastNonAlloc(
                    previous,
                    radius,
                    direction.normalized,
                    hitResults,
                    distance,
                    hittableLayers,
                    QueryTriggerInteraction.Ignore
                );

                for (int j = 0; j < hitsCount; j++)
                {
                    Collider hitCollider = hitResults[j].collider;
                    // رسیدن به GameObject ریشه‌ای (والد اصلی)
                    GameObject rootObject = hitCollider.transform.root.gameObject;

                    // فیلترهای عبور:
                    // 1. اگر همین GameObject در همین فریم برخورد کرده باشد → رد
                    if (hitThisFrame.Contains(rootObject)) continue;
                    // 2. اگر در کل حمله به این GameObject آسیب زده‌ایم → رد
                    if (hitTargets.Contains(rootObject)) continue;
                    // 3. اگر با خود مهاجم برخورد کند → رد
                    if (rootObject == attackerTransform.gameObject) continue;

                    // ثبت برخورد
                    hitThisFrame.Add(rootObject);
                    hitTargets.Add(rootObject);

                    // اعمال آسیب
                    ApplyHit(hitCollider, hitResults[j].point, distance);
                }
            }

            // به‌روزرسانی موقعیت قبلی
            lastPositions[i] = current;
        }
    }

    private void ApplyHit(Collider hitCollider, Vector3 hitPoint, float bladeTravelDistance)
    {
        // ---------- 1. بررسی Perfect Parry ----------
        Health targetHealth = hitCollider.GetComponentInParent<Health>();
        if (targetHealth != null && targetHealth.IsParrying)
        {
            EnemyStateMachine enemyAttacker = attackerTransform.GetComponent<EnemyStateMachine>();
            if (enemyAttacker != null)
            {
                enemyAttacker.SwitchState(new EnemyStunnedState(enemyAttacker));
                // افکت پارری
                HitFeedbackManager.Instance?.TriggerHitFeedback(hitPoint, Vector3.up, false, 0.1f);
            }
            return; // آسیب وارد نمی‌شود
        }

        // ---------- 2. محاسبه‌ی آسیب نهایی ----------
        float speed = bladeTravelDistance / Time.deltaTime;
        float multiplier = Mathf.Clamp(speed / 10f, 1f, 1f);   // ضریب سرعت
        int finalDamage = Mathf.RoundToInt(baseDamage * multiplier);

        // محاسبه جهت Knockback
        Vector3 knockbackDir = (hitCollider.transform.position - attackerTransform.position);
        knockbackDir.y = 0f;
        knockbackDir.Normalize();

        // ---------- 3. اعمال آسیب به باس یا دشمن معمولی ----------
        IBossDamageable bossDamageable = hitCollider.GetComponentInParent<IBossDamageable>();
        IDamageable damageable = hitCollider.GetComponentInParent<IDamageable>();

        if (bossDamageable != null)
        {
            bossDamageable.TakeBossDamage(finalDamage, poiseDamage, knockbackDir, knockbackForce);
        }
        else if (damageable != null)
        {
            damageable.TakeDamage(finalDamage, knockbackDir, knockbackForce);
        }
        else
        {
            // نه باس نه آسیب‌پذیر معمولی، مثلاً دیوار
            return;
        }

        // ---------- 4. افکت‌های بصری ----------
        Vector3 effectPoint = hitCollider.ClosestPoint(transform.position);
        HitFeedbackManager.Instance?.TriggerHitFeedback(effectPoint, knockbackDir, true, 0.08f);
    }

    // ---------- توابع عمومی برای کنترل حمله (از Animation Events صدا زده می‌شوند) ----------
    public void StartAttack()
    {
        attacking = true;
        hitTargets.Clear();   // ریست لیست GameObjectهای آسیب‌دیده در حمله‌ی جدید

        // ذخیره‌ی موقعیت اولیه‌ی نقاط تیغه
        for (int i = 0; i < bladePoints.Length; i++)
        {
            if (bladePoints[i] != null)
                lastPositions[i] = bladePoints[i].position;
        }

        // فعال‌سازی تریل شمشیر (در صورت وجود)
        if (weaponTrail != null)
        {
            weaponTrail.Clear();
            weaponTrail.emitting = true;
        }
    }

    public void EndAttack()
    {
        attacking = false;

        if (weaponTrail != null)
            weaponTrail.emitting = false;
    }

    // برای تنظیم مقدار آسیب از بیرون (مثلاً از StateMachine دشمن)
    public void SetAttack(int damage, float knockback)
    {
        baseDamage = damage;
        knockbackForce = knockback;
    }
}
