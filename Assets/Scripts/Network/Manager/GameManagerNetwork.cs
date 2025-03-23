using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GameManagerNetwork : NetworkBehaviour
{
    public static GameManagerNetwork instance;
    [SerializeField] private InputReader inputReader;

    private List<PlayerNetwork> players = new List<PlayerNetwork>();

    private NetworkVariable<int> playersReady = new NetworkVariable<int>(0);
    private HashSet<ulong> readyPlayers = new HashSet<ulong>();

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
        int seekerCount = Mathf.Max(1, players.Count / 4); // 1 Seeker for 3 Hiders
        List<PlayerNetwork> shuffledPlayers = new List<PlayerNetwork>(players);
        shuffledPlayers.Shuffle();

        for (int i = 0; i < shuffledPlayers.Count; i++)
        {
            PlayerRole role = i < seekerCount ? PlayerRole.Seeker : PlayerRole.Hider;
            shuffledPlayers[i].SetRole(role);
        }
    }
}