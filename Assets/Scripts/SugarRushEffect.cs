using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SugarRushEffect : MonoBehaviour
{
    [Header("World")]
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private SpriteRenderer rays;
    [SerializeField] private Color backgroundTint;
    [SerializeField] private float raysAlpha = 0.45f;

    [Header("Screen")]
    [SerializeField] private Image frame;
    [SerializeField] private Color[] frameColors;

    private Sequence frameLoop;

    private void Start()
    {
        rays.transform.DORotate(new Vector3(0f, 0f, -360f), 9f, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear).SetLoops(-1).SetLink(gameObject);
    }

    public void Play()
    {
        background.DOColor(backgroundTint, 0.3f).SetLink(gameObject);
        rays.DOFade(raysAlpha, 0.3f).SetLink(gameObject);

        frame.color = frameColors[0];
        frameLoop = DOTween.Sequence().SetLoops(-1).SetLink(gameObject);
        for (int i = 1; i <= frameColors.Length; i++)
        {
            frameLoop.Append(frame.DOColor(frameColors[i % frameColors.Length], 0.35f));
        }
    }

    public void Stop()
    {
        frameLoop?.Kill();
        frame.DOFade(0f, 0.4f).SetLink(gameObject);
        rays.DOFade(0f, 0.4f).SetLink(gameObject);
        background.DOColor(Color.white, 0.4f).SetLink(gameObject);
    }
}
