using Unity.Netcode;
using UnityEngine;

public class HiderTransformation : NetworkBehaviour
{
    [Header("References")] [SerializeField]
    private PlayerNetwork playerNetwork;

    [SerializeField] private GameObject baseSkin;
    [SerializeField] private GameObject transformedSkin;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private MeshFilter transformedMeshFilter;
    [SerializeField] private MeshRenderer transformedMeshRenderer;

    [Header("Raycast Settings")] [SerializeField]
    private float raycastDistance = 20f;

    private NetworkVariable<bool> isTransformed = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Start()
    {
        transformedSkin.SetActive(false);
    }

    public void TryTransform()
    {
        if (playerNetwork.GetRole() == PlayerRole.Seeker) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance))
        {
            HideObject hideObject = hit.transform.GetComponent<HideObject>();
            if (hideObject != null)
            {
                RequestTransformServerRpc(hit.transform.GetComponent<NetworkObject>().NetworkObjectId);
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestTransformServerRpc(ulong hideObjectId)
    {
        NetworkObject hideObjectNetwork = NetworkManager.Singleton.SpawnManager.SpawnedObjects[hideObjectId];
        if (hideObjectNetwork != null)
        {
            TransformToObject(hideObjectNetwork);
            ApplyTransformationClientRpc(hideObjectId);
        }
    }

    [ClientRpc]
    private void ApplyTransformationClientRpc(ulong hideObjectId)
    {
        NetworkObject hideObjectNetwork = NetworkManager.Singleton.SpawnManager.SpawnedObjects[hideObjectId];
        if (hideObjectNetwork != null)
        {
            TransformToObject(hideObjectNetwork);
        }
    }

    private void TransformToObject(NetworkObject hideObjectNetwork)
    {
        MeshFilter hideObjectMeshFilter = hideObjectNetwork.GetComponent<MeshFilter>();
        MeshRenderer hideObjectMeshRenderer = hideObjectNetwork.GetComponent<MeshRenderer>();

        if (hideObjectMeshFilter != null && hideObjectMeshRenderer != null)
        {
            baseSkin.SetActive(false);
            transformedSkin.SetActive(true);

            transformedMeshFilter.mesh = hideObjectMeshFilter.mesh;
            transformedMeshRenderer.materials = hideObjectMeshRenderer.materials;

            isTransformed.Value = true;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestRevertServerRpc()
    {
        RevertToOriginalSkinInternal();
        RevertTransformationClientRpc();
    }

    [ClientRpc]
    private void RevertTransformationClientRpc()
    {
        RevertToOriginalSkinInternal();
    }

    private void RevertToOriginalSkinInternal()
    {
        baseSkin.SetActive(true);
        transformedSkin.SetActive(false);
        isTransformed.Value = false;
    }
}