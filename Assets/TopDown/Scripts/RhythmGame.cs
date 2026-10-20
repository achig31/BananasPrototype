using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RhythmGame : MonoBehaviour
{
    [SerializeField] Tile tilePrefab;

    [Header("Spawning")]
    [SerializeField] float spawnInterval = 0.8f;
    [SerializeField] float spawnY = 6f;
    [SerializeField] float laneSpacing = 1.5f;

    [Header("Timing")]
    [SerializeField] float fallSpeed = 4f;
    [SerializeField] float hitLineY = -3f;
    [SerializeField] float hitWindow = 0.6f; // units above/below the line

    // One place to edit color <-> key mapping. Order = lane order left to right.
    static readonly (TileColor type, Key key, Color color)[] Lanes =
    {
        (TileColor.Blue,   Key.W, Color.blue),
        (TileColor.Red,    Key.A, Color.red),
        (TileColor.Yellow, Key.S, Color.yellow),
        (TileColor.Green,  Key.D, Color.green),
    };

    readonly List<Tile> active = new();
    float timer;

    void Update()
    {
        // Spawn on a fixed beat
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer -= spawnInterval;
            SpawnTile();
        }

        // Input
        foreach (var lane in Lanes)
            if (Keyboard.current[lane.key].wasPressedThisFrame)
                TryHit(lane.type);

        // Misses: tile fell past the window
        for (int i = active.Count - 1; i >= 0; i--)
        {
            if (active[i].transform.position.y < hitLineY - hitWindow)
            {
                Debug.Log($"missed ({active[i].Type})");
                Destroy(active[i].gameObject);
                active.RemoveAt(i);
            }
        }
    }

    void SpawnTile()
    {
        int laneIndex = Random.Range(0, Lanes.Length);
        float x = (laneIndex - (Lanes.Length - 1) / 2f) * laneSpacing;

        Tile tile = Instantiate(tilePrefab, new Vector3(x, spawnY, 0), Quaternion.identity);
        tile.Init(Lanes[laneIndex].type, Lanes[laneIndex].color, fallSpeed);
        active.Add(tile);
    }

    void TryHit(TileColor type)
    {
        // Find the closest tile of this color inside the hit window
        Tile best = null;
        float bestDist = hitWindow;

        foreach (var tile in active)
        {
            if (tile.Type != type) continue;
            float dist = Mathf.Abs(tile.transform.position.y - hitLineY);
            if (dist <= bestDist) { best = tile; bestDist = dist; }
        }

        if (best == null)
        {
            Debug.Log($"no tile to hit ({type})");
            return;
        }

        Debug.Log($"hit ({type})");
        active.Remove(best);
        Destroy(best.gameObject);
    }

    // Shows the hit window in the Scene view so you can tune it visually
    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(new Vector3(0, hitLineY, 0), new Vector3(8, hitWindow * 2, 0));
    }
}