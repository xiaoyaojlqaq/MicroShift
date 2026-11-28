using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class Prop : MonoBehaviour
{
    public NPCType nPCType;
    public PlayableDirector playable;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            switch (nPCType)
            {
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


            PlayerControl.canMove = false;
            playable.Play();
            Destroy(gameObject);
        }
    }
}
