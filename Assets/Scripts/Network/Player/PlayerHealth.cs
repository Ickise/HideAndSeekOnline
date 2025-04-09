using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    [SerializeField] private float maxHealth = 100f;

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
        Debug.Log($"Player {OwnerClientId} has died.");
    }
}