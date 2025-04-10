using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour, IUpdate
{
    [SerializeField, Header("References")] private GameManagerNetwork gameManagerNetwork;
    [SerializeField] private TextMeshProUGUI timerText;

    private void OnEnable()
    {
        Subscribe();
    }

    private void Subscribe()
    {
        UpdateManager.RegisterUpdate(this);
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        UpdateManager.UnregisterUpdate(this);
    }

    public void UpdateTick()
    {
        UpdateTextUI();
    }

    private void UpdateTextUI()
    {
        if (gameManagerNetwork == null || timerText == null)
            return;

        float timeRemaining = gameManagerNetwork.GetTimer();

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}