using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkMovement : NetworkBehaviour, IFixedUpdate
{
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private PlayerCollisionHandler playerCollisionHandler;
    [SerializeField] private Transform cameraTransform;

    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float airControlFactor = 0.5f;
    [SerializeField] private float customGravity = -9.81f;

    private Vector2 inputDirection;
    private bool isSprinting;
    private GameManagerNetwork gameManagerNetwork;

    private void OnEnable()
    {
        gameManagerNetwork = GameManagerNetwork.instance;
        UpdateManager.RegisterFixedUpdate(this);

        if (gameManagerNetwork == null)
        {
            Debug.LogError("GameManagerNetwork instance is null!");
        }
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterFixedUpdate(this);
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            if (gameManagerNetwork != null)
            {
                gameManagerNetwork.RegisterPlayer(null, this);
            }
        }
    }


    public void SetMovementInput(Vector2 newMovementInput)
    {
        if (IsOwner)
        {
            inputDirection = newMovementInput;
        }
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
        float currentSpeed = isSprinting ? sprintSpeed : movementSpeed;
        return moveDirection.normalized * currentSpeed;
    }

    private Vector3 GetFlattenedDirection(Vector3 direction)
    {
        direction.y = 0f;
        return direction.normalized;
    }

    [ServerRpc]
    public void RequestJumpServerRpc()
    {
        if (!IsServer) return;

        if (playerCollisionHandler.IsGroundedServer())
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}