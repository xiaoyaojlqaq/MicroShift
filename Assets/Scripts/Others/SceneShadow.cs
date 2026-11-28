using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SceneShadow : MonoBehaviour
{
    public Transform shadow1;
    public Transform shadow2;
    public Transform shadow3;
    public static PlayerControl player;

    public float shadow1Speed=0.6f;
    public float shadow2Speed=0.4f;
    public float shadow3Speed=0.2f;

    private float timer;
    private void Start()
    {
        if (player == null)
        {
            player = FindObjectOfType<PlayerControl>();
        }
    }
    private void LateUpdate()
    {
        ShowShadow();
    }
    
    void ShowShadow()
    {
        if (InputManager.Instance.isMove && Mathf.Abs(player.body.velocity.x) >= 0.1f)
        {
            timer += Time.deltaTime;
            shadow1.Translate(Mathf.Sin(timer) * shadow1Speed * Time.deltaTime * 0.5f, 0, 0);
            shadow2.Translate(Mathf.Sin(timer) * shadow2Speed * Time.deltaTime * 0.5f, 0, 0);
            shadow3.Translate(Mathf.Sin(timer) * shadow3Speed * Time.deltaTime * 0.5f, 0, 0);
        }
    }
}
