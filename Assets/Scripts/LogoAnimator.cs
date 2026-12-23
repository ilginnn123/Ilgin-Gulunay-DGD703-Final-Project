using UnityEngine;
using DG.Tweening;

public class LogoAnimator : MonoBehaviour
{
    [SerializeField] private RectTransform[] letters;
    [SerializeField] private bool playIntroOnStart;
    [SerializeField] private float waveHeight = 14f;

    private void Start()
    {
        if (playIntroOnStart) PlayIntro();
    }

    // Letters drop in one by one with a jelly squash, then keep waving.
    public float PlayIntro()
    {
        for (int i = 0; i < letters.Length; i++)
        {
            RectTransform letter = letters[i];
            CanvasGroup group = letter.GetComponent<CanvasGroup>();
            float targetY = letter.anchoredPosition.y;
            float delay = i * 0.07f;

            group.alpha = 0f;
            letter.localScale = new Vector3(0.6f, 1.4f, 1f);
            letter.anchoredPosition += Vector2.up * 260f;

            Sequence drop = DOTween.Sequence().SetDelay(delay).SetLink(letter.gameObject);
            drop.Append(group.DOFade(1f, 0.15f));
            drop.Join(letter.DOAnchorPosY(targetY, 0.32f).SetEase(Ease.InQuad));
            drop.Append(letter.DOScale(new Vector3(1.25f, 0.7f, 1f), 0.08f));
            drop.Append(letter.DOScale(1f, 0.6f).SetEase(Ease.OutElastic));
            drop.AppendCallback(() => Wave(letter, targetY));
        }
        return letters.Length * 0.07f + 0.6f;
    }

    public void Cheer()
    {
        for (int i = 0; i < letters.Length; i++)
        {
            letters[i].DOPunchScale(new Vector3(0.18f, 0.28f, 0f), 0.45f, 6, 0.8f)
                .SetDelay(i * 0.03f).SetLink(letters[i].gameObject);
        }
    }

    private void Wave(RectTransform letter, float baseY)
    {
        letter.DOAnchorPosY(baseY + waveHeight, 0.9f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetLink(letter.gameObject);
    }
}
