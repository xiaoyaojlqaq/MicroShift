using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class LastEndControl : MonoBehaviour
{
    public static LastEndControl instance;
    public PlayableDirector playableHappy;
    public PlayableDirector playableBad;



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
    public void PlayEnd(bool isHappyVa)
    {
        if (isHappyVa)
        {
            playableHappy.Play();
        }
        else
        {
            playableBad.Play();
        }
    }
}
