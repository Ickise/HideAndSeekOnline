using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField, Header("References")] private InputReader inputReader;

    [SerializeField] private Camera mainCamera;
    
    [SerializeField, Header("Settings")] private float xSensitivity = 0.3f;
    [SerializeField] private float ySensitivity = 0.3f;
    [SerializeField] private float minimumYAngle = -90f;
    [SerializeField] private float maximumYAngle = 90f;

    private float xRotation;
    private float yRotation;

    private void OnEnable()
    {
        inputReader.OnCameraRotationEvent += UpdateOnCameraRotationEvent;
    }

    private void OnDisable()
    {
        inputReader.OnCameraRotationEvent -= UpdateOnCameraRotationEvent;
    }
    
    private void UpdateOnCameraRotationEvent(Vector2 cameraRotation)
    {
        xRotation += cameraRotation.x * xSensitivity;
        yRotation += cameraRotation.y * -ySensitivity;

        yRotation = Mathf.Clamp(yRotation, minimumYAngle, maximumYAngle);

        mainCamera.transform.rotation = Quaternion.Euler(yRotation, xRotation, 0f);
    }
}