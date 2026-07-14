using UnityEngine;

public class EnemyDeadState : EnemyBaseState
{
    public EnemyDeadState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        if (stateMachine.HasAttackToken)
        {
            EnemyCombatManager.Instance.ReturnAttackToken();
            stateMachine.HasAttackToken = false;
        }


        // 1. پخش انیمیشن مرگ
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.DieHash, 0.1f);

        // 2. غیرفعال کردن کالیژن و NavMeshAgent تا پلیر به جنازه گیر نکند
        stateMachine.GetComponent<Collider>().enabled = false;
        stateMachine.Agent.enabled = false;

        // 3. در صورت نیاز، محو کردن جسد بعد از چند ثانیه (اختیاری)
        GameObject.Destroy(stateMachine.gameObject, 15f); // بعد از 3 ثانیه حذف می‌شود
    }

    public override void Tick(float deltaTime)
    {
        // دشمن مرده است، پس هیچ کاری در آپدیت انجام نمی‌دهد
    }

    public override void Exit() { }
}
