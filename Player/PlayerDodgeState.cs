using UnityEngine;

public class PlayerDodgeState : PlayerBaseState
{
    private Vector3 dodgeDirection;
    private float dodgeDuration = 0.5f;
    private float dodgeTimer;
    private float dodgeSpeed = 7f;
    private float staminaCost = 20f;

    private int currentDodgeAnimationHash;

    public PlayerDodgeState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        if (!stateMachine.Stamina.TryConsumeStamina(staminaCost))
        {
            stateMachine.SwitchState(stateMachine.MovementState);
            return;
        }

        stateMachine.InputReader.ConsumeDodge();

        Vector2 moveInput = stateMachine.InputReader.MovementValue;

        if (moveInput == Vector2.zero)
        {
            // دوج به عقب (پیش‌فرض) وقتی دکمه‌ای زده نشده
            dodgeDirection = -stateMachine.transform.forward;
            currentDodgeAnimationHash = stateMachine.DodgeBackHash;
        }
        else
        {
            // محاسبه جهت حرکت بر اساس زاویه دوربین ایزومتریک
            Vector3 cameraForward = stateMachine.MainCameraTransform.forward;
            Vector3 cameraRight = stateMachine.MainCameraTransform.right;

            // صفر کردن محور Y تا حرکت کاملاً روی سطح زمین باشد
            cameraForward.y = 0f;
            cameraRight.y = 0f;
            cameraForward.Normalize();
            cameraRight.Normalize();

            // جهت حرکت در فضای جهانی (World Space)
            dodgeDirection = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;

            // تبدیل جهت جهانی به جهت محلی (Local Space) نسبت به جهت نگاه کاراکتر
            Vector3 localDodgeDirection = stateMachine.transform.InverseTransformDirection(dodgeDirection);

            // حالا با توجه به فضای محلی کاراکتر، انیمیشن درست را انتخاب می‌کنیم
            // محور Z محلی = جلو/عقب | محور X محلی = چپ/راست
            if (Mathf.Abs(localDodgeDirection.z) > Mathf.Abs(localDodgeDirection.x))
            {
                if (localDodgeDirection.z > 0f)
                    currentDodgeAnimationHash = stateMachine.DodgeForwardHash;
                else
                    currentDodgeAnimationHash = stateMachine.DodgeBackHash;
            }
            else
            {
                if (localDodgeDirection.x > 0f)
                    currentDodgeAnimationHash = stateMachine.DodgeRightHash;
                else
                    currentDodgeAnimationHash = stateMachine.DodgeLeftHash;
            }
        }

        stateMachine.Health.SetInvulnerable(true, 0.3f);
        stateMachine.Animator.CrossFadeInFixedTime(currentDodgeAnimationHash, 0.2f);
        dodgeTimer = dodgeDuration;
    }

    public override void Tick(float deltaTime)
    {
        // حرکت دادن کاراکتر در مسیر محاسبه شده
        stateMachine.Controller.Move(dodgeDirection * (dodgeSpeed * deltaTime));

        dodgeTimer -= deltaTime;
        if (dodgeTimer <= 0f)
        {
            stateMachine.SwitchState(stateMachine.MovementState);
        }
    }

    public override void Exit()
    {
        stateMachine.Health.SetInvulnerable(false);
    }
}
