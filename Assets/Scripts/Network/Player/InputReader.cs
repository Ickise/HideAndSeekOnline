using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "ScriptableObjects/InputReader")]
public class InputReader : ScriptableObject, PlayerInputActions.IPlayerActions
{
    public event Action<Vector3> Move = delegate { };
    
    private PlayerInputActions playerInput;

    private void OnEnable()
    {
        if (playerInput == null)
        {
            playerInput = new PlayerInputActions();
            playerInput.Player.SetCallbacks(this);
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
            Move.Invoke(Vector3.zero);
            return;
        }

        Move.Invoke(playerInput.Player.Move.ReadValue<Vector3>());
    }
}