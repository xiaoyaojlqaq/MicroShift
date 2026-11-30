using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{

    public static HealthManager instance;
    public int maxHealth;
    public int currHealth;
    public Transform[] leafs;
    public GameObject[] textAnima;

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

    public void ResetUI()
    {
        currHealth++;
        currHealth = Mathf.Clamp(currHealth, 0, maxHealth);
        for(int i = 0; i <= currHealth; i++)
        {
            leafs[i].GetComponent<Image>().DOFade(1, 0.5f); 
        }
    }

    public void PlayHealthAnima(bool isSucces)
    {
        if (isSucces) 
        {
            textAnima[0].SetActive(true);
            ResetUI();
        }
        else textAnima[1].SetActive(true);
    }
}
