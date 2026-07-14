using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    [field: SerializeField] public InputReader InputReader { get; private set; }
    [field: SerializeField] public CharacterController Controller { get; private set; }
    [field: SerializeField] public Animator Animator { get; private set; }
    [field: SerializeField] public AutoTargeter Targeter { get; private set; }
    [field: SerializeField] public WeaponDamage Weapon { get; private set; }
    [field: SerializeField] public Health Health { get; private set; }
    [field: SerializeField] public PlayerStamina Stamina { get; private set; }
    [field: SerializeField] public WeaponEquipmentManager EquipmentManager { get; private set; }
    [field: SerializeField] public List<CombatData> Attacks { get; private set; }



    [field: Header("Movement Settings")]
    [field: SerializeField] public float MoveSpeed { get; private set; } = 5.5f;
    [field: SerializeField] public float RotationSmoothTime { get; private set; } = 0.12f;
    [field: SerializeField] public float RotationSpeed { get; private set; } = 10f;
    [field: SerializeField] public float SpeedChangeRate { get; private set; } = 10f;


    [field: Header("Physics & Gravity")]
    [field: SerializeField] public float Gravity { get; set; } = -15f;
    [field: SerializeField] public float FallTimeout { get; private set; } = 0.15f;
    [field: SerializeField] public float GroundedOffset { get; private set; } = -0.14f;
    [field: SerializeField] public float GroundedRadius { get; private set; } = 0.28f;
    [field: SerializeField] public LayerMask GroundLayers { get; private set; }
    [field: SerializeField] public bool Grounded { get; set; } = true;

    public float _verticalVelocity { get; set; }
    public float _fallTimeoutDelta { get; set; }
    private const float _terminalVelocity = 53.0f;
    public float VerticalVelocity => _verticalVelocity;


    [Header("Throw Weapon Settings")]
    public BoomerangMace BoomerangWeapon;
    public Transform RightHandTransform;  // Bone of right hand
    public GameObject MaceOnBackModel; // Mace decor 

    [Header("Animation Hashes")]
    public readonly int LocomotionHash = Animator.StringToHash("Locomotion");
    public readonly int SpeedHash = Animator.StringToHash("Speed");
    public readonly int GroundedHash = Animator.StringToHash("Grounded");
    public readonly int FreeFallHash = Animator.StringToHash("FreeFall");
    public readonly int MotionSpeedHash = Animator.StringToHash("MotionSpeed");
    public readonly int BlockHash = Animator.StringToHash("Block");
    public readonly int ImpactHash = Animator.StringToHash("Impact");
    public readonly int DeadHash = Animator.StringToHash("Dead");

    public readonly int DodgeForwardHash = Animator.StringToHash("DodgeForward");
    public readonly int DodgeBackHash = Animator.StringToHash("DodgeBack");
    public readonly int DodgeLeftHash = Animator.StringToHash("DodgeLeft");
    public readonly int DodgeRightHash = Animator.StringToHash("DodgeRight");
    public readonly int DrawWeaponHash = Animator.StringToHash("DrawSword");
    public readonly int SheatheHash = Animator.StringToHash("Sheathe");

    public Transform MainCameraTransform { get; private set; }

    public PlayerMovementState MovementState { get; private set; }
    public PlayerAttackingState AttackState { get; private set; }


    private void Awake()
    {
        MovementState = new PlayerMovementState(this);
        AttackState = new PlayerAttackingState(this, 0);

        Grounded = false;

        if (Camera.main != null)
        {
            MainCameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogError("Main Camera is missing in the scene!");
        }

        EquipmentManager = GetComponent<WeaponEquipmentManager>();
    }

    private void Start()
    {
        SwitchState(MovementState);
    }

    // Shared Health events
    private void OnEnable()
    {
        Health.OnKnockbackReceived += HandleKnockback;
        Health.OnDie += HandleDeath;
    }

    private void OnDisable()
    {
        Health.OnKnockbackReceived -= HandleKnockback;
        Health.OnDie -= HandleDeath;
    }

    public void SetVerticalVelocity(float value)
    {
        _verticalVelocity = value;
    }


    private void HandleKnockback(Vector3 direction, float force)
    {
        // When hits , the state machine switches into a impact state
        SwitchState(new PlayerImpactState(this, direction, force));
    }

    private void HandleDeath()
    {
        // When health ends , he goes to the dead state.
        SwitchState(new PlayerDeadState(this));
    }

    public void OnMaceCaught()
    {
        if (MaceOnBackModel != null)
        {
            MaceOnBackModel.SetActive(true);
        }
    }

    public void ApplyGravity(float deltaTime)
    {
        if (Grounded)
        {
            Animator.SetBool(FreeFallHash, false);

            if (_verticalVelocity < -2f)
                _verticalVelocity = -5f; // snap to ground

            else
                _verticalVelocity = -5f; // always stick to ground
        }
        else
        {
            Animator.SetBool(FreeFallHash, true);
            _verticalVelocity += Gravity * deltaTime;
            _verticalVelocity = Mathf.Clamp(_verticalVelocity, -50f, 50f);
        }
    }


    private void OnDrawGizmosSelected()
    {
        Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
        Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

        if (Grounded) Gizmos.color = transparentGreen;
        else Gizmos.color = transparentRed;

        // when selected, draw a gizmo in the position of, and matching radius of, the grounded collider
        Gizmos.DrawSphere(
            new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z),
            GroundedRadius);
    }


}
