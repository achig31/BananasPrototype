using TMPro;
using UnityEngine;

public class JudgementDisplay : MonoBehaviour
{
    [SerializeField] private HitJudge judge;
    [SerializeField] private TMP_Text label;
    [SerializeField] private float showDuration = 0.6f;

    private string message = "";
    private int lane;
    private float hideAtTime;

    private void Awake()
    {
        if (label != null) label.enabled = false;
    }

    private void OnEnable()
    {
        judge.Judged += Show;
    }

    private void OnDisable()
    {
        judge.Judged -= Show;
    }

    private void Show(string result, int judgedLane)
    {
        message = result;
        lane = judgedLane;
        hideAtTime = Time.time + showDuration;

        if (label == null) return;
        label.text = message;
        label.enabled = true;
    }

    private void Update()
    {
        if (label == null || !label.enabled) return;

        if (Time.time > hideAtTime)
        {
            label.enabled = false;
            return;
        }

        label.color = GetColor();
    }

    private Color GetColor()
    {
        if (message == "PERFECT!")
        {
            return Color.HSVToRGB(Mathf.Repeat(Time.time * 0.5f, 1f), 0.8f, 1f);
        }

        if (message == "Early!")
        {
            Color.RGBToHSV(Banana.LaneColors[lane], out float h, out float s, out float v);
            return Color.HSVToRGB(h, s * 0.45f, Mathf.Clamp01(v * 1.15f));
        }

        if (message == "Late!")
        {
            Color.RGBToHSV(Banana.LaneColors[lane], out float h, out float s, out float v);
            return Color.HSVToRGB(h, s, v * 0.55f);
        }

        return new Color(0.15f, 0.15f, 0.15f);
    }
}
