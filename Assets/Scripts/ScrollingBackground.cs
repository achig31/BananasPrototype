using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 3f;                        // keep identical on every layer
    [SerializeField, Range(0f, 1.5f)] private float parallaxFactor = 1f;  // fraction of baseSpeed
    [SerializeField] private float tileWidth = 20f;                       // world width of ONE tile

    private void Update()
    {
        float move = baseSpeed * parallaxFactor * Time.deltaTime;

        foreach (Transform tile in transform)
        {
            tile.localPosition += Vector3.left * move;

            // Fully past the left edge: jump to the end of the line
            if (tile.localPosition.x <= -tileWidth)
            {
                tile.localPosition += Vector3.right * tileWidth * transform.childCount;
            }
        }
    }

    // Right-click the component header > "Auto Setup From Children".
    // Reads the first tile's real width and spaces all tiles exactly that far apart.
    [ContextMenu("Auto Setup From Children")]
    private void AutoSetup()
    {
        if (transform.childCount == 0)
        {
            Debug.LogError("Add at least one tile child first.", this);
            return;
        }

        SpriteRenderer sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null)
        {
            Debug.LogError("The first child needs a SpriteRenderer with a sprite.", this);
            return;
        }

        tileWidth = sr.bounds.size.x;

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform tile = transform.GetChild(i);
            Vector3 p = tile.localPosition;
            p.x = i * tileWidth;
            tile.localPosition = p;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(tile);
#endif
        }

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
        Debug.Log($"{name}: tile width = {tileWidth}", this);
    }
}