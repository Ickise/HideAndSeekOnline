using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AuthenticateUI : MonoBehaviour
{
    [SerializeField, Header("References")] private Button authenticateButton;
    [SerializeField] private TextMeshProUGUI errorMessageText;
    [SerializeField] private GameObject errorMessageParent;

    private void Awake()
    {
        authenticateButton.onClick.AddListener(() =>
        {
            string playerName = EditPlayerName.Instance.GetPlayerName();

            if (!IsValidPlayerName(playerName))
            {
                ShowErrorMessage("Invalid name. Use only letters, numbers, spaces, '-', or '_'.");
                return;
            }

            LobbyManager.instance.Authenticate(playerName);
            Hide();
        });
    }

    private bool IsValidPlayerName(string playerName)
    {
        const string validNameRegex = @"^[a-zA-Z0-9 _-]{1,30}$";
        return !string.IsNullOrEmpty(playerName) && Regex.IsMatch(playerName, validNameRegex);
    }

    private void ShowErrorMessage(string message)
    {
        errorMessageText.text = message;
        errorMessageParent.SetActive(true);
    }

    private void Hide()
    {
        errorMessageParent.SetActive(false);
        gameObject.SetActive(false);
    }

    public void ValidatePlayerName()
    {
        string playerName = EditPlayerName.Instance.GetPlayerName();

        if (!IsValidPlayerName(playerName))
        {
            ShowErrorMessage("Invalid name. Please use only letters, numbers, spaces, '-', or '_'.");
        }
        else
        {
            errorMessageParent.SetActive(false);
        }
    }
}