using System;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour, IUpdate
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameManagerNetwork gameManager;

    private void OnEnable()
    {
        UpdateManager.RegisterUpdate(this);
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterUpdate(this);
    }

    private void Start()
    {
        gameManager = GameManagerNetwork.instance;
    }

    public void UpdateTick()
    {
        UpdateTextUI();
    }

    private void UpdateTextUI()
    {
        if (gameManager == null || timerText == null)
            return;

        float timeRemaining = gameManager.GetTimer();

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}