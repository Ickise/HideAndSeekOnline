using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerNetworkInputController : NetworkBehaviour
{
    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private PlayerNetworkMovement playerMovement;
    [SerializeField] private PlayerNetwork playerNetwork;
    [FormerlySerializedAs("hiderTransformationHandler")] [SerializeField] private HiderTransformation hiderTransformation;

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
        inputReader.OnHideEvent += OnHideEvent;
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            inputReader.OnMoveEvent -= OnMoveEvent;
            inputReader.OnJumpEvent -= OnJumpEvent;
            inputReader.OnAbilityEvent -= OnAbilityEvent;
            inputReader.OnHideEvent -= OnHideEvent;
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

    private void OnHideEvent()
    {
        hiderTransformation.TryTransform();
        Debug.Log("l'input de hide a été reçu");
    }
}