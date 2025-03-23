using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GameManagerNetwork : NetworkBehaviour
{
    public static GameManagerNetwork instance;
 
    [SerializeField, Header("References")] private InputReader inputReader;
  
    private List<PlayerNetwork> players = new List<PlayerNetwork>();

    private NetworkVariable<int> playersReady = new NetworkVariable<int>(0);
    private HashSet<ulong> readyPlayers = new HashSet<ulong>();

    private NetworkVariable<float> gameTimer = new NetworkVariable<float>(300f);
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void OnEnable()
    {
        inputReader.EnablePlayerInputs();
    }

    private void OnDisable()
    {
        inputReader.DisablePlayerInputs();
    }
    
    private void Update()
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

    public void RegisterPlayer(PlayerNetwork player)
    {
        if (IsServer)
        {
            players.Add(player);
        }
    }

    // Il faut mettre cette fonction sur un bouton pour que le joueur puisse cliquer dessus.
    public void PlayerReady(ulong playerId)
    {
        if (IsServer)
        {
            if (readyPlayers.Contains(playerId))
            {
                readyPlayers.Remove(playerId);
                playersReady.Value--;
            }
            else
            {
                readyPlayers.Add(playerId);
                playersReady.Value++;
            }

            if (playersReady.Value == players.Count)
            {
                StartGame();
            }
        }
    }

    private void StartGame()
    {
        int seekerCount = Mathf.Max(1, players.Count / 4); // 1 Seeker/3 Hiders.
        List<PlayerNetwork> shuffledPlayers = new List<PlayerNetwork>(players);
        shuffledPlayers.Shuffle();

        for (int i = 0; i < shuffledPlayers.Count; i++)
        {
            PlayerRole role = i < seekerCount ? PlayerRole.Seeker : PlayerRole.Hider;
            shuffledPlayers[i].SetRole(role);
        }
        
        gameTimer.Value = 300f;
    }
    
    public void CheckGameEnd() // Appeler cette fonction à chaque fois qu'un joueur se fait capturer par les Seekers pour vérifier si les Hiders ont gagné. 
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
}