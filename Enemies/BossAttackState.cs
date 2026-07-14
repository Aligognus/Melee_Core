using UnityEngine;

public class BossAttackState : BossBaseState
{
    private const string ATTACK_TAG = "Attack";
    private float safetyTimer; // تایمر امنیتی برای جلوگیری از گیر کردن استیت

    public BossAttackState(BossStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Agent.ResetPath();
        stateMachine.Agent.velocity = Vector3.zero;
        stateMachine.Animator.SetFloat(stateMachine.SpeedHash, 0f);

        // پخش انیمیشن
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.Attack1Hash, 0.1f);

        // تنظیم تایمر امنیتی (مثلاً اگر انیمیشن باگ خورد، بعد از 3 ثانیه قطعا از این استیت خارج شود)
        safetyTimer = 3f;
    }

    public override void Tick(float deltaTime)
    {
        ApplyGravity(deltaTime);
        FacePlayer(deltaTime);

        // کم کردن تایمر امنیتی
        safetyTimer -= deltaTime;

        // گرفتن زمان دقیق انیمیشن
        float normalizedTime = GetNormalizedTime(stateMachine.Animator, ATTACK_TAG);

        // اگر انیمیشن تمام شد (به 1 رسید) یا تایمر امنیتی صفر شد
        if (normalizedTime >= 1f || safetyTimer <= 0f)
        {
            stateMachine.SwitchState(new BossChaseState(stateMachine));
        }
    }

    public override void Exit()
    {
        stateMachine.LastAttackTime = Time.time;
    }
}
