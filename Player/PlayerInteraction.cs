using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    public InputReader inputReader;
    public Animator playerAnimator;

    // به جای Lever، حالا هر جسم قابل تعاملی را ذخیره می‌کنیم
    private IInteractable currentInteractable;

    private void Awake()
    {
        if (inputReader == null) inputReader = GetComponent<InputReader>();
        if (playerAnimator == null) playerAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (inputReader.IsInteracting && currentInteractable != null)
        {
            if (playerAnimator != null) playerAnimator.SetTrigger("Interact");

            // فراخوانی تعامل (چه اهرم باشد چه صندوق)
            currentInteractable.Interact();
            inputReader.ConsumeInteract();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // چک میکند آیا جسم قابلیت تعامل دارد؟
        if (other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            currentInteractable = interactable;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            if (currentInteractable == interactable)
            {
                currentInteractable = null;
            }
        }
    }

    // این دو متد را به انتهای کلاس PlayerInteraction اضافه کن:

    public void ForceSetInteractable(IInteractable interactable)
    {
        currentInteractable = interactable;
    }

    public void ForceClearInteractable(IInteractable interactable)
    {
        if (currentInteractable == interactable)
        {
            currentInteractable = null;
        }
    }
}
