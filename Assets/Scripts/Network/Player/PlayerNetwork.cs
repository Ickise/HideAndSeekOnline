using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour, IUpdate
{
    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private Material speedSkin;
    [SerializeField] private Material seekerSkin;
    [SerializeField] private Material hiderSkin;
    [SerializeField] private Material invisibilitySkin;
    [SerializeField] private MeshRenderer meshRenderer;

    [SerializeField, Header("Settings")] private float baseMoveSpeed = 3f;

    private float currentSpeedMultiplier = 1f;

    private PlayerClass playerClass;

    private Vector3 direction;

    private GameManagerNetwork gameManagerNetwork;

    private NetworkVariable<ClassType> selectedClass = new NetworkVariable<ClassType>(ClassType.Speedy);
    private NetworkVariable<PlayerRole> playerRole = new NetworkVariable<PlayerRole>(PlayerRole.Hider);

    private void OnEnable()
    {
        UpdateManager.RegisterUpdate(this);
        inputReader.Move += Move;
        inputReader.Ability += UseAbility;

        gameManagerNetwork = GameManagerNetwork.instance;
        if (gameManagerNetwork == null)
        {
            Debug.LogError("GameManagerNetwork instance is null!");
        }
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterUpdate(this);

        inputReader.Move -= Move;
        inputReader.Ability -= UseAbility;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            ClassType chosenClass = LobbyManager.instance.GetLocalPlayerClass();
            Debug.Log($"[Client] Calling SelectClassServerRpc with class {chosenClass}");
            SelectClassServerRpc(chosenClass);
            if (gameManagerNetwork != null)
            {
                gameManagerNetwork.RegisterPlayer(this);
            }
            else
            {
                Debug.LogError("GameManagerNetwork is null in OnNetworkSpawn");
            }
        }
        else
        {
            ForceApplyClassServerRpc();
        }
    }

    public void UpdateAppearance()
    {
        if (playerRole.Value == PlayerRole.Hider)
        {
            meshRenderer.material = hiderSkin;
        }
        else
        {
            meshRenderer.material = seekerSkin;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void SelectClassServerRpc(ClassType newClass)
    {
        Debug.Log($"[Server] SelectClassServerRpc called with class {newClass}");
        selectedClass.Value = newClass;
        ApplyClassServerRpc(newClass);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ApplyClassServerRpc(ClassType classType)
    {
        Debug.Log($"[Server] Applying class {classType} to {OwnerClientId}");

        playerClass = CreateClass(classType);

        if (playerClass != null)
        {
            ChangeSkin(playerClass.Skin);
            ApplyClassEffectsClientRpc(classType);
        }
        else
        {
            Debug.LogError("Failed to assign playerClass in ApplyClassServerRpc");
        }
    }

    [ClientRpc]
    private void ApplyClassEffectsClientRpc(ClassType classType)
    {
        Debug.Log($"[Client] ApplyClassEffectsClientRpc called with class {classType}");

        playerClass = CreateClass(classType);
        if (playerClass != null)
            ChangeSkin(playerClass.Skin);

        if (IsOwner)
        {
            IAbility ability = playerClass.GetAbility();
            NetworkManagerUI.instance.AbilityUI.Initialize(ability);
        }

        UpdateAppearance();
    }

    protected virtual void Move(Vector3 movement)
    {
        direction = movement;
    }

    protected virtual void ChangeSkin(Material skin)
    {
        meshRenderer.material = skin;
    }

    private void UseAbility()
    {
        if (!IsOwner) return;

        if (playerClass == null)
        {
            Debug.LogWarning("[Client] playerClass is null in UseAbility, recreating...");
            playerClass = CreateClass(selectedClass.Value);
        }

        Debug.Log("Client: UseAbility called");
        UseAbilityServerRpc();
    }


    [ServerRpc]
    private void UseAbilityServerRpc()
    {
        Debug.Log("Server: UseAbilityServerRpc called");
        playerClass?.ActivateAbility();
        UseAbilityClientRpc();
    }

    [ClientRpc]
    private void UseAbilityClientRpc()
    {
        Debug.Log("Client: UseAbilityClientRpc called");
        playerClass?.ActivateAbility();
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        currentSpeedMultiplier = multiplier;
    }

    public void SetRole(PlayerRole role)
    {
        playerRole.Value = role;
    }

    [ServerRpc(RequireOwnership = false)]
    public void ForceApplyClassServerRpc()
    {
        ApplyClassServerRpc(selectedClass.Value);
    }

    public PlayerRole GetRole()
    {
        return playerRole.Value;
    }

    public void UpdateTick()
    {
        if (!IsOwner || direction == Vector3.zero)
            return;

        transform.position += direction * (baseMoveSpeed * currentSpeedMultiplier * Time.deltaTime);
    }

    private PlayerClass CreateClass(ClassType classType)
    {
        switch (classType)
        {
            case ClassType.Speedy:
                return new SpeedBoostClass(speedSkin, this);
            case ClassType.Invisibility:
                return new InvisibilityClass(invisibilitySkin, this);
            default:
                Debug.LogError("Unknown class type");
                return null;
        }
    }

    public void SetInvisible(bool isInvisible)
    {
        if (isInvisible)
        {
            meshRenderer.enabled = false;
        }
        else
        {
            meshRenderer.enabled = true;
        }
    }
}