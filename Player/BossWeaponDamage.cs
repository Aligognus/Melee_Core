using System.Collections.Generic;
using UnityEngine;

public class BossWeaponDamage : MonoBehaviour
{
    [Header("Boss Weapon Settings")]
    public Transform[] bladePoints;
    public LayerMask targetLayers; // لایه‌ای که پلیر در آن است
    public float radius = 0.5f;    // معمولاً سلاح باس شعاع برخورد بیشتری دارد

    [Header("Damage Stats")]
    public int baseDamage = 30;
    public float knockbackForce = 15f; // باس پلیر را بیشتر پرت می‌کند

    [Header("Visual Effects")]
    [SerializeField] private TrailRenderer _weaponTrail;

    private Vector3[] lastPositions;
    private HashSet<Collider> hitTargets = new HashSet<Collider>();
    private RaycastHit[] hitResults = new RaycastHit[10];
    private Transform bossTransform;
    private bool attacking;

    void Awake()
    {
        lastPositions = new Vector3[bladePoints.Length];
        bossTransform = transform.root; // روت همان باس است
    }

    void LateUpdate()
    {
        if (!attacking) return;

        for (int i = 0; i < bladePoints.Length; i++)
        {
            Vector3 current = bladePoints[i].position;
            Vector3 previous = lastPositions[i];
            Vector3 direction = current - previous;
            float distance = direction.magnitude;

            if (distance > 0)
            {
                int hitsCount = Physics.SphereCastNonAlloc(previous, radius, direction.normalized, hitResults, distance, targetLayers);

                for (int j = 0; j < hitsCount; j++)
                {
                    Collider hitCollider = hitResults[j].collider;
                    if (hitTargets.Contains(hitCollider)) continue;

                    hitTargets.Add(hitCollider);
                    ApplyHit(hitCollider, hitResults[j].point);
                }
            }
            lastPositions[i] = current;
        }
    }

    void ApplyHit(Collider hitCollider, Vector3 hitPoint)
    {
        // حمله باس به پلیر می‌خورد (پلیر از IDamageable معمولی استفاده می‌کند)
        if (hitCollider.TryGetComponent(out IDamageable damageable))
        {
            Vector3 knockbackDir = (hitCollider.transform.position - bossTransform.position);
            knockbackDir.y = 0;
            knockbackDir.Normalize();

            // اعمال دمیج به پلیر
            damageable.TakeDamage(baseDamage, knockbackDir, knockbackForce);

            Vector3 hitEffectPoint = hitCollider.ClosestPoint(transform.position);
            Vector3 splatterDirection = knockbackDir;

            if (HitFeedbackManager.Instance != null)
            {
                // افکت خون پلیر
                HitFeedbackManager.Instance.TriggerHitFeedback(hitEffectPoint, splatterDirection, true, 0.1f);
            }
        }
    }

    public void StartAttack(int tempDamage = -1)
    {
        if (tempDamage != -1) baseDamage = tempDamage; // قابلیت تغییر دمیج در حملات مختلف باس

        attacking = true;
        hitTargets.Clear();

        for (int i = 0; i < bladePoints.Length; i++) lastPositions[i] = bladePoints[i].position;

        if (_weaponTrail != null)
        {
            _weaponTrail.Clear();
            _weaponTrail.emitting = true;
        }
    }

    public void EndAttack()
    {
        attacking = false;
        if (_weaponTrail != null) _weaponTrail.emitting = false;
    }
}
