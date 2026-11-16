using UnityEngine;
using UnityEngine.UI;

// Put this on any Button to play a sound when it's clicked
// The sound plays from one object that survives scene changes,
[RequireComponent(typeof(Button))]
public class PlayClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private static AudioSource sharedSource;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(Play);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(Play);
    }

    private void Play()
    {
        if (clip == null)
        {
            Debug.LogWarning("PlayClickSound has no clip assigned.", this);
            return;
        }

        GetSharedSource().PlayOneShot(clip, volume);
    }

    // Created the first time any button is clicked, then kept for the rest of the game.
    private static AudioSource GetSharedSource()
    {
        if (sharedSource == null)
        {
            var go = new GameObject("UISound");
            DontDestroyOnLoad(go);
            sharedSource = go.AddComponent<AudioSource>();
            sharedSource.playOnAwake = false;
            sharedSource.spatialBlend = 0f;   // 2D: same volume everywhere on screen
        }
        return sharedSource;
    }
}
