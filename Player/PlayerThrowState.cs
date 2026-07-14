using UnityEngine;

public class PlayerThrowState : PlayerBaseState
{
    private bool _hasThrown;
    private float _stateTimer;
    private float _animationDuration = 1.5f; // مدت زمان کل انیمیشن پرتاب (در یونیتی تنظیم کن)

    public PlayerThrowState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.InputReader.ConsumeHeavyAttack();
        _hasThrown = false;
        _stateTimer = 0f;

        if (stateMachine.Targeter != null)
            stateMachine.Targeter.FindBestTarget();

        // اسم انیمیشن پرتاب گرز در سیستم انیماتور شما
        stateMachine.Animator.CrossFadeInFixedTime("Throw", 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        stateMachine.ApplyGravity(deltaTime);
        Vector3 movement = new Vector3(0f, stateMachine.VerticalVelocity, 0f);
        stateMachine.Controller.Move(movement * deltaTime);

        _stateTimer += deltaTime;

        // چرخش سمت دشمن قبل از پرتاب
        if (!_hasThrown && stateMachine.Targeter != null && stateMachine.Targeter.CurrentTarget != null)
        {
            FaceTarget(stateMachine.Targeter.CurrentTarget.position, deltaTime);
        }

        // در وسط زمان انیمیشن، گرز را پرتاب کن
        if (_stateTimer >= (_animationDuration / 2f) && !_hasThrown)
        {
            PerformThrow();
        }

        // وقتی زمان انیمیشن تمام شد، برگرد به حالت حرکت
        if (_stateTimer >= _animationDuration)
        {
            stateMachine.SwitchState(new PlayerMovementState(stateMachine));
        }
    }

    private void PerformThrow()
    {
        _hasThrown = true;

        // خاموش کردن مدل گرافیکی گرز روی پشت پلیر (باید این متغیر را در StateMachine بسازی)
        if (stateMachine.MaceOnBackModel != null)
            stateMachine.MaceOnBackModel.SetActive(false);

        // پرتاب گرز
        if (stateMachine.BoomerangWeapon != null && stateMachine.RightHandTransform != null)
        {
            stateMachine.BoomerangWeapon.transform.position = stateMachine.RightHandTransform.position;
            // پرتاب گرز و پاس دادن stateMachine به عنوان پارامتر سوم
            stateMachine.BoomerangWeapon.Throw(stateMachine.RightHandTransform, stateMachine.transform.forward, stateMachine);
        }
    }

    public override void Exit() { }
}
