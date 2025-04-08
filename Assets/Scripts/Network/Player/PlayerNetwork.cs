using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    public float Health = 100; // à modifier

    [SerializeField, Header("References")] private GameObject hiderSkin;
    [SerializeField] private GameObject seekerSkin;
    [SerializeField] private ClassDatabase classDatabase;
    [SerializeField] private SkinnedMeshRenderer hiderSkinnedMeshRenderer;
    [SerializeField] private SkinnedMeshRenderer seekerSkinnedMeshRenderer;
    
    private float currentSpeedMultiplier = 1f;
    private PlayerClass playerClass;

    private GameObject playerSkin;
    private SkinnedMeshRenderer playerSkinnedMeshRenderer;

    private GameManagerNetwork gameManagerNetwork;
    private UIManagerNetwork _uiManagerNetwork;

    private NetworkVariable<ClassType> selectedClass = new NetworkVariable<ClassType>(ClassType.Speedy);
    private NetworkVariable<PlayerRole> playerRole = new NetworkVariable<PlayerRole>(PlayerRole.Hider);

    private void OnEnable()
    {
        _uiManagerNetwork = UIManagerNetwork.instance;

        gameManagerNetwork = GameManagerNetwork.instance;
        if (gameManagerNetwork == null)
        {
            Debug.LogError("GameManagerNetwork instance is null!");
        }
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            gameManagerNetwork.RegisterPlayer(this);
            ClassType chosenClass = LobbyManager.instance.GetLocalPlayerClass();

            Debug.Log($"[Client] Calling SelectClassServerRpc with class {chosenClass}");
            SelectClassServerRpc(chosenClass);
        }
        else
        {
            ForceApplyClassServerRpc();
        }

        InitializeAppearance();
    }

    public void InitializeAppearance()
    {
        playerSkin = playerRole.Value == PlayerRole.Hider ? hiderSkin : seekerSkin;
        playerSkin.SetActive(true);

        playerSkinnedMeshRenderer =
            playerRole.Value == PlayerRole.Hider ? hiderSkinnedMeshRenderer : seekerSkinnedMeshRenderer;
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

        if (IsOwner)
        {
            IAbility ability = playerClass.GetAbility();

            _uiManagerNetwork.InitializeAbilityUI(ability);
            _uiManagerNetwork.UpdateAbilityUI(classDatabase.GetClassData(classType)?.abilityIcon);
        }

        InitializeAppearance();
        ChangeSkin(playerClass.Skin);
    }


    protected virtual void ChangeSkin(Material skin)
    {
        playerSkinnedMeshRenderer.material = skin;
    }

    public void UseAbilityEvent()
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

    public float GetSpeedMultiplier()
    {
        return currentSpeedMultiplier;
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

    private PlayerClass CreateClass(ClassType classType)
    {
        var classData = classDatabase.GetClassData(classType);
        if (classData == null)
        {
            Debug.LogError($"No class data found for class type: {classType}");
            return null;
        }

        switch (classType)
        {
            case ClassType.Speedy:
                return new SpeedBoostClass(classData.classSkin, this);
            case ClassType.Invisibility:
                return new InvisibilityClass(classData.classSkin, this);
            default:
                Debug.LogError("Unknown class type");
                return null;
        }
        
    }


    public void SetInvisible(bool isInvisible)
    {
        if (isInvisible)
        {
            playerSkin.SetActive(false);
        }
        else
        {
            playerSkin.SetActive(true);
        }
    }
}