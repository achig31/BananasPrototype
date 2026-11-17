using UnityEngine;
using UnityEngine.InputSystem;

// Lets the player close the game so the arcade launcher can take over again.
// Creates itself when the game starts and lives across every scene, so it
// doesn't need to be placed in any scene.

// One press of the quit input closes the game.
public class QuitHandler : MonoBehaviour
{
    // Keyboard key that quits. Arcade encoders often send keyboard keys, so
    // change this to whatever key the cabinet's quit/exit button sends.
    private const Key QuitKey = Key.UpArrow;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("QuitHandler");
        go.AddComponent<QuitHandler>();
        DontDestroyOnLoad(go);
    }

    private void Update()
    {
        if (QuitPressed())
        {
            Quit();
        }
    }

    private static bool QuitPressed()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard[QuitKey].wasPressedThisFrame)
        {
            return true;
        }

        // Gamepad fallback: Select + Start together.
        Gamepad gamepad = Gamepad.current;
        if (gamepad != null && gamepad.selectButton.isPressed && gamepad.startButton.isPressed)
        {
            return true;
        }

        return false;
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
