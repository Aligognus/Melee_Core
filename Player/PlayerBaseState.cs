using UnityEngine;

public abstract class PlayerBaseState : State
{
    protected PlayerStateMachine stateMachine;

    public PlayerBaseState(PlayerStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public void FaceTarget(Vector3 targetPosition, float deltaTime)
    {
        Vector3 lookPos = targetPosition - stateMachine.transform.position;

        if (lookPos.sqrMagnitude <= 0.1f) { return; }

        Quaternion targetRotation = Quaternion.LookRotation(lookPos);

        stateMachine.transform.rotation = Quaternion.Slerp(
            stateMachine.transform.rotation,
            targetRotation,
            stateMachine.RotationSpeed * deltaTime);
    }


}
