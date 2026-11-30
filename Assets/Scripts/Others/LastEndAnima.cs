using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Playables;
using UnityEngine.UI;

public class LastEndAnima : MonoBehaviour
{
    public Text text;

    //public LocalizationSettings stringTable;
    public void ShowHappy()
    {

        string content = LocalizationSettings.StringDatabase.GetTableEntry("LastEnd", "happy1").Entry.GetLocalizedString();
        string content2 = LocalizationSettings.StringDatabase.GetTableEntry("LastEnd", "happy2").Entry.GetLocalizedString();
        text.DOText(content, content.Length * 0.1f).OnComplete(() =>
        {
            text.text = null;
            text.DOText(content2, content.Length * 0.1f).SetDelay(1);
        });

    }

    public void ShowBad()
    {

        string content = LocalizationSettings.StringDatabase.GetTableEntry("LastEnd", "bad1").Entry.GetLocalizedString();
        string content2 = LocalizationSettings.StringDatabase.GetTableEntry("LastEnd", "bad2").Entry.GetLocalizedString();
        text.DOText(content, content.Length * 0.1f).OnComplete(() =>
        {
            text.text = null;
            text.DOText(content2, content.Length * 0.1f).SetDelay(1);
        });

    }

    public void EndAnima()
    {
        SceneAnima.instance.PlayAnima();
        SceneAnima.instance.PlayingCenterAction += NemuManager.instance.ReturnAction;
    }
}
