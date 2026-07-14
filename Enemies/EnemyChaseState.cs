using UnityEngine;

public class EnemyChaseState : EnemyBaseState
{
    public EnemyChaseState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(stateMachine.LocomotionHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        // --- بخش جدید: بررسی خون برای عقب نشینی ---
        // (فرض بر این است که در اسکریپت Health متغیرهای CurrentHealth و MaxHealth را دارید. 
        // اگر اسمشان فرق دارد، آن‌ها را تغییر دهید)
        if (!stateMachine.HasRetreated)
        {
            float healthPercentage = (float)stateMachine.Health.CurrentHealth / stateMachine.Health.MaxHealth;
            if (healthPercentage <= 0.2f)
            {
                stateMachine.SwitchState(new EnemyRetreatState(stateMachine));
                return; // حتما return کنید تا بقیه کدهای این فریم اجرا نشود
            }
        }

        // ۱. بررسی مرگ پلیر
        Health playerHealth = stateMachine.Player.GetComponent<Health>();
        if (playerHealth != null && playerHealth.IsDead)
        {
            stateMachine.SwitchState(new EnemyIdleState(stateMachine));
            return;
        }

        if (stateMachine.Player == null) return;

        // ۲. بررسی خروج از رنج دید
        if (!IsInDetectionRange())
        {
            stateMachine.SwitchState(new EnemyIdleState(stateMachine));
            return;
        }

        // ۳. بررسی رنج حمله
        if (IsInAttackRange())
        {
            // وقتی در رنج هستیم، همیشه به پلیر نگاه کنیم و جاذبه اعمال شود
            FacePlayer(deltaTime);
            ApplyGravity(deltaTime);

            // بررسی Cooldown
            if (Time.time >= stateMachine.LastAttackTime + stateMachine.AttackCooldown)
            {
                // درخواست اجازه حمله از مدیر
                if (!stateMachine.HasAttackToken)
                {
                    stateMachine.HasAttackToken = EnemyCombatManager.Instance.RequestAttackToken();
                }

                // اگر اجازه داشت، حمله کند
                if (stateMachine.HasAttackToken)
                {
                    if (stateMachine.Type == EnemyType.Melee)
                        stateMachine.SwitchState(new EnemyAttackState(stateMachine));
                    else if (stateMachine.Type == EnemyType.Ranged)
                        stateMachine.SwitchState(new EnemyRangedAttackState(stateMachine));
                    return;
                }
                else
                {
                    // 🌟 اگر اجازه حمله نداشت: فقط دور پلیر قدم بزند (Strafe) 
                    Vector3 strafeMove = stateMachine.transform.right * stateMachine.StrafeDirection;
                    stateMachine.Controller.Move(strafeMove * stateMachine.StrafingSpeed * deltaTime);

                    // تنظیم انیماتور 2D برای Strafe
                    stateMachine.Animator.SetFloat(stateMachine.HorizontalHash, stateMachine.StrafeDirection, 0.1f, deltaTime);
                    stateMachine.Animator.SetFloat(stateMachine.VerticalHash, 0f, 0.1f, deltaTime);
                    return;
                }
            }
            else
            {
                Vector3 strafeDirection = stateMachine.transform.right * stateMachine.StrafeDirection;
                stateMachine.Controller.Move(strafeDirection * stateMachine.StrafingSpeed * deltaTime);

                // ✅ تنظیم انیماتور 2D برای Strafe (دوره Cooldown)
                stateMachine.Animator.SetFloat(stateMachine.HorizontalHash, stateMachine.StrafeDirection, 0.1f, deltaTime);
                stateMachine.Animator.SetFloat(stateMachine.VerticalHash, 0f, 0.1f, deltaTime);

                // برای امنیت، اگر توکنی دستمان است پس می دهیم
                if (stateMachine.HasAttackToken)
                {
                    EnemyCombatManager.Instance.ReturnAttackToken();
                    stateMachine.HasAttackToken = false;
                }
                return;
            }
        }

        // ۴. اگر در رنج حمله نبود -> به سمت پلیر بدو
        stateMachine.Agent.SetDestination(stateMachine.Player.position);
        MoveToDestination(deltaTime);
        FacePlayer(deltaTime);
        ApplyGravity(deltaTime);

        // پخش انیمیشن دویدن رو به جلو در Blend Tree 2D
        stateMachine.Animator.SetFloat(stateMachine.HorizontalHash, 0f, 0.1f, deltaTime);
        stateMachine.Animator.SetFloat(stateMachine.VerticalHash, 1f, 0.1f, deltaTime);

        // اگر در حال دویدن هستیم توکن را پس بدهیم تا بقیه بتوانند حمله کنند
        if (stateMachine.HasAttackToken)
        {
            EnemyCombatManager.Instance.ReturnAttackToken();
            stateMachine.HasAttackToken = false;
        }
    }

    private void MoveToDestination(float deltaTime)
    {
        if (stateMachine.Agent.hasPath)
        {
            Vector3 desiredVelocity = stateMachine.Agent.desiredVelocity.normalized * stateMachine.MovementSpeed;

            // صفر کردن حرکت عمودی برای جلوگیری از تداخل با جاذبه
            desiredVelocity.y = 0f;

            stateMachine.Controller.Move(desiredVelocity * deltaTime);

            // سینک کردن موقعیت ایجنت با کنترلر
            stateMachine.Agent.nextPosition = stateMachine.transform.position;
        }
    }

    public override void Exit()
    {
        stateMachine.Agent.ResetPath();

        // ریست کردن پارامترهای حرکتی 2D
        stateMachine.Animator.SetFloat(stateMachine.HorizontalHash, 0f);
        stateMachine.Animator.SetFloat(stateMachine.VerticalHash, 0f);
    }
}
