using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllNPCInfor : MonoBehaviour
{
    public static bool isFinshNPC0;
    public static AllNPCInfor instance;
    [Header("NPC0")]
    public int NPC0CurrDialogueIndex;

    [Header("NPC1")]
    public int NPC1CurrDialogueIndex;

    [Header("NPC2")]
    public int NPC2CurrDialogueIndex; 

    [Header("NPC3")]
    public int NPC3CurrDialogueIndex; 

    [Header("NPC4")]
    public int NPC4CurrDialogueIndex; 

    [Header("NPC5")]
    public int NPC5CurrDialogueIndex;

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


    public void CheckEndAnima()
    {
        if (NPC1CurrDialogueIndex == 2 && NPC2CurrDialogueIndex == 2 && NPC3CurrDialogueIndex == 2 && NPC4CurrDialogueIndex == 2 && NPC5CurrDialogueIndex == 2)
        {
            if (HealthManager.instance.currHealth >= 3)
            {
                LastEndControl.instance.PlayEnd(true);
            }
            else
            {
                LastEndControl.instance.PlayEnd(false);
            }
        }
    }
}
