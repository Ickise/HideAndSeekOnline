using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class AudioManagerNetwork : NetworkBehaviour
{
    public static AudioManagerNetwork instance;

    [SerializeField, Header("References")] private AudioSource mainAudioSource;
    [SerializeField] private AudioSource playOnceAudioSource;

    [SerializeField] private List<SoundData> soundDataList;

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
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void PlaySound(int index)
    {
        if (index < 0 || index >= soundDataList.Count)
        {
            Debug.LogWarning("Invalid SoundData index");
            return;
        }

        SoundData data = soundDataList[index];
        playOnceAudioSource.PlayOneShot(SetAudioParameters(data, playOnceAudioSource).AudioToPlay);
    }

    private void PlayRandomSound()
    {
        if (soundDataList.Count == 0)
        {
            Debug.LogWarning("SoundData list is empty");
            return;
        }

        int randomIndex = Random.Range(0, soundDataList.Count);
        PlaySound(randomIndex);
    }

    private void PlayMusic(int index, bool isLoop = false)
    {
        if (index < 0 || index >= soundDataList.Count)
        {
            Debug.LogWarning("Invalid SoundData index");
            return;
        }

        SoundData data = soundDataList[index];
        if (mainAudioSource.isPlaying && mainAudioSource.clip == data.AudioToPlay)
            return;

        mainAudioSource.clip = SetAudioParameters(data, mainAudioSource).AudioToPlay;
        mainAudioSource.Play();

        if (isLoop)
        {
            mainAudioSource.loop = true;
        }
    }

    private SoundData SetAudioParameters(SoundData soundData, AudioSource audioSource)
    {
        audioSource.volume = soundData.Volume;
        audioSource.pitch = soundData.GetPitch();
        audioSource.outputAudioMixerGroup = soundData.AudioMixerGroup;
        return soundData;
    }

    public void PlaySoundForAll(int soundIndex)
    {
        PlaySoundClientRpc(soundIndex);
    } 
    public void PlayMusicForAll(int soundIndex)
    {
        PlayMusicClientRpc(soundIndex);
    }

    [ClientRpc]
    private void PlaySoundClientRpc(int soundIndex)
    {
        PlaySound(soundIndex);
    }

    [ClientRpc]
    private void PlayMusicClientRpc(int soundIndex)
    {
        PlayMusic(soundIndex, true);
    }
}