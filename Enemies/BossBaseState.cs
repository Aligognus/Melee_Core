using UnityEngine;

public abstract class BossBaseState : State
{
    protected BossStateMachine stateMachine;

    public BossBaseState(BossStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    // متد کمکی برای چرخیدن باس به سمت پلیر (باس‌ها معمولا آرام‌تر می‌چرخند)
    protected void FacePlayer(float deltaTime)
    {
        if (stateMachine.Player == null) return;

        Vector3 lookPos = stateMachine.Player.position - stateMachine.transform.position;
        lookPos.y = 0f;

        if (lookPos.sqrMagnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookPos);
            stateMachine.transform.rotation = Quaternion.Slerp(stateMachine.transform.rotation, targetRotation, deltaTime * 5f);
        }
    }

    protected bool IsInAttackRange()
    {
        if (stateMachine.Player == null) return false;

        float distanceSqr = (stateMachine.Player.position - stateMachine.transform.position).sqrMagnitude;
        return distanceSqr <= (stateMachine.AttackRange * stateMachine.AttackRange);
    }

    protected void ApplyGravity(float deltaTime)
    {
        if (!stateMachine.Controller.isGrounded)
        {
            stateMachine.Controller.Move(new Vector3(0, -9.81f * deltaTime, 0));
        }
    }
}
