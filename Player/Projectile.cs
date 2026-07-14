using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float knockbackForce = 0f;

    [Header("Visual Effects")]
    [SerializeField] private GameObject hitVFXPrefab; // 🩸 پریفب افکت خون یا جرقه

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<Health>(out Health playerHealth))
            {
                Vector3 knockbackDir = transform.forward;
                knockbackDir.y = 0f;
                knockbackDir.Normalize();

                playerHealth.TakeDamage(damage, knockbackDir, knockbackForce);

                // 🩸 اسپاون کردن افکت خون در محل برخورد
                if (hitVFXPrefab != null)
                {
                    // گرفتن دقیق‌ترین نقطه برخورد روی کلایدر پلیر
                    Vector3 hitPoint = other.ClosestPoint(transform.position);

                    // چرخش افکت به سمت دوربینی یا در خلاف جهت تیر (تا خون به سمت بیرون بپاشد)
                    Quaternion vfxRotation = Quaternion.LookRotation(-transform.forward);

                    Instantiate(hitVFXPrefab, hitPoint, vfxRotation);
                }
            }

            Destroy(gameObject);
        }
        // اگر به دیوار خورد (میتوانید اینجا افکت گرد و خاک بگذارید)
        else if (!other.CompareTag("Enemy") && !other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
