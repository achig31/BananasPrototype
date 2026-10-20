using UnityEngine;

public enum TileColor { Blue, Red, Green, Yellow }

public class Tile : MonoBehaviour
{
    public TileColor Type { get; private set; }
    float speed;

    public void Init(TileColor type, Color tint, float fallSpeed)
    {
        Type = type;
        speed = fallSpeed;
        GetComponent<SpriteRenderer>().color = tint;
    }

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);
    }
}