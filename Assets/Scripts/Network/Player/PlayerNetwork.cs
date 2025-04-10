using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField, Header("References")] private GameObject hiderSkin;
    [SerializeField] private GameObject seekerSkin;
    [SerializeField] private GameObject playerVisual;

    [SerializeField] private ClassDatabase classDatabase;

    [SerializeField] private SkinnedMeshRenderer hiderRenderer;
    [SerializeField] private SkinnedMeshRenderer seekerRenderer;

    [SerializeField] private Animator hiderAnimator;
    [SerializeField] private Animator seekerAnimator;

    private float speedMultiplier = 1f;

    private PlayerClass currentClass;

    private SkinnedMeshRenderer activeRenderer;

    private Animator activeAnimator;

    private UIManagerNetwork uiManagerNetwork;
    private MouseManager mouseManager;

    private NetworkVariable<ClassType> selectedClass = new NetworkVariable<ClassType>(ClassType.Speedy);
    private NetworkVariable<PlayerRole> playerRole = new NetworkVariable<PlayerRole>(PlayerRole.Hider);

    private void OnEnable()
    {
        GetSingletons();
    }

    private void GetSingletons()
    {
        uiManagerNetwork = UIManagerNetwork.instance;
        mouseManager = MouseManager.instance;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            ClassType chosenClass = LobbyManager.instance.GetLocalPlayerClass();
            RequestClassSelectionServerRpc(chosenClass);

            mouseManager.DisableCursor();
        }
        else
        {
            ApplyClassServerRpc();
        }

        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        bool isHider = playerRole.Value == PlayerRole.Hider;
        hiderSkin.SetActive(isHider);
        seekerSkin.SetActive(!isHider);

        activeAnimator = isHider ? hiderAnimator : seekerAnimator;
        activeRenderer = isHider ? hiderRenderer : seekerRenderer;

        if (TryGetComponent(out PlayerNetworkAnimator networkAnimator))
        {
            networkAnimator.Animator = activeAnimator;
        }
    }

    private void UpdateSkin(Material skin)
    {
        activeRenderer.material = skin;
    }

    public void TriggerAbility()
    {
        if (!IsOwner || currentClass == null) return;

        UseAbilityServerRpc();
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }

    public float GetSpeedMultiplier() => speedMultiplier;

    public void SetRole(PlayerRole role)
    {
        playerRole.Value = role;
    }

    public PlayerRole GetRole() => playerRole.Value;

    private PlayerClass CreateClass(ClassType classType)
    {
        var classData = classDatabase.GetClassData(classType);
        if (classData == null)
        {
            Debug.LogError($"Class data not found for class type: {classType}");
            return null;
        }

        return classType switch
        {
            ClassType.Speedy => new SpeedBoostClass(classData.classSkin, this),
            ClassType.Invisibility => new InvisibilityClass(classData.classSkin, this),
            _ => throw new System.ArgumentException($"Unknown class type: {classType}")
        };
    }

    public void SetVisibility(bool isVisible)
    {
        playerVisual.SetActive(isVisible);
    }

    [ServerRpc]
    private void UseAbilityServerRpc()
    {
        currentClass?.ActivateAbility();
        UseAbilityClientRpc();
    }

    [ClientRpc]
    private void UseAbilityClientRpc()
    {
        currentClass?.ActivateAbility();
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestClassSelectionServerRpc(ClassType newClass)
    {
        selectedClass.Value = newClass;
        ApplyClassServerRpc();
    }

    [ServerRpc(RequireOwnership = false)]
    private void ApplyClassServerRpc()
    {
        currentClass = CreateClass(selectedClass.Value);

        if (currentClass != null)
        {
            ApplyClassEffectsClientRpc(selectedClass.Value);
        }
    }

    [ClientRpc]
    private void ApplyClassEffectsClientRpc(ClassType classType)
    {
        currentClass = CreateClass(classType);

        if (IsOwner)
        {
            IAbility ability = currentClass.GetAbility();

            uiManagerNetwork.InitializeAbilityUI(ability);
            uiManagerNetwork.UpdateAbilityUI(classDatabase.GetClassData(classType)?.abilityIcon);
        }

        UpdateAppearance();
        UpdateSkin(currentClass.Skin);
    }
}