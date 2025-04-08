using System.Collections.Generic;
using System.Linq;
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
    [SerializeField] private List<Vector3> spawnPoints;

    private List<PlayerNetwork> players = new List<PlayerNetwork>();
    private HashSet<ulong> clientsLoaded = new HashSet<ulong>();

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
            Debug.LogError("Instance déjà existante");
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

    public void RegisterPlayer(PlayerNetwork player)
    {
        players.Add(player);
        Debug.Log($"Player {player.OwnerClientId} registered. Total players: {players.Count}");
        player.ForceApplyClassServerRpc();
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
        List<PlayerNetwork> shuffledPlayers = new List<PlayerNetwork>(players);
        List<Vector3> availableSpawnPoints = new List<Vector3>(spawnPoints);

        shuffledPlayers.Shuffle();

        PlayerRole[] roles = new PlayerRole[shuffledPlayers.Count];
        for (int i = 0; i < shuffledPlayers.Count; i++)
        {
            PlayerRole role = i < seekerCount ? PlayerRole.Seeker : PlayerRole.Hider;
            shuffledPlayers[i].SetRole(role);
            roles[i] = role;

            Vector3 spawnPoint = availableSpawnPoints[Random.Range(0, availableSpawnPoints.Count)];
            availableSpawnPoints.Remove(spawnPoint);

            shuffledPlayers[i].transform.position = spawnPoint;
        }

        Vector3[] positions = shuffledPlayers.Select(p => p.transform.position).ToArray();
        SyncPlayerPositionsClientRpc(positions);

        SyncPlayerAppearancesClientRpc(roles);

        gameTimer.Value = 300f;

        Debug.Log("SetupGame terminé, le jeu commence");
    }

    [ClientRpc]
    private void SyncPlayerPositionsClientRpc(Vector3[] positions)
    {
        for (int i = 0; i < players.Count; i++)
        {
            players[i].transform.position = positions[i];
        }
    }

    [ClientRpc]
    private void SyncPlayerAppearancesClientRpc(PlayerRole[] roles)
    {
        for (int i = 0; i < players.Count; i++)
        {
            players[i].SetRole(roles[i]);
            players[i].InitializeAppearance();
        }
    }

    public void CheckGameEnd()
    {
        int hidersRemaining = 0;
        int seekersCount = 0;

        foreach (var player in players)
        {
            if (player.GetRole() == PlayerRole.Hider)
                hidersRemaining++;
            else
                seekersCount++;
        }

        if (hidersRemaining == 0)
        {
            EndGame(true);
        }
    }

    private void EndGame(bool seekersWin)
    {
        Debug.Log(seekersWin ? "Seekers win!" : "Hiders win!");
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