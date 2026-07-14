using UnityEngine;

public class BoomerangMace : MonoBehaviour
{
    [Header("Throw Settings")]
    public float ThrowSpeed = 20f;
    public float ReturnSpeed = 30f;
    public float MaxDistance = 12f;
    public float SpinSpeed = 1200f;

    [Header("Damage Settings")]
    public int DamageAmount = 40;
    public float KnockbackForce = 5f;
    private float _poiseDamage = 20f; // مقدار دمیجی که به مقاومت باس می‌زند
    private int _damage; // مقدار دمیج گرز

    [Header("Collision Settings")]
    [Tooltip("لایه‌هایی که گرز نباید از آن‌ها رد شود (مثل دیوار، زمین و موانع)")]
    public LayerMask ObstacleLayers; // 🌟 اضافه شدن لایه‌بندی موانع

    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    private Transform _playerHand;

    private bool isThrown = false;
    private bool _isReturning = false;

    // رفرنس به مدل گرافیکی گرز برای چرخش
    [SerializeField] private Transform maceVisual;

    private PlayerStateMachine _player;

    void Start()
    {
        _damage = DamageAmount; // از Inspector استفاده کن
    }

    public void Throw(Transform returnPoint, Vector3 forwardDirection, PlayerStateMachine player)
    {
        _player = player;
        if (isThrown) return;

        // جدا کردن و تنظیم موقعیت
        transform.SetParent(null);
        transform.position = returnPoint.position;
        _startPosition = returnPoint.position;
        _playerHand = returnPoint;
        _targetPosition = _startPosition + (forwardDirection.normalized * MaxDistance);

        // فعال‌سازی و ریست چرخش مدل
        gameObject.SetActive(true);
        if (maceVisual != null)
            maceVisual.localRotation = Quaternion.identity;

        isThrown = true;
        _isReturning = false;
    }

    void Update()
    {
        if (!isThrown) return;

        // چرخاندن مدل گرافیکی گرز
        if (maceVisual != null)
        {
            maceVisual.Rotate(Vector3.up, SpinSpeed * Time.deltaTime, Space.World);
        }

        if (!_isReturning)
        {
            // مسیر رفت
            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, ThrowSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, _targetPosition) < 0.1f)
            {
                _isReturning = true;
            }
        }
        else
        {
            // مسیر برگشت به سمت دست پلیر
            transform.position = Vector3.MoveTowards(transform.position, _playerHand.position, ReturnSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, _playerHand.position) < 0.5f)
            {
                CatchMace();
            }
        }
    }

    private void CatchMace()
    {
        isThrown = false;
        transform.SetParent(_playerHand);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        gameObject.SetActive(false);

        _player?.OnMaceCaught();
    }

    private void OnTriggerEnter(Collider other)
    {
        // بررسی اینکه سلاح پرتاب شده باشد و به خود پلیر برخورد نکرده باشد
        if (isThrown && other.transform != _player.transform)
        {
            // 🌟 ۱. بررسی برخورد با دیوار و موانع
            // بررسی می‌کنیم که آیا لایه آبجکتی که با آن برخورد کردیم، در ObstacleLayers قرار دارد یا خیر
            if (((1 << other.gameObject.layer) & ObstacleLayers) != 0)
            {
                // اگر به دیوار خورد، بلافاصله برگردد
                _isReturning = true;

                // در اینجا می‌توانید افکت جرقه (Spark) یا صدای برخورد با سنگ را هم پخش کنید

                return; // خروج از تابع تا بقیه کدها (بررسی دشمن) اجرا نشوند
            }

            bool hasHitTarget = false;
            Vector3 knockbackDir = (other.transform.position - transform.position).normalized;
            knockbackDir.y = 0;

            // ۲. بررسی برخورد با دشمن معمولی
            if (other.TryGetComponent(out IDamageable normalEnemy))
            {
                normalEnemy.TakeDamage(_damage, knockbackDir, KnockbackForce);
                hasHitTarget = true;
                _isReturning = true;
            }

            // ۳. بررسی برخورد با باس
            else if (other.TryGetComponent(out IBossDamageable boss))
            {
                boss.TakeBossDamage(_damage, _poiseDamage, knockbackDir, KnockbackForce);
                hasHitTarget = true;
                _isReturning = true; // گرز بعد از خوردن به باس برگردد
            }

            // ۴. اگر به هدفی (باس یا دشمن) برخورد کردیم، افکت خون را اجرا کن
            if (hasHitTarget && HitFeedbackManager.Instance != null)
            {
                Vector3 hitEffectPoint = other.ClosestPoint(transform.position);
                HitFeedbackManager.Instance.TriggerHitFeedback(hitEffectPoint, knockbackDir, true, 0.1f);
            }
        }
    }
}
