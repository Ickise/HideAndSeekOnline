using System.Linq;
using UnityEngine;
using System;
using TMPro;

public class ConsoleUI : MonoBehaviour
{
    [SerializeField, Header("References")] private TextMeshProUGUI text;

    [SerializeField, Header("Settings")] private int maxLineCount = 10;

    private string myLog;
    private int lineCount;

    private void OnEnable()
    {
        Application.logMessageReceived += Log;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= Log;
    }

    private void Log(string logString, string stackTrace, LogType type)
    {
        switch (type)
        {
            case LogType.Assert:
                logString = "<color=white>" + logString + "</color>";
                break;
            case LogType.Log:
                logString = "<color=white>" + logString + "</color>";
                break;
            case LogType.Warning:
                logString = "<color=yellow>" + logString + "</color>";
                break;
            case LogType.Exception:
                logString = "<color=red>" + logString + "</color>";
                break;
            case LogType.Error:
                logString = "<color=red>" + logString + "</color>";
                break;
        }

        myLog = myLog + "\n" + logString;
        lineCount++;

        if (lineCount > maxLineCount)
        {
            lineCount--;
            myLog = DeleteLines(myLog, 1);
        }

        text.text = myLog;
    }

    private string DeleteLines(string message, int linesToRemove)
    {
        return message.Split(Environment.NewLine.ToCharArray(), linesToRemove + 1).Skip(linesToRemove).FirstOrDefault();
    }
}