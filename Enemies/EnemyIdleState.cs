public class EnemyIdleState : EnemyBaseState
{
    public EnemyIdleState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.LocomotionHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        ApplyGravity(deltaTime);

        if (IsInDetectionRange())
        {
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }

    public override void Exit() { }
}
