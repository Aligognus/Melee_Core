using UnityEngine;

public interface IBossDamageable
{
    // دریافت دمیج جان + دمیج مقاومت (Poise) همراه با پارامترهای ضربه
    void TakeBossDamage(int healthDamage, float poiseDamage, Vector3 knockbackDirection, float knockbackForce);
}
