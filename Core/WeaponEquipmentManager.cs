using UnityEngine;

public class WeaponEquipmentManager : MonoBehaviour
{
    [Header("Weapon Settings")]
    [Tooltip("آبجکت شمشیر شما")]
    public GameObject swordObject;

    [Header("Mount Points")]
    [Tooltip("نقطه‌ای روی استخوان دست راست")]
    public Transform handMountPoint;
    [Tooltip("نقطه‌ای روی استخوان کمر یا پشت برای غلاف")]
    public Transform sheathMountPoint;

    [Header("Auto Sheathe Settings")]
    [Tooltip("مدت زمان انتظار برای غلاف کردن شمشیر بعد از آخرین حمله")]
    public float autoSheatheTime = 5f;

    private float _lastAttackTime;
    public bool IsWeaponDrawn { get; private set; }

    private void Start()
    {
        ForceSheatheWeapon();
    }

    // متد Update کاملا حذف شد!

    public void ResetSheatheTimer()
    {
        _lastAttackTime = Time.time;
    }

    public bool ShouldAutoSheathe()
    {
        return IsWeaponDrawn && (Time.time - _lastAttackTime > autoSheatheTime);
    }

    // این متد باید توسط Animation Event در انیمیشن "کشیدن شمشیر" فراخوانی شود
    public void DrawWeapon()
    {
        ResetSheatheTimer();

        if (!IsWeaponDrawn)
        {
            swordObject.transform.SetParent(handMountPoint);
            swordObject.transform.localPosition = Vector3.zero;
            swordObject.transform.localRotation = Quaternion.identity;

            IsWeaponDrawn = true;
        }
    }

    // این متد باید توسط Animation Event در انیمیشن "غلاف کردن" فراخوانی شود
    public void SheatheWeapon()
    {
        if (IsWeaponDrawn)
        {
            ForceSheatheWeapon();
        }
    }

    private void ForceSheatheWeapon()
    {
        swordObject.transform.SetParent(sheathMountPoint);
        swordObject.transform.localPosition = Vector3.zero;
        swordObject.transform.localRotation = Quaternion.identity;

        IsWeaponDrawn = false;
    }
}
