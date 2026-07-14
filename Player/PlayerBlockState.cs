using UnityEngine;

public class PlayerBlockState : PlayerBaseState
{
    private float parryWindowDuration = 0.2f; // زمان طلایی پری
    private float blockTimer;

    public PlayerBlockState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.BlockHash, 0.1f);
        blockTimer = 0f;
        stateMachine.Health.IsParrying = true; // شروع پری
        stateMachine.Health.SetInvulnerable(true); // جلوگیری از دمیج در حالت دفاع
    }

    public override void Tick(float deltaTime)
    {
        blockTimer += deltaTime;

        // بعد از گذشت 0.2 ثانیه، پری تمام می‌شود اما دفاع (Block) ادامه دارد
        if (blockTimer > parryWindowDuration)
        {
            stateMachine.Health.IsParrying = false;
        }

        if (!stateMachine.InputReader.IsBlocking)
        {
            stateMachine.SwitchState(stateMachine.MovementState);
            return;
        }

        stateMachine.ApplyGravity(deltaTime);
        stateMachine.Controller.Move(Vector3.up * (stateMachine.VerticalVelocity * deltaTime));
    }


    public override void Exit()
    {
        stateMachine.Health.IsParrying = false;
        stateMachine.Health.SetInvulnerable(false);
    }
}
