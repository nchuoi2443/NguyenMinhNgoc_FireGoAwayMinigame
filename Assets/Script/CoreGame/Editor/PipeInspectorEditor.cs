#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Pipe), true)]
public class PipeInspectorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(8f);
        if (GUILayout.Button("Rotate Pipe"))
        {
            Pipe pipe = (Pipe)target;
            Undo.RecordObject(pipe.transform, "Rotate Pipe");
            pipe.RotateFromInspectorButton();
            EditorUtility.SetDirty(pipe);
        }
    }
}
#endif
