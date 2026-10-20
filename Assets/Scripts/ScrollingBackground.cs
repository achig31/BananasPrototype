using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 3f;
    [SerializeField] private float tileWidth = 20f;

    private void Update()
    {
        foreach (Transform tile in transform)
        {
            tile.position += Vector3.left * scrollSpeed * Time.deltaTime;

            // Fully past the left edge: jump to the end of the line
            if (tile.position.x <= -tileWidth)
            {
                tile.position += Vector3.right * tileWidth * transform.childCount;
            }
        }
    }
}