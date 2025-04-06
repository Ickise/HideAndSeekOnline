using System;
using Unity.Netcode;
using Unity.Services.Authentication;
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
        if (IsOwner)
        {
            string playerId = AuthenticationService.Instance.PlayerId;
            var player = LobbyManager.Instance.GetJoinedLobby().Players.Find(p => p.Id == playerId);

            if (player != null && player.Data.TryGetValue(LobbyManager.KEY_PLAYER_CLASS, out var classData))
            {
                if (Enum.TryParse(classData.Value, out ClassType classType))
                {
                    SelectClassServerRpc(classType);
                }
            }

            gameManagerNetwork.RegisterPlayer(this);
        }

        selectedClass.OnValueChanged += (oldValue, newValue) => ApplyClassServerRpc(newValue);
    }


    [ServerRpc]
    private void SelectClassServerRpc(ClassType newClass)
    {
        selectedClass.Value = newClass;
    }

    [ServerRpc]
    private void ApplyClassServerRpc(ClassType classType)
    {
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
    
    public PlayerRole GetRole()
    {
        return playerRole.Value;
    }
}