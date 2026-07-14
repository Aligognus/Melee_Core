using UnityEngine;

public class PlayerSheatheWeaponState : PlayerBaseState
{
    private const float CrossFadeDuration = 0.1f;

    public PlayerSheatheWeaponState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.SheatheHash, CrossFadeDuration);
    }

    public override void Tick(float deltaTime)
    {
        if (GetNormalizedTime(stateMachine.Animator, "Sheathe") >= 1f)
        {
            stateMachine.SwitchState(new PlayerMovementState(stateMachine));
        }
    }

    public override void Exit() { }
}
