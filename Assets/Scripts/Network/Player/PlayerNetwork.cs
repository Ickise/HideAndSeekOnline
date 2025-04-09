using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField, Header("References")] private GameObject hiderSkin;
    [SerializeField] private GameObject seekerSkin;
    [SerializeField] private ClassDatabase classDatabase;
    [SerializeField] private SkinnedMeshRenderer hiderSkinnedMeshRenderer;
    [SerializeField] private SkinnedMeshRenderer seekerSkinnedMeshRenderer;
    [SerializeField] private GameObject playerVisual;

    private float currentSpeedMultiplier = 1f;
    private PlayerClass playerClass;

    private SkinnedMeshRenderer playerSkinnedMeshRenderer;

    private UIManagerNetwork _uiManagerNetwork;

    private NetworkVariable<ClassType> selectedClass = new NetworkVariable<ClassType>(ClassType.Speedy);
    private NetworkVariable<PlayerRole> playerRole = new NetworkVariable<PlayerRole>(PlayerRole.Hider);
    
    private void OnEnable()
    {
        _uiManagerNetwork = UIManagerNetwork.instance;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            ClassType chosenClass = LobbyManager.instance.GetLocalPlayerClass();
            SelectClassServerRpc(chosenClass);
        }
        else
        {
            ForceApplyClassServerRpc();
        }

        InitializeAppearance();
    }

    private void InitializeAppearance()
    {
        hiderSkin.SetActive(playerRole.Value == PlayerRole.Hider);
        seekerSkin.SetActive(playerRole.Value == PlayerRole.Seeker);

        playerSkinnedMeshRenderer =
            playerRole.Value == PlayerRole.Hider ? hiderSkinnedMeshRenderer : seekerSkinnedMeshRenderer;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SelectClassServerRpc(ClassType newClass)
    {
        selectedClass.Value = newClass;
        ApplyClassServerRpc(newClass);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ApplyClassServerRpc(ClassType classType)
    {
        playerClass = CreateClass(classType);

        if (playerClass != null)
        {
            ApplyClassEffectsClientRpc(classType);
        }
    }

    [ClientRpc]
    private void ApplyClassEffectsClientRpc(ClassType classType)
    {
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
            playerClass = CreateClass(selectedClass.Value);
        }

        UseAbilityServerRpc();
    }


    [ServerRpc]
    private void UseAbilityServerRpc()
    {
        playerClass?.ActivateAbility();
        UseAbilityClientRpc();
    }

    [ClientRpc]
    private void UseAbilityClientRpc()
    {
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
    private void ForceApplyClassServerRpc()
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
            playerVisual.SetActive(false);
        }
        else
        {
            playerVisual.SetActive(true);
        }
    }
}