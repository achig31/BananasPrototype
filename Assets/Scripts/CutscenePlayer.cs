using System.Collections;
using UnityEngine;

/// Plays a list of images one after another, each for its own duration,
/// then moves to the next scene via SceneTransition (set it to Manual mode).
public class CutscenePlayer : MonoBehaviour
{
    [System.Serializable]
    public class Slide
    {
        public Sprite image;
        [Min(0f)] public float duration = 2f;
    }

    [Tooltip("The SpriteRenderer that shows the cutscene images.")]
    [SerializeField] private SpriteRenderer target;

    [SerializeField] private Slide[] slides;

    [Tooltip("Optional. Called after the last slide. Set its mode to Manual.")]
    [SerializeField] private SceneTransition sceneTransition;

    [Tooltip("Optional. Shown when the last slide appears (start it disabled). " +
             "If set, the cutscene waits on the last slide instead of auto-advancing.")]
    [SerializeField] private GameObject showOnLastSlide;

    private void Start()
    {
        if (target == null) target = GetComponent<SpriteRenderer>();
        if (showOnLastSlide != null) showOnLastSlide.SetActive(false);
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        for (int i = 0; i < slides.Length; i++)
        {
            target.sprite = slides[i].image;

            bool isLast = i == slides.Length - 1;
            if (isLast && showOnLastSlide != null)
            {
                showOnLastSlide.SetActive(true);
                yield break; // the button handles leaving the scene
            }

            yield return new WaitForSeconds(slides[i].duration);
        }

        if (sceneTransition != null)
            sceneTransition.GoToNextScene(0f);
    }
}
