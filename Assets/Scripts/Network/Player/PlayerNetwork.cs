using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private Material speedSkin;
    [SerializeField] private Material invisibilitySkin;
    [SerializeField] private MeshRenderer meshRenderer;

    [SerializeField, Header("Settings")] private float baseMoveSpeed = 3f;

    private float currentSpeedMultiplier = 1f;

    private PlayerClass playerClass;

    private Vector3 direction;

    private GameManagerNetwork gameManagerNetwork;
    
    private NetworkVariable<ClassType> networkClass = new NetworkVariable<ClassType>();
    private NetworkVariable<ClassType> selectedClass = new NetworkVariable<ClassType>(ClassType.Speedy);
    private NetworkVariable<PlayerRole> playerRole = new NetworkVariable<PlayerRole>(PlayerRole.Hider);

    private void Start()
    {
        gameManagerNetwork = GameManagerNetwork.instance;
    }

    private void OnEnable()
    {
        inputReader.Move += Move;
        inputReader.Ability += UseAbility;
    }

    private void OnDisable()
    {
        inputReader.Move -= Move;
        inputReader.Ability -= UseAbility;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsOwner)
        {
            ClassType chosenClass = LobbyManager.Instance.GetLocalPlayerClass();
            Debug.Log($"Class from lobby: {chosenClass}");
            switch (chosenClass)
            {
                case ClassType.Speedy:
                    playerClass = new SpeedBoostClass(speedSkin, this);
                    break;
                case ClassType.Invisibility:
                    playerClass = new InvisibilityClass(invisibilitySkin, this);
                    break;
            }
            gameManagerNetwork.RegisterPlayer(this);

            SelectClassServerRpc(chosenClass);
            ChangeSkin(playerClass.Skin);
        }
    }
    
    public void SetCharacterClass(ClassType classType)
    {
        if (IsServer)
        {
            networkClass.Value = classType;
        }
        else
        {
            SubmitClassServerRpc(classType);
        }

        // Appliquer les effets visuels / stats ici
    }

    [ServerRpc]
    private void SubmitClassServerRpc(ClassType classType)
    {
        networkClass.Value = classType;
        ApplyClassEffectsClientRpc(classType);
    }

    [ClientRpc]
    private void ApplyClassEffectsClientRpc(ClassType classType)
    {
        // Appliquer effets visuels pour tous les clients
    }

    
    [ServerRpc]
    private void SelectClassServerRpc(ClassType newClass)
    {
        selectedClass.Value = newClass;
        ApplyClassServerRpc(newClass); 
    }

    [ServerRpc]
    private void ApplyClassServerRpc(ClassType classType)
    {
        Debug.Log($"[Server] Applying class {classType} to {OwnerClientId}");

        switch (classType)
        {
            case ClassType.Speedy:
                playerClass = new SpeedBoostClass(speedSkin, this);
                break;
            case ClassType.Invisibility:
                playerClass = new InvisibilityClass(invisibilitySkin, this);
                break;
        }

        ChangeSkin(playerClass.Skin);
    }
    
    protected virtual void Move(Vector3 movement)
    {
        direction = movement;
    }

    [ServerRpc]
    protected virtual void ChangeSkin(Material skin)
    {
        meshRenderer.material = skin;
    }

    private void UseAbility()
    {
        playerClass?.ActivateAbility();
    }

    void Update()
    {
        if (!IsOwner || direction == Vector3.zero)
            return;

        transform.position += direction * baseMoveSpeed * currentSpeedMultiplier * Time.deltaTime;
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        currentSpeedMultiplier = multiplier;
    }
    
    public void SetRole(PlayerRole role)
    {
        playerRole.Value = role;
    }
    
    [ServerRpc]
    public void ForceApplyClassServerRpc()
    {
        ApplyClassServerRpc(selectedClass.Value);
    }
    
    public PlayerRole GetRole()
    {
        return playerRole.Value;
    }
}