using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMesh;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float disappearTimer = 0.8f;
    [SerializeField] private float fadeSpeed = 3f;

    private Color textColor;
    private Transform mainCameraTransform;

    public void Setup(int damageAmount, bool isCritical = false)
    {
        textMesh.text = damageAmount.ToString();

        // اگر ضربه کریتیکال بود، متن را بزرگتر و به رنگ زرد/نارنجی در بیاور (مثل اساسینز کرید)
        if (isCritical)
        {
            textMesh.fontSize *= 1.3f;
            textMesh.color = new Color(1f, 0.6f, 0f); // نارنجی کتیبه‌ای
        }

        textColor = textMesh.color;
        if (Camera.main != null) mainCameraTransform = Camera.main.transform;
    }

    private void LateUpdate()
    {
        // حرکت به سمت بالا
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // افکت بیلبرد (رو به دوربین بودن)
        if (mainCameraTransform != null)
        {
            transform.rotation = mainCameraTransform.rotation;
        }

        // شمارش معکوس برای محو شدن
        disappearTimer -= Time.deltaTime;
        if (disappearTimer <= 0f)
        {
            // کم کردن آلفا (شفافیت) برای محو شدن نرم
            textColor.a -= fadeSpeed * Time.deltaTime;
            textMesh.color = textColor;

            if (textColor.a <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}