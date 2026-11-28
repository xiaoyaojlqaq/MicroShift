using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCIdleState0 : INPCState
{
    NPCControl control;

    public NPCIdleState0(NPCControl control)
    {
        this.control = control;
    }

    public void EnterState()
    {
        control.animator.SetBool("isRun", false);
        control.rigidbody.velocity = Vector2.zero;
    }

    public void UpdateState()
    {

    }

    public void ExitState()
    {
        
    }
}
