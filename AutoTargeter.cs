using UnityEngine;

public class AutoTargeter : MonoBehaviour
{
    [Header("Targeting Settings")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float detectionRadius = 7f;

    // زاویه‌ای که پلیر می‌تواند دشمن را ببیند (مثلا 0.5 یعنی 90 درجه جلوی پلیر)
    [SerializeField, Range(-1f, 1f)] private float fieldOfViewDot = 0f;

    // آرایه از پیش ساخته شده برای جلوگیری از GC در موبایل
    private Collider[] _hitColliders = new Collider[15];

    public Transform CurrentTarget { get; private set; }

    // این متد در لحظه شروع حمله صدا زده می‌شود
    public void FindBestTarget()
    {
        CurrentTarget = null;

        // پیدا کردن تمام کالایدرهای دشمن در شعاع مشخص (بدون تولید GC)
        int hits = Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, _hitColliders, enemyLayer);

        float closestDistance = Mathf.Infinity;
        Transform bestTarget = null;

        for (int i = 0; i < hits; i++)
        {
            Collider enemyCollider = _hitColliders[i];

            // بررسی زنده بودن دشمن (جلوگیری از قفل شدن روی جنازه‌ها)
            if (enemyCollider.TryGetComponent(out Health health) && health.IsDead)
                continue;

            Vector3 directionToEnemy = enemyCollider.transform.position - transform.position;
            directionToEnemy.y = 0; // نادیده گرفتن ارتفاع برای بازی‌های Top-Down
            float distanceToEnemy = directionToEnemy.magnitude;

            // بررسی زاویه: آیا دشمن جلوی بازیکن است؟
            // استفاده از Dot Product بسیار بهینه‌تر از Vector3.Angle برای موبایل است
            Vector3 normalizedDirection = directionToEnemy / distanceToEnemy;
            float dotProduct = Vector3.Dot(transform.forward, normalizedDirection);

            // اگر دشمن در زاویه دید ما بود و نزدیک‌ترین بود، او را انتخاب کن
            if (dotProduct >= fieldOfViewDot && distanceToEnemy < closestDistance)
            {
                closestDistance = distanceToEnemy;
                bestTarget = enemyCollider.transform;
            }
        }

        // اگر هیچ دشمنی جلوی ما نبود، نزدیک‌ترین دشمن در اطراف (حتی پشت سر) را انتخاب کن
        // این کار باعث می‌شود اگر بازیکن اشتباهی رو به دیوار حمله کرد، پلیر خودکار به سمت دشمن پشت سرش بچرخد
        if (bestTarget == null && hits > 0)
        {
            FindClosestTargetIgnoringAngle(hits);
        }
        else
        {
            CurrentTarget = bestTarget;
        }
    }

    public void CancelTargeting()
    {
        // Clean current target
        CurrentTarget = null;

        // نکته: اگر در آینده برای تارگتینگ یک UI (مثل علامت 🎯 روی دشمن) ساختید،
        // باید کد خاموش کردن آن UI را هم در همین قسمت قرار دهید.
    }

    private void FindClosestTargetIgnoringAngle(int hits)
    {
        float closestDistance = Mathf.Infinity;

        Transform closestTarget = null;

        for (int i = 0; i < hits; i++)
        {
            Collider enemyCollider = _hitColliders[i];

            if (enemyCollider.TryGetComponent(out Health health) && health.IsDead)
                continue;

            float distance = Vector3.SqrMagnitude(enemyCollider.transform.position - transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = enemyCollider.transform;
            }
        }

        CurrentTarget = closestTarget;
    }

    // برای نمایش محدوده تشخیص در ادیتور
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
