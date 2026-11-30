using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;




public class AudioConst
{
    public const string masterVName = "MasterV";
    public const string playerVName = "PlayerV";
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioMixer audioMixer;


    [Header("PlayerAudio")]
    private AudioSource playerAudio;
    public AudioSource PlayerAudio => playerAudio;
    public AudioMixerGroup playerMixerGroup;
    public AudioClip runClip;
    public AudioClip jumpClip;

    [Header("UI")]
    public AudioSource UIAudio;
    public AudioClip clickClip;
    public AudioClip nemuClip;
    public AudioClip shifftClip;

    private void Awake()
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
    // Start is called before the first frame update
    void Start()
    {
        if (playerAudio == null)
        {
            playerAudio = gameObject.AddComponent<AudioSource>();
            playerAudio.outputAudioMixerGroup = playerMixerGroup;
            playerAudio.playOnAwake = false;
            playerAudio.loop = true;
        }
    }
    public void SetVolume(string name, float volume)
    {
        audioMixer.SetFloat(name, volume);
    }
    public void PlayAudio(AudioClipType audioClipType)
    {
        if (audioClipType == AudioClipType.PlayerNone)
        {
            playerAudio.clip = null;
            playerAudio.Stop();
        }

        if (audioClipType == AudioClipType.PlayerRun && Time.timeScale == 1)
        {
            if (!playerAudio.clip == jumpClip || (playerAudio.clip == jumpClip && !playerAudio.isPlaying))
            {
                playerAudio.clip = runClip;
                playerAudio.Play();
            }
        }

        if (audioClipType == AudioClipType.PlayerJump && Time.timeScale == 1)
        {
            playerAudio.PlayOneShot(jumpClip);
        }

        if (audioClipType == AudioClipType.ButtonClick)
        {
            UIAudio.PlayOneShot(clickClip);
        }

        if (audioClipType == AudioClipType.OpenNemu)
        {
            UIAudio.PlayOneShot(nemuClip);
        }
        if (audioClipType == AudioClipType.Shift)
        {
            UIAudio.PlayOneShot(shifftClip);
        }
    }
}
public enum AudioClipType
{
    PlayerNone,
    PlayerRun,
    PlayerJump,
    ButtonClick,
    OpenNemu,
    Shift,
}