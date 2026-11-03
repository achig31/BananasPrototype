using UnityEngine;

// The four possible results
public enum BananaType
{
    Golden,
    Ripe,
    Unripe,
    Rotten
}

// Put this on any object in the gameplay scene
// All thresholds are editable in the Inspector
public class BananaRank : MonoBehaviour
{
    [Header("Golden banana: needs BOTH")]
    [SerializeField, Range(0f, 1f)] private float goldenMinHitRate = 0.90f;
    [SerializeField, Range(0f, 1f)] private float goldenMinPerfectRate = 0.50f;

    [Header("Ripe banana")]
    [SerializeField, Range(0f, 1f)] private float ripeMinHitRate = 0.85f;

    [Header("Debug")]
    [SerializeField] private bool logResult = true;

    public BananaType Evaluate(int perfect, int early, int late, int totalNotes)
    {
        // An empty chart has nothing to judge, so fall back to the gentlest result
        if (totalNotes <= 0) return BananaType.Unripe;

        int hits = perfect + early + late;
        float hitRate = (float)hits / totalNotes;         // misses count against the player
        float perfectRate = (float)perfect / totalNotes;  // measured against ALL notes

        BananaType result;

        if (hitRate >= goldenMinHitRate && perfectRate >= goldenMinPerfectRate)
        {
            result = BananaType.Golden;
        }
        else if (hitRate >= ripeMinHitRate)
        {
            result = BananaType.Ripe;
        }
        else if (late > early)
        {
            result = BananaType.Rotten;
        }
        else
        {
            result = BananaType.Unripe;   // leaned early, or tied
        }

        if (logResult)
        {
            Debug.Log($"Banana rank: {result} | hit {hitRate:P0}, perfect {perfectRate:P0}, " +
                      $"P/E/L = {perfect}/{early}/{late}, total {totalNotes}", this);
        }

        return result;
    }
}