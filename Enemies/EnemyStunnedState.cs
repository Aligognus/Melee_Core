using UnityEngine;

public class EnemyStunnedState : EnemyBaseState
{
    private float stunDuration = 2.5f; // مدت زمانی که دشمن گیج می‌ماند
    private float stunTimer;

    public EnemyStunnedState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stunTimer = stunDuration;

        // پخش انیمیشن گیج شدن دشمن
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.StunHash, 0.1f);

        // متوقف کردن حرکت دشمن
        stateMachine.Agent.ResetPath();
        stateMachine.Agent.velocity = Vector3.zero;
    }

    public override void Tick(float deltaTime)
    {
        stunTimer -= deltaTime;
        if (stunTimer <= 0f)
        {
            // بعد از اتمام گیجی، برگردد به حالت تعقیب (یا هر استیت دیگری که دارید)
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }

    public override void Exit() { }
}
