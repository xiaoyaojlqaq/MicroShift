using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.UI;
public class TimeSpaceShiftShaderControl : MonoBehaviour
{
    public static TimeSpaceShiftShaderControl instance;
    public bool isPlay;
    public float maxShaderProcess;
    public float playSpeed;
    bool isIncrease;
    Material material;
    public float shaderProcess;
    public RawImage rawImage;

    [HideInInspector]public PlayableDirector playable;
    public RenderTexture[] renders;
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
    // Start is called before the first frame update
    void Start()
    {
        playable = GetComponent<PlayableDirector>();
        isIncrease = true;
        material = rawImage.material;
        NemuManager.instance.SetResolutionAction += (resolution) =>
        {
            switch (resolution)
            {
                case Resolution.R1920_1080:
                    SetRenderTX(0);
                    break;

                case Resolution.R2560_1440:
                    SetRenderTX(1);
                    break;

                case Resolution.R2560_1600:
                    SetRenderTX(2);
                    break;
            }
        };
    }

    private void Update()
    {
        Show();
    }

    void SetRenderTX(int index)
    {
        material.SetTexture("_Texture2D", renders[index]);
    }
    void Show()
    {
        if (isPlay)
        {
            rawImage.gameObject.SetActive(true);
            if (shaderProcess >= maxShaderProcess)
            {
                isIncrease = false;
            }
            else if (shaderProcess < 0)
            {
                shaderProcess = 0;
                isPlay = false;
                rawImage.gameObject.SetActive(false);
                isIncrease = true;
            }
            if (isIncrease) shaderProcess += Time.deltaTime * playSpeed;
            else shaderProcess -= Time.deltaTime * playSpeed;
            material.SetFloat("_process", shaderProcess);
        }
    }

    public void PlayAnima()
    {
        playable.Play();
        AudioManager.instance.PlayAudio(AudioClipType.Shift);
        isPlay = true;
    }
}
