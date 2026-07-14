using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    private bool _hasAppliedDamage;
    private bool _isHitboxActive;

    public EnemyAttackState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _hasAppliedDamage = false;
        _isHitboxActive = false;
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.AttackHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        Health playerHealth = stateMachine.Player.GetComponent<Health>();

        if (playerHealth != null && playerHealth.IsDead)
        {
            stateMachine.SwitchState(new EnemyIdleState(stateMachine));
            return;
        }

        FacePlayer(deltaTime);

        float normalizedTime = GetNormalizedTime(stateMachine.Animator, "Attack");

        if (normalizedTime >= stateMachine.HitboxStartTime && normalizedTime <= stateMachine.HitboxEndTime)
        {
            if (!_isHitboxActive)
            {
                if (!_hasAppliedDamage)
                {
                    stateMachine.Weapon.SetAttack((int)stateMachine.AttackDamage, stateMachine.KnockbackForce);
                    _hasAppliedDamage = true;
                }
                stateMachine.Weapon.StartAttack();
                _isHitboxActive = true;
            }
        }
        else if (normalizedTime > stateMachine.HitboxEndTime)
        {
            if (_isHitboxActive)
            {
                stateMachine.Weapon.EndAttack();
                _isHitboxActive = false;
            }
        }

        if (normalizedTime >= 1f)
        {
            stateMachine.LastAttackTime = Time.time;
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
            return; // 🌟 این Return مهم است تا کدهای بعد از سوییچ اجرا نشوند
        }
    }

    public override void Exit()
    {
        stateMachine.Weapon.EndAttack();

        // 🌟 فیکس اصلی اینجاست: توکن فقط وقتی دشمن از استیت حمله خارج می‌شود پس داده می‌شود
        if (stateMachine.HasAttackToken)
        {
            EnemyCombatManager.Instance.ReturnAttackToken();
            stateMachine.HasAttackToken = false;
        }
    }

}
