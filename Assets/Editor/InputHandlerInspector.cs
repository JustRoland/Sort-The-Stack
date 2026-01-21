using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(InputHandler))]
public class InputHandlerInspector : Editor
{
    SerializedProperty debug;
    SerializedProperty timer;
    SerializedProperty startTimer;
    SerializedProperty mousePos;
    SerializedProperty startPos;
    SerializedProperty currentPos;
    SerializedProperty endPos;
    SerializedProperty swipVelocity;

    private void OnEnable()
    {
        debug = serializedObject.FindProperty(nameof(InputHandler.debug));
        timer = serializedObject.FindProperty(nameof(InputHandler.timer));
        startTimer = serializedObject.FindProperty(nameof(InputHandler.startTimer));
        mousePos = serializedObject.FindProperty(nameof(InputHandler.fps));
        startPos = serializedObject.FindProperty(nameof(InputHandler.touchStartPosition));
        currentPos = serializedObject.FindProperty(nameof(InputHandler.touchCurrentPosition));
        endPos = serializedObject.FindProperty(nameof(InputHandler.touchEndPosition));
        swipVelocity = serializedObject.FindProperty(nameof(InputHandler.swipeVelocity));
    }


    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        serializedObject.Update();

        if (debug.boolValue)
        {
            EditorGUILayout.PropertyField(timer);
            EditorGUILayout.PropertyField(startTimer);
            EditorGUILayout.PropertyField(mousePos);
            EditorGUILayout.PropertyField(startPos);
            EditorGUILayout.PropertyField(currentPos);
            EditorGUILayout.PropertyField(endPos);
            EditorGUILayout.PropertyField(swipVelocity);

        }

        serializedObject.ApplyModifiedProperties();
    }

}
