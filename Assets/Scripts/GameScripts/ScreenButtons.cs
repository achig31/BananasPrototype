using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class ScreenButtons : MonoBehaviour
{
    [SerializeField] private Key key;
    [SerializeField] private float pressedScale = 0.8f;
    [SerializeField] private float bounceScale = 1.08f;
    [SerializeField] private float pressDuration = 0.04f;
    [SerializeField] private float bounceDuration = 0.08f;
    [SerializeField] private float settleDuration = 0.1f;

    private Vector3 originalScale;
    private Keyboard keyboard;
    private bool wasPressed;
    private Coroutine animationCoroutine;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        keyboard = Keyboard.current;

        if (keyboard == null) return;

        bool pressed = keyboard[key].isPressed;

        if (pressed && !wasPressed)
        {
            if (animationCoroutine != null)
            {
                StopCoroutine(animationCoroutine);
            }

            animationCoroutine = StartCoroutine(ClickAnimation());
        }

        wasPressed = pressed;
    }

    private IEnumerator ClickAnimation()
    {
        yield return ScaleTo(pressedScale, pressDuration);
        yield return ScaleTo(bounceScale, bounceDuration);
        yield return ScaleTo(1f, settleDuration);

        transform.localScale = originalScale;
        animationCoroutine = null;
    }

    private IEnumerator ScaleTo(float target, float duration)
    {
        float start = transform.localScale.x / originalScale.x;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float progress = Mathf.Clamp01(time / duration);
            progress = Mathf.SmoothStep(0f, 1f, progress);

            float scale = Mathf.Lerp(start, target, progress);
            transform.localScale = originalScale * scale;

            yield return null;
        }

        transform.localScale = originalScale * target;
    }
}