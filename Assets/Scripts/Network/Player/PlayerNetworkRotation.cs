using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkRotation : NetworkBehaviour, IUpdate
{
    [SerializeField, Header("References")] private Transform cameraAnchor;

    [SerializeField, Header("Settings")] private float rotationLerpSpeed = 10f;

    private NetworkVariable<Quaternion> playerRotation = new NetworkVariable<Quaternion>(
        Quaternion.identity,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            Subscribe();
        }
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
        if (IsOwner)
        {
            UpdateRotationFromCamera();
        }
        else
        {
            SmoothRotatePlayer();
        }
    }

    private void UpdateRotationFromCamera()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, cameraAnchor.rotation.eulerAngles.y, 0f);
        playerRotation.Value = targetRotation;
    }

    private void SmoothRotatePlayer()
    {
        transform.rotation =
            Quaternion.Lerp(transform.rotation, playerRotation.Value, rotationLerpSpeed * Time.deltaTime);
    }
}