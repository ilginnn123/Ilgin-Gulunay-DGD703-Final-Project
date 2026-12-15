using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

public class SplashController : MonoBehaviour
{
    [SerializeField] private TMP_Text logoText;
    [SerializeField] private Image barFill;
    [SerializeField] private RectTransform barBackground;
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float loadDuration = 3f;
    [SerializeField] private string nextScene = "MainMenu";

    private void Start()
    {
        barFill.fillAmount = 0f;
        logoText.transform.localScale = Vector3.one * 0.3f;
        logoText.alpha = 0f;

        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        seq.Append(logoText.transform.DOScale(1f, 0.8f).SetEase(Ease.OutBack));
        seq.Join(DOTween.To(() => logoText.alpha, x => logoText.alpha = x, 1f, 0.6f));
        seq.Append(barFill.DOFillAmount(1f, loadDuration).SetEase(Ease.InOutSine));
        seq.Append(barBackground.DOPunchScale(new Vector3(0.15f, 0.4f, 0f), 0.4f, 8, 0.8f));
        seq.Join(logoText.transform.DOPunchScale(Vector3.one * 0.12f, 0.4f, 8, 0.8f));
        seq.AppendInterval(0.15f);
        seq.Append(fadeOverlay.DOFade(1f, 0.5f));
        seq.OnComplete(() => SceneManager.LoadScene(nextScene));
    }
}