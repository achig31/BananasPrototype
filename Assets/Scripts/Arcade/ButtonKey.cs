using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Put this on any UI Button: pressing one of the keys acts like clicking it
[RequireComponent(typeof(Button))]
public class ButtonKey : MonoBehaviour
{
    [SerializeField] private Key[] keys;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Update()
    {
        if (!button.interactable) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        foreach (Key key in keys)
        {
            if (key != Key.None && keyboard[key].wasPressedThisFrame)
            {
                button.onClick.Invoke();
                return;
            }
        }
    }
}
