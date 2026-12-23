using UnityEngine;

// Keeps the background sprite covering the camera on every aspect ratio.
[RequireComponent(typeof(SpriteRenderer))]
public class WorldBackground : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float overscan = 1.05f;
    [SerializeField, Range(0f, 1f)] private float groundLine = 0.2f;

    private SpriteRenderer spriteRenderer;
    private float lastAspect;

    public float GroundY { get; private set; }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Fit();
    }

    private void Update()
    {
        if (!Mathf.Approximately(lastAspect, targetCamera.aspect)) Fit();
    }

    private void Fit()
    {
        lastAspect = targetCamera.aspect;
        float viewHeight = targetCamera.orthographicSize * 2f;
        float viewWidth = viewHeight * lastAspect;
        Vector2 size = spriteRenderer.sprite.bounds.size;
        float scale = Mathf.Max(viewHeight / size.y, viewWidth / size.x) * overscan;
        transform.localScale = new Vector3(scale, scale, 1f);

        float bottom = -targetCamera.orthographicSize * overscan;
        transform.position = new Vector3(0f, bottom + size.y * scale * 0.5f, 10f);
        GroundY = bottom + size.y * scale * groundLine;
    }
}
