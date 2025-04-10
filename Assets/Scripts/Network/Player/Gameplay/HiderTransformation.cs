using Unity.Netcode;
using UnityEngine;

public class HiderTransformation : NetworkBehaviour
{
    [SerializeField, Header("References")] private PlayerNetwork playerNetwork;
    [SerializeField] private MeshRenderer transformedMeshRenderer;
    [SerializeField] private MeshFilter transformedMeshFilter;
    [SerializeField] private GameObject transformedSkin;
    [SerializeField] private GameObject baseSkin;
    [SerializeField] private Camera playerCamera;

    [SerializeField, Header("Settings")] private float raycastDistance = 20f;

    private NetworkVariable<bool> isTransformed = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Start()
    {
        SetTransformationState(false);
    }

    public void TryTransform()
    {
        if (playerNetwork.GetRole() == PlayerRole.Seeker) return;

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit,
                raycastDistance))
        {
            if (hit.transform.TryGetComponent(out HideObject hideObject) &&
                hit.transform.TryGetComponent(out NetworkObject networkObject))
            {
                RequestTransformServerRpc(networkObject.NetworkObjectId);
                RequestSetTransformationStateServerRpc(true);
            }
        }
    }

    private void ApplyTransformation(NetworkObject hideObjectNetwork)
    {
        if (hideObjectNetwork.TryGetComponent(out MeshFilter hideObjectMeshFilter) &&
            hideObjectNetwork.TryGetComponent(out MeshRenderer hideObjectMeshRenderer))
        {
            SetTransformationState(true);
            UpdateTransformedAppearance(hideObjectMeshFilter, hideObjectMeshRenderer);
            
            AudioManagerNetwork.instance.PlaySoundForAll(3);
        }
    }

    private void UpdateTransformedAppearance(MeshFilter hideObjectMeshFilter, MeshRenderer hideObjectMeshRenderer)
    {
        transformedMeshFilter.mesh = hideObjectMeshFilter.mesh;
        transformedMeshRenderer.materials = hideObjectMeshRenderer.materials;
    }

    private void RevertTransformation()
    {
        SetTransformationState(false);
        
        AudioManagerNetwork.instance.PlaySoundForAll(3);
    }

    private void SetTransformationState(bool transformed)
    {
        if (IsServer)
        {
            isTransformed.Value = transformed;
        }

        baseSkin.SetActive(!transformed);
        transformedSkin.SetActive(transformed);
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestTransformServerRpc(ulong hideObjectId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(hideObjectId,
                out NetworkObject hideObjectNetwork))
        {
            ApplyTransformation(hideObjectNetwork);
            ApplyTransformationClientRpc(hideObjectId);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestSetTransformationStateServerRpc(bool transformed)
    {
        SetTransformationState(transformed);
    }

    [ClientRpc]
    private void ApplyTransformationClientRpc(ulong hideObjectId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(hideObjectId,
                out NetworkObject hideObjectNetwork))
        {
            ApplyTransformation(hideObjectNetwork);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestRevertServerRpc()
    {
        RevertTransformation();
        RevertTransformationClientRpc();
    }

    [ClientRpc]
    private void RevertTransformationClientRpc()
    {
        RevertTransformation();
    }
}