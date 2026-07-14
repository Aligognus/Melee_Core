using UnityEngine;

public class PlayerDeadState : PlayerBaseState
{
    public PlayerDeadState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.DeadHash, 0.1f);

        stateMachine.InputReader.enabled = false;

        if (stateMachine.Targeter != null)
        {
            stateMachine.Targeter.CancelTargeting();
        }

        stateMachine.GetComponent<Collider>().enabled = false;

        Debug.Log("Player is Dead! Game Over.");
        // TODO: Game Over
    }

    public override void Tick(float deltaTime) { }

    public override void Exit() { }
}
