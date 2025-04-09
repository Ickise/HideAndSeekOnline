using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Camera spectatorCamera;
    [SerializeField] private GameObject playerCameraParent;
    [SerializeField] private GameObject playerVisuals;
    [SerializeField] private Collider playerCollider;
    [SerializeField] private PlayerNetwork playerNetwork;
    [SerializeField] private PlayerNetworkInputController playerNetworkInputController;

    private NetworkVariable<float> currentHealth = new NetworkVariable<float>(
        100f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private UIManagerNetwork uiManager;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            currentHealth.Value = maxHealth;
        }

        if (IsOwner)
        {
            uiManager = UIManagerNetwork.instance;
            uiManager.InitializeHealthBar(this);
        }
    }

    public void TakeDamage(float damage)
    {
        if (IsServer)
        {
            currentHealth.Value = Mathf.Max(0, currentHealth.Value - damage);
            if (currentHealth.Value <= 0)
            {
                HandleDeath();
            }
        }
    }

    public float GetHealth()
    {
        return currentHealth.Value;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }

    private void HandleDeath()
    {
        Debug.Log($"Player {OwnerClientId} has died");

        if (!IsServer) return;

        GameManagerNetwork.instance.UnregisterPlayer(playerNetwork);
        
        GameManagerNetwork.instance.CheckGameEnd();

        HandleDeathClientRpc();
    }

    [ClientRpc]
    private void HandleDeathClientRpc()
    {
        Debug.Log($"Updating death state for player {OwnerClientId} on all clients");

        playerVisuals.SetActive(false);
        playerCollider.enabled = false;

        if (!IsOwner) return;
        playerNetworkInputController.enabled = false;
        playerCameraParent.SetActive(false);
        spectatorCamera.gameObject.SetActive(true);
    }
}