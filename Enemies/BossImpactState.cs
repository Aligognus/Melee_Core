using UnityEngine;

public class BossImpactState : BossBaseState
{
    private float durationTimer;

    public BossImpactState(BossStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        // تنظیم زمان گیج ماندن باس (مثلاً 3 ثانیه)
        durationTimer = stateMachine.StaggerDuration;

        // توقف حرکت
        if (stateMachine.Agent.isOnNavMesh)
        {
            stateMachine.Agent.isStopped = true;
            stateMachine.Agent.ResetPath();
            stateMachine.Agent.velocity = Vector3.zero;
        }

        // غیرفعال کردن موقت کلایدر شمشیر باس (اگر وسط حمله گیج شد، شمشیرش دمیج ندهد)
        stateMachine.DisableWeaponCollision();

        // پخش انیمیشن Stagger/Impact
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.ImpactHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        ApplyGravity(deltaTime);

        // کم کردن تایمر
        durationTimer -= deltaTime;

        // وقتی زمان گیج بودن تمام شد، برگردد به حالت تعقیب (یا Idle)
        if (durationTimer <= 0f)
        {
            stateMachine.SwitchState(new BossChaseState(stateMachine));
        }
    }

    public override void Exit()
    {
        // در صورت نیاز کاری هنگام خروج انجام شود
    }
}
