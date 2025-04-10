using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    [SerializeField, Header("References")] private PlayerNetworkInputController inputController;
    [SerializeField] private PlayerNetwork playerNetwork;

    [SerializeField] private Camera spectatorCamera;

    [SerializeField] private GameObject cameraParent;
    [SerializeField] private GameObject playerVisuals;

    [SerializeField] private Collider playerCollider;

    [SerializeField, Header("Settings")] private float maxHealth = 100f;

    private NetworkVariable<float> currentHealth = new NetworkVariable<float>(
        100f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private GameManagerNetwork gameManagerNetwork;
    private UIManagerNetwork uiManager;
    private MouseManager mouseManager;

    public override void OnNetworkSpawn()
    {
        Initialize();
    }

    private void Initialize()
    {
        gameManagerNetwork = GameManagerNetwork.instance;
        mouseManager = MouseManager.instance;

        if (IsServer)
        {
            ResetHealth();
        }

        if (IsOwner)
        {
            InitializeUI();
        }
    }

    private void ResetHealth()
    {
        currentHealth.Value = maxHealth;
    }

    private void InitializeUI()
    {
        uiManager = UIManagerNetwork.instance;
        uiManager.InitializeHealthBar(this);
    }

    public void TakeDamage(float damage)
    {
        if (!IsServer) return;

        currentHealth.Value = Mathf.Max(0, currentHealth.Value - damage);

        if (IsDead())
        {
            HandleDeath();
            AudioManagerNetwork.instance.PlaySoundForAll(2);
        }
    }

    public float GetHealth() => currentHealth.Value;

    public float GetMaxHealth() => maxHealth;

    private bool IsDead() => currentHealth.Value <= 0;

    private void HandleDeath()
    {
        if (IsServer)
        {
            NotifyGameManager();
        }

        UpdateDeathStateClientRpc();
    }

    private void NotifyGameManager()
    {
        gameManagerNetwork.UnregisterPlayer(playerNetwork);
        gameManagerNetwork.CheckGameEnd();
    }

    private void DisablePlayerControls()
    {
        inputController.enabled = false;
        cameraParent.SetActive(false);
        spectatorCamera.gameObject.SetActive(true);
    }

    [ClientRpc]
    private void UpdateDeathStateClientRpc()
    {
        if (IsOwner)
        {
            DisablePlayerControls();
            mouseManager.EnableCursor();
        }

        playerVisuals.SetActive(false);
        playerCollider.enabled = false;
    }
}