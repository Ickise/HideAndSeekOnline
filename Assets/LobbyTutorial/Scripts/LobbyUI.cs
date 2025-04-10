using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    public static LobbyUI instance { get; private set; }

    [SerializeField] private Transform playerSingleTemplate;
    [SerializeField] private Transform container;
    [SerializeField] private TextMeshProUGUI lobbyNameText;
    [SerializeField] private TextMeshProUGUI playerCountText;
    [SerializeField] private TextMeshProUGUI gameModeText;
    [SerializeField] private GameObject lobbyUIObject;
    [SerializeField] private Button leaveLobbyButton;
    [SerializeField] private Button changeGameModeButton;
    [SerializeField] private Button readyButton;
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button chooseSpeedyButton;
    [SerializeField] private Button chooseInvisibilityButton;
    [SerializeField] private GameManagerNetwork gameManagerNetwork;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        playerSingleTemplate.gameObject.SetActive(false);
        InitializeButtons();
    }

    private void InitializeButtons()
    {
        chooseSpeedyButton.onClick.AddListener(() => { LobbyManager.instance.UpdatePlayerClass(ClassType.Speedy); });
        chooseInvisibilityButton.onClick.AddListener(() =>
        {
            LobbyManager.instance.UpdatePlayerClass(ClassType.Invisibility);
        });

        readyButton.onClick.AddListener(() =>
        {
            LobbyManager.instance.SetPlayerReady(true);
            readyButton.interactable = false;
        });

        startGameButton.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartHost();
            gameManagerNetwork.StartGame();
        });

        leaveLobbyButton.onClick.AddListener(() => { LobbyManager.instance.LeaveLobby(); });

        changeGameModeButton.onClick.AddListener(() => { LobbyManager.instance.ChangeGameMode(); });
    }

    private void Start()
    {
        InitializeEvents();
    }

    private void InitializeEvents()
    {
        LobbyManager.instance.OnJoinedLobby += UpdateLobby_Event;
        LobbyManager.instance.OnJoinedLobbyUpdate += UpdateLobby_Event;
        LobbyManager.instance.OnLobbyGameModeChanged += UpdateLobby_Event;
        LobbyManager.instance.OnLeftLobby += LobbyManager_OnLeftLobby;
        LobbyManager.instance.OnKickedFromLobby += LobbyManager_OnLeftLobby;

        Hide();
    }
    
    private void OnDestroy()
    {
        if (LobbyManager.instance != null)
        {
            LobbyManager.instance.OnJoinedLobby -= UpdateLobby_Event;
            LobbyManager.instance.OnJoinedLobbyUpdate -= UpdateLobby_Event;
            LobbyManager.instance.OnLobbyGameModeChanged -= UpdateLobby_Event;
            LobbyManager.instance.OnLeftLobby -= LobbyManager_OnLeftLobby;
            LobbyManager.instance.OnKickedFromLobby -= LobbyManager_OnLeftLobby;
        }
    }
    
    private void LobbyManager_OnLeftLobby(object sender, System.EventArgs e)
    {
        ClearLobby();
        Hide();
    }

    private void UpdateLobby_Event(object sender, LobbyManager.LobbyEventArgs e)
    {
        UpdateLobby();
    }

    private void UpdateLobby()
    {
        UpdateLobby(LobbyManager.instance.GetJoinedLobby());
    }

    private void UpdateLobby(Lobby lobby)
    {
        ClearLobby();

        foreach (Player player in lobby.Players)
        {
            Transform playerSingleTransform = Instantiate(playerSingleTemplate, container);
            playerSingleTransform.gameObject.SetActive(true);
            LobbyPlayerSingleUI lobbyPlayerSingleUI = playerSingleTransform.GetComponent<LobbyPlayerSingleUI>();

            lobbyPlayerSingleUI.SetKickPlayerButtonVisible(
                LobbyManager.instance.IsLobbyHost() &&
                player.Id != AuthenticationService.Instance.PlayerId // Don't allow kick self
            );

            lobbyPlayerSingleUI.UpdatePlayer(player);
        }

        bool isHost = LobbyManager.instance.IsLobbyHost();

        readyButton.gameObject.SetActive(!isHost);

        startGameButton.gameObject.SetActive(isHost);

        if (isHost)
        {
            bool allReady = true;

            foreach (var player in lobby.Players)
            {
                if (!player.Data.TryGetValue(LobbyManager.KEY_PLAYER_READY, out var readyData) ||
                    readyData.Value != "true")
                {
                    allReady = false;
                    break;
                }
            }

            startGameButton.interactable = allReady;
        }

        changeGameModeButton.gameObject.SetActive(LobbyManager.instance.IsLobbyHost());

        lobbyNameText.text = lobby.Name;
        playerCountText.text = lobby.Players.Count + "/" + lobby.MaxPlayers;
        gameModeText.text = lobby.Data[LobbyManager.KEY_GAME_MODE].Value;

        Show();
    }

    private void ClearLobby()
    {
        readyButton.interactable = true;

        if(container == null) return;
        
        foreach (Transform child in container)
        {
            if (child == playerSingleTemplate) continue;
            Destroy(child.gameObject);
        }
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
}