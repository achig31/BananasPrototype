using UnityEngine;

public class JudgementDisplay : MonoBehaviour
{
    [SerializeField] private HitJudge judge;

    private string message = "";
    private int lane;
    private float hideAtTime;
    private GUIStyle style;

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
        hideAtTime = Time.time + 0.6f;
    }

    private void OnGUI()
    {
        if (Time.time > hideAtTime) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 35,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        if (message == "PERFECT!")
        {
            style.normal.textColor = Color.HSVToRGB(
                Mathf.Repeat(Time.time * 0.5f, 1f),
                0.8f,
                1f
            );
        }
        else if (message == "Early!")
        {
            Color baseColor = Banana.LaneColors[lane];

            Color.RGBToHSV(baseColor, out float h, out float s, out float v);

            s *= 0.45f;
            v = Mathf.Clamp01(v * 1.15f);

            style.normal.textColor = Color.HSVToRGB(h, s, v);
        }
        else if (message == "Late!")
        {
            Color baseColor = Banana.LaneColors[lane];

            Color.RGBToHSV(baseColor, out float h, out float s, out float v);

            v *= 0.55f;

            style.normal.textColor = Color.HSVToRGB(h, s, v);
        }
        else
        {
            style.normal.textColor = new Color(0.15f, 0.15f, 0.15f);
        }

        GUI.Label(
            new Rect(0, 80, Screen.width, 80),
            message,
            style
        );
    }
}