using UnityEngine;

public class PlayerNetworkRotation : MonoBehaviour
{
    [SerializeField, Header("References")] private Transform cameraPivot;
    [SerializeField] private float rotationSpeed = 10f;

    private Quaternion targetRotation;

    public void UpdateRotationFromCamera()
    {
        targetRotation = Quaternion.Euler(0f, cameraPivot.rotation.eulerAngles.y, 0f);
    }

    public void RotatePlayer()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}