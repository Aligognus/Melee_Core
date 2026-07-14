using UnityEngine;

public class EnemyImpactState : EnemyBaseState
{
    private Vector3 _knockbackVelocity;
    private float _duration = 0.5f;
    private float _timer;

    public EnemyImpactState(EnemyStateMachine stateMachine, Vector3 direction, float force) : base(stateMachine)
    {
        _knockbackVelocity = direction * force;
    }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.HitHash, 0.1f);
        _timer = _duration;

        if (stateMachine.Weapon != null)
            stateMachine.Weapon.EndAttack();

        if (stateMachine.HasAttackToken)
        {
            EnemyCombatManager.Instance.ReturnAttackToken();
            stateMachine.HasAttackToken = false;
        }
    }

    public override void Tick(float deltaTime)
    {
        ApplyGravity(deltaTime);
        MoveKnockback(deltaTime);

        float normalizedTime = GetNormalizedTime(stateMachine.Animator, "Impact"); // اسم تگ انیمیشن

        if (normalizedTime >= 1f)
        {
            // 🌟 بررسی سلامتی برای عقب نشینی
            if (stateMachine.EnemyHealth.HealthPercentage <= 0.5f && !stateMachine.HasRetreated)
            {
                stateMachine.SwitchState(new EnemyRetreatState(stateMachine));
                return; // 🌟 اضافه شدن Return برای جلوگیری از اجرای ادامه کد
            }
            else
            {
                stateMachine.SwitchState(new EnemyChaseState(stateMachine));
                return; // 🌟 اضافه شدن Return
            }
        }

        _timer -= deltaTime;

        if (_timer <= 0f)
        {
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }

    private void MoveKnockback(float deltaTime)
    {
        _knockbackVelocity.y += Physics.gravity.y * deltaTime;
        stateMachine.Controller.Move(_knockbackVelocity * deltaTime);
        _knockbackVelocity.x = Mathf.Lerp(_knockbackVelocity.x, 0, deltaTime * 5f);
        _knockbackVelocity.z = Mathf.Lerp(_knockbackVelocity.z, 0, deltaTime * 5f);
    }

    public override void Exit() { }
}
