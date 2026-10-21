using UnityEngine;

public class BananaSpawner : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private Banana bananaPrefab;
    [SerializeField] private Transform hitPoint;
    [SerializeField] private float spawnX = 10f;       // just off the right edge of the screen
    [SerializeField] private float travelTime = 2f;    // seconds a banana is in flight
    [SerializeField] private float arcHeight = 3f;     // how high the arc bumps up

    private int nextNoteIndex = 0;

    private void Update()
    {
        if (!conductor.IsPlaying) return;

        SongChart chart = conductor.Chart;

        // spawn every note whose "leave the right edge" time has arrived
        while (nextNoteIndex < chart.notes.Count)
        {
            ChartNote note = chart.notes[nextNoteIndex];

            if (conductor.SongTime < note.time - travelTime) break;   // not yet

            SpawnBanana(note.lane, note.time);
            nextNoteIndex++;
        }
    }

    private void SpawnBanana(int lane, float hitTime)
    {
        Vector3 hitPos = hitPoint.position;
        Vector3 startPos = new Vector3(spawnX, hitPos.y, 0f);

        Banana banana = Instantiate(bananaPrefab, startPos, bananaPrefab.transform.rotation);
        banana.Init(conductor, lane, hitTime, startPos, hitPos, travelTime, arcHeight);
    }
}