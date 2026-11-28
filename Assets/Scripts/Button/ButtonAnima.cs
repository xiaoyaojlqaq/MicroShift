using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonAnima : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public float choosedScale;
    public float clickScale;
    RectTransform rectTransform;
    Button button;


    private void Awake()
    {
        button = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        button.onClick.AddListener(Click);
    }


    void Click()
    {
        AudioManager.instance.PlayAudio(AudioClipType.ButtonClick);
        rectTransform.DOScale(clickScale, 0.5f).SetUpdate(true).OnComplete(() =>
        {
            rectTransform.DOScale(1, 0.5f).SetUpdate(true);
        });
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        rectTransform.DOScale(choosedScale, 0.5f).SetUpdate(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.DOScale(1, 0.5f).SetUpdate(true);
    }
    // Start is called before the first frame update

    private void OnDestroy()
    {
        button.onClick.RemoveListener(Click);
    }
}
