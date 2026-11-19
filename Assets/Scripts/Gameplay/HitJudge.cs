using System;
using UnityEngine;

public class HitJudge : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private InputReader inputReader;

    [SerializeField] private float perfectWindow = 0.05f;
    [SerializeField] private float hitWindow = 0.15f;

    [SerializeField] private AudioClip perfectClip;
    [SerializeField, Range(0f, 1f)] private float perfectVolume = 1f;

    private AudioSource sfxSource;

    public event Action<string, int> Judged;
    public event Action<int> ScoreChanged;

    public int Score { get; private set; }

    // Running tallies of each judgement, readable by other scripts
    public int PerfectCount { get; private set; }
    public int EarlyCount { get; private set; }
    public int LateCount { get; private set; }
    public int MissedCount { get; private set; }

    // Convenience values derived from the tallies and the chart
    public int HitCount => PerfectCount + EarlyCount + LateCount;
    public int TotalNotes => conductor.Chart.notes.Count;

    private void Awake()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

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

        Banana target = FindBananaInWindow(lane, conductor.SongTime);

        if (target == null)
        {
            return;
        }

        float difference = conductor.SongTime - target.HitTime;

        target.Judged = true;

        if (Mathf.Abs(difference) <= perfectWindow)
        {
            PerfectCount++;  
            AddScore(100);
            Judged?.Invoke("PERFECT!", target.Lane);
            if (perfectClip != null) sfxSource.PlayOneShot(perfectClip, perfectVolume);
        }
        else if (difference < 0f)
        {
            EarlyCount++;    
            AddScore(75);
            Judged?.Invoke("Early!", target.Lane);
        }
        else
        {
            LateCount++;   
            AddScore(50);
            Judged?.Invoke("Late!", target.Lane);
        }

        Destroy(target.gameObject);
    }


    private void Update()
    {
        foreach (Banana banana in Banana.Active)
        {
            if (!banana.Judged && conductor.SongTime > banana.HitTime + hitWindow)
            {
                banana.Judged = true;

                MissedCount++; 
                AddScore(0);
                Judged?.Invoke("Missed!", banana.Lane);
            }
        }
    }

    private Banana FindBananaInWindow(int lane, float now)
    {
        Banana best = null;
        float bestDistance = hitWindow;

        foreach (Banana banana in Banana.Active)
        {
            if (banana.Judged) continue;
            if (banana.Lane != lane) continue;

            float distance = Mathf.Abs(banana.HitTime - now);

            if (distance <= bestDistance)
            {
                best = banana;
                bestDistance = distance;
            }
        }

        return best;
    }

    private void AddScore(int points)
    {
        Score += points;
        ScoreChanged?.Invoke(Score);
    }
}