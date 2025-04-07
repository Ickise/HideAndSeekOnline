using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerNetwork : NetworkBehaviour, IUpdate
{
    public static GameManagerNetwork instance;

    [SerializeField, Header("References")] private InputReader inputReader;

    private List<PlayerNetwork> players = new List<PlayerNetwork>();
    private HashSet<ulong> clientsLoaded = new HashSet<ulong>();

    private NetworkVariable<float> gameTimer = new NetworkVariable<float>(300f);

    [SerializeField] private NetworkManager networkManager;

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
            Debug.LogError("wtf pas d'instance");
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
            networkManager.SceneManager.LoadScene("Game", LoadSceneMode.Single);
            networkManager.SceneManager.OnLoadComplete += OnSceneLoaded;
        }
    }

    public float GetTimer()
    {
        return gameTimer.Value;
    }

    public void RegisterPlayer(PlayerNetwork player)
    {
        if (IsServer)
        {
            players.Add(player);
            player.ForceApplyClassServerRpc();
        }
    }

    private void OnSceneLoaded(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
    {
        Debug.Log($"Client {clientId} a chargé la scène {sceneName}");
        clientsLoaded.Add(clientId);

        if (AllClientsLoaded())
        {
            Debug.Log("Tous les clients ont chargé la scène. Setup du game !");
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
        int seekerCount = Mathf.Max(1, players.Count / 4); // 1 Seeker/3 Hiders.
        List<PlayerNetwork> shuffledPlayers = new List<PlayerNetwork>(players);
        shuffledPlayers.Shuffle();

        for (int i = 0; i < shuffledPlayers.Count; i++)
        {
            PlayerRole role = i < seekerCount ? PlayerRole.Seeker : PlayerRole.Hider;
            shuffledPlayers[i].SetRole(role);
            shuffledPlayers[i].UpdateAppearance();
        }

        gameTimer.Value = 300f;
        Debug.Log("SetupGame terminé. Le jeu commence");
    }

    public void
        CheckGameEnd() // Appeler cette fonction à chaque fois qu'un joueur se fait capturer par les Seekers pour vérifier si les Hiders ont gagné. 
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
        if (seekersWin)
        {
            Debug.Log("Seekers win!");
        }
        else
        {
            Debug.Log("Hiders win!");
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
}