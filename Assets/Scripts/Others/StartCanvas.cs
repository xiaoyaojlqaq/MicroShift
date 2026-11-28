using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartCanvas : MonoBehaviour
{

    public Button startButton;
    public Button settingButton;
    public Button quitButton;
    public Dropdown resolutionDropdown;
    public Toggle fullScreenToggle;
    public Dropdown languageDropDown;
    // Start is called before the first frame update
    void Start()
    {
        startButton.onClick.AddListener(NemuManager.instance.StartAction.Invoke);
        quitButton.onClick.AddListener(NemuManager.instance.QuitAction.Invoke);
        resolutionDropdown.onValueChanged.AddListener((int index) =>
        {
            switch (index)
            {
                case 0:
                    NemuManager.instance.SetResolutionAction(Resolution.R1920_1080);
                    break;
                case 1:
                    NemuManager.instance.SetResolutionAction(Resolution.R2560_1440);
                    break;
                case 2:
                    NemuManager.instance.SetResolutionAction(Resolution.R2560_1600);
                    break;

            }
        });
        fullScreenToggle.onValueChanged.AddListener((bool result) =>
        {
            NemuManager.instance.SetFullScreen(result);
        });
        languageDropDown.onValueChanged.AddListener((int index) =>
        {
            switch (index)
            {
                case 0:
                    NemuManager.instance.China();
                    break;
                case 1:
                    NemuManager.instance.English();
                    break;
            }
        });
    }
}
