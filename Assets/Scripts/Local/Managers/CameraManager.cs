using UnityEngine;

public class CameraManager : MonoBehaviour, ILateUpdate
{
    [SerializeField, Header("References")]private InputReader inputReader;
    [SerializeField] private PlayerNetworkRotation playerNetworkRotation;
    
    [SerializeField, Header("Settings")] private float distance = 5f;
    [SerializeField] private float height = 2f;
    [SerializeField] private float rotationSpeed = 5f;

    private Vector2 cameraRotation;

    private Transform playerTransform;
    private Transform cameraPivot;

    private void OnEnable()
    {
        inputReader.OnCameraRotationEvent += RotateCamera;
        UpdateManager.RegisterLateUpdate(this);
    }

    private void OnDisable()
    {
        inputReader.OnCameraRotationEvent -= RotateCamera;
        UpdateManager.UnregisterLateUpdate(this);
    }

    public void Setup(Transform player, Transform pivot)
    {
        playerTransform = player;
        cameraPivot = pivot;
    }

    public void LateUpdateTick()
    {
        UpdateCamera();
    }
    
    private void RotateCamera(Vector2 rotationInput)
    {
        cameraRotation.x += rotationInput.x * rotationSpeed * Time.deltaTime;
        cameraRotation.y -= rotationInput.y * rotationSpeed * Time.deltaTime;
        cameraRotation.y = Mathf.Clamp(cameraRotation.y, -30f, 60f);

        cameraPivot.localRotation = Quaternion.Euler(cameraRotation.y, cameraRotation.x, 0f);

        if (playerTransform.TryGetComponent(out PlayerNetworkMovement playerNetworkMovement))
        {
            playerNetworkMovement.UpdateCameraRotation(cameraPivot.rotation);
        }
    }
    
    private void UpdateCamera()
    {
        if (playerTransform == null) return;

        Vector3 targetPosition = playerTransform.position - cameraPivot.forward * distance + Vector3.up * height;
        transform.position = targetPosition;
        transform.LookAt(playerTransform.position + Vector3.up * height);
        
        playerNetworkRotation.UpdateRotationFromCamera();
    }
}