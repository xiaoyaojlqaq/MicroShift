using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
public class NPCEndAnima : MonoBehaviour
{
    PlayableDirector playable;
    // Start is called before the first frame update
    void Start()
    {
        playable = GetComponent<PlayableDirector>();
    }

    public void AnimaPause()
    {
        playable.Pause();
        InputManager.Instance.InteractPerformed += Interact;
    }
    public void AnimaStop()
    {
        playable.Pause();
        InputManager.Instance.InteractPerformed += InteractExit;

    }


    void Interact(InputAction.CallbackContext callbackContext)
    {
        playable.Play();
        InputManager.Instance.InteractPerformed -= Interact;
    }

    void InteractExit(InputAction.CallbackContext callbackContext)
    {
        PlayerControl.canMove = true;
        playable.Play();
        InputManager.Instance.InteractPerformed -= InteractExit;
        PlayerControl.isFinshTask = true;

    }
}
