using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager intance;
    public GameObject chooseCanvas;
    public int index;
    public bool isInitLocatization;
    public int chooseNumb;
    public StringTable resultTable;

    Action buttonAction;
    bool isFinshCurrDialogue;
    private void Awake()
    {
        if (intance == null)
        {
            intance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        isFinshCurrDialogue = true;
    }

    public void SetChooseNum(int num)
    {
        chooseNumb = num;
        buttonAction();
    }

    public void InitLocatization(string tableName, PlayerControl playerControl, NPCControl nPCControl)
    {
        Debug.Log("InitLocatization");
        chooseNumb = 0;
        index = 0;
        resultTable = LocalizationSettings.StringDatabase.GetTable(tableName);
        if (!resultTable)
        {
            Debug.Log("not found table");
            return;
        }
        PlayerControl.canMove = false;
        playerControl.stringEvent.SetTable(tableName);
        nPCControl.stringEvent.SetTable(tableName);
    }
    
    public void DialogueShow(DialogueInfo dialogueInfo, PlayerControl playerControl, NPCControl nPCControl)
    {
        if (!isInitLocatization)
        {
            isInitLocatization = true;
            InitLocatization(dialogueInfo.tableName, playerControl, nPCControl);
        }
        if (!isFinshCurrDialogue) return;
        isFinshCurrDialogue = false;
        if (resultTable.GetEntry("player" + index.ToString()) != null)
        {
            Debug.Log("player dialogue");
            playerControl.DialogueImage.SetActive(true);
            nPCControl.DialogueImage.SetActive(false);
            playerControl.stringEvent.SetEntry("player" + index.ToString());
            //string content= LocalizationSettings.StringDatabase.GetTableEntry("tableName", "player" + index.ToString()).Entry.GetLocalizedString();
            Text text = playerControl.DialogueImage.GetComponentInChildren<Text>();
            string cont = text.text;

            text.text = null;
            text.DOText(cont, cont.Length * 0.05f).OnComplete(() =>
            {
                isFinshCurrDialogue = true;
            });
            //if (!text) Debug.Log("dontFind Text");
            //playerControl.DialogueImage.GetComponent<RectTransform>().sizeDelta = playerControl.DialogueImage.GetComponentInChildren<RectTransform>().sizeDelta;
            index++;
        }
        else if (resultTable.GetEntry("npc" + index.ToString()) != null)
        {
            Debug.Log("npc dialogue");
            playerControl.DialogueImage.SetActive(false);
            nPCControl.DialogueImage.SetActive(true);
            nPCControl.stringEvent.SetEntry("npc" + index.ToString());
            //string content = LocalizationSettings.StringDatabase.GetTableEntry("tableName", "npc" + index.ToString()).Entry.GetLocalizedString();
            //TextMeshProUGUI text = nPCControl.DialogueImage.GetComponentInChildren<TextMeshProUGUI>();
            //nPCControl.DialogueImage.GetComponent<RectTransform>().sizeDelta = nPCControl.DialogueImage.GetComponentInChildren<RectTransform>().sizeDelta;
            Text text = nPCControl.DialogueImage.GetComponentInChildren<Text>();
            string cont = text.text;

            text.text = null;
            text.DOText(cont, cont.Length * 0.05f).OnComplete(() =>
            {
                isFinshCurrDialogue = true;
            });
            index++;
        }
        else if (resultTable.GetEntry("choose" + index.ToString()) != null)
        {
            isFinshCurrDialogue = true;
            Debug.Log("Enter choose");
            buttonAction = () =>
            {
                DialogueShow(dialogueInfo, playerControl, nPCControl);
            };
            chooseCanvas.gameObject.SetActive(true);
            if (chooseNumb == 1)
            {
                InitLocatization(dialogueInfo.choose1Table, playerControl, nPCControl);
                DialogueShow(dialogueInfo, playerControl, nPCControl);

                Debug.Log("InitLocatization1");
            }
            else if (chooseNumb == 2)
            {
                InitLocatization(dialogueInfo.choose2Table, playerControl, nPCControl);
                DialogueShow(dialogueInfo, playerControl, nPCControl);

                Debug.Log("InitLocatization2");
            }
            else return;
        }
        else if(resultTable.GetEntry("good" + index.ToString()) != null)
        {
            isFinshCurrDialogue = true;
            HealthManager.instance.PlayHealthAnima(true);
            SetNumb(nPCControl.currNPC);
            nPCControl.currLocalizationTable++;
            Debug.Log("dialogue end");
            CurrActionCanvas.localize.SetEntry(null);
            CurrActionCanvas.text.text = null;
            playerControl.DialogueImage.SetActive(false);
            nPCControl.DialogueImage.SetActive(false);
            index = 0;
            isInitLocatization = false;
            PlayerControl.canMove = true;
            Invoke("CleckEnd", 2);
            return;
        }
        else if (resultTable.GetEntry("bad" + index.ToString()) != null)
        {
            isFinshCurrDialogue = true;
            HealthManager.instance.PlayHealthAnima(false);
            SetNumb(nPCControl.currNPC);
            nPCControl.currLocalizationTable++;
            Debug.Log("dialogue end");
            CurrActionCanvas.localize.SetEntry(null);
            CurrActionCanvas.text.text = null;
            playerControl.DialogueImage.SetActive(false);
            nPCControl.DialogueImage.SetActive(false);
            index = 0;
            isInitLocatization = false;
            PlayerControl.canMove = true;
            Invoke("CleckEnd", 2);
            return;
        }
        else
        {
            if (nPCControl.currNPC == NPCType.NPC0)
            {
                nPCControl.GetComponentInParent<Transform>().gameObject.SetActive(false);
                AllNPCInfor.isFinshNPC0 = true;
            }
            if (dialogueInfo.haveTask)
            {
                PlayerControl.isAcceptTask = true;
                playerControl.shiftScene = nPCControl.sceneIndex;
                switch (nPCControl.currNPC)
                {
                    case NPCType.NPC1:
                        CurrActionCanvas.localize.SetEntry("NPC1Name");
                        Debug.Log("set1");
                        break;
                    case NPCType.NPC2:
                        CurrActionCanvas.localize.SetEntry("NPC2Name");
                        Debug.Log("set2");
                        break;
                    case NPCType.NPC3:
                        CurrActionCanvas.localize.SetEntry("NPC3Name");
                        Debug.Log("set3");
                        break;
                    case NPCType.NPC4:
                        CurrActionCanvas.localize.SetEntry("NPC4Name");
                        Debug.Log("set4");
                        break;
                    case NPCType.NPC5:
                        CurrActionCanvas.localize.SetEntry("NPC5Name");
                        Debug.Log("set5");
                        break;
                }
            }
            Debug.Log("dialogue end");

            playerControl.DialogueImage.SetActive(false);
            nPCControl.DialogueImage.SetActive(false);
            index = 0;
            PlayerControl.canMove = true;
            return;
        }
    }


    void SetNumb(NPCType currNPC)
    {
        switch (currNPC)
        {
            case NPCType.NPC0:
                AllNPCInfor.instance.NPC0CurrDialogueIndex++;
                break;
            case NPCType.NPC1:
                AllNPCInfor.instance.NPC1CurrDialogueIndex++;
                break;
            case NPCType.NPC2:
                AllNPCInfor.instance.NPC2CurrDialogueIndex++;
                break;
            case NPCType.NPC3:
                AllNPCInfor.instance.NPC3CurrDialogueIndex++;
                break;
            case NPCType.NPC4:
                AllNPCInfor.instance.NPC4CurrDialogueIndex++;
                break;
            case NPCType.NPC5:
                AllNPCInfor.instance.NPC5CurrDialogueIndex++;
                break;
        }
    }


    public void CleckEnd()
    {
        AllNPCInfor.instance.CheckEndAnima();
    }
    public void ExitDialogue()
    {
        chooseNumb = 0;
        index = 0;
        isInitLocatization = false;
        chooseCanvas.SetActive(false);
        isFinshCurrDialogue = true;
    }
}
