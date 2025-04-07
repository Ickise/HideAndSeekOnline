using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUI : MonoBehaviour
{
    public static LobbyUI Instance { get; private set; }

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
        Instance = this;

        playerSingleTemplate.gameObject.SetActive(false);

        chooseSpeedyButton.onClick.AddListener(() =>
        {
            LobbyManager.Instance.UpdatePlayerCharacter(ClassType.Speedy);
            LobbyManager.Instance.UpdatePlayerClass(ClassType.Speedy);
            Debug.Log("set speedy");
        });
        chooseInvisibilityButton.onClick.AddListener(() =>
        {
            LobbyManager.Instance.UpdatePlayerCharacter(ClassType.Invisibility);
            LobbyManager.Instance.UpdatePlayerClass(ClassType.Invisibility);
            Debug.Log("set Invisibility");

        });

        readyButton.onClick.AddListener(() =>
        {
            LobbyManager.Instance.SetPlayerReady(true);
            readyButton.interactable = false;
        });
        
        startGameButton.onClick.AddListener(() =>
        {
            lobbyUIObject.SetActive(false);
            NetworkManager.Singleton.StartHost();
            gameManagerNetwork.StartGame();
        });

        leaveLobbyButton.onClick.AddListener(() => { LobbyManager.Instance.LeaveLobby(); });

        changeGameModeButton.onClick.AddListener(() => { LobbyManager.Instance.ChangeGameMode(); });
    }

    private void Start()
    {
        LobbyManager.Instance.OnJoinedLobby += UpdateLobby_Event;
        LobbyManager.Instance.OnJoinedLobbyUpdate += UpdateLobby_Event;
        LobbyManager.Instance.OnLobbyGameModeChanged += UpdateLobby_Event;
        LobbyManager.Instance.OnLeftLobby += LobbyManager_OnLeftLobby;
        LobbyManager.Instance.OnKickedFromLobby += LobbyManager_OnLeftLobby;

        Hide();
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
        UpdateLobby(LobbyManager.Instance.GetJoinedLobby());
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
                LobbyManager.Instance.IsLobbyHost() &&
                player.Id != AuthenticationService.Instance.PlayerId // Don't allow kick self
            );

            lobbyPlayerSingleUI.UpdatePlayer(player);
        }

        bool isHost = LobbyManager.Instance.IsLobbyHost();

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

        changeGameModeButton.gameObject.SetActive(LobbyManager.Instance.IsLobbyHost());

        lobbyNameText.text = lobby.Name;
        playerCountText.text = lobby.Players.Count + "/" + lobby.MaxPlayers;
        gameModeText.text = lobby.Data[LobbyManager.KEY_GAME_MODE].Value;

        Show();
    }

    private void ClearLobby()
    {
        readyButton.interactable = true;
        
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