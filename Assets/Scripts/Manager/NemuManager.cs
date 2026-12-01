using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

public class NemuManager : MonoBehaviour
{

    public static NemuManager instance;
    public bool isPause;
    public bool isFullScreen;
    public Resolution currResolution;
    public Action StartAction;
    public Action SettingAction;
    public Action PauseAction;
    public Action QuitAction;
    public Action<Resolution> SetResolutionAction;
    public Action ReturnAction;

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
        StartAction = StartGame;
        PauseAction = Pause;
        QuitAction = ExitGame;
        SetResolutionAction = SetResolution;
        ReturnAction = Return;
        isFullScreen = true;
    }

    public void StartGame()
    {
        SceneAnima.instance.PlayAnima();
        SceneAnima.instance.PlayingCenterAction += LoadStartScene;
    }
    void LoadStartScene()
    {
        SceneManager.LoadScene(1);
        SceneAnima.instance.PlayingCenterAction -= LoadStartScene;
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        if (EditorApplication.isPlaying)
        {
            EditorApplication.ExitPlaymode();
        }
#else
        Application.Quit();
#endif

    }

    public void Return()
    {
        SceneManager.LoadScene(0);
        DontDestoryOB.instance.DestoryAll();
    }
    public void Pause()
    {
        isPause = !isPause;
        if (isPause) Time.timeScale = 0;
        else Time.timeScale = 1;
    }


    public void China()
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[0];
    }

    public void English()
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[1];
    }


    public void SetResolution(Resolution resolution)
    {
        switch (resolution)
        {
            case Resolution.R1920_1080:
                currResolution = Resolution.R1920_1080;
                Screen.SetResolution(1920, 1080, isFullScreen);
                break;

            case Resolution.R2560_1440:
                currResolution = Resolution.R2560_1440;
                Screen.SetResolution(2560, 1440, isFullScreen);
                break;

            case Resolution.R2560_1600:
                currResolution = Resolution.R2560_1600;
                Screen.SetResolution(2560, 1600, isFullScreen);
                break;
        }
    }

    public void SetFullScreen(bool isFull)
    {
        isFullScreen = isFull;
        SetResolution(currResolution);
    }

}
public enum Resolution
{
    R2560_1600,
    R1920_1080,
    R2560_1440,
}
