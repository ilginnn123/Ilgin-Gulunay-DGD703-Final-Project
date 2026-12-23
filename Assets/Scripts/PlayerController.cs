using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float maxSpeed = 13f;
    [SerializeField] private float acceleration = 70f;
    [SerializeField] private float edgePadding = 1f;
    [SerializeField] private float maxX = 7.5f;

    [Header("Growing")]
    [SerializeField] private int maxFullness = 8;
    [SerializeField] private int fullnessToBurst = 4;
    [SerializeField] private float growthPerCandy = 0.085f;
    [SerializeField, Range(0f, 1f)] private float slowestSpeed = 0.6f;
    [SerializeField] private float burstRadius = 3f;
    [SerializeField] private float radiusPerCandy = 0.35f;

    [Header("Look")]
    [SerializeField] private Transform visual;
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Sprite happySprite;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite winSprite;
    [SerializeField] private Sprite sadSprite;
    [SerializeField] private JellyEyes eyes;
    [SerializeField] private float leanAngle = 12f;
    [SerializeField] private float mouthOpenDistance = 3f;

    [Header("Scene")]
    [SerializeField] private WorldBackground background;
    [SerializeField] private Camera gameCamera;

    private float velocity;
    private int fullness;
    private bool hasSpecialFace;
    private Tween faceTween;

    public bool CanBurst => fullness >= fullnessToBurst;
    public float Fullness => (float)fullness / maxFullness;
    private float Size => 1f + fullness * growthPerCandy;

    private void Start()
    {
        StartWobble();
    }

    private void Update()
    {
        float input = GameManager.Instance.IsPlaying ? ReadInput() : 0f;
        float speed = maxSpeed * Mathf.Lerp(1f, slowestSpeed, Fullness);
        velocity = Mathf.MoveTowards(velocity, input * speed, acceleration * Time.deltaTime);

        float limit = Mathf.Min(maxX, gameCamera.orthographicSize * gameCamera.aspect - edgePadding * Size);
        float x = transform.position.x + velocity * Time.deltaTime;
        if (Mathf.Abs(x) > limit)
        {
            x = Mathf.Clamp(x, -limit, limit);
            velocity = 0f;
        }
        transform.position = new Vector3(x, background.GroundY, 0f);

        Quaternion lean = Quaternion.Euler(0f, 0f, -velocity / maxSpeed * leanAngle);
        visual.localRotation = Quaternion.Lerp(visual.localRotation, lean, 12f * Time.deltaTime);

        LookAtCandy();
        if (GameManager.Instance.IsPlaying && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) Burst();
    }

    private void LookAtCandy()
    {
        Vector3 eyePosition = eyes.transform.position;
        FallingItem candy = FallingItem.FindClosestCandy(eyePosition);
        Vector2 direction = candy != null ? (Vector2)(candy.transform.position - eyePosition) : Vector2.zero;
        eyes.LookTowards(direction / 3f);

        if (hasSpecialFace) return;
        bool isClose = candy != null && direction.magnitude < mouthOpenDistance * Size;
        body.sprite = isClose ? openSprite : happySprite;
    }

    private void Burst()
    {
        if (!CanBurst) return;
        float radius = burstRadius + fullness * radiusPerCandy;
        fullness = 0;
        UpdateSize(0.7f, Ease.OutElastic);
        ShowFace(winSprite, 0.5f);
        Squash(new Vector3(0.7f, 1.45f, 1f));
        GameManager.Instance.BurstJelly(transform.position + Vector3.up, radius);
    }

    private void UpdateSize(float duration, Ease ease)
    {
        transform.DOKill();
        transform.DOScale(Size, duration).SetEase(ease).SetLink(gameObject);
    }

    private float ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return 0f;

        float input = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input += 1f;
        return input;
    }

    public void OnCandy(bool grow)
    {
        if (grow && fullness < maxFullness)
        {
            fullness++;
            UpdateSize(0.3f, Ease.OutBack);
        }
        ShowFace(winSprite, 0.35f);
        Squash(new Vector3(1.25f, 0.75f, 1f));
    }

    public void OnBomb()
    {
        ShowFace(sadSprite, 0.9f);
        Squash(new Vector3(1.4f, 0.55f, 1f));
        body.DOKill();
        body.color = Color.white;
        body.DOFade(0.35f, 0.1f).SetLoops(8, LoopType.Yoyo).SetLink(gameObject);
    }

    public void OnGameEnd(bool won)
    {
        faceTween?.Kill();
        SetSpecialFace(won ? winSprite : sadSprite);
        if (won) visual.DOLocalJump(Vector3.zero, 1.6f, 3, 1.4f).SetUpdate(true).SetLink(gameObject);
    }

    private void ShowFace(Sprite face, float duration)
    {
        faceTween?.Kill();
        SetSpecialFace(face);
        faceTween = DOVirtual.DelayedCall(duration, ClearSpecialFace, false).SetLink(gameObject);
    }

    private void SetSpecialFace(Sprite face)
    {
        hasSpecialFace = true;
        body.sprite = face;
        eyes.SetVisible(false);
    }

    private void ClearSpecialFace()
    {
        hasSpecialFace = false;
        body.sprite = happySprite;
        eyes.SetVisible(true);
    }

    private void Squash(Vector3 scale)
    {
        visual.DOKill();
        DOTween.Sequence().SetTarget(visual).SetLink(gameObject)
            .Append(visual.DOScale(scale, 0.07f))
            .Append(visual.DOScale(1f, 0.5f).SetEase(Ease.OutElastic))
            .OnComplete(StartWobble);
    }

    private void StartWobble()
    {
        visual.DOScale(new Vector3(1.05f, 0.95f, 1f), 0.5f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }
}
