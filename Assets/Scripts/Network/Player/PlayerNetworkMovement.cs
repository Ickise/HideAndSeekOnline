using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkMovement : NetworkBehaviour, IFixedUpdate
{
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private PlayerCollisionHandler playerCollisionHandler;
    [SerializeField] private Transform cameraTransform;

    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float customGravity = -9.81f;

    private Vector2 inputDirection;
    private GameManagerNetwork gameManagerNetwork;

    private void OnEnable()
    {
        gameManagerNetwork = GameManagerNetwork.instance;
        UpdateManager.RegisterFixedUpdate(this);
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterFixedUpdate(this);
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            gameManagerNetwork?.RegisterPlayer(null, this);
        }
    }

    public void SetMovementInput(Vector2 newMovementInput)
    {
        if (IsOwner)
        {
            inputDirection = newMovementInput;
        }
    }

    public void TriggerJump()
    {
        if (IsOwner && playerCollisionHandler.IsGrounded())
        {
            RequestJumpServerRpc();
        }
    }

    [ServerRpc (RequireOwnership = false)]
    private void RequestJumpServerRpc()
    {
        if (!playerCollisionHandler.IsGrounded()) return;

        NotifyJumpClientRpc();
    }
    
    private void ApplyJump()
    {
        playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
    
    [ClientRpc]
    private void NotifyJumpClientRpc()
    {
        if (!IsOwner) return;
        ApplyJump();
    }

    public void FixedUpdateTick()
    {
        if (!IsOwner) return;

        ApplyCustomGravity();
        Move();
    }

    private void ApplyCustomGravity()
    {
        if (!playerCollisionHandler.IsGrounded())
        {
            playerRb.AddForce(Vector3.up * customGravity, ForceMode.Acceleration);
        }
    }

    private void Move()
    {
        Vector3 moveDirection = ComputeMoveDirection();
        playerRb.linearVelocity = new Vector3(moveDirection.x, playerRb.linearVelocity.y, moveDirection.z);
    }

    private Vector3 ComputeMoveDirection()
    {
        Vector3 forward = GetFlattenedDirection(cameraTransform.forward);
        Vector3 right = GetFlattenedDirection(cameraTransform.right);
        Vector3 moveDirection = forward * inputDirection.y + right * inputDirection.x;
        return moveDirection.normalized * movementSpeed;
    }

    private Vector3 GetFlattenedDirection(Vector3 direction)
    {
        direction.y = 0f;
        return direction.normalized;
    }
}