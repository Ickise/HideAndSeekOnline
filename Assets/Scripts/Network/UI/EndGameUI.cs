using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameUI : MonoBehaviour
{
    [SerializeField, Header("References")] private TextMeshProUGUI winnerText;
    
    [SerializeField, Header("Settings")] private string menuSceneName = "Menu";
    [SerializeField] private string gameSceneName = "Game";

    public void OnReplayButton()
    {
        if (!NetworkManager.Singleton.IsHost) return;
        
        UIManagerNetwork.instance.ResetUI();
        GameManagerNetwork.instance.StartGame();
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
        GameManagerNetwork.instance.ResetGame();
        
        GameManagerNetwork.instance.SignOutPlayer();

        UIManagerNetwork.instance.ResetUI();

        SceneManager.LoadScene(menuSceneName);
    }
}