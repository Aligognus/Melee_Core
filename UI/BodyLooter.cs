using UnityEngine;

public class BodyLooter : MonoBehaviour, IInteractable
{
    private Health _enemyHealth;
    private LootSpawner _lootSpawner;
    private bool _hasBeenLooted = false;

    [Header("Visual Indicators (Realistic style)")]
    [SerializeField] private GameObject lootParticlePrefab; // یک افکت ذره‌ای شیک برای جسد پُر
    [SerializeField] private GameObject lootTextIndicator;  // یک بوم یا متن کوچک بالای سر جسد
    [SerializeField] private Vector3 indicatorOffset = new Vector3(0f, 0.5f, 0f);

    private GameObject _spawnedParticle;

    private void Start()
    {
        _enemyHealth = GetComponent<Health>();
        _lootSpawner = GetComponent<LootSpawner>();

        // خاموش کردن اندیکاتورها در شروع بازی
        if (lootTextIndicator != null) lootTextIndicator.SetActive(false);

        this.enabled = false;
    }

    private void OnEnable()
    {
        // فعال کردن افکت ذره‌ای به محض مرگ دشمن (اگر لوت داشته باشد)
        if (_lootSpawner != null && _lootSpawner.HasLoot() && lootParticlePrefab != null)
        {
            _spawnedParticle = Instantiate(lootParticlePrefab, transform.position + indicatorOffset, Quaternion.identity, transform);
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            if (distance <= 3f)
            {
                PlayerInteraction playerInteraction = player.GetComponent<PlayerInteraction>();
                if (playerInteraction != null)
                {
                    playerInteraction.ForceSetInteractable(this);
                    if (lootTextIndicator != null) lootTextIndicator.SetActive(true); // نمایش متن راهنما
                }
            }
        }
    }

    // وقتی پلیر نزدیک جسد می‌شود (از طریق کلایدر تریکری که ساختیم)
    private void OnTriggerEnter(Collider other)
    {
        if (!_enemyHealth.IsDead || _hasBeenLooted) return;

        if (other.CompareTag("Player"))
        {
            if (lootTextIndicator != null) lootTextIndicator.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (lootTextIndicator != null) lootTextIndicator.SetActive(false);
        }
    }

    public void Interact()
    {
        if (_enemyHealth == null || !_enemyHealth.IsDead || _hasBeenLooted) return;
        if (_lootSpawner == null || !_lootSpawner.HasLoot()) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerInventorySystem playerInventory = player.GetComponent<PlayerInventorySystem>();
            if (playerInventory != null)
            {
                Debug.Log("<color=cyan>[Looting Jasad...]</color>");

                foreach (var loot in _lootSpawner.DroppedLoot)
                {
                    playerInventory.PickUpItem(loot.itemData, loot.quantity);
                }

                _lootSpawner.ClearLoot();
                _hasBeenLooted = true;

                // خاموش و حذف کردن جلوه‌های بصری لوت
                if (_spawnedParticle != null) Destroy(_spawnedParticle);
                if (lootTextIndicator != null) lootTextIndicator.SetActive(false);

                PlayerInteraction playerInteraction = player.GetComponent<PlayerInteraction>();
                if (playerInteraction != null) playerInteraction.ForceClearInteractable(this);

                Destroy(gameObject, 1f);
            }
        }
    }
}