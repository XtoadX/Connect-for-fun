

using UnityEngine;

public class FallingDiscs : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 0.4f;
    [SerializeField] private float spawnHeight = 7f;
    [SerializeField] private float horizontalRange = 9f;

    [Header("Fall Settings")]
    [SerializeField] private float minFallSpeed = 1f;
    [SerializeField] private float maxFallSpeed = 3f;

    [Header("Appearance")]
    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 1f;

    [Header("Rendering")]
    [SerializeField] private int sortingOrder = 10;

    [SerializeField]
    private Color redColor =
        new Color(1f, 0.1f, 0.1f);

    [SerializeField]
    private Color yellowColor =
        new Color(1f, 0.85f, 0.1f);

    private float timer;

    private Sprite discSprite;

    private void Awake()
    {
        discSprite = CreateCircleSprite();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnDisc();
        }
    }

    private void SpawnDisc()
    {
        GameObject disc = new GameObject("BackgroundDisc");

        SpriteRenderer sr =
            disc.AddComponent<SpriteRenderer>();

        sr.sprite = discSprite;

        sr.color = Random.value > 0.5f
            ? redColor
            : yellowColor;

        sr.sortingOrder = sortingOrder;

        float x = Random.Range(
            -horizontalRange,
            horizontalRange
        );

        disc.transform.position = new Vector3(
            x,
            spawnHeight,
            0f
        );

        float size = Random.Range(minSize, maxSize);

        disc.transform.localScale =
            new Vector3(size, size, 1f);

        float speed = Random.Range(
            minFallSpeed,
            maxFallSpeed
        );

        BackgroundDiscMovement movement =
            disc.AddComponent<BackgroundDiscMovement>();

        movement.Initialize(speed);
    }

    private Sprite CreateCircleSprite()
    {
        int resolution = 128;

        Texture2D texture = new Texture2D(
            resolution,
            resolution,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        for (int x = 0; x < resolution; x++)
        {
            for (int y = 0; y < resolution; y++)
            {
                float dx = x - resolution / 2f;
                float dy = y - resolution / 2f;

                float distance = Mathf.Sqrt(
                    dx * dx + dy * dy
                );

                texture.SetPixel(
                    x,
                    y,
                    distance <= resolution / 2f - 2
                        ? Color.white
                        : Color.clear
                );
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, resolution, resolution),
            new Vector2(0.5f, 0.5f),
            resolution
        );
    }
}

public class BackgroundDiscMovement : MonoBehaviour
{
    private float fallSpeed;

    public void Initialize(float speed)
    {
        fallSpeed = speed;
    }

    private void Update()
    {
        transform.position += Vector3.down *
            fallSpeed * Time.deltaTime;

        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }
}
