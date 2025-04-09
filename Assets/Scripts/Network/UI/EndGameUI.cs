using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameUI : MonoBehaviour
{
    [SerializeField, Header("References")] private TextMeshProUGUI winnerText;
    [SerializeField] private string menuSceneName = "Menu";

    public void OnReplayButton()
    {
        if (NetworkManager.Singleton.IsHost)
        {
            NetworkManager.Singleton.SceneManager.LoadScene("Game", LoadSceneMode.Single);
        }
    }

    public void UpdateWinnerText(string text)
    {
        if (winnerText != null)
        {
            winnerText.text = text;
        }
    }

    public void OnReadyButton()
    {
        if (NetworkManager.Singleton.LocalClientId != null)
        {
            GameManagerNetwork.instance.ResetGame();
            UIManagerNetwork.instance.ResetUI();
            GameManagerNetwork.instance.StartGame();
        }
    }
    
    public void OnQuitButton()
    {
        GameManagerNetwork.instance.ResetGame();

        GameManagerNetwork.instance.SignOutPlayer();

        UIManagerNetwork.instance.ResetUI();

        SceneManager.LoadScene(menuSceneName);
    }
}