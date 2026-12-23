using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Image))]
public class JellyMascot : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite happySprite;
    [SerializeField] private JellyEyes eyes;
    [SerializeField] private float jumpHeight = 120f;
    [SerializeField] private float lookDistance = 400f;

    private Image image;
    private RectTransform rect;
    private Vector2 startPosition;
    private bool isJumping;

    private void Start()
    {
        image = GetComponent<Image>();
        rect = (RectTransform)transform;
        startPosition = rect.anchoredPosition;
        StartWobble();
    }

    private void Update()
    {
        if (Mouse.current == null) return;
        Vector2 toMouse = Mouse.current.position.ReadValue() - (Vector2)eyes.transform.position;
        eyes.LookTowards(toMouse / lookDistance);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isJumping) return;
        isJumping = true;

        AudioManager.Play(Sfx.Collect);
        rect.DOKill();
        rect.localScale = Vector3.one;
        image.sprite = happySprite;
        eyes.SetVisible(false);

        DOTween.Sequence().SetLink(gameObject)
            .Append(rect.DOScale(new Vector3(1.2f, 0.75f, 1f), 0.1f))
            .Append(rect.DOScale(new Vector3(0.9f, 1.12f, 1f), 0.12f))
            .Join(rect.DOJumpAnchorPos(startPosition, jumpHeight, 1, 0.5f))
            .Append(rect.DOScale(new Vector3(1.2f, 0.78f, 1f), 0.08f))
            .Append(rect.DOScale(1f, 0.5f).SetEase(Ease.OutElastic))
            .OnComplete(() =>
            {
                image.sprite = idleSprite;
                eyes.SetVisible(true);
                isJumping = false;
                StartWobble();
            });
    }

    private void StartWobble()
    {
        rect.DOScale(new Vector3(1.05f, 0.94f, 1f), 0.8f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }
}
