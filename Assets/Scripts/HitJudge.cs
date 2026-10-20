using System;
using UnityEngine;

public class HitJudge : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private float hitWindow = 0.15f;   // seconds before/after the beat that still counts

    public event Action<string> Judged;   // "Hit", "Missed", or "Wrong"

    private void OnEnable()
    {
        inputReader.LanePressed += OnLanePressed;
    }

    private void OnDisable()
    {
        inputReader.LanePressed -= OnLanePressed;
    }

    private void OnLanePressed(int lane)
    {
        if (!conductor.IsPlaying) return;

        Banana target = FindBananaInWindow(conductor.SongTime);

        if (target == null)
        {
            Judged?.Invoke("Missed");   // pressed too early, too late, or with nothing there
            return;
        }

        target.Judged = true;

        if (target.Lane == lane)
        {
            Judged?.Invoke("Hit");
            Destroy(target.gameObject);
        }
        else
        {
            Judged?.Invoke("Wrong");    // banana keeps flying past, already scored
        }
    }

    private void Update()
    {
        // bananas that slipped past the window with no key press
        foreach (Banana banana in Banana.Active)
        {
            if (!banana.Judged && conductor.SongTime > banana.HitTime + hitWindow)
            {
                banana.Judged = true;
                Judged?.Invoke("Missed");
            }
        }
    }

    // The unscored banana closest to the beat, if it is inside the window
    private Banana FindBananaInWindow(float now)
    {
        Banana best = null;
        float bestDistance = hitWindow;

        foreach (Banana banana in Banana.Active)
        {
            if (banana.Judged) continue;

            float distance = Mathf.Abs(banana.HitTime - now);
            if (distance <= bestDistance)
            {
                best = banana;
                bestDistance = distance;
            }
        }
        return best;
    }
}