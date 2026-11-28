using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Localization.Components;


public enum NPCType
{
    NPC0,NPC1,NPC2, NPC3, NPC4, NPC5,
}
public class NPCControl : MonoBehaviour
{
    public NPCType currNPC;
    public float runSpeed;
    public float jumpForce;
    public GameObject WaitDialogueImage;
    public GameObject DialogueImage;
    [HideInInspector]public Rigidbody2D rigidbody;
    public Collider2D coll;
    public Collider2D trigger;
    public Dictionary<StateType, INPCState> states;
    [HideInInspector]public INPCState currState;

    public float[] idleTimeRange;
    public float[] runTimeRange;
    public Transform[] runRange;


    [HideInInspector]public Collision2D colledEnterOB;
    [HideInInspector]public Collision2D colledExistOB;
    [HideInInspector]public Collider2D triggeredEnterOB;
    [HideInInspector]public Collider2D triggeredExistOB;

    public Transform canvas;

    public DialogueInfo[] localizationTable;

    public int currLocalizationTable;

    [HideInInspector]public bool isEnterDialogue;
    [HideInInspector] public LocalizeStringEvent stringEvent;
    [HideInInspector]public Animator animator;
    public Transform bedTrans;
    [HideInInspector]public bool isSleep;

    public static bool IsSleep;
    public int sceneIndex;
    public virtual void Awake()
    {
        switch (currNPC)
        {
            case NPCType.NPC0:
                currLocalizationTable = AllNPCInfor.instance.NPC0CurrDialogueIndex;
                break;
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
            {StateType.Idle, new NPCIdleState(this)},
            {StateType.Run, new NPCRunState(this)},
            {StateType.Dialogue,new NPCDialogueState(this) },
            {StateType.GotoSleep,new NPCGoToSleepState(this) },
        };

        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        stringEvent = GetComponent<LocalizeStringEvent>();
        IsSleep = false;
    }
    // Start is called before the first frame update
    public virtual void Start()
    {
        currState = states[StateType.Idle];
        currState.EnterState();
    }

    // Update is called once per frame
    public virtual void Update()
    {
        canvas.position = transform.position;
        if (WorldTime.isDaytime) DialogueTrigger();
        
        currState.UpdateState();
    }

    public void SwitchState(StateType newState)
    {
        currState.ExitState();
        currState = states[newState];
        currState.EnterState();
    }

    public bool DialogueTrigger()
    {
        if (triggeredEnterOB != null && triggeredEnterOB.CompareTag("Player"))
        {
            return true;
        }
        return false;
    }

    public void SleepTrigger()
    {
        if (!WorldTime.isDaytime)
        {
            SwitchState(StateType.GotoSleep);
        }
    }

    
    private void OnDestroy()
    {
        IsSleep = true;
    }
}

public enum StateType
{
    Idle,

    Run,

    Dialogue,

    GotoSleep,
}