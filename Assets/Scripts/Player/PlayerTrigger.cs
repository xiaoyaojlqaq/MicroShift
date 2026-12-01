using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTrigger : MonoBehaviour
{
    PlayerControl playerControl;
    Action<InputAction.CallbackContext> action;
    // Start is called before the first frame update
    void Start()
    {
        playerControl = GetComponentInParent<PlayerControl>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("NPC") && WorldTime.isDaytime && !playerControl.isEnterDialogue)
        {
            if (collision.GetComponentInParent<NPCControl>().currNPC != NPCType.NPC0 && !AllNPCInfor.isFinshNPC0) return;
            NPCControl nPCControl = collision.GetComponentInParent<NPCControl>();
            if (nPCControl.localizationTable.Length < nPCControl.currLocalizationTable + 1) return;
            Debug.Log("enter");
            playerControl.isEnterDialogue = true;

            nPCControl.SwitchState(StateType.Dialogue);
            nPCControl.isEnterDialogue = true;
            action = (InputAction.CallbackContext ctx) =>
            {
                DialogueManager.intance.DialogueShow(nPCControl.localizationTable[nPCControl.currLocalizationTable],
                    playerControl,
                    nPCControl);
            };
            InputManager.Instance.InteractPerformed += action;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("NPC"))
        {
            if (collision.GetComponentInParent<NPCControl>())
            {
                collision.GetComponentInParent<NPCControl>().isEnterDialogue = false;
            }
            
            playerControl.isEnterDialogue = false;
            playerControl.DialogueImage.SetActive(false);
            DialogueManager.intance.ExitDialogue();
            InputManager.Instance.InteractPerformed -= action;
        }
    }
}
