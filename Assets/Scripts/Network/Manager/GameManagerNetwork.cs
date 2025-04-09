using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerNetwork : NetworkBehaviour, IUpdate
{
    public static GameManagerNetwork instance;

    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private NetworkManager networkManager;
    [SerializeField] private UIManagerNetwork uiManagerNetwork;
    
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
    

    public void RegisterPlayer(PlayerNetwork player)
    {
        players.Add(player);
        activePlayers.Add(player);
        Debug.Log($"Player {player.OwnerClientId} registered. Total players: {players.Count}");
        player.ForceApplyClassServerRpc();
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
            EndGame(true); // Les Seekers gagnent
        }
        else if (seekersCount == 0)
        {
            EndGame(false); // Les Hiders gagnent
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

    public float GetTimer()
    {
        return gameTimer.Value;
    }
    
    private void OnSceneLoaded(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
    {
        Debug.Log($"Client {clientId} a chargé la scène {sceneName}");
        clientsLoaded.Add(clientId);

        if (AllClientsLoaded())
        {
            Debug.Log("Tous les clients ont chargé la scène, setup du jeu en cours...");
            SetupGame();
        }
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

    private void SetupGame()
    {
        if (IsServer)
        {
            StartGameClientRpc();
        }

        int seekerCount = Mathf.Max(1, players.Count / LobbyCreateUI.Instance.GetMaxPlayers());

        PlayerRole[] playerRoles = new PlayerRole[players.Count];

        for (int i = 0; i < players.Count; i++)
        {
            PlayerRole role = i < seekerCount ? PlayerRole.Seeker : PlayerRole.Hider;
            players[i].SetRole(role);
            playerRoles[i] = role;
        }

        gameTimer.Value = 300f;

        Debug.Log("SetupGame terminé, positions définies manuellement.");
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