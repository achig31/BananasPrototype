using UnityEditor;

// Hides the fields that don't apply to the selected mode.
[CustomEditor(typeof(SceneTransition))]
public class SceneTransitionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty mode = serializedObject.FindProperty("mode");
        EditorGUILayout.PropertyField(mode);

        var current = (SceneTransition.Mode)mode.enumValueIndex;

        if (current == SceneTransition.Mode.Timed || current == SceneTransition.Mode.Manual)
            EditorGUILayout.PropertyField(serializedObject.FindProperty("delaySeconds"));

        if (current == SceneTransition.Mode.Button)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("button"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("keys"), true);
        }

        if (current == SceneTransition.Mode.Manual)
            EditorGUILayout.HelpBox("Waits until another script calls GoToNextScene() (e.g. GameOverController).", MessageType.Info);

        EditorGUILayout.PropertyField(serializedObject.FindProperty("nextSceneName"));

        serializedObject.ApplyModifiedProperties();
    }
}