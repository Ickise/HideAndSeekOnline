using Unity.Netcode;
using UnityEngine;

public class PlayerCollisionHandler : NetworkBehaviour, IFixedUpdate
{
    [SerializeField, Header("Settings")] private float groundCheckDistance = 0.2f;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [SerializeField] private LayerMask groundLayers;

    private NetworkVariable<bool> grounded = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    private void OnEnable()
    {
        Subscribe();
    }

    private void Subscribe()
    {
        UpdateManager.RegisterFixedUpdate(this);
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        UpdateManager.UnregisterFixedUpdate(this);
    }

    public bool IsGrounded() => grounded.Value;

    private void CheckGrounded()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + Vector3.down * groundCheckDistance,
            groundCheckRadius, groundLayers);

        grounded.Value = colliders.Length > 0;
    }

    public void FixedUpdateTick()
    {
        if (!IsOwner) return;
        CheckGrounded();
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.color = grounded.Value ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.down * groundCheckDistance, groundCheckRadius);
    }*/
}