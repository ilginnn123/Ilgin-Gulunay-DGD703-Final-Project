using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SplashController : MonoBehaviour
{
    [Header("Logo")]
    [SerializeField] private LogoAnimator logo;

    [Header("Loading Bar")]
    [SerializeField] private RectTransform barBackground;
    [SerializeField] private RectTransform barFill;
    [SerializeField] private RectTransform barStripes;
    [SerializeField] private float emptyWidth = 58f;
    [SerializeField] private float fullWidth = 870f;
    [SerializeField] private TMP_Text loadingText;

    [Header("Jelly")]
    [SerializeField] private RectTransform jelly;
    [SerializeField] private Image jellyImage;
    [SerializeField] private Sprite jellyWinSprite;
    [SerializeField] private UIBurst readyBurst;

    [Header("Timing")]
    [SerializeField] private float loadDuration = 3f;
    [SerializeField] private string nextScene = "MainMenu";

    private float progress;

    private void Start()
    {
        CanvasGroup barGroup = barBackground.GetComponent<CanvasGroup>();
        barGroup.alpha = 0f;
        barBackground.localScale = Vector3.one * 0.6f;
        ShowProgress(0f);

        barStripes.DOAnchorPosX(-128f, 0.9f).SetRelative().SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart).SetLink(gameObject);

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.AppendInterval(0.35f);
        sequence.AppendCallback(() => logo.PlayIntro());
        sequence.AppendInterval(1f);
        sequence.Append(barGroup.DOFade(1f, 0.25f));
        sequence.Join(barBackground.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        sequence.AppendCallback(StartHopping);
        sequence.Append(DOTween.To(() => progress, ShowProgress, 1f, loadDuration).SetEase(Ease.InOutSine));
        sequence.AppendCallback(ShowReady);
        sequence.AppendInterval(0.9f);
        sequence.OnComplete(() => SceneFader.Load(nextScene));
    }

    private void ShowProgress(float value)
    {
        progress = value;
        float width = Mathf.Lerp(emptyWidth, fullWidth, value);
        barFill.sizeDelta = new Vector2(width, barFill.sizeDelta.y);
        jelly.anchoredPosition = new Vector2(barFill.anchoredPosition.x + width - emptyWidth * 0.5f, jelly.anchoredPosition.y);
        loadingText.text = "Loading... " + Mathf.RoundToInt(value * 100f) + "%";
    }

    private void StartHopping()
    {
        RectTransform body = jellyImage.rectTransform;
        body.DOAnchorPosY(34f, 0.26f).SetRelative().SetEase(Ease.OutQuad)
            .SetLoops(-1, LoopType.Yoyo).SetLink(body.gameObject);
        body.DOScale(new Vector3(0.93f, 1.08f, 1f), 0.26f).SetEase(Ease.OutQuad)
            .SetLoops(-1, LoopType.Yoyo).SetLink(body.gameObject);
    }

    private void ShowReady()
    {
        AudioManager.Play(Sfx.Ready);
        loadingText.text = "Ready!";
        loadingText.transform.DOPunchScale(Vector3.one * 0.35f, 0.4f, 6, 0.8f).SetLink(gameObject);
        barBackground.DOPunchScale(new Vector3(0.08f, 0.3f, 0f), 0.45f, 7, 0.8f).SetLink(gameObject);
        logo.Cheer();

        RectTransform body = jellyImage.rectTransform;
        body.DOKill();
        body.localScale = Vector3.one;
        body.anchoredPosition = Vector2.zero;
        jellyImage.sprite = jellyWinSprite;
        body.DOJumpAnchorPos(Vector2.zero, 110f, 1, 0.55f).SetLink(body.gameObject);
        body.DORotate(new Vector3(0f, 0f, -360f), 0.55f, RotateMode.FastBeyond360).SetLink(body.gameObject);
        readyBurst.Play();
    }
}
