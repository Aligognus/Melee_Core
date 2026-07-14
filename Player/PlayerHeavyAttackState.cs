using UnityEngine;

public class PlayerHeavyAttackState : PlayerBaseState
{
    private bool _hasThrown;

    public PlayerHeavyAttackState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        // مصرف اینپوت دکمه حمله سنگین
        stateMachine.InputReader.ConsumeHeavyAttack();
        _hasThrown = false;

        if (stateMachine.Targeter != null)
            stateMachine.Targeter.FindBestTarget();

        // 🔴 اسم انیمیشن پرتاب رو اینجا بذار (مثلا "Throw")
        stateMachine.Animator.CrossFadeInFixedTime("Throw", 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        stateMachine.ApplyGravity(deltaTime);

        Vector3 movement = new Vector3(0f, stateMachine.VerticalVelocity, 0f);
        stateMachine.Controller.Move(movement * deltaTime);

        // تا وقتی پرتاب نکرده، بچرخه سمت دشمن
        if (!_hasThrown && stateMachine.Targeter != null && stateMachine.Targeter.CurrentTarget != null)
        {
            FaceTarget(stateMachine.Targeter.CurrentTarget.position, deltaTime);
        }

        float normalizedTime = GetNormalizedTime(stateMachine.Animator, "Attack");

        // تو فریم 50% انیمیشن، گرز رو پرت میکنه
        if (normalizedTime >= 0.5f && !_hasThrown)
        {
            PerformThrow();
        }

        // وقتی انیمیشن تموم شد برگرده به حالت حرکت
        if (normalizedTime >= 1f)
        {
            stateMachine.SwitchState(new PlayerMovementState(stateMachine));
        }
    }

    private void PerformThrow()
    {
        _hasThrown = true;

        // خاموش کردن گرزی که تو دستشه
        if (stateMachine.MaceOnBackModel != null)
            stateMachine.MaceOnBackModel.SetActive(false);

        // پرتاب گرز بومرنگی
        if (stateMachine.BoomerangWeapon != null && stateMachine.RightHandTransform != null)
        {
            stateMachine.BoomerangWeapon.transform.position = stateMachine.RightHandTransform.position;
            // پرتاب گرز و پاس دادن stateMachine به عنوان پارامتر سوم
            stateMachine.BoomerangWeapon.Throw(stateMachine.RightHandTransform, stateMachine.transform.forward, stateMachine);
        }
    }

    public override void Exit() { }
}
