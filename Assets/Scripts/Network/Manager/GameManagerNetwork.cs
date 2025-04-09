using System.Collections.Generic;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerNetwork : NetworkBehaviour, IUpdate
{
    public static GameManagerNetwork instance;

    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private NetworkManager networkManager;
    [SerializeField] private UIManagerNetwork uiManagerNetwork;
    [SerializeField] private GameObject playerPrefab;

    [SerializeField, Header("Settings")] private string sceneName = "Game";

    private List<PlayerNetwork> activePlayers = new List<PlayerNetwork>();
    private List<PlayerNetwork> players = new List<PlayerNetwork>();
    private HashSet<ulong> clientsLoaded = new HashSet<ulong>();
    private HashSet<ulong> readyPlayers = new HashSet<ulong>();

    private NetworkVariable<float> gameTimer = new NetworkVariable<float>(300f);

    private void Awake()
    {
        InitializeSingleton();
    }

    private void InitializeSingleton()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        UpdateManager.RegisterUpdate(this);
        inputReader.EnablePlayerInputs();
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterUpdate(this);
        inputReader.DisablePlayerInputs();
    }

    public void UnregisterPlayer(PlayerNetwork player)
    {
        if (activePlayers.Contains(player))
        {
            activePlayers.Remove(player);
            Debug.Log($"Player {player.OwnerClientId} unregistered. Active players: {activePlayers.Count}");
        }
    }

    public void CheckGameEnd()
    {
        Debug.Log("Checking game end conditions...");
        int hidersRemaining = 0;
        int seekersCount = 0;

        foreach (var player in activePlayers)
        {
            if (player.GetRole() == PlayerRole.Hider)
            {
                hidersRemaining++;
            }
            else if (player.GetRole() == PlayerRole.Seeker)
            {
                seekersCount++;
            }
        }

        if (hidersRemaining == 0)
        {
            EndGame(true);
        }
        else if (seekersCount == 0)
        {
            EndGame(false);
        }
    }

    public void StartGame()
    {
        if (IsHost)
        {
            clientsLoaded.Clear();

            ShowLoadingUIClientRpc();

            networkManager.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
            networkManager.SceneManager.OnLoadComplete += OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
    {
        Debug.Log($"Client {clientId} a chargé la scène {sceneName}");
        clientsLoaded.Add(clientId);

        if (AllClientsLoaded())
        {
            Debug.Log("Tous les clients ont chargé la scène, setup du jeu en cours...");
            ResetAndSetupGame();
        }
    }

    private void ResetAndSetupGame()
    {
        if (!IsServer) return;

        foreach (var player in players)
        {
            if (player != null)
            {
                Destroy(player.gameObject);
            }
        }

        players.Clear();
        activePlayers.Clear();

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            GameObject newPlayerObject = Instantiate(playerPrefab);
            PlayerNetwork newPlayer = newPlayerObject.GetComponent<PlayerNetwork>();

            newPlayerObject.GetComponent<NetworkObject>().SpawnAsPlayerObject(client.ClientId);

            players.Add(newPlayer);
            activePlayers.Add(newPlayer);
        }

        int seekerCount = Mathf.Max(1, players.Count / LobbyCreateUI.Instance.GetMaxPlayers());

        for (int i = 0; i < players.Count; i++)
        {
            PlayerRole role = i < seekerCount ? PlayerRole.Seeker : PlayerRole.Hider;
            players[i].SetRole(role);
        }

        gameTimer.Value = 300f;
        
        StartGameClientRpc();

        Debug.Log("Réinitialisation et configuration du jeu terminées");
    }

    public float GetTimer()
    {
        return gameTimer.Value;
    }

    private bool AllClientsLoaded()
    {
        foreach (var client in networkManager.ConnectedClientsList)
        {
            if (!clientsLoaded.Contains(client.ClientId))
                return false;
        }

        return true;
    }

    public void ResetGame()
    {
        if (NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsClient)
        {
            NetworkManager.Singleton.Shutdown();
        }

        players.Clear();
        activePlayers.Clear();
        clientsLoaded.Clear();
        readyPlayers.Clear();

        gameTimer.Value = 300f;

        Debug.Log("Game reset complete.");
    }

    public async void SignOutPlayer()
    {
        if (AuthenticationService.Instance.IsSignedIn)
        {
            InitializationOptions initializationOptions = new InitializationOptions();

            await UnityServices.InitializeAsync(initializationOptions);

            AuthenticationService.Instance.SignedOut += () => { Debug.Log("Signed out successfully."); };

            AuthenticationService.Instance.SignOut();
        }
    }

    private void EndGame(bool seekersWin)
    {
        Debug.Log(seekersWin ? "Seekers win!" : "Hiders win!");

        if (uiManagerNetwork != null)
        {
            string winnerMessage = seekersWin ? "Seekers Win!" : "Hiders Win!";
            uiManagerNetwork.UpdateWinnerTextClientRpc(winnerMessage);

            ShowEndGameUIClientRpc();
        }
    }

    [ClientRpc]
    private void ShowEndGameUIClientRpc()
    {
        if (uiManagerNetwork != null)
        {
            uiManagerNetwork.ShowEndGameUI();
        }
    }

    public void SetHostGame()
    {
        NetworkManager.Singleton.StartHost();
    }

    public void SetClientGame()
    {
        NetworkManager.Singleton.StartClient();
    }

    private void UpdateTimer()
    {
        if (IsServer && gameTimer.Value > 0)
        {
            gameTimer.Value -= Time.deltaTime;
            if (gameTimer.Value <= 0)
            {
                EndGame(false);
            }
        }
    }

    public void UpdateTick()
    {
        UpdateTimer();
    }


    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerReadyServerRpc(ulong clientId)
    {
        readyPlayers.Add(clientId);

        if (readyPlayers.Count == players.Count)
        {
            NetworkManager.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }

    [ClientRpc]
    private void ShowLoadingUIClientRpc()
    {
        if (uiManagerNetwork != null)
        {
            uiManagerNetwork.TransitionToLoading();
        }
    }

    [ClientRpc]
    private void StartGameClientRpc()
    {
        if (uiManagerNetwork != null)
        {
            uiManagerNetwork.TransitionToInGame();
        }
    }
}