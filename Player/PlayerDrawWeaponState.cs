using UnityEngine;

public class PlayerDrawWeaponState : PlayerBaseState
{
    private const float CrossFadeDuration = 0.1f;

    public PlayerDrawWeaponState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.DrawWeaponHash, CrossFadeDuration);
    }

    public override void Tick(float deltaTime)
    {
        if (GetNormalizedTime(stateMachine.Animator, "DrawSword") >= 1f)
        {
            stateMachine.SwitchState(new PlayerMovementState(stateMachine));
        }
    }

    public override void Exit()
    {
    }
}
