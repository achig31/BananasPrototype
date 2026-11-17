using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private HitJudge judge;
    [SerializeField] private TMP_Text scoreText;

    [SerializeField] private float perfectGlowDuration = 0.4f;
    [SerializeField] private float rainbowSpeed = 2f;

    private float perfectGlowTimer;

    private void OnEnable()
    {
        judge.ScoreChanged += UpdateScore;
        judge.Judged += OnJudged;

        UpdateScore(judge.Score);
    }

    private void OnDisable()
    {
        judge.ScoreChanged -= UpdateScore;
        judge.Judged -= OnJudged;
    }

    private void Update()
    {
        if (perfectGlowTimer > 0f)
        {
            perfectGlowTimer -= Time.deltaTime;

            float hue = Mathf.Repeat(Time.time * rainbowSpeed, 1f);
            Color rainbowColor = Color.HSVToRGB(hue, 0.8f, 1f);

            scoreText.color = rainbowColor;
        }
        else
        {
            scoreText.color = Color.white;
        }
    }

    private void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }

    private void OnJudged(string result, int lane)
    {
        if (result == "PERFECT!")
        {
            perfectGlowTimer = perfectGlowDuration;
        }
    }
}