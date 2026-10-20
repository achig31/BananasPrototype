using UnityEngine;

public class JudgementDisplay : MonoBehaviour
{
    [SerializeField] private HitJudge judge;

    private string message = "";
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

    private void Show(string result)
    {
        message = result;
        hideAtTime = Time.time + 0.6f;
    }

    private void OnGUI()
    {
        if (Time.time > hideAtTime) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 48,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        if (message == "Hit") style.normal.textColor = new Color(0f, 0.5f, 0f);
        else if (message == "Wrong") style.normal.textColor = new Color(0.9f, 0.5f, 0f);
        else style.normal.textColor = new Color(0.8f, 0f, 0f);

        GUI.Label(new Rect(0, 80, Screen.width, 80), message, style);
    }
}