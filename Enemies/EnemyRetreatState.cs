using UnityEngine;

public class EnemyRetreatState : EnemyBaseState
{
    private float retreatDuration = 2.5f; // چقدر عقب نشینی طول بکشد
    private float timer = 0f;
    private float retreatSpeed = 2f;

    public EnemyRetreatState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.HasRetreated = true; // مارک میکنیم که دیگه عقب نشینی نکنه
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.LocomotionHash, 0.1f);

        // توکن را پس بدهد تا بقیه حمله کنند
        if (stateMachine.HasAttackToken)
        {
            EnemyCombatManager.Instance.ReturnAttackToken();
            stateMachine.HasAttackToken = false;
        }
    }

    public override void Tick(float deltaTime)
    {
        ApplyGravity(deltaTime);
        FacePlayer(deltaTime); // هنگام عقب رفتن همچنان به پلیر نگاه کند

        timer += deltaTime;

        // حرکت به سمت عقب (خلاف جهت پلیر)
        Vector3 retreatDirection = -stateMachine.transform.forward;
        stateMachine.Controller.Move(retreatDirection * retreatSpeed * deltaTime);

        // 🌟 آپدیت مهم: استفاده از انیماتور 2D برای حرکت به عقب (Vertical = -1)
        stateMachine.Animator.SetFloat(stateMachine.HorizontalHash, 0f, 0.1f, deltaTime);
        stateMachine.Animator.SetFloat(stateMachine.VerticalHash, -1f, 0.1f, deltaTime);

        if (timer >= retreatDuration)
        {
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }

    public override void Exit()
    {
        // بعد از خروج متغیرها صفر شوند تا لیز نخورد
        stateMachine.Animator.SetFloat(stateMachine.HorizontalHash, 0f);
        stateMachine.Animator.SetFloat(stateMachine.VerticalHash, 0f);
    }
}
