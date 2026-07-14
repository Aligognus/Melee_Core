using UnityEngine;
using UnityEngine.AI;

public class BossStateMachine : StateMachine // ارث‌بری از همان استیت ماشین پایه
{
    [field: Header("References")]
    [field: SerializeField] public Animator Animator { get; private set; }
    [field: SerializeField] public CharacterController Controller { get; private set; }
    [field: SerializeField] public NavMeshAgent Agent { get; private set; }
    [field: SerializeField] public BossWeaponDamage WeaponDamageCmp { get; private set; }
    [field: SerializeField] public BossHealth bossHealth { get; private set; }

    // فرض می‌کنیم اسکریپت Health اختصاصی یا مشترکی دارید
    // [field: SerializeField] public Health Health { get; private set; }

    [field: Header("Combat Settings")]
    [field: SerializeField] public float MovementSpeed { get; private set; } = 3f;
    [field: SerializeField] public float AttackRange { get; private set; } = 4f;
    [field: SerializeField] public float AttackCooldown { get; private set; } = 2.5f;
    [field: SerializeField] public float StaggerDuration { get; private set; } = 3f;

    [field: Header("Super Armor (Poise)")]
    [field: SerializeField] public float MaxPoise { get; private set; } = 100f;
    [field: SerializeField] public float PoiseRecoveryRate { get; private set; } = 5f;
    public float CurrentPoise { get; set; }
    public bool IsPlayerDead { get; private set; } = false;
    private Health playerHealth;

    // متغیرهای مخفی برای منطق بازی
    public Transform Player { get; private set; }
    public float LastAttackTime { get; set; }
    public bool IsInPhaseTwo { get; set; }

    [field: Header("AI Settings")]
    [field: SerializeField] public float DetectionRadius { get; private set; } = 10f;


    // هش‌های انیمیشن (نام‌ها را بر اساس انیماتور خودت تنظیم کن)
    public readonly int LocomotionHash = Animator.StringToHash("Locomotion");
    public readonly int SpeedHash = Animator.StringToHash("Speed");
    public readonly int Attack1Hash = Animator.StringToHash("Attack1");
    public readonly int AttackHash = Animator.StringToHash("Attack");
    public readonly int ImpactHash = Animator.StringToHash("Impact");
    public readonly int DieHash = Animator.StringToHash("Die");
    public readonly int PhaseTransitionHash = Animator.StringToHash("PhaseChange");


    private void Start()
    {
        Agent = GetComponent<NavMeshAgent>();
        Player = GameObject.FindGameObjectWithTag("Player").transform;
        CurrentPoise = MaxPoise;

        // پیدا کردن اسکریپت جان باس و اتصال به ایونت مرگ
        bossHealth = GetComponent<BossHealth>();

        if (bossHealth != null)
        {
            bossHealth.OnDie += HandleBossDeath;
        }

        if (Player != null)
        {
            // 🌟 این خط فراموش شده بود! باید اسکریپت Health پلیر را بگیریم
            playerHealth = Player.GetComponent<Health>();

            if (playerHealth != null)
            {
                playerHealth.OnDie += HandlePlayerDeath;
            }
        }

        // تنظیمات اولیه ایجنت
        Agent.updatePosition = false;
        Agent.updateRotation = false;

        SwitchState(new BossIdleState(this));
    }


    private void Update()
    {
        // ریکاوری آرام مقاومت باس تا زمانی که ضربه نخورده
        if (CurrentPoise < MaxPoise)
        {
            CurrentPoise += PoiseRecoveryRate * Time.deltaTime;
        }

        currentState?.Tick(Time.deltaTime);
    }

    private void OnEnable()
    {
        if (bossHealth != null)
        {
            bossHealth.OnPoiseBroken += HandlePoiseBroken;
        }
    }

    private void OnDisable()
    {
        // جدا کردن ایونت (برای جلوگیری از مموری لیک)
        if (bossHealth != null)
        {
            bossHealth.OnPoiseBroken -= HandlePoiseBroken;
        }
    }

    private void OnDestroy()
    {
        if (bossHealth != null)
        {
            bossHealth.OnDie -= HandleBossDeath;
        }
        // 🌟 حتماً هنگام از بین رفتن باس، ایونت را لغو کنید تا Memory Leak نشود
        if (playerHealth != null)
        {
            playerHealth.OnDie -= HandlePlayerDeath;
        }
    }

    private void HandleBossDeath()
    {
        SwitchState(new BossDeadState(this));
    }

    // این متد را به BossStateMachine اضافه کن
    public void TakeDamage(float healthDamage, float poiseDamage)
    {
        // ۱. کم کردن جان باس (از اسکریپت Health اختصاصی یا مشترکتان استفاده کنید)
        // GetComponent<Health>().TakeDamage(healthDamage);

        // ۲. کم کردن مقاومت (Poise)
        CurrentPoise -= poiseDamage;

        // چاپ برای تست در کنسول
        Debug.Log($"Boss took {healthDamage} damage. Poise remaining: {CurrentPoise}");

        // ۳. بررسی شکسته شدن مقاومت
        if (CurrentPoise <= 0)
        {
            CurrentPoise = 0; // جلوگیری از منفی شدن

            // اگر الان در حالت گیجی یا مردن نیست، به حالت گیجی برود
            if (!(currentState is BossImpactState)) // اگر استیت مردن هم داری اینجا اضافه کن
            {
                SwitchState(new BossImpactState(this));
            }
        }
    }

    private void HandlePlayerDeath()
    {
        IsPlayerDead = true;

        // توقف حرکت باس
        if (Agent.isOnNavMesh)
        {
            Agent.ResetPath();
            Agent.velocity = Vector3.zero;
        }

        // 🌟 تغییر اجباری وضعیت باس به حالت بیکار (یا پیروزی اگر دارید)
        SwitchState(new BossIdleState(this));
    }


    // این دو متد را در انتهای کلاس اضافه کنید
    public void EnableWeaponCollision()
    {
        if (WeaponDamageCmp != null) WeaponDamageCmp.StartAttack();
    }

    public void DisableWeaponCollision()
    {
        if (WeaponDamageCmp != null) WeaponDamageCmp.EndAttack();
    }

    private void HandlePoiseBroken()
    {
        // برای جلوگیری از باگ: اگر باس الان در استیت Impact است، دوباره واردش نشو
        if (currentState is BossImpactState) return;

        // وقتی پویز شکست، فوراً استیت را به Impact تغییر بده
        SwitchState(new BossImpactState(this));
    }

    // این متد برای دیباگ بصری در ادیتور یونیتی عالی است
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, DetectionRadius); // رسم دایره زرد رنگ برای محدوده دید
    }

}
