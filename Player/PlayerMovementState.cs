using UnityEngine;

public class PlayerMovementState : PlayerBaseState
{
    private float _animationBlend;
    private float _targetRotation;
    private float _rotationVelocity;

    private PlayerSlopeHandler slopeHandler;

    public PlayerMovementState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        slopeHandler = new PlayerSlopeHandler(stateMachine.Controller, stateMachine.transform);
        stateMachine._fallTimeoutDelta = stateMachine.FallTimeout;

        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.LocomotionHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        HandleCombatTransitions();
        GroundedCheck();
        stateMachine.ApplyGravity(deltaTime);
        HandleMovement(deltaTime);
    }

    private void GroundedCheck()
    {
        Vector3 spherePos = stateMachine.transform.position +
                            Vector3.up * -stateMachine.GroundedOffset;

        stateMachine.Grounded = stateMachine.Controller.isGrounded;


        stateMachine.Animator.SetBool(stateMachine.GroundedHash, stateMachine.Grounded);
    }


    private void HandleMovement(float deltaTime)
    {
        Vector2 input = stateMachine.InputReader.MovementValue;
        Vector3 inputDir = new Vector3(input.x, 0, input.y).normalized;

        float targetSpeed = input != Vector2.zero ? stateMachine.MoveSpeed : 0f;
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, deltaTime * 8f);

        Vector3 targetDir = Vector3.zero;

        if (input != Vector2.zero)
        {
            _targetRotation = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg +
                              stateMachine.MainCameraTransform.eulerAngles.y;

            float rotation = Mathf.SmoothDampAngle(
                stateMachine.transform.eulerAngles.y,
                _targetRotation,
                ref _rotationVelocity,
                stateMachine.RotationSmoothTime);

            stateMachine.transform.rotation = Quaternion.Euler(0, rotation, 0);

            targetDir = Quaternion.Euler(0, _targetRotation, 0) * Vector3.forward;
        }

        // Slope handling
        if (stateMachine.Grounded && slopeHandler.OnSlope(out Vector3 slopeDown, out float slopeAngle))
        {
            if (slopeAngle < 60)
            {
                // Downhill boost
                if (slopeDown.y < -0.1f)
                    targetDir += slopeDown * 0.5f;
            }
            else
            {
                // Steep slope sliding
                targetDir = slopeDown * (stateMachine.MoveSpeed * 1.5f);
            }
        }

        Vector3 move =
            targetDir.normalized * (targetSpeed * deltaTime) +
            Vector3.up * (stateMachine._verticalVelocity * deltaTime);

        stateMachine.Controller.Move(move);

        stateMachine.Animator.SetFloat(stateMachine.SpeedHash, _animationBlend);
    }

    private void HandleCombatTransitions()
    {
        if (stateMachine.InputReader.IsDodging)
        {
            stateMachine.SwitchState(new PlayerDodgeState(stateMachine));
            return;
        }

        if (stateMachine.InputReader.IsBlocking)
        {
            stateMachine.SwitchState(new PlayerBlockState(stateMachine));
            return;
        }

        if (stateMachine.InputReader.IsHeavyAttacking &&
            stateMachine.Stamina.TryConsumeStamina(50f))
        {
            stateMachine.SwitchState(new PlayerThrowState(stateMachine));
            return;
        }

        if (stateMachine.InputReader.IsAttacking)
        {
            if (!stateMachine.EquipmentManager.IsWeaponDrawn)
            {
                stateMachine.SwitchState(new PlayerDrawWeaponState(stateMachine));
            }
            else
            {
                stateMachine.EquipmentManager.ResetSheatheTimer();
                stateMachine.SwitchState(stateMachine.AttackState);
            }
            return;
        }

        if (stateMachine.EquipmentManager.ShouldAutoSheathe())
        {
            stateMachine.SwitchState(new PlayerSheatheWeaponState(stateMachine));
        }
    }

    public override void Exit() { }
}
