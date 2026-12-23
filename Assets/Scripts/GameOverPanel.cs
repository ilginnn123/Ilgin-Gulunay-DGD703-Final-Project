using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(PopupPanel))]
public class GameOverPanel : MonoBehaviour
{
    [Header("Result")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text candyText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private Image jellyImage;
    [SerializeField] private Sprite winSprite;
    [SerializeField] private Sprite loseSprite;

    [Header("Stars")]
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite starFull;
    [SerializeField] private Sprite starEmpty;

    [Header("Win Effects")]
    [SerializeField] private RectTransform rays;
    [SerializeField] private UIBurst confetti;

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private string gameScene = "Game";

    public void Show(bool won, int score, int candies, int goal, int bestCombo, int lives)
    {
        restartButton.onClick.AddListener(() => SceneFader.Load(gameScene));

        titleText.text = won ? "YOU WIN!" : "GAME OVER";
        candyText.text = "Candies: " + candies + " / " + goal;
        comboText.text = "Best combo: " + bestCombo;
        scoreText.text = "Score: 0";
        jellyImage.sprite = won ? winSprite : loseSprite;
        rays.gameObject.SetActive(won);

        GetComponent<PopupPanel>().Show();
        AudioManager.Play(won ? Sfx.Win : Sfx.Lose);

        CountScore(score);
        AnimateJelly(won);
        ShowStars(won ? lives : 0);
        if (won) PlayWinEffects();
    }

    private void CountScore(int score)
    {
        int shown = 0;
        DOTween.To(() => shown, value =>
        {
            shown = value;
            scoreText.text = "Score: " + value;
        }, score, 0.9f).SetDelay(0.4f).SetEase(Ease.OutCubic).SetLink(gameObject)
            .OnComplete(() => scoreText.transform.DOPunchScale(Vector3.one * 0.25f, 0.35f, 6).SetLink(gameObject));
    }

    private void ShowStars(int earned)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].sprite = starEmpty;
            if (i >= earned) continue;

            Image star = stars[i];
            DOVirtual.DelayedCall(0.7f + i * 0.25f, () =>
            {
                AudioManager.Play(Sfx.Pop, 1f + star.transform.GetSiblingIndex() * 0.15f);
                star.sprite = starFull;
                star.transform.localScale = Vector3.one * 2f;
                star.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack).SetLink(gameObject);
            }).SetLink(gameObject);
        }
    }

    private void AnimateJelly(bool won)
    {
        RectTransform jelly = jellyImage.rectTransform;
        if (won)
        {
            jelly.DOAnchorPosY(38f, 0.38f).SetRelative().SetEase(Ease.OutQuad)
                .SetLoops(-1, LoopType.Yoyo).SetDelay(0.5f).SetLink(gameObject);
        }
        else
        {
            jelly.DOLocalRotate(new Vector3(0f, 0f, 6f), 1.1f).From(new Vector3(0f, 0f, -6f))
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }
    }

    private void PlayWinEffects()
    {
        rays.DORotate(new Vector3(0f, 0f, -360f), 14f, RotateMode.FastBeyond360).SetEase(Ease.Linear)
            .SetLoops(-1).SetLink(gameObject);
        confetti.Play();
        DOVirtual.DelayedCall(0.7f, confetti.Play).SetLink(gameObject);
    }
}
