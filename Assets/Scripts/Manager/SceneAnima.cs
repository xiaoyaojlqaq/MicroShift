using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class SceneAnima : MonoBehaviour
{
    public static SceneAnima instance;
    PlayableDirector playable;
    private bool isPlaying;
    public bool IsPlaying => isPlaying;

    public Action PlayingCenterAction;
    public Action PlayingEndAction;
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
        playable = GetComponent<PlayableDirector>();
    }
    public void PlayingCenter()
    {
        PlayingCenterAction?.Invoke();
    }
    public void PlayingEnd()
    {
        PlayingEndAction?.Invoke();
        PlayingCenterAction = null;
        PlayingEndAction = null;
    }
    public void PlayAnima()
    {
        playable.Play();
    }
}
