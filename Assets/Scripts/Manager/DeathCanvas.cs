using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using System;

public class DeathCanvas : MonoBehaviour
{
    public static DeathCanvas instance;
    public Button continueButton, returnButton, quitButton;
    PlayableDirector playable;
    // Start is called before the first frame update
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
    void Start()
    {
        playable = GetComponent<PlayableDirector>();
        continueButton.onClick.AddListener(() =>
        {
            PlayerControl.deathAction.Invoke(false);
            playable.Stop();
        });
        returnButton.onClick.AddListener(() =>
        {
            SceneAnima.instance.PlayAnima();
            SceneAnima.instance.PlayingCenterAction += NemuManager.instance.ReturnAction;
        });
        quitButton.onClick.AddListener(() =>
        {
            NemuManager.instance.ExitGame();
        });
    }
    private void OnDestroy()
    {
        SceneAnima.instance.PlayingCenterAction -= NemuManager.instance.ReturnAction;
    }
    public void PlayAnima()
    {
        PlayerControl.deathAction.Invoke(true);
        PlayerControl.canMove = false;
        playable.Play();
    }
}
