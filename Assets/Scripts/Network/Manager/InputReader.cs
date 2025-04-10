using UnityEngine.InputSystem;
using UnityEngine;
using System;

[CreateAssetMenu(menuName = "ScriptableObjects/InputReader")]
public class InputReader : ScriptableObject, PlayerInputActions.IPlayerActions, PlayerInputActions.ICameraActions
{
    public event Action<Vector2> OnCameraRotationEvent = delegate { };
    public event Action<Vector2> OnMoveEvent = delegate { };
    public event Action OnAbilityEvent = delegate { };
    public event Action OnAttackEvent = delegate { };
    public event Action OnHideEvent = delegate { };
    public event Action OnJumpEvent = delegate { };

    private PlayerInputActions playerInputActions;

    private void OnEnable()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (playerInputActions == null)
        {
            playerInputActions = new PlayerInputActions();
            playerInputActions.Player.SetCallbacks(this);
            playerInputActions.Camera.SetCallbacks(this);
        }
    }

    public void EnablePlayerInputs()
    {
        playerInputActions.Enable();
    }

    public void DisablePlayerInputs()
    {
        playerInputActions.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            OnMoveEvent.Invoke(Vector3.zero);
            return;
        }

        OnMoveEvent.Invoke(playerInputActions.Player.Move.ReadValue<Vector2>());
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

        OnCameraRotationEvent.Invoke(playerInputActions.Camera.CameraRotation.ReadValue<Vector2>());
    }
}