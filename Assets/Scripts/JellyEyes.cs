using UnityEngine;
using DG.Tweening;

// Moves the eyes a little towards a point and blinks from time to time.
public class JellyEyes : MonoBehaviour
{
    [SerializeField] private float maxOffset = 0.09f;
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private Vector2 blinkInterval = new Vector2(1.8f, 4f);

    private Vector3 restPosition;
    private Vector3 offset;
    private Vector3 targetOffset;
    private float nextBlink;

    private void Awake()
    {
        restPosition = transform.localPosition;
        nextBlink = Random.Range(blinkInterval.x, blinkInterval.y);
    }

    private void Update()
    {
        offset = Vector3.Lerp(offset, targetOffset, followSpeed * Time.deltaTime);
        transform.localPosition = restPosition + offset;

        nextBlink -= Time.deltaTime;
        if (nextBlink > 0f) return;
        nextBlink = Random.Range(blinkInterval.x, blinkInterval.y);
        transform.DOKill(true);
        transform.DOScaleY(0.1f, 0.07f).SetLoops(2, LoopType.Yoyo).SetLink(gameObject);
    }

    // Direction can be longer than 1; it is limited to the eye socket.
    public void LookTowards(Vector2 direction)
    {
        targetOffset = Vector2.ClampMagnitude(direction, 1f) * maxOffset;
    }

    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }
}
