using UnityEngine;

public class BananaSpawner : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private Banana bananaPrefab;
    [SerializeField] private Transform hitPoint;
    [SerializeField] private Transform spawnPoint;        
    [SerializeField] private float travelTime = 2f;    // seconds a banana is in flight
    [SerializeField] private float arcHeight = 3f;     // how high the arc bumps up
    [SerializeField] private float maxRotation = 15f;

    private int nextNoteIndex = 0;

    private void Update()
    {
        if (!conductor.IsPlaying) return;

        SongChart chart = conductor.Chart;

        // spawn every note whose "leave the right edge" time has arrived
        while (nextNoteIndex < chart.notes.Count)
        {
            ChartNote note = chart.notes[nextNoteIndex];

            if (conductor.SongTime < note.time - travelTime) break;  

            SpawnBanana(note.lane, note.time);
            nextNoteIndex++;
        }
    }

    private void SpawnBanana(int lane, float hitTime)
    {
        Vector3 hitPos = hitPoint.position;
        Vector3 startPos = spawnPoint.position;
        startPos.z = 0f;

        Quaternion rotation = bananaPrefab.transform.rotation * Quaternion.Euler(0f, 0f, Random.Range(-maxRotation, maxRotation));
        Banana banana = Instantiate(bananaPrefab, startPos, rotation);
        banana.Init(conductor, lane, hitTime, startPos, hitPos, travelTime, arcHeight);
    }
}