using UnityEngine;

public class PlayerAttackingState : PlayerBaseState
{
    private CombatData _attackData;

    private int _currentAttackIndex;
    private bool _comboRequested;
    private bool _isHitboxActive;

    public PlayerAttackingState(PlayerStateMachine stateMachine, int attackIndex) : base(stateMachine)
    {
        _attackData = stateMachine.Attacks[attackIndex];
        _currentAttackIndex = attackIndex;
    }

    public override void Enter()
    {
        _comboRequested = false;
        _isHitboxActive = false;

        stateMachine.Weapon.SetAttack(_attackData.Damage, _attackData.Knockback);
        stateMachine.InputReader.ConsumeAttack();

        if (stateMachine.Targeter != null)
        {
            stateMachine.Targeter.FindBestTarget();
        }

        stateMachine.Animator.CrossFadeInFixedTime(_attackData.AnimationHash, _attackData.TransitionDuration);
    }

    public override void Tick(float deltaTime)
    {
        stateMachine.ApplyGravity(deltaTime);

        Vector3 movement = new Vector3(0, stateMachine.VerticalVelocity, 0);
        stateMachine.Controller.Move(movement * deltaTime);

        if (stateMachine.InputReader.IsAttacking)
        {
            _comboRequested = true;
            stateMachine.InputReader.ConsumeAttack();
        }

        float normalizedTime = GetNormalizedTime(stateMachine.Animator, "Attack");


        if (normalizedTime < 0.6f && stateMachine.Targeter != null && stateMachine.Targeter.CurrentTarget != null)
        {
            FaceTarget(stateMachine.Targeter.CurrentTarget.position, deltaTime);
        }

        if (normalizedTime >= _attackData.HitboxStartTime && normalizedTime <= _attackData.HitboxEndTime)
        {
            if (!_isHitboxActive)
            {
                stateMachine.Weapon.StartAttack();
                _isHitboxActive = true;
            }
        }
        else if (normalizedTime > _attackData.HitboxEndTime)
        {
            if (_isHitboxActive)
            {
                stateMachine.Weapon.EndAttack();
                _isHitboxActive = false;
            }
        }

        if (normalizedTime < _attackData.ForceTime)
        {
            stateMachine.Controller.Move(stateMachine.transform.forward * (_attackData.Force * deltaTime));
        }

        if (normalizedTime >= _attackData.ComboAttackTime)
        {
            if (_comboRequested && _attackData.ComboStateIndex != -1)
            {
                stateMachine.SwitchState(new PlayerAttackingState(stateMachine, _attackData.ComboStateIndex));
                return;
            }
        }

        if (normalizedTime >= 1f)
        {
            stateMachine.SwitchState(stateMachine.MovementState);
        }
    }

    public override void Exit()
    {
        if (_isHitboxActive)
        {
            stateMachine.Weapon.EndAttack();
            _isHitboxActive = false;
        }
    }

}
