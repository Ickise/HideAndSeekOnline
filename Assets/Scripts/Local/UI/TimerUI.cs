using System;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameManagerNetwork gameManager;

    private void Start()
    {
        gameManager = GameManagerNetwork.instance;
    }

    private void Update()
    {
        if (gameManager == null || timerText == null)
            return;

        float timeRemaining = gameManager.GetTimer();

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}