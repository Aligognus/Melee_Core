using UnityEngine;

public class BossDeadState : BossBaseState
{
    public BossDeadState(BossStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        // ۱. پخش انیمیشن مرگ
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.DieHash, 0.1f);

        // ۲. متوقف کردن و غیرفعال کردن NavMeshAgent
        if (stateMachine.Agent.enabled && stateMachine.Agent.isOnNavMesh)
        {
            stateMachine.Agent.isStopped = true;
            stateMachine.Agent.enabled = false;
        }

        // ۳. غیرفعال کردن CharacterController
        // این کار باعث می‌شود پلیر به جسد باس گیر نکند و بتواند از روی آن رد شود
        if (stateMachine.Controller != null)
        {
            stateMachine.Controller.enabled = false;
        }

        // ۴. (اختیاری) دراپ کردن لوت یا افکت مرگ می‌تواند اینجا صدا زده شود
        // DropLoot();
    }

    public override void Tick(float deltaTime)
    {
        // در استیت مرگ نیازی به آپدیت چیزی نیست
        // چون CharacterController خاموش شده، جاذبه را هم اینجا اعمال نمی‌کنیم 
        // (انیمیشن مرگ خودش باس را روی زمین نگه می‌دارد)
    }

    public override void Exit()
    {
        // باس مرده است و هرگز از این استیت خارج نمی‌شود!
    }

}
