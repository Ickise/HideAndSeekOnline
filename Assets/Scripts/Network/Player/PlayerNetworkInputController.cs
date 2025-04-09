using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkInputController : NetworkBehaviour
{
    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private PlayerNetworkMovement playerMovement;
    [SerializeField] private PlayerNetwork playerNetwork;
    [SerializeField] private HiderTransformation hiderTransformation;
    [SerializeField] private GameObject attackColliderPrefab;

    [SerializeField, Header("Settings")] private float attackDamage = 20f;
    [SerializeField] private float selfDamage = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDuration = 0.5f;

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
        inputReader.OnAttackEvent += OnAttackEvent;
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            inputReader.OnMoveEvent -= OnMoveEvent;
            inputReader.OnJumpEvent -= OnJumpEvent;
            inputReader.OnAbilityEvent -= OnAbilityEvent;
            inputReader.OnHideEvent -= OnHideEvent;
            inputReader.OnAttackEvent -= OnAttackEvent;
        }
    }

    private void OnDisable()
    {
        inputReader.OnMoveEvent -= OnMoveEvent;
        inputReader.OnJumpEvent -= OnJumpEvent;
        inputReader.OnAbilityEvent -= OnAbilityEvent;
        inputReader.OnHideEvent -= OnHideEvent;
        inputReader.OnAttackEvent -= OnAttackEvent;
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
    }

    private void OnAttackEvent()
    {
        if (playerNetwork.GetRole() != PlayerRole.Seeker) return;

        RequestAttackServerRpc();
    }

    [ServerRpc]
    private void RequestAttackServerRpc()
    {
        GameObject attackCollider = Instantiate(attackColliderPrefab,
            transform.position + transform.forward * attackRange, Quaternion.identity);
        attackCollider.GetComponent<SeekerAttackCollider>().Initialize(this, attackDamage, selfDamage);
        Destroy(attackCollider, attackDuration);
    }
}