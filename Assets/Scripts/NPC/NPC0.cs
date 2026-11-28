using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Components;
using static UnityEditor.Rendering.InspectorCurveEditor;
using static UnityEditor.VersionControl.Asset;

public class NPC0 : NPCControl
{

    public override void Awake()
    {
        if (AllNPCInfor.isFinshNPC0)
        {
            Destroy(gameObject);
            return;
        }

        switch (currNPC)
        {
            case NPCType.NPC1:
                currLocalizationTable = AllNPCInfor.instance.NPC1CurrDialogueIndex;
                break;
            case NPCType.NPC2:
                currLocalizationTable = AllNPCInfor.instance.NPC2CurrDialogueIndex;
                break;
            case NPCType.NPC3:
                currLocalizationTable = AllNPCInfor.instance.NPC3CurrDialogueIndex;
                break;
            case NPCType.NPC4:
                currLocalizationTable = AllNPCInfor.instance.NPC4CurrDialogueIndex;
                break;
            case NPCType.NPC5:
                currLocalizationTable = AllNPCInfor.instance.NPC5CurrDialogueIndex;
                break;
        }

        states = new Dictionary<StateType, INPCState>()
        {
            {StateType.Idle, new NPCIdleState0(this)},
            {StateType.Dialogue,new NPCDialogueState(this) },
        };

        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        stringEvent = GetComponent<LocalizeStringEvent>();
        IsSleep = false;
    }

    public override void Start()
    {
        base.Start();
    }
    public override void Update()
    {
        canvas.position = transform.position;
        currState.UpdateState();
    }
}
