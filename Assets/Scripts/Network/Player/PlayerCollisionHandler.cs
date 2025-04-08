using Unity.Netcode;
using UnityEngine;

public class PlayerCollisionHandler : NetworkBehaviour, IFixedUpdate
{
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float groundCheckDistance = 1f;
    [SerializeField] private float groundCheckRadius = 0.2f;

    private NetworkVariable<bool> grounded = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private void OnEnable()
    {
        UpdateManager.RegisterFixedUpdate(this);
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterFixedUpdate(this);
    }

    public bool IsGrounded() => grounded.Value;

    private void CheckGrounded()
    {
        bool isGrounded = Physics.SphereCast(transform.position, groundCheckRadius, Vector3.down, out _, groundCheckDistance, groundLayers);
        
        if (IsOwner)
        {
            grounded.Value = isGrounded;
        }
    }

    public void FixedUpdateTick()
    {
        if (!IsOwner) return;

        CheckGrounded();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = grounded.Value ? Color.green : Color.red;
        Gizmos.DrawSphere(transform.position + Vector3.down * groundCheckDistance, groundCheckRadius);
    }
}