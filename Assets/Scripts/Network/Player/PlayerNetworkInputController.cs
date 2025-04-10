using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkInputController : NetworkBehaviour
{
    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private HiderTransformation transformationController;
    [SerializeField] private PlayerNetworkMovement movementController;
    [SerializeField] private PlayerNetworkAnimator playerNetworkAnimator;
    [SerializeField] private PlayerNetwork playerNetwork;

    [SerializeField] private GameObject attackColliderPrefab;
    [SerializeField] private GameObject playerVisuals;

    [SerializeField, Header("Settings")] private float attackDamage = 20f;
    [SerializeField] private float attackDuration = 0.5f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float selfDamage = 10f;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            enabled = false;
            return;
        }

        RegisterInputEvents();
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            UnregisterInputEvents();
        }
    }

    private void OnDisable()
    {
        UnregisterInputEvents();
    }

    private void RegisterInputEvents()
    {
        inputReader.OnMoveEvent += HandleMoveInput;
        inputReader.OnJumpEvent += HandleJumpInput;
        inputReader.OnAbilityEvent += HandleAbilityInput;
        inputReader.OnHideEvent += HandleHideInput;
        inputReader.OnAttackEvent += HandleAttackInput;
    }

    private void UnregisterInputEvents()
    {
        inputReader.OnMoveEvent -= HandleMoveInput;
        inputReader.OnJumpEvent -= HandleJumpInput;
        inputReader.OnAbilityEvent -= HandleAbilityInput;
        inputReader.OnHideEvent -= HandleHideInput;
        inputReader.OnAttackEvent -= HandleAttackInput;
    }

    private void HandleMoveInput(Vector2 movement)
    {
        movementController.SetMovementInput(movement);
        float moveAmount = Mathf.Clamp01(Mathf.Abs(movement.x) + Mathf.Abs(movement.y));
        playerNetworkAnimator?.SetMoveAmount(moveAmount);
    }

    private void HandleJumpInput()
    {
        movementController.TriggerJump();
        playerNetworkAnimator?.TriggerJump();
    }

    private void HandleAbilityInput()
    {
        playerNetwork?.TriggerAbility();
    }

    private void HandleHideInput()
    {
        transformationController.TryTransform();
    }

    private void HandleAttackInput()
    {
        if (playerNetwork.GetRole() != PlayerRole.Seeker) return;

        ExecuteAttackServerRpc();
    }

    [ServerRpc]
    private void ExecuteAttackServerRpc()
    {
        if (playerVisuals == null) return;

        Vector3 forwardDirection = playerVisuals.transform.forward;
        Vector3 spawnPosition = playerVisuals.transform.position + forwardDirection * attackRange;

        GameObject attackCollider = Instantiate(attackColliderPrefab, spawnPosition, playerVisuals.transform.rotation);
        attackCollider.GetComponent<SeekerAttackCollider>().Initialize(this, attackDamage, selfDamage);

        Destroy(attackCollider, attackDuration);
    }
}