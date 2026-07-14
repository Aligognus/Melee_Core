using DuloGames.UI;
using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    [SerializeField] private UIProgressBar _staminaBar;
    [SerializeField] private PlayerStamina _playerStamina;

    [Header("Settings")]
    [SerializeField] private bool showStaminaNumbers = true; // If want to show stamina numbers
    [SerializeField] private TMPro.TextMeshProUGUI staminaText; // Stamina number text


    private void Start()
    {
        if (_staminaBar == null)
        {
            _staminaBar = GetComponent<UIProgressBar>();
            if (_staminaBar == null)
            {
                Debug.LogError("UIProgressBar component not found on " + gameObject.name);
                return;
            }
        }
    }

    private void OnEnable()
    {
        if (_playerStamina == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                _playerStamina = player.GetComponent<PlayerStamina>();
            }

            if (_playerStamina == null)
            {
                Debug.LogError("Stamina component not found on Player!");
                return;
            }
        }

        // وصل کردن UI به ایونت پلیر 
        _playerStamina.OnStaminaChanged += UpdateStaminaUI;

        // UI رو با مقدار اولیه استقامت آپدیت کن
        UpdateStaminaUI(_playerStamina.MaxStamina);
    }

    private void OnDisable()
    {
        // قطع کردن اتصال در زمان غیرفعال شدن
        _playerStamina.OnStaminaChanged -= UpdateStaminaUI;
    }
    private void UpdateStaminaUI(float currentStamina) // اسم ورودی رو تغییر دادیم تا واضح بشه
    {
        if (_playerStamina == null || _staminaBar == null) return;

        // محاسبه درصد استقامت برای اسلایدر (مقدار بین 0 تا 1)
        float staminaPercentage = currentStamina / _playerStamina.MaxStamina;

        // آپدیت fillAmount در پکیج DuloGames
        _staminaBar.fillAmount = staminaPercentage;

        // اگر می‌خوای عدد سلامت رو هم نشون بدی
        if (showStaminaNumbers && staminaText != null)
        {
            // استفاده از Mathf.RoundToInt برای اینکه اعداد اعشاری توی UI نشون داده نشن
            staminaText.text = $"{Mathf.RoundToInt(currentStamina)}/{Mathf.RoundToInt(_playerStamina.MaxStamina)}";
        }
    }

}
