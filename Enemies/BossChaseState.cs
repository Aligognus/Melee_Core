using UnityEngine;

public class BossChaseState : BossBaseState
{
    // فاصله ایمنی برای جلوگیری از برخورد فیزیکی و شوت شدن کاراکترها
    private float safeDistance = 1.5f;

    public BossChaseState(BossStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.LocomotionHash, 0.1f);

        if (stateMachine.Agent.isOnNavMesh)
        {
            stateMachine.Agent.isStopped = false;
        }
    }

    public override void Tick(float deltaTime)
    {
        // 🌟 اگر وسط تعقیب پلیر مرد، فوراً برو به حالت بیکاری
        if (stateMachine.IsPlayerDead)
        {
            stateMachine.SwitchState(new BossIdleState(stateMachine));
            return;
        }

        if (stateMachine.Player == null) return;

        ApplyGravity(deltaTime);
        FacePlayer(deltaTime);

        float distanceToPlayer = Vector3.Distance(stateMachine.transform.position, stateMachine.Player.transform.position);

        // ۱. منطق حمله و Cooldown
        if (distanceToPlayer <= stateMachine.AttackRange)
        {
            if (Time.time >= stateMachine.LastAttackTime + stateMachine.AttackCooldown)
            {
                stateMachine.SwitchState(new BossAttackState(stateMachine));
                return; // بلافاصله خارج شویم
            }
            else
            {
                // توقف در زمان Cooldown
                StopMoving(deltaTime);
                return;
            }
        }

        // ۲. منطق حرکت (جلوگیری از شوت شدن)
        MoveToDestination(deltaTime, distanceToPlayer);
    }

    // 🌟 فاصله تا پلیر را به عنوان ورودی می‌گیریم
    private void MoveToDestination(float deltaTime, float distanceToPlayer)
    {
        if (stateMachine.Agent.isOnNavMesh)
        {
            // اگر باس به اندازه کافی نزدیک شده، فیزیکِ حرکت را قطع کن تا در هم فرو نروند
            if (distanceToPlayer <= safeDistance)
            {
                StopMoving(deltaTime);
                return;
            }

            stateMachine.Agent.destination = stateMachine.Player.transform.position;

            // محاسبه حرکت بر اساس سرعت ایجنت
            Vector3 movement = stateMachine.Agent.desiredVelocity.normalized * stateMachine.MovementSpeed;

            // اعمال حرکت به CharacterController
            stateMachine.Controller.Move(movement * deltaTime);

            // سینک کردن موقعیت ایجنت با کنترلر فیزیکی
            stateMachine.Agent.nextPosition = stateMachine.transform.position;

            // --- اصلاح بخش انیمیشن ---
            if (movement.sqrMagnitude > 0.1f)
            {
                stateMachine.Animator.SetFloat(stateMachine.SpeedHash, 1f, 0.1f, deltaTime);
            }
            else
            {
                stateMachine.Animator.SetFloat(stateMachine.SpeedHash, 0f, 0.1f, deltaTime);
            }
        }
    }

    private void StopMoving(float deltaTime)
    {
        if (stateMachine.Agent.isOnNavMesh)
        {
            stateMachine.Agent.ResetPath();
            stateMachine.Agent.velocity = Vector3.zero;
        }
        // انیمیشن Idle
        stateMachine.Animator.SetFloat(stateMachine.SpeedHash, 0f, 0.1f, deltaTime);
    }

    public override void Exit()
    {
        if (stateMachine.Agent.isOnNavMesh)
        {
            stateMachine.Agent.ResetPath();
        }
    }

}
