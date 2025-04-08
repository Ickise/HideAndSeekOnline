using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CountDown : MonoBehaviour
{
    public Animation hideAlert;
    [Header("Number")]
    public Image Number;
    public List<Sprite> numberSprites = new List<Sprite>();
    [Header("Sound")]
    private AudioSource hideAudioSource;
    void Start()
    {
        hideAudioSource = GetComponent<AudioSource>();
        StartCoroutine(StartCountDown());  
    }

    IEnumerator StartCountDown()
    {
        yield return new WaitForSeconds(0.5f);
        hideAlert.Play();
        hideAudioSource.Play();
        yield return new WaitForSeconds(1.5f);
        hideAlert.gameObject.SetActive(false);
        Number.gameObject.SetActive(true);
        for(int i = numberSprites.Count - 1; i >= 0; i--)
        {
            Number.sprite = numberSprites[i];
            yield return new WaitForSeconds(1);
        }
        //ici on a fini le compte à rebours (qui n'est pas mon script)
        gameObject.SetActive(false);
    }
}
