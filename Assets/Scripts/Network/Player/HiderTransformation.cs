using UnityEngine;

public class HiderTransformation : MonoBehaviour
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
                TransformToObject(hideObject);
            }
        }
    }

    private void TransformToObject(HideObject hideObject)
    {
        MeshFilter hideObjectMeshFilter = hideObject.GetComponent<MeshFilter>();
        MeshRenderer hideObjectMeshRenderer = hideObject.GetComponent<MeshRenderer>();

        if (hideObjectMeshFilter != null && hideObjectMeshRenderer != null)
        {
            baseSkin.SetActive(false);

            transformedSkin.SetActive(true);

            transformedMeshFilter.mesh = hideObjectMeshFilter.mesh;
            transformedMeshRenderer.materials = hideObjectMeshRenderer.materials;
        }
    }

    public void RevertToOriginalSkin()
    {
        baseSkin.SetActive(true);
        transformedSkin.SetActive(false);
    }
}