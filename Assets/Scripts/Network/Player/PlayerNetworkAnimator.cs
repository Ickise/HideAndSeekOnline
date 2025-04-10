using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkAnimator : NetworkBehaviour
{
    private Animator animator;

    private const string MOVE_AMOUNT_ANIMATION_VARIABLE = "Move amount";
    private const string JUMP_ANIMATION_VARIABLE = "Jump";

    public Animator Animator
    {
        get => animator;
        set => animator = value;
    }

    public void SetMoveAmount(float moveAmount)
    {
        animator.SetFloat(MOVE_AMOUNT_ANIMATION_VARIABLE, moveAmount);
        SyncAnimationVariable(moveAmount, UpdateMoveAmountClientRpc, UpdateMoveAmountServerRpc);
    }

    public void SetGroundedState(bool isGrounded)
    {
        animator.SetBool(JUMP_ANIMATION_VARIABLE, !isGrounded);
        SyncAnimationVariable(isGrounded, UpdateGroundedStateClientRpc, UpdateGroundedStateServerRpc);
    }

    public void TriggerJump()
    {
        animator.SetTrigger(JUMP_ANIMATION_VARIABLE);
        SyncAnimationTrigger(TriggerJumpClientRpc, TriggerJumpServerRpc);
    }

    private void SyncAnimationVariable<T>(T value, System.Action<T> clientRpc, System.Action<T> serverRpc)
    {
        if (IsServer)
        {
            clientRpc(value);
        }
        else
        {
            serverRpc(value);
        }
    }

    private void SyncAnimationTrigger(System.Action clientRpc, System.Action serverRpc)
    {
        if (IsServer)
        {
            clientRpc();
        }
        else
        {
            serverRpc();
        }
    }

    [ClientRpc]
    private void UpdateMoveAmountClientRpc(float moveAmount)
    {
        if (!IsOwner)
        {
            animator.SetFloat(MOVE_AMOUNT_ANIMATION_VARIABLE, moveAmount);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void UpdateMoveAmountServerRpc(float moveAmount)
    {
        UpdateMoveAmountClientRpc(moveAmount);
    }

    [ClientRpc]
    private void UpdateGroundedStateClientRpc(bool isGrounded)
    {
        if (!IsOwner)
        {
            animator.SetBool(JUMP_ANIMATION_VARIABLE, !isGrounded);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void UpdateGroundedStateServerRpc(bool isGrounded)
    {
        UpdateGroundedStateClientRpc(isGrounded);
    }

    [ClientRpc]
    private void TriggerJumpClientRpc()
    {
        if (!IsOwner)
        {
            animator.SetTrigger(JUMP_ANIMATION_VARIABLE);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void TriggerJumpServerRpc()
    {
        TriggerJumpClientRpc();
    }
}