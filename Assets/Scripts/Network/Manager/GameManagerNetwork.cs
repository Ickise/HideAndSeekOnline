using Unity.Services.Authentication;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GameManagerNetwork : NetworkBehaviour, IUpdate
{
    public static GameManagerNetwork instance;

    [SerializeField, Header("References")] private InputReader inputReader;
    [SerializeField] private NetworkManager networkManager;
    [SerializeField] private UIManagerNetwork uiManagerNetwork;
    [SerializeField] private MouseManager mouseManager;

    [SerializeField] private GameObject playerPrefab;

    [SerializeField, Header("Settings")] private string sceneName = "Game";

    [SerializeField] private List<Vector3> spawnPositions = new List<Vector3>
    {
        new Vector3(-12f, -13.5f, -13f),
        new Vector3(7.5f, -13.5f, -13f),
        new Vector3(-7.5f, -13.5f, 10.5f),
        new Vector3(-12f, -13.5f, 10.5f),
    };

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
        Subscribe();
    }

    private void Subscribe()
    {
        UpdateManager.RegisterUpdate(this);
        inputReader.EnablePlayerInputs();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        UpdateManager.UnregisterUpdate(this);
        inputReader.DisablePlayerInputs();
    }

    public void UpdateTick()
    {
        UpdateTimer();
    }

    private void UpdateTimer()
    {
        if (!IsServer) return;

        if (gameTimer.Value > 0)
        {
            gameTimer.Value -= Time.deltaTime;

            if (gameTimer.Value <= 0)
            {
                EndGame(false);
            }
        }
    }

    public void UnregisterPlayer(PlayerNetwork player)
    {
        if (activePlayers.Contains(player))
        {
            activePlayers.Remove(player);
        }
    }

    public void CheckGameEnd()
    {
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
        if (!IsHost) return;

        clientsLoaded.Clear();

        ShowLoadingUIClientRpc();

        networkManager.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        networkManager.SceneManager.OnLoadComplete += OnSceneLoaded;
    }

    private void OnSceneLoaded(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
    {
        clientsLoaded.Add(clientId);

        if (AllClientsLoaded())
        {
            ResetAndSetupGame();
        }
    }

    private void ResetAndSetupGame()
    {
        if (!IsServer) return;

        DestroyExistingPlayers();
        SpawnNewPlayers();
        AssignPlayerRoles();

        StartGameClientRpc();
        gameTimer.Value = 300f;
    }

    private void DestroyExistingPlayers()
    {
        foreach (var player in players)
        {
            if (player != null)
            {
                Destroy(player.gameObject);
            }
        }

        players.Clear();
        activePlayers.Clear();
    }

    private void SpawnNewPlayers()
    {
        List<Vector3> availablePositions = new List<Vector3>(spawnPositions);

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (availablePositions.Count == 0)
            {
                Debug.LogError("Not enough spawn positions for all players!");
                return;
            }

            int randomIndex = Random.Range(0, availablePositions.Count);
            Vector3 spawnPosition = availablePositions[randomIndex];
            availablePositions.RemoveAt(randomIndex);

            GameObject newPlayerObject = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            PlayerNetwork newPlayer = newPlayerObject.GetComponent<PlayerNetwork>();

            newPlayerObject.GetComponent<NetworkObject>().SpawnAsPlayerObject(client.ClientId);

            players.Add(newPlayer);
            activePlayers.Add(newPlayer);
        }
    }

    private void AssignPlayerRoles()
    {
        Utils.ShufflePlayers(players);

        int totalPlayers = players.Count;
        int seekersCount = Mathf.Clamp((totalPlayers - 1) / 5 + 1, 1, totalPlayers - 1);

        for (int i = 0; i < seekersCount; i++)
        {
            players[i].SetRole(PlayerRole.Seeker);
        }

        for (int i = seekersCount; i < players.Count; i++)
        {
            players[i].SetRole(PlayerRole.Hider);
        }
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

    private void ResetGame()
    {
        if (NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsClient)
        {
            NetworkManager.Singleton.Shutdown();
        }

        players.Clear();
        activePlayers.Clear();
        clientsLoaded.Clear();
        readyPlayers.Clear();
    }

    private void SignOutPlayer()
    {
        AuthenticationService.Instance.SignedOut += () => { Debug.Log("Signed out successfully"); };

        AuthenticationService.Instance.SignOut();
    }

    public void ResetGameState()
    {
        ResetGame();
        SignOutPlayer();
    }

    private void EndGame(bool seekersWin)
    {
        Debug.Log(seekersWin ? "Seekers win!" : "Hiders win!");

        if (uiManagerNetwork != null)
        {
            string winnerMessage = seekersWin ? "Seekers Win!" : "Hiders Win!";
            UpdateWinnerTextForAllClientRpc(winnerMessage);

            ShowEndGameUIClientRpc();
        }

        EnableCursorForAllPlayersClientRpc();
    }

    [ClientRpc]
    private void UpdateWinnerTextForAllClientRpc(string winnerMessage)
    {
        if (uiManagerNetwork != null)
        {
            uiManagerNetwork.UpdateWinnerTextClientRpc(winnerMessage);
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

    [ClientRpc]
    private void ShowLoadingUIClientRpc()
    {
        if (uiManagerNetwork != null)
        {
            uiManagerNetwork.ShowLoadingUI();
        }
    }

    [ClientRpc]
    private void StartGameClientRpc()
    {
        if (uiManagerNetwork != null)
        {
            uiManagerNetwork.ShowInGameUI();
        }
    }

    [ClientRpc]
    private void EnableCursorForAllPlayersClientRpc()
    {
        mouseManager.EnableCursor();
    }
}