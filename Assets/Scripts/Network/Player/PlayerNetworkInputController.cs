using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkInputController : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private PlayerNetworkMovement playerMovement;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        inputReader.OnMoveEvent += OnMoveEvent;
        inputReader.OnJumpEvent += OnJumpInput;
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            inputReader.OnMoveEvent -= OnMoveEvent;
            inputReader.OnJumpEvent -= OnJumpInput;
        }
    }

    private void OnMoveEvent(Vector2 movement)
    {
        playerMovement.SetMovementInput(movement);
    }

    private void OnJumpInput()
    {
        if (IsOwner)
        {
            playerMovement.RequestJumpServerRpc();
        }
    }
}