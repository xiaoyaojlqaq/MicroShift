using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TextReplace))]
public class TextEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("replace"))
        {
            TextReplace textReplace = (TextReplace)target;
            textReplace.Replace();
        }
    }
}
