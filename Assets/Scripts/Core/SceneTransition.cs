using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Drop this on any scene to move to the next one!
///   Timed  : automatically loads the next scene after `delaySeconds` (cut scene)
///   Button : loads the next scene when `button` is clicked (title, tutorial)
///   Manual : waits until code calls GoToNextScene(), then waits `delaySeconds` (gameplay -> score)
public class SceneTransition : MonoBehaviour
{
    public enum Mode { Timed, Button, Manual }

    [SerializeField] private Mode mode = Mode.Button;
    [SerializeField] private float delaySeconds = 5f;
    [SerializeField] private Button button;

    [SerializeField] private Key[] keys;

    [Tooltip("Leave empty to load the next scene in Build Settings.")]
    [SerializeField] private string nextSceneName;

    private CancellationTokenSource cts;
    private bool isTransitioning;
    private bool buttonUsableLastFrame;

    private void Awake()
    {
        cts = new CancellationTokenSource();
    }

    private void OnEnable()
    {
        if (mode == Mode.Button)
        {
            if (button == null)
                Debug.LogError("SceneTransition is in Button mode but no button is assigned.", this);
            else
                button.onClick.AddListener(OnButtonClicked);
        }
    }

    private void OnDisable()
    {
        if (button != null) button.onClick.RemoveListener(OnButtonClicked);
    }

    private void Start()
    {
        if (mode == Mode.Timed)
            _ = TransitionAsync(delaySeconds);
    }

    private void Update()
    {
        if (mode != Mode.Button || button == null || keys == null || keys.Length == 0) return;
        // Only accept a key press if the button was already showing last frame.
        // Otherwise the same press that revealed this button (e.g. the tutorial's
        // Next button turning on Page2, using the same key) would also click it.
        bool usable = button.interactable && button.gameObject.activeInHierarchy;
        bool usableLastFrame = buttonUsableLastFrame;
        buttonUsableLastFrame = usable;
        if (!usable || !usableLastFrame) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        foreach (Key key in keys)
        {
            if (key != Key.None && keyboard[key].wasPressedThisFrame)
            {
                // Invoke the button's click so everything listening to it
                // (this transition, click sound, etc.) runs as if it was clicked.
                button.onClick.Invoke();
                return;
            }
        }
    }

    private void OnDestroy()
    {
        cts.Cancel();
        cts.Dispose();
    }

    private void OnButtonClicked()
    {
        _ = TransitionAsync(0f);
    }

    /// Call from code (e.g. game over). Waits `delaySeconds` first.
    public void GoToNextScene()
    {
        _ = TransitionAsync(delaySeconds);
    }

    /// Same, with a custom delay.
    public void GoToNextScene(float delay)
    {
        _ = TransitionAsync(delay);
    }

    private async Task TransitionAsync(float delay)
    {
        if (isTransitioning) return;   // ignore double clicks / repeated triggers
        isTransitioning = true;

        if (button != null) button.interactable = false;

        try
        {
            CancellationToken token = cts.Token;

            // unscaled time so this still works if Time.timeScale is 0
            float endTime = Time.unscaledTime + delay;
            while (Time.unscaledTime < endTime)
            {
                token.ThrowIfCancellationRequested();
                await Task.Yield();
            }

            AsyncOperation op = StartLoad();
            if (op == null) return;

            while (!op.isDone)
            {
                token.ThrowIfCancellationRequested();
                await Task.Yield();
            }
        }
        catch (OperationCanceledException)
        {
            // object was destroyed (scene is changing), nothing to do
        }
    }

    private AsyncOperation StartLoad()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
            return SceneManager.LoadSceneAsync(nextSceneName);

        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("No next scene in Build Settings. Add scenes or set Next Scene Name.", this);
            isTransitioning = false;
            if (button != null) button.interactable = true;
            return null;
        }
        return SceneManager.LoadSceneAsync(next);
    }
}