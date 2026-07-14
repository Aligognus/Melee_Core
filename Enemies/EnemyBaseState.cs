using UnityEngine;

public abstract class EnemyBaseState : State
{
    protected EnemyStateMachine stateMachine;

    public EnemyBaseState(EnemyStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }


    protected void ApplyGravity(float deltaTime)
    {
        Vector3 gravityMove = new Vector3(0, Physics.gravity.y, 0);

        stateMachine.Controller.Move(gravityMove * deltaTime);
    }



    protected bool IsInDetectionRange()
    {
        if (stateMachine.Player == null) return false;
        float distanceSqr = (stateMachine.Player.position - stateMachine.transform.position).sqrMagnitude;
        return distanceSqr <= (stateMachine.DetectionRange * stateMachine.DetectionRange);
    }

    protected bool IsInAttackRange()
    {
        if (stateMachine.Player == null) return false;
        float distanceSqr = (stateMachine.Player.position - stateMachine.transform.position).sqrMagnitude;
        return distanceSqr <= (stateMachine.AttackRange * stateMachine.AttackRange);
    }

    protected void FacePlayer(float deltaTime)
    {
        if (stateMachine.Player == null) return;

        Vector3 lookPos = stateMachine.Player.position - stateMachine.transform.position;
        lookPos.y = 0f;

        if (lookPos.sqrMagnitude < 0.1f) return;


        Quaternion targetRotation = Quaternion.LookRotation(lookPos);
        stateMachine.transform.rotation = Quaternion.Slerp(stateMachine.transform.rotation, targetRotation, deltaTime * 5f);
    }
}
