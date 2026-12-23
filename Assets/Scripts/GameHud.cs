using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class GameHud : MonoBehaviour
{
    [Header("Score")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private RectTransform scoreIcon;
    [SerializeField] private RectTransform goalFill;
    [SerializeField] private TMP_Text goalText;
    [SerializeField] private float goalEmptyWidth = 30f;
    [SerializeField] private float goalFullWidth = 420f;

    [Header("Time")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private RectTransform timeIcon;
    [SerializeField] private Color warningColor;
    [SerializeField] private int warningSeconds = 10;

    [Header("Combo and Sugar Rush")]
    [SerializeField] private RectTransform comboBadge;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private RectTransform rushFill;
    [SerializeField] private RectTransform rushStripes;
    [SerializeField] private float rushEmptyWidth = 30f;
    [SerializeField] private float rushFullWidth = 314f;

    [Header("Jelly Meter")]
    [SerializeField] private RectTransform fullnessFill;
    [SerializeField] private Image fullnessImage;
    [SerializeField] private RectTransform spaceKey;
    [SerializeField] private CanvasGroup spaceGroup;
    [SerializeField] private float fullnessEmptyWidth = 30f;
    [SerializeField] private float fullnessFullWidth = 284f;
    [SerializeField] private Color fullnessColor;
    [SerializeField] private Color readyColor;

    [Header("Lives")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartScared;
    [SerializeField] private Sprite heartEmpty;
    [SerializeField] private JellySplatter splatter;
    [SerializeField] private Image hitFlash;

    [Header("Messages")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private string[] praises = { "Yummy!", "Sweet!", "Jelly-cious!" };

    [Header("Entrance")]
    [SerializeField] private RectTransform topBar;

    private int shownScore;
    private int goal;
    private int praiseIndex;
    private int shownMultiplier = 1;
    private bool isBurstReady;

    public void Setup(int candyGoal, int lives, int seconds)
    {
        goal = candyGoal;
        scoreText.text = "0";
        goalText.text = "0 / " + goal;
        timeText.text = seconds.ToString();
        goalFill.sizeDelta = new Vector2(goalEmptyWidth, goalFill.sizeDelta.y);
        for (int i = 0; i < hearts.Length; i++) hearts[i].sprite = i < lives ? heartFull : heartEmpty;
        messageText.transform.localScale = Vector3.zero;
        comboBadge.localScale = Vector3.zero;
        spaceGroup.alpha = 0.35f;
        SetRush(0f, false);
        SetFullness(0f, false);
        rushStripes.DOAnchorPosX(-128f, 0.8f).SetRelative().SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart).SetLink(gameObject);

        topBar.anchoredPosition += Vector2.up * 220f;
        topBar.DOAnchorPosY(-220f, 0.6f).SetRelative().SetEase(Ease.OutBack).SetDelay(0.3f).SetLink(gameObject);

        hearts[0].transform.parent.DOScale(1.05f, 0.5f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    public void PlayCountdown(Action onFinished)
    {
        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.AppendInterval(0.7f);
        foreach (string step in new[] { "3", "2", "1" })
        {
            sequence.AppendCallback(() =>
            {
                AudioManager.Play(Sfx.Tick);
                ShowMessage(step, 0.4f);
            });
            sequence.AppendInterval(0.7f);
        }
        sequence.AppendCallback(() =>
        {
            AudioManager.Play(Sfx.Ready);
            ShowMessage("GO!", 0.5f);
            onFinished();
        });
    }

    public void SetScore(int score, int candies)
    {
        DOTween.Kill(scoreText);
        DOTween.To(() => shownScore, value =>
        {
            shownScore = value;
            scoreText.text = value.ToString();
        }, score, 0.3f).SetTarget(scoreText).SetLink(gameObject);

        Punch(scoreText.transform, 0.35f);
        Punch(scoreIcon, 0.3f);

        goalText.text = candies + " / " + goal;
        float width = Mathf.Lerp(goalEmptyWidth, goalFullWidth, (float)candies / goal);
        goalFill.DOKill();
        goalFill.DOSizeDelta(new Vector2(width, goalFill.sizeDelta.y), 0.4f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    public void SetCombo(int combo, int multiplier)
    {
        if (multiplier > 1)
        {
            comboText.text = "x" + multiplier;
            comboBadge.DOKill();
            comboBadge.localScale = Vector3.one;
            float strength = multiplier > shownMultiplier ? 0.6f : 0.2f;
            comboBadge.DOPunchScale(Vector3.one * strength, 0.35f, 7, 0.8f).SetLink(gameObject);
        }
        else if (shownMultiplier > 1)
        {
            comboBadge.DOKill();
            comboBadge.DOScale(0f, 0.25f).SetEase(Ease.InBack).SetLink(gameObject);
        }
        shownMultiplier = multiplier;
    }

    public void SetRush(float charge, bool isRush)
    {
        float width = Mathf.Lerp(rushEmptyWidth, rushFullWidth, charge);
        float step = isRush ? 1f : 10f * Time.deltaTime;
        rushFill.sizeDelta = new Vector2(Mathf.Lerp(rushFill.sizeDelta.x, width, step), rushFill.sizeDelta.y);
        if (isRush) goalText.text = "BONUS!";
    }

    public void SetFullness(float fullness, bool canBurst)
    {
        float width = Mathf.Lerp(fullnessEmptyWidth, fullnessFullWidth, fullness);
        fullnessFill.sizeDelta = new Vector2(Mathf.Lerp(fullnessFill.sizeDelta.x, width, 12f * Time.deltaTime), fullnessFill.sizeDelta.y);
        if (canBurst == isBurstReady) return;

        isBurstReady = canBurst;
        fullnessImage.DOColor(canBurst ? readyColor : fullnessColor, 0.2f).SetLink(gameObject);
        spaceGroup.DOFade(canBurst ? 1f : 0.35f, 0.2f).SetLink(gameObject);
        spaceKey.DOKill();
        spaceKey.localScale = Vector3.one;
        if (canBurst)
        {
            spaceKey.DOScale(1.14f, 0.32f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }
    }

    public void SetTime(int seconds)
    {
        timeText.text = seconds.ToString();
        if (seconds > warningSeconds) return;

        AudioManager.Play(Sfx.Tick);
        timeText.color = warningColor;
        Punch(timeText.transform, 0.4f);
        timeIcon.DOComplete();
        timeIcon.DOPunchRotation(new Vector3(0f, 0f, 18f), 0.5f, 12).SetLink(gameObject);
    }

    public void SetLives(int lives)
    {
        Image heart = hearts[lives];
        heart.transform.DOKill();
        DOTween.Sequence().SetLink(gameObject)
            .Append(heart.transform.DOScale(1.5f, 0.12f))
            .AppendCallback(() => heart.sprite = heartEmpty)
            .Append(heart.transform.DOScale(1f, 0.45f).SetEase(Ease.OutElastic));
        heart.transform.DOShakeRotation(0.4f, new Vector3(0f, 0f, 30f)).SetLink(gameObject);

        for (int i = 0; i < lives; i++) hearts[i].sprite = lives == 1 ? heartScared : heartFull;
        if (lives == 1)
        {
            hearts[0].transform.DOShakeRotation(0.6f, new Vector3(0f, 0f, 14f), 14).SetLoops(-1).SetLink(gameObject);
        }
        splatter.Play();

        hitFlash.DOKill();
        hitFlash.DOFade(0.45f, 0.06f).SetLink(gameObject)
            .OnComplete(() => hitFlash.DOFade(0f, 0.35f).SetLink(gameObject));
    }

    public void ShowPraise()
    {
        ShowMessage(praises[praiseIndex++ % praises.Length], 0.6f);
    }

    public void ShowRushMessage()
    {
        ShowMessage("SUGAR RUSH!", 0.9f);
    }

    private void ShowMessage(string message, float holdTime)
    {
        Transform target = messageText.transform;
        DOTween.Kill(target);
        messageText.text = message;
        target.localScale = Vector3.zero;
        DOTween.Sequence().SetTarget(target).SetLink(gameObject)
            .Append(target.DOScale(1f, 0.25f).SetEase(Ease.OutBack))
            .AppendInterval(holdTime - 0.25f)
            .Append(target.DOScale(0f, 0.15f).SetEase(Ease.InBack));
    }

    private void Punch(Transform target, float strength)
    {
        target.DOComplete();
        target.DOPunchScale(Vector3.one * strength, 0.3f, 6, 0.8f).SetLink(gameObject);
    }
}
