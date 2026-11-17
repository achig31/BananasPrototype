using UnityEngine;

// Hides the mouse cursor in builds (arcade cabinet). Runs automatically at startup 
public static class HideCursor
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Apply()
    {
#if !UNITY_EDITOR
        Cursor.visible = false;
#endif
    }
}
