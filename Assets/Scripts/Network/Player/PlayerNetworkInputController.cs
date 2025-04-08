using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkInputController : NetworkBehaviour
{
    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private PlayerNetworkMovement playerMovement;
    [SerializeField] private PlayerNetwork playerNetwork;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        inputReader.OnMoveEvent += OnMoveEvent;
        inputReader.OnJumpEvent += OnJumpEvent;
        inputReader.OnAbilityEvent += OnAbilityEvent;
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            inputReader.OnMoveEvent -= OnMoveEvent;
            inputReader.OnJumpEvent -= OnJumpEvent;
            inputReader.OnAbilityEvent -= OnAbilityEvent;
        }
    }

    private void OnMoveEvent(Vector2 movement)
    {
        playerMovement.SetMovementInput(movement);
    }
    
    private void OnJumpEvent()
    {
        playerMovement.TriggerJump();
    }

    private void OnAbilityEvent()
    {
        if (playerNetwork == null) return;
        
        playerNetwork.UseAbilityEvent();
    }
}