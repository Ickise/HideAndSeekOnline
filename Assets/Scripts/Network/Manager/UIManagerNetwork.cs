using Unity.Netcode;
using UnityEngine;

public class UIManagerNetwork : MonoBehaviour
{
    public static UIManagerNetwork instance;

    [Header("References")] [SerializeField]
    private GameObject loadingUI;

    [SerializeField] private GameObject inGameUI;
    [SerializeField] private AbilityUI abilityUI;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private GameObject endGameUIScreen;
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
        loadingUI.SetActive(false);
        inGameUI.SetActive(false);
        endGameUIScreen.SetActive(false);
    }

    public void ShowEndGameUI()
    {
        if (endGameUI != null)
        {
            inGameUI.SetActive(false);
            endGameUIScreen.SetActive(true);
        }
    }

    public void TransitionToLoading()
    {
        loadingUI.SetActive(true);
        inGameUI.SetActive(false);
    }

    public void TransitionToInGame()
    {
        loadingUI.SetActive(false);
        inGameUI.SetActive(true);
    }
    
    public void TransitionToMenu()
    {
        loadingUI.SetActive(false);
        endGameUIScreen.SetActive(false);
        inGameUI.SetActive(true);
    }

    public void InitializeHealthBar(PlayerHealth playerHealth)
    {
        if (healthBar != null)
        {
            healthBar.Initialize(playerHealth);
        }
    }

    [ClientRpc]
    public void UpdateWinnerTextClientRpc(string text)
    {
        endGameUI.UpdateWinnerText(text);
    }
}