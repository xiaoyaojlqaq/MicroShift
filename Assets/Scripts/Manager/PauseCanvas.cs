using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.UI;
public class PauseCanvas : MonoBehaviour
{
    public static PauseCanvas instance;
    public Button continueButton, returnButton, quitButton;
    bool isOpen;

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
        InputManager.Instance.EscPerformed += Show;


        continueButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
        });
        returnButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
            SceneAnima.instance.PlayAnima();
            SceneAnima.instance.PlayingCenterAction += NemuManager.instance.ReturnAction;
        });
        quitButton.onClick.AddListener(() =>
        {
            Time.timeScale = 1;
            NemuManager.instance.ExitGame();
        });
    }
    private void OnDestroy()
    {
        InputManager.Instance.EscPerformed -= Show;
        Time.timeScale = 1;

    }


    void Show(InputAction.CallbackContext callbackContext)
    {
        if(DeathCanvas.instance.isOpen) return;
        AudioManager.instance.PlayAudio(AudioClipType.OpenNemu);
        isOpen = !isOpen;
        if (isOpen) Time.timeScale = 0;
        else Time.timeScale = 1;
        transform.GetChild(0).gameObject.SetActive(isOpen);
    }
}
