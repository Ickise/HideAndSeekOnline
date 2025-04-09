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
            GameManagerNetwork.instance.SetPlayerReadyServerRpc(NetworkManager.Singleton.LocalClientId);
            GameManagerNetwork.instance.StartGame();
        }
    }

    public void OnQuitButton()
    {
        if (NetworkManager.Singleton.IsHost)
        {
            NetworkManager.Singleton.SceneManager.LoadScene(menuSceneName, LoadSceneMode.Single);
            NetworkManager.Singleton.Shutdown();
        }
        else
        {
            NetworkManager.Singleton.Shutdown();
            SceneManager.LoadScene(menuSceneName);
        }
        UIManagerNetwork.instance.TransitionToMenu();
    }
}