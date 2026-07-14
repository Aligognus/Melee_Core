using UnityEngine;

public class BossIdleState : BossBaseState
{
    public BossIdleState(BossStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        // سرعت حرکت در انیماتور را روی 0 قرار می‌دهیم تا انیمیشن ایستادن پخش شود
        stateMachine.Animator.SetFloat(stateMachine.SpeedHash, 0f);

        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.LocomotionHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        // جاذبه را اعمال می‌کنیم تا باس روی هوا نماند
        ApplyGravity(deltaTime);

        if (stateMachine.IsPlayerDead)
            return;


        // اگر پلیر وجود نداشت، هیچ کاری نکن
        if (stateMachine.Player == null) return;

        // محاسبه فاصله بین باس و پلیر
        float distanceToPlayer = Vector3.Distance(stateMachine.transform.position, stateMachine.Player.transform.position);

        // اگر پلیر وارد محدوده دید (Detection Radius) شد، به استیت تعقیب سوییچ کن
        if (distanceToPlayer <= stateMachine.DetectionRadius)
        {
            stateMachine.SwitchState(new BossChaseState(stateMachine));
        }
    }

    public override void Exit()
    {
    }

}
