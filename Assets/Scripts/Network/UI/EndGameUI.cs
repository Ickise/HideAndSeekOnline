using UnityEngine.SceneManagement;
using Unity.Netcode;
using UnityEngine;
using TMPro;

public class EndGameUI : MonoBehaviour
{
    [SerializeField, Header("References")] private TextMeshProUGUI winnerText;

    [SerializeField, Header("Settings")] private string menuSceneName = "Menu";

    private GameManagerNetwork gameManagerNetwork;
    private UIManagerNetwork uiManagerNetwork;

    private void Start()
    {
        InitializeManagers();
    }

    private void InitializeManagers()
    {
        gameManagerNetwork = GameManagerNetwork.instance;
        uiManagerNetwork = UIManagerNetwork.instance;
    }

    public void HandleReplayButton()
    {
        if (!NetworkManager.Singleton.IsHost) return;

        ResetGameUI();
        gameManagerNetwork.StartGame();
    }

    public void UpdateWinnerText(string text)
    {
        if (winnerText == null) return;

        winnerText.text = text;
    }

    public void HandleQuitButton()
    {
        gameManagerNetwork.ResetGameState();
        ResetGameUI();
        LoadMenuScene();
    }

    private void ResetGameUI()
    {
        uiManagerNetwork.ResetUI();
    }

    private void LoadMenuScene()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}