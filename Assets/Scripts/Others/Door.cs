using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public int shiftRoomIndex;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerControl.interAction.Invoke(true);
            InputManager.Instance.InteractPerformed += ShiftScene;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerControl.interAction.Invoke(false);
            InputManager.Instance.InteractPerformed -= ShiftScene;
        }
    }


    void ShiftScene(InputAction.CallbackContext ctx)
    {
        SceneAnima.instance.PlayAnima();
        SceneAnima.instance.PlayingCenterAction += (() =>
        {
            SceneManager.LoadScene(shiftRoomIndex);
        });
        InputManager.Instance.InteractPerformed -= ShiftScene;
    }
}
