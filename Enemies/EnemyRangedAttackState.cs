using UnityEngine;

public class EnemyRangedAttackState : EnemyBaseState
{
    private readonly int RangedAttackHash = Animator.StringToHash("RangedAttack");
    private const float CrossFadeDuration = 0.1f;

    // یک تایمر برای اطمینان از خروج از استیت
    private float stateTimer;
    private float animationDuration = 1.5f; // زمان تقریبی انیمیشن تیراندازی به ثانیه

    public EnemyRangedAttackState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        FacePlayer(0f);
        stateMachine.Animator.CrossFadeInFixedTime(RangedAttackHash, CrossFadeDuration);

        // تنظیم تایمر
        stateTimer = 0f;
    }

    public override void Tick(float deltaTime)
    {
        ApplyGravity(deltaTime);
        FacePlayer(deltaTime);

        stateTimer += deltaTime;

        // روش اول: بررسی از طریق انیماتور (به شرطی که تگ Attack روی انیمیشن ست شده باشد)
        float normalizedTime = GetNormalizedTime(stateMachine.Animator, "Attack");

        // اگر انیمیشن تمام شد یا تایمر ما از حد گذشت (به عنوان سیستم پشتیبان)
        if (normalizedTime >= 1f || stateTimer >= animationDuration)
        {
            // 🌟 آپدیت کردن زمان آخرین حمله برای محاسبه Cooldown
            stateMachine.LastAttackTime = Time.time;

            // بازگشت به استیت Chase
            stateMachine.SwitchState(new EnemyChaseState(stateMachine));
        }
    }

    public override void Exit()
    {
    }

}
