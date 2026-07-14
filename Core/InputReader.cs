using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    public Vector2 MovementValue { get; private set; }
    public bool IsAttacking { get; private set; }
    public bool IsHeavyAttacking { get; set; }
    public bool IsTargeting { get; private set; }
    public bool IsDodging { get; private set; }
    public bool IsBlocking { get; private set; }
    public bool IsInteracting { get; private set; }
    public bool analogMovement { get; private set; }

    // Inventory open/close event
    public event Action OpenInventoryEvent;
    public event Action OnDropEvent;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction targetAction;
    private InputAction dodgeAction;
    private InputAction blockAction;
    private InputAction heavyAttackAction;
    private InputAction interactAction;
    public InputAction inventoryAction { get; private set; }
    public InputAction dropAction { get; private set; }


    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
        attackAction = playerInput.actions["Attack"];
        heavyAttackAction = playerInput.actions["Heavy Attack"];
        targetAction = playerInput.actions["Target"];
        dodgeAction = playerInput.actions["Dodge"];
        blockAction = playerInput.actions["Parry"];
        interactAction = playerInput.actions["Interact"];
        inventoryAction = playerInput.actions["Inventory"];
        dropAction = playerInput.actions["Drop"];
    }

    private void Update()
    {
        MovementValue = moveAction.ReadValue<Vector2>();
    }

    private void OnEnable()
    {
        attackAction.performed += OnAttackPerformed;
        attackAction.canceled += OnAttackCanceled;

        heavyAttackAction.performed += OnHeavyAttackPerformed;
        heavyAttackAction.canceled += OnHeavyAttackCanceled;

        targetAction.performed += OnTargetPerformed;
        targetAction.canceled += OnTargetCanceled;

        dodgeAction.performed += OnDodgePerformed;
        dodgeAction.canceled += OnDodgeCanceled;

        blockAction.performed += OnBlockPerformed;
        blockAction.canceled += OnBlockCanceled;

        interactAction.performed += OnInteractPerformed;
        interactAction.canceled += OnInteractCanceled;

        inventoryAction.performed += OnInventoryPerformed;
        dropAction.performed += OnDropedPerformed;
    }

    private void OnDisable()
    {
        attackAction.performed -= OnAttackPerformed;
        attackAction.canceled -= OnAttackCanceled;

        heavyAttackAction.performed -= OnHeavyAttackPerformed;
        heavyAttackAction.canceled -= OnHeavyAttackCanceled;

        targetAction.performed -= OnTargetPerformed;
        targetAction.canceled -= OnTargetCanceled;

        dodgeAction.performed -= OnDodgePerformed;
        dodgeAction.canceled -= OnDodgeCanceled;

        blockAction.performed -= OnBlockPerformed;
        blockAction.canceled -= OnBlockCanceled;

        interactAction.performed -= OnInteractPerformed;
        interactAction.canceled -= OnInteractCanceled;

        inventoryAction.performed -= OnInventoryPerformed;
        dropAction.performed -= OnDropedPerformed;
    }

    private void OnDropedPerformed(InputAction.CallbackContext context)
    {
        OnDropEvent?.Invoke();
    }

    private void OnInventoryPerformed(InputAction.CallbackContext context)
    {
        OpenInventoryEvent?.Invoke();
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        IsAttacking = true;
    }

    private void OnAttackCanceled(InputAction.CallbackContext context)
    {
        IsAttacking = false;
    }

    public void OnHeavyAttackPerformed(InputAction.CallbackContext context)
    {
        IsHeavyAttacking = true;
    }

    private void OnHeavyAttackCanceled(InputAction.CallbackContext context)
    {
        IsHeavyAttacking = false;
    }

    private void OnTargetPerformed(InputAction.CallbackContext context)
    {
        IsTargeting = true;
    }

    private void OnTargetCanceled(InputAction.CallbackContext context)
    {
        IsTargeting = false;
    }

    private void OnDodgePerformed(InputAction.CallbackContext context)
    {
        IsDodging = true;
    }

    private void OnDodgeCanceled(InputAction.CallbackContext context)
    {
        IsDodging = false;
    }

    private void OnBlockPerformed(InputAction.CallbackContext context)
    {
        IsBlocking = true;
    }

    private void OnBlockCanceled(InputAction.CallbackContext context)
    {
        IsBlocking = false;
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        IsInteracting = true;
    }

    private void OnInteractCanceled(InputAction.CallbackContext context)
    {
        IsInteracting = false;
    }


    ///////////////////////////////////////////////////////////////////////////////////////////

    // Helping methods for State Machine
    public void ConsumeAttack()
    {
        IsAttacking = false;
    }

    public void ConsumeHeavyAttack()
    {
        IsHeavyAttacking = false;
    }

    public void ConsumeDodge()
    {
        IsDodging = false;
    }

    public void ConsumeParry()
    {
        IsBlocking = false;
    }

    public void ConsumeInteract()
    {
        IsInteracting = false;
    }
}
