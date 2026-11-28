using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Components;

public class CurrActionCanvas : MonoBehaviour
{
    public static CurrActionCanvas instance;
    public static LocalizeStringEvent localize;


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
        localize = GetComponent<LocalizeStringEvent>();
        localize.SetTable("CommonTable");
    }
}
