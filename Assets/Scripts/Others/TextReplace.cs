using UnityEngine;
using UnityEngine.UI;

public class TextReplace : MonoBehaviour
{
    public Font font;

    public void Replace()
    {
        Text[] gameObjects= GameObject.FindObjectsOfType<Text>(true);
        foreach (Text text in gameObjects)
        {
            text.font = font;
            Debug.Log(text.ToString());
        }
    }
}