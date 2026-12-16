using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public float speed = 1f;
    public Vector2 areaSize = new Vector2(30f, 30f);

    private SpriteRenderer sr;
    private Vector3 startPos;
    private float tileHeight;
    private float offset;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = areaSize;

        startPos = transform.position;
        tileHeight = sr.sprite.bounds.size.y * transform.localScale.y;
    }

    void Update()
    {
        offset = Mathf.Repeat(offset + speed * Time.deltaTime, tileHeight);
        transform.position = startPos + Vector3.down * offset;
    }
}