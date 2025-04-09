using Unity.Netcode;
using UnityEngine;

public class UIManagerNetwork : MonoBehaviour
{
    public static UIManagerNetwork instance;

    [Header("References")] [SerializeField]
    private GameObject loadingUI;

    [SerializeField] private GameObject inGameUI;
    [SerializeField] private GameObject endGameUIScreen;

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

    public void ShowEndGameUI()
    {
        endGameUIScreen.SetActive(true);
        loadingUI.SetActive(false);
        inGameUI.SetActive(false);
    }

    public void ShowLoadingUI()
    {
        loadingUI.SetActive(true);
        inGameUI.SetActive(false);
        endGameUIScreen.SetActive(false);
    }

    public void ShowInGameUI()
    {
        inGameUI.SetActive(true);
        loadingUI.SetActive(false);
        endGameUIScreen.SetActive(false);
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