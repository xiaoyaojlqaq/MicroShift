using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class DeathCanvas : MonoBehaviour
{
    public static DeathCanvas instance;
    public Button continueButton, returnButton, quitButton;
    PlayableDirector playable;
    public bool isOpen;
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
            isOpen = false;
            PlayerControl.deathAction.Invoke(false);
            playable.Stop();
        });
        returnButton.onClick.AddListener(() =>
        {
            isOpen = false;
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
        isOpen = false;
        SceneAnima.instance.PlayingCenterAction -= NemuManager.instance.ReturnAction;
    }
    public void PlayAnima()
    {
        isOpen = true;
        PlayerControl.deathAction.Invoke(true);
        PlayerControl.canMove = false;
        playable.Play();
    }
}
