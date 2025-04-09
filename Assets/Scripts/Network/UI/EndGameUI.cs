using UnityEngine.SceneManagement;
using Unity.Netcode;
using UnityEngine;
using TMPro;

public class EndGameUI : MonoBehaviour
{
    [SerializeField, Header("References")] private TextMeshProUGUI winnerText;

    [SerializeField, Header("Settings")] private string menuSceneName = "Menu";
    [SerializeField] private string gameSceneName = "Game";

    private GameManagerNetwork gameManagerNetwork;
    private UIManagerNetwork uiManagerNetwork;

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        gameManagerNetwork = GameManagerNetwork.instance;
        uiManagerNetwork = UIManagerNetwork.instance;
    }

    public void OnReplayButton()
    {
        if (!NetworkManager.Singleton.IsHost) return;

        uiManagerNetwork.ResetUI();
        gameManagerNetwork.StartGame();
    }

    public void UpdateWinnerText(string text)
    {
        if (winnerText != null)
        {
            winnerText.text = text;
        }
    }

    public void OnQuitButton()
    {
        gameManagerNetwork.ResetGame();

        gameManagerNetwork.SignOutPlayer();

        uiManagerNetwork.ResetUI();

        SceneManager.LoadScene(menuSceneName);
    }
}