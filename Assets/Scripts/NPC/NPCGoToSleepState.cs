using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCGoToSleepState : INPCState
{
    public NPCControl control;
    public NPCGoToSleepState(NPCControl control)
    {
        this.control = control;
    }

    public void EnterState()
    {
        control.animator.SetBool("isRun", true);
    }

    public void UpdateState()
    {
        if (control.transform.position.x < control.bedTrans.position.x - 1)
        {
            control.rigidbody.velocity = new Vector2(control.runSpeed, control.rigidbody.velocity.y);
            control.transform.localScale = Vector2.one;
        }
        else if (control.transform.position.x > control.bedTrans.position.x + 1)
        {
            control.rigidbody.velocity = new Vector2(-control.runSpeed, control.rigidbody.velocity.y);
            control.transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            control.animator.SetBool("isRun", false);
            control.isSleep = true;
            NPCControl.IsSleep = true;
            control.animator.SetBool("isSleep", control.isSleep);
            control.transform.position = control.bedTrans.position;
        }

        if (WorldTime.isDaytime)
        {
            control.SwitchState(StateType.Idle);
        }
    }

    public void ExitState()
    {
        control.isSleep = false;
        NPCControl.IsSleep = false;
        control.animator.SetBool("isSleep", control.isSleep);

    }

}
