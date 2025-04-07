using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public static Timer instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public static void Register(float duration, Action callback)
    {
        instance.StartCoroutine(instance.RunTimer(duration, callback));
    }

    private System.Collections.IEnumerator RunTimer(float duration, Action callback)
    {
        yield return new WaitForSeconds(duration);
        callback?.Invoke();
    }
}