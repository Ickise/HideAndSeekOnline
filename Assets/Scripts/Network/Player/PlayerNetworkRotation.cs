using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkRotation : NetworkBehaviour, IUpdate
{
    [SerializeField, Header("References")] private Transform cameraPivot;
    [SerializeField] private float rotationSpeed = 10f;

    private NetworkVariable<Quaternion> networkRotation = new NetworkVariable<Quaternion>(
        Quaternion.identity,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            UpdateManager.RegisterUpdate(this);
        }
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterUpdate(this);
    }

    public void UpdateRotationFromCamera()
    {
        if (!IsOwner) return;

        Quaternion targetRotation = Quaternion.Euler(0f, cameraPivot.rotation.eulerAngles.y, 0f);
        if (networkRotation.Value != targetRotation)
        {
            networkRotation.Value = targetRotation;
        }
    }

    public void RotatePlayer()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, networkRotation.Value, rotationSpeed * Time.deltaTime);
    }

    public void UpdateTick()
    {
        if (IsOwner)
        {
            UpdateRotationFromCamera();
        }
        else
        {
            RotatePlayer();
        }
    }
}