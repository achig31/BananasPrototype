using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float baseSpeed = 3f;
    [SerializeField, Range(0f, 1.5f)] private float parallaxFactor = 1f;

    private Vector3 startPosition;
    private float spriteWidth;
    private float scrolled;

    private void Start()
    {
        startPosition = transform.position;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        spriteWidth = sr.bounds.size.x;

        // Second copy placed directly after the first one
        GameObject copy = new GameObject(name + "_Copy");
        SpriteRenderer copySr = copy.AddComponent<SpriteRenderer>();
        copySr.sprite = sr.sprite;
        copySr.sharedMaterial = sr.sharedMaterial;
        copySr.sortingLayerID = sr.sortingLayerID;
        copySr.sortingOrder = sr.sortingOrder;

        copy.transform.SetParent(transform, false);
        copy.transform.localPosition = Vector3.right * (spriteWidth / transform.lossyScale.x);
    }

    private void Update()
    {
        scrolled = Mathf.Repeat(scrolled + baseSpeed * parallaxFactor * Time.deltaTime, spriteWidth);
        transform.position = startPosition + Vector3.left * scrolled;
    }
}