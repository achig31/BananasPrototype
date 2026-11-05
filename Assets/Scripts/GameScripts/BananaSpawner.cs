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

    [Header("Throw animation")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private float throwLeadTime = 0.15f;  // seconds from throw start to release frame
    private static readonly int ThrowStateHash = Animator.StringToHash("Gorilla_Throw");

    private int nextNoteIndex = 0;
    private int nextThrowIndex = 0;

    private void Update()
    {
        if (!conductor.IsPlaying) return;

        SongChart chart = conductor.Chart;

        // 1) Start the throw animation slightly BEFORE the banana spawns
        while (nextThrowIndex < chart.notes.Count)
        {
            ChartNote note = chart.notes[nextThrowIndex];
            if (conductor.SongTime < note.time - travelTime - throwLeadTime) break;

            characterAnimator.Play(ThrowStateHash, 0, 0f);
            nextThrowIndex++;
        }

        // 2) Spawn the banana at the release moment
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
    }
}