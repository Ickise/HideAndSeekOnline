using Unity.Netcode;
using UnityEngine;

public class PlayerCollisionHandler : NetworkBehaviour, IFixedUpdate
{
    [SerializeField, Header("References")] private PlayerNetworkAnimator networkAnimator;

    [SerializeField, Header("Settings")] private float groundCheckDistance = 0.2f;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayers;

    private NetworkVariable<bool> isGrounded = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private void OnEnable()
    {
        UpdateManager.RegisterFixedUpdate(this);
        networkAnimator = GetComponent<PlayerNetworkAnimator>();
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterFixedUpdate(this);
    }

    public bool IsGrounded() => isGrounded.Value;

    public void FixedUpdateTick()
    {
        if (!IsOwner) return;

        CheckGroundedState();
    }

    private void CheckGroundedState()
    {
        bool wasGrounded = isGrounded.Value;
        isGrounded.Value = Physics.CheckSphere(transform.position + Vector3.down * groundCheckDistance,
            groundCheckRadius, groundLayers);

        if (isGrounded.Value != wasGrounded)
        {
            networkAnimator.SetGroundedState(isGrounded.Value);
        }
    }
    
    /*private void OnDrawGizmos()
  {
      Gizmos.color = grounded.Value ? Color.green : Color.red;
      Gizmos.DrawWireSphere(transform.position + Vector3.down * groundCheckDistance, groundCheckRadius);
  }*/
}