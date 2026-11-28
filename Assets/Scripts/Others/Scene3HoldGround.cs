using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scene3HoldGround : MonoBehaviour
{
    public Sprite[] sprites;
    public SpriteRenderer groundSR;
    // Start is called before the first frame update
    void Start()
    {
        groundSR.sprite = sprites[0];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            groundSR.sprite = sprites[1];
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            groundSR.sprite = sprites[0];
        }
    }
}
