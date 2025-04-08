using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour, IFixedUpdate
{
    [SerializeField, Header("Settings")] private LayerMask groundLayers;
    [SerializeField] private float groundCheckDistance = 1f;
    [SerializeField] private float groundCheckRadius = 0.2f;

    private bool grounded;

    private void OnEnable()
    {
        UpdateManager.RegisterFixedUpdate(this);
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterFixedUpdate(this);
    }

    private void CheckGrounded()
    {
        grounded = Physics.SphereCast(transform.position, groundCheckRadius, Vector3.down, out _, groundCheckDistance, groundLayers);
    }

    public bool IsGrounded()
    {
        return grounded;
    }

    public bool IsGroundedServer()
    {
        return Physics.SphereCast(transform.position, groundCheckRadius, Vector3.down, out _, groundCheckDistance, groundLayers);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = grounded ? Color.green : Color.red;
        Gizmos.DrawSphere(transform.position + Vector3.down * groundCheckDistance, groundCheckRadius);
    }

    public void FixedUpdateTick()
    {
        CheckGrounded();
    }
}