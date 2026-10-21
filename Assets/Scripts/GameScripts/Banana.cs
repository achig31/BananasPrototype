using System.Collections.Generic;
using UnityEngine;

public class Banana : MonoBehaviour
{
    // Index = lane. Edit these to change the look of each color.
    public static readonly Color[] LaneColors =
    {
        new Color(0.9f, 0.1f, 0.1f),  // 0 Red
        new Color(0.1f, 0.25f, 0.9f), // 1 Blue
        new Color(0.1f, 0.75f, 0.2f), // 2 Green
        new Color(1f, 0.9f, 0.1f),    // 3 Yellow
    };

    // Every banana currently in the scene (the HitJudge reads this)
    public static readonly List<Banana> Active = new List<Banana>();

    public int Lane { get; private set; }
    public float HitTime { get; private set; }   // song time (seconds) when it should be hit
    public bool Judged { get; set; }             // true once it has been scored

    private Conductor conductor;
    private Vector3 startPos;
    private Vector3 hitPos;
    private float travelTime;
    private float arcHeight;

    public void Init(Conductor conductor, int lane, float hitTime,
                     Vector3 startPos, Vector3 hitPos, float travelTime, float arcHeight)
    {
        this.conductor = conductor;
        Lane = lane;
        HitTime = hitTime;
        this.startPos = startPos;
        this.hitPos = hitPos;
        this.travelTime = travelTime;
        this.arcHeight = arcHeight;

        GetComponent<SpriteRenderer>().color = LaneColors[lane];
        Active.Add(this);
    }

    private void OnDestroy()
    {
        Active.Remove(this);
    }

    private void Update()
    {
        // progress: 0 when spawned, 1 exactly on the hit point, above 1 after passing it
        float p = 1f - (HitTime - conductor.SongTime) / travelTime;

        Vector3 pos = Vector3.LerpUnclamped(startPos, hitPos, p);
        if (p <= 1f)
        {
            pos.y += arcHeight * 4f * p * (1f - p);   // a bump that peaks at the halfway point
        }
        transform.position = pos;

        // Missed or wrong bananas keep flying past, then clean up
        if (conductor.SongTime > HitTime + 0.4f)
        {
            Destroy(gameObject);
        }
    }
}