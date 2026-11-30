using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class CurrActionCanvas : MonoBehaviour
{
    public static CurrActionCanvas instance;
    public static LocalizeStringEvent localize;
    public static Text text;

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
    private void OnEnable()
    {
        text = GetComponentInChildren<Text>();
        localize = GetComponent<LocalizeStringEvent>();
        localize.SetTable("CommonTable");
    }
}
