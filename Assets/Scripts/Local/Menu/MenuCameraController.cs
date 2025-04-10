using UnityEngine;

public class MenuCameraController : MonoBehaviour, IUpdate
{
    [Header("References")] [SerializeField]
    private Transform target;

    [Header("Settings")] [SerializeField] private float rotationSpeed = 20f;

    private void OnEnable()
    {
        Subscribe();
    }

    private void Subscribe()
    {
        UpdateManager.RegisterUpdate(this);
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        UpdateManager.UnregisterUpdate(this);
    }

    public void UpdateTick()
    {
        CameraMovement();
    }

    private void CameraMovement()
    {
        if (target == null) return;

        float angle = rotationSpeed * Time.deltaTime;
        transform.RotateAround(target.position, Vector3.up, angle);


        transform.LookAt(target.position);
    }
}