using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerImpactState : PlayerBaseState
{
    private Vector3 _knockbackVelocity;
    private float _duration = 0.5f; // Time's that player dosent have control match with animation
    private float _timer;
    private float transitionDuration = 0.1f;

    public PlayerImpactState(PlayerStateMachine stateMachine, Vector3 direction, float force) : base(stateMachine)
    {
        _knockbackVelocity = direction * force;
    }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.ImpactHash, transitionDuration);

        _timer = _duration;

        stateMachine.Weapon.EndAttack();
    }

    public override void Tick(float deltaTime)
    {
        MoveKnockback(deltaTime);

        _timer -= deltaTime;

        if (_timer <= 0f)
        {
            stateMachine.SwitchState(new PlayerMovementState(stateMachine));
        }
    }

    private void MoveKnockback(float deltaTime)
    {
        _knockbackVelocity.y += stateMachine.Gravity * deltaTime;

        // Move player back
        stateMachine.Controller.Move(_knockbackVelocity * deltaTime);

        // Friction: Gradual reduction in backward throw speed (Smooth Stop)
        _knockbackVelocity.x = Mathf.Lerp(_knockbackVelocity.x, 0, deltaTime * 5f);
        _knockbackVelocity.z = Mathf.Lerp(_knockbackVelocity.z, 0, deltaTime * 5f);
    }

    public override void Exit()
    {

    }
}
