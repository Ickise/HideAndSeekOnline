using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkMovement : NetworkBehaviour, IUpdate, IFixedUpdate, ILateUpdate
{
    [SerializeField, Header("References")] private Rigidbody playerRb;
    [SerializeField] private PlayerCollisionHandler playerCollisionHandler;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private CameraManager cameraManager;
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private PlayerNetwork playerNetwork;
    [SerializeField] private PlayerNetworkRotation playerNetworkRotation;

    [SerializeField, Header("Settings")] private float movementSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float customGravity = -9.81f;

    private Vector2 inputDirection;

    private NetworkVariable<Quaternion> cameraRotation = new NetworkVariable<Quaternion>(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    public override void OnNetworkSpawn()
    {
        mainCamera.SetActive(IsOwner);

        if (IsOwner)
        {
            UpdateManager.RegisterUpdate(this);
            UpdateManager.RegisterFixedUpdate(this);
            UpdateManager.RegisterLateUpdate(this);
            cameraManager.Setup(transform, cameraPivot);
        }
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterUpdate(this);
        UpdateManager.UnregisterFixedUpdate(this);
        UpdateManager.UnregisterLateUpdate(this);
    }

    public void UpdateTick()
    {
        if (!IsOwner) return;

        cameraRotation.Value = cameraPivot.rotation;
    }

    public void FixedUpdateTick()
    {
        if (!IsOwner) return;

        ApplyCustomGravity();
        Move();
    }

    public void LateUpdateTick()
    {
        if (!IsOwner) return;

        cameraPivot.rotation = cameraRotation.Value;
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

    [ServerRpc(RequireOwnership = false)]
    private void RequestJumpServerRpc()
    {
        if (!playerCollisionHandler.IsGrounded()) return;

        NotifyJumpClientRpc();
    }

    [ClientRpc]
    private void NotifyJumpClientRpc()
    {
        if (!IsOwner) return;

        ApplyJump();
    }

    private void ApplyJump()
    {
        playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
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

        playerNetworkRotation.RotatePlayer();
    }

    private Vector3 ComputeMoveDirection()
    {
        Vector3 forward = GetFlattenedDirection(cameraPivot.forward);
        Vector3 right = GetFlattenedDirection(cameraPivot.right);
        Vector3 moveDirection = forward * inputDirection.y + right * inputDirection.x;
        return moveDirection.normalized * (movementSpeed * playerNetwork.GetSpeedMultiplier());
    }

    private Vector3 GetFlattenedDirection(Vector3 direction)
    {
        direction.y = 0f;
        return direction.normalized;
    }

    public void UpdateCameraRotation(Quaternion newRotation)
    {
        if (!IsOwner) return;

        cameraRotation.Value = newRotation;
    }
}