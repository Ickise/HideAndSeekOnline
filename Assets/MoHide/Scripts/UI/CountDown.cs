using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class CountDown : NetworkBehaviour
{
    [SerializeField] private Animation hideAlert;
    [SerializeField, Header("Number")] private Image numberImage;
    [SerializeField] private List<Sprite> numberSprites = new List<Sprite>();
    [SerializeField, Header("Sound")] private AudioSource hideAudioSource;

    private NetworkVariable<int> countdownValue = new NetworkVariable<int>(
        10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server
    );

    private void OnEnable()
    {
        countdownValue.OnValueChanged += OnCountdownValueChanged;
    }

    private void OnDisable()
    {
        countdownValue.OnValueChanged -= OnCountdownValueChanged;
    }

    private void Start()
    {
        if (IsServer)
        {
            StartCountdown();
        }
    }

    private void StartCountdown()
    {
        if (!IsServer) return;

        StartCoroutine(StartCountdownServer());
    }

    private IEnumerator StartCountdownServer()
    {
        yield return new WaitForSeconds(0.5f);
        hideAlert.Play();
        hideAudioSource.Play();

        yield return new WaitForSeconds(1.5f);

        hideAlert.gameObject.SetActive(false);
        numberImage.gameObject.SetActive(true);

        for (int i = countdownValue.Value; i >= 0; i--)
        {
            countdownValue.Value = i;
            yield return new WaitForSeconds(1f);
        }

        countdownValue.Value = -1;
    }


    private void OnCountdownValueChanged(int previousValue, int newValue)
    {
        if (newValue >= 0 && newValue < numberSprites.Count)
        {
            numberImage.sprite = numberSprites[newValue];
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
