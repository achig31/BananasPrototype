using UnityEngine;

public class BananaSpawner : MonoBehaviour
{
    [SerializeField] private Conductor conductor;
    [SerializeField] private Banana bananaPrefab;
    [SerializeField] private Transform hitPoint;
    [SerializeField] private Transform spawnPoint;        // put this at the character's hand
    [SerializeField] private float travelTime = 2f;
    [SerializeField] private float arcHeight = 3f;
    [SerializeField] private float maxRotation = 15f;

    [Header("Animation")]
    [SerializeField] private Animator gorillaAnimator;
    private static readonly int ThrowTrigger = Animator.StringToHash("Throw");

    private int nextNoteIndex = 0;

    private void Update()
    {
        if (!conductor.IsPlaying) return;

        SongChart chart = conductor.Chart;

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

        Quaternion rotation = bananaPrefab.transform.rotation *
                              Quaternion.Euler(0f, 0f, Random.Range(-maxRotation, maxRotation));
        Banana banana = Instantiate(bananaPrefab, startPos, rotation);
        banana.Init(conductor, lane, hitTime, startPos, hitPos, travelTime, arcHeight);

        if (gorillaAnimator != null) gorillaAnimator.SetTrigger(ThrowTrigger);
    }
}