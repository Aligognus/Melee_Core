using UnityEngine;
using UnityEngine.AI;

public enum EnemyType { Melee, Ranged }

[RequireComponent(typeof(NavMeshAgent), typeof(CharacterController), typeof(Health))]
public class EnemyStateMachine : StateMachine
{
    [field: Header("Enemy Type Settings")]
    [field: SerializeField] public EnemyType Type { get; private set; } // انتخاب نوع دشمن در اینسپکتور

    [field: Header("Ranged Settings")]
    [field: SerializeField] public GameObject ArrowPrefab { get; private set; } // پریفب تیر
    [field: SerializeField] public Transform ArrowSpawnPoint { get; private set; } // نقطه‌ای که تیر از آن خارج می‌شود (روی دست یا کمان دشمن)

    [field: SerializeField] public Animator Animator { get; private set; }
    [field: SerializeField] public NavMeshAgent Agent { get; private set; }
    [field: SerializeField] public CharacterController Controller { get; private set; }
    [field: SerializeField] public Health Health { get; private set; }
    [field: SerializeField] public WeaponDamage Weapon { get; private set; }


    [field: SerializeField] public float DetectionRange { get; private set; } = 10f;
    [field: SerializeField] public float MovementSpeed { get; private set; } = 4f;
    [field: SerializeField] public float AttackRange { get; private set; } = 2f;
    [field: SerializeField] public float AttackDamage { get; private set; } = 10f;
    [field: SerializeField] public float KnockbackForce { get; private set; } = 5f;
    [field: SerializeField] public float AttackCooldown { get; private set; } = 1.5f; // تاخیر بین حملات
    [HideInInspector] public float LastAttackTime; // زمانی که آخرین حمله انجام شده



    [Header("Hitbox Timing (0.0 to 1.0)")]
    public float HitboxStartTime = 0.3f; // در 30 درصد انیمیشن دمیج روشن می‌شود
    public float HitboxEndTime = 0.6f;   // در 60 درصد خاموش می‌شود


    [field: Header("Tactics Settings")]
    [field: SerializeField] public float StrafingSpeed { get; private set; } = 2f; // سرعت چرخیدن دور پلیر وقتی منتظر است

    public Health EnemyHealth { get; private set; }
    public bool HasRetreated { get; set; } = false; // آیا قبلا عقب نشینی کرده؟
    public bool HasAttackToken { get; set; } = false; // آیا الان اجازه حمله دارد؟
    public float StrafeDirection { get; set; } = 1f; // یک متغیر برای جهت چرخش تصادفی (چپ یا راست)


    public Transform Player { get; private set; }

    // انیمیشن‌ها (بهینه‌سازی شده)
    public readonly int LocomotionHash = Animator.StringToHash("Locomotion");
    public readonly int HorizontalHash = Animator.StringToHash("Horizontal");
    public readonly int VerticalHash = Animator.StringToHash("Vertical");
    public readonly int AttackHash = Animator.StringToHash("Attack");
    public readonly int SpeedHash = Animator.StringToHash("Speed");
    public readonly int HitHash = Animator.StringToHash("Hit");
    public readonly int DieHash = Animator.StringToHash("Die");
    public readonly int StunHash = Animator.StringToHash("Stun");

    private void Awake()
    {
        EnemyHealth = GetComponent<Health>();

        StrafeDirection = Random.value > 0.5f ? 1f : -1f;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Player = playerObj.transform;
        }

        // تنظیمات اولیه ایجنت
        Agent.updatePosition = false; // ما خودمان با CharacterController حرکت می‌دهیم
        Agent.updateRotation = false; // ما خودمان چرخش را کنترل می‌کنیم
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Player = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure there's a GameObject with tag 'Player'");
        }

        SwitchState(new EnemyIdleState(this));
    }

    private void OnEnable()
    {
        Health.OnDie += HandleDeath;
        Health.OnKnockbackReceived += HandleKnockback;
    }

    private void OnDisable()
    {
        Health.OnDie -= HandleDeath;
        Health.OnKnockbackReceived -= HandleKnockback;
    }



    private void HandleDeath()
    {
        SwitchState(new EnemyDeadState(this));
    }

    private void HandleKnockback(Vector3 direction, float force)
    {
        // سوییچ به استیت ایمپکت و ارسال جهت و نیرو به آن
        SwitchState(new EnemyImpactState(this, direction, force));
    }

    public void SpawnProjectile()
    {
        if (ArrowPrefab != null && ArrowSpawnPoint != null)
        {
            // اسپاون کردن تیر و تنظیم جهت آن به سمت پلیر
            Vector3 aimDirection = (Player.position + Vector3.up * 1.5f) - ArrowSpawnPoint.position; // 1.5f برای اینکه به سینه پلیر شلیک کند نه پاهایش
            Quaternion rotation = Quaternion.LookRotation(aimDirection);

            Instantiate(ArrowPrefab, ArrowSpawnPoint.position, rotation);
        }
    }

    public void StartAttack()
    {
        if (Weapon != null)
            Weapon.StartAttack();
    }

    public void EndAttack()
    {
        if (Weapon != null)
            Weapon.EndAttack();
    }

}
