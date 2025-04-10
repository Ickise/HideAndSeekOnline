using Unity.Netcode;
using UnityEngine;

public class UIManagerNetwork : MonoBehaviour
{
    public static UIManagerNetwork instance;

    [SerializeField, Header("References")] private GameObject loadingUI;

    [SerializeField] private GameObject endGameUIScreen;
    [SerializeField] private GameObject inGameUI;

    [SerializeField] private AbilityUI abilityUI;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private EndGameUI endGameUI;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            HideAll();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateAbilityUI(Sprite icon)
    {
        if (abilityUI != null)
        {
            abilityUI.SetIcon(icon);
        }
    }

    public void InitializeAbilityUI(IAbility ability)
    {
        if (abilityUI != null)
        {
            abilityUI.Initialize(ability);
        }
    }

    private void HideAll()
    {
        endGameUIScreen.SetActive(false);
        loadingUI.SetActive(false);
        inGameUI.SetActive(false);
    }

    private void SetActiveUI(GameObject activeUI)
    {
        endGameUIScreen.SetActive(activeUI == endGameUIScreen);
        loadingUI.SetActive(activeUI == loadingUI);
        inGameUI.SetActive(activeUI == inGameUI);
    }

    public void ShowEndGameUI()
    {
        SetActiveUI(endGameUIScreen);
    }

    public void ShowLoadingUI()
    {
        SetActiveUI(loadingUI);
    }

    public void ShowInGameUI()
    {
        SetActiveUI(inGameUI);
    }

    public void ResetUI()
    {
        HideAll();
    }

    public void InitializeHealthBar(PlayerHealth playerHealth)
    {
        healthBar.Initialize(playerHealth);
    }

    [ClientRpc]
    public void UpdateWinnerTextClientRpc(string text)
    {
        endGameUI.UpdateWinnerText(text);
    }
}