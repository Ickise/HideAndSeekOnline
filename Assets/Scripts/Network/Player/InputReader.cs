using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "ScriptableObjects/InputReader")]
public class InputReader : ScriptableObject, PlayerInputActions.IPlayerActions, PlayerInputActions.ICameraActions
{
    public event Action<Vector2> OnMoveEvent = delegate { };
    public event Action<Vector2> OnCameraRotationEvent = delegate { };
    public event Action OnJumpEvent = delegate { };
    public event Action OnHideEvent = delegate { };
    public event Action OnAttackEvent = delegate { };
    public event Action OnAbilityEvent = delegate { };
    
    private PlayerInputActions playerInput;

    private void OnEnable()
    {
        if (playerInput == null)
        {
            playerInput = new PlayerInputActions();
            playerInput.Player.SetCallbacks(this);
            playerInput.Camera.SetCallbacks(this);
        }
    }

    public void EnablePlayerInputs()
    {
        playerInput.Enable();
    }

    public void DisablePlayerInputs()
    {
        playerInput.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            OnMoveEvent.Invoke(Vector3.zero);
            return;
        }

        OnMoveEvent.Invoke(playerInput.Player.Move.ReadValue<Vector2>());
    }
    
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        OnJumpEvent.Invoke();
    }

    public void OnHide(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        OnHideEvent.Invoke();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        OnAttackEvent.Invoke();
    }

    public void OnUseAbility(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        OnAbilityEvent.Invoke();
    }

    public void OnCameraRotation(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        OnCameraRotationEvent.Invoke(playerInput.Camera.CameraRotation.ReadValue<Vector2>());
    }
}