using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class HitFeedbackManager : MonoBehaviour
{
    public static HitFeedbackManager Instance { get; private set; }

    [Header("Hit Stop Settings")]
    [SerializeField, Range(0f, 1f)] private float _timeScaleDuringHitStop = 0.05f;

    [Header("Cinemachine Shake Settings")]
    [SerializeField] private CinemachineImpulseSource _impulseSource;
    [SerializeField] private float _shakeForce = 1f; // قدرت لرزش

    private float _originalTimeScale;
    private Coroutine _hitStopCoroutine;

    [Header("VFX Prefabs")]
    [SerializeField] private GameObject _bloodVFXPrefab; // پریفب خون
    [SerializeField] private GameObject _sparkVFXPrefab; // پریفب جرقه (برای دفاع یا زره)


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            _originalTimeScale = Time.timeScale;

            // اگر کامپوننت را دستی نداده باشید، خودش پیدا می‌کند
            if (_impulseSource == null)
                _impulseSource = GetComponent<CinemachineImpulseSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public void TriggerHitFeedback(Vector3 hitPoint, Vector3 hitNormal, bool isFlesh = true, float hitStopDuration = 0.08f)
    {
        if (_hitStopCoroutine != null) StopCoroutine(_hitStopCoroutine);
        _hitStopCoroutine = StartCoroutine(HitStopRoutine(hitStopDuration));
        if (_impulseSource != null) _impulseSource.GenerateImpulseWithForce(_shakeForce);

        // 2. تولید افکت خون یا جرقه
        GameObject vfxPrefab = isFlesh ? _bloodVFXPrefab : _sparkVFXPrefab;

        if (vfxPrefab != null)
        {
            // چرخش افکت به سمتی که ضربه خورده است (برای پاشش طبیعی‌تر خون)
            Quaternion rotation = Quaternion.LookRotation(hitNormal);

            // ساخت افکت
            GameObject vfxInstance = Instantiate(vfxPrefab, hitPoint, rotation);

            // حذف افکت بعد از ۲ ثانیه برای جلوگیری از پر شدن مموری
            Destroy(vfxInstance, 2f);
        }
    }

    /// <summary>
    /// متد مخصوص ضربه‌های سنگین محیطی (مثل کوبیدن گرز به زمین) که نیازی به خون و جرقه ندارند
    /// </summary>
    public void TriggerSmashFeedback(float hitStopDuration = 0.15f)
    {
        // 1. توقف زمان
        if (_hitStopCoroutine != null) StopCoroutine(_hitStopCoroutine);
        _hitStopCoroutine = StartCoroutine(HitStopRoutine(hitStopDuration));

        // 2. لرزش دوربین (با قدرت ضربدر $1.5$ برای اینکه سنگین‌تر از ضربات عادی حس شود)
        if (_impulseSource != null)
        {
            _impulseSource.GenerateImpulseWithForce(_shakeForce * 1.5f);
        }
    }


    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = _timeScaleDuringHitStop;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = _originalTimeScale;
    }
}
