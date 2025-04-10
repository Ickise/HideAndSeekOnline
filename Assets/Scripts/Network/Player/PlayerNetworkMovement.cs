using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkMovement : NetworkBehaviour, IUpdate, IFixedUpdate, ILateUpdate
{
    [SerializeField, Header("References")] private PlayerNetworkRotation rotationController;
    [SerializeField] private PlayerCollisionHandler collisionHandler;
    [SerializeField] private PlayerNetworkAnimator networkAnimator;
    [SerializeField] private CameraManager cameraManager;
    [SerializeField] private PlayerNetwork playerNetwork;
    [SerializeField] private Transform cameraAnchor;
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private Rigidbody playerRigidbody;

    [SerializeField, Header("Settings")] private float moveSpeed = 5f;
    [SerializeField] private float gravityForce = -9.81f;
    [SerializeField] private float jumpForce = 5f;

    private Vector2 movementInput;

    private NetworkVariable<Quaternion> cameraRotation = new NetworkVariable<Quaternion>(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    public override void OnNetworkSpawn()
    {
        mainCamera.SetActive(IsOwner);

        if (!IsOwner) return;

        RegisterUpdateHandlers();
        cameraManager.Setup(transform, cameraAnchor);
    }

    private void OnDisable()
    {
        UnregisterUpdateHandlers();
    }

    private void RegisterUpdateHandlers()
    {
        UpdateManager.RegisterUpdate(this);
        UpdateManager.RegisterFixedUpdate(this);
        UpdateManager.RegisterLateUpdate(this);
    }

    private void UnregisterUpdateHandlers()
    {
        UpdateManager.UnregisterUpdate(this);
        UpdateManager.UnregisterFixedUpdate(this);
        UpdateManager.UnregisterLateUpdate(this);
    }

    public void UpdateTick()
    {
        if (!IsOwner) return;

        cameraRotation.Value = cameraAnchor.rotation;
    }

    public void FixedUpdateTick()
    {
        if (!IsOwner) return;

        ApplyGravity();
        ProcessMovement();
    }

    public void LateUpdateTick()
    {
        if (!IsOwner) return;

        cameraAnchor.rotation = cameraRotation.Value;
    }

    public void SetMovementInput(Vector2 input)
    {
        if (IsOwner)
        {
            movementInput = input;
        }
    }

    public void TriggerJump()
    {
        if (IsOwner && collisionHandler.IsGrounded())
        {
            RequestJumpServerRpc();
        }
    }

    private void ApplyGravity()
    {
        if (!collisionHandler.IsGrounded())
        {
            playerRigidbody.AddForce(Vector3.up * gravityForce, ForceMode.Acceleration);
        }
    }

    private void ProcessMovement()
    {
        Vector3 direction = CalculateMovementDirection();
        playerRigidbody.linearVelocity = new Vector3(direction.x, playerRigidbody.linearVelocity.y, direction.z);

        float moveAmount = Mathf.Clamp01(Mathf.Abs(movementInput.y) + Mathf.Abs(movementInput.x));
        networkAnimator.SetMoveAmount(moveAmount);

        rotationController.SmoothRotatePlayer();
    }

    private Vector3 CalculateMovementDirection()
    {
        Vector3 forward = FlattenDirection(cameraAnchor.forward);
        Vector3 right = FlattenDirection(cameraAnchor.right);
        return (forward * movementInput.y + right * movementInput.x).normalized * (moveSpeed * playerNetwork.GetSpeedMultiplier());
    }

    public void UpdateCameraRotation(Quaternion newRotation)
    {
        if (!IsOwner) return;

        cameraRotation.Value = newRotation;
    }
    
    private Vector3 FlattenDirection(Vector3 direction)
    {
        direction.y = 0f;
        return direction.normalized;
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestJumpServerRpc()
    {
        if (!collisionHandler.IsGrounded()) return;

        NotifyJumpClientRpc();
    }

    [ClientRpc]
    private void NotifyJumpClientRpc()
    {
        if (!IsOwner) return;

        playerRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        networkAnimator.TriggerJump();
    }
}