using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Image))]
public class SceneFader : MonoBehaviour
{
    [SerializeField] private float fadeInDuration = 0.45f;
    [SerializeField] private float fadeOutDuration = 0.35f;
    [SerializeField] private float inputDelay = 0.5f;

    private static SceneFader current;

    private Image overlay;
    private bool isLoading;

    private void Awake()
    {
        current = this;
        overlay = GetComponent<Image>();
        SetAlpha(1f);
    }

    private void Start()
    {
        // Blocks clicks until the new screen is ready, so a double click cannot hit its buttons.
        overlay.raycastTarget = true;
        overlay.DOFade(0f, fadeInDuration).SetUpdate(true).SetLink(gameObject);
        DOVirtual.DelayedCall(fadeInDuration + inputDelay, UnlockInput).SetLink(gameObject);
    }

    private void UnlockInput()
    {
        if (!isLoading) overlay.raycastTarget = false;
    }

    public static void Load(string sceneName)
    {
        if (current == null)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
            return;
        }
        current.FadeAndLoad(sceneName);
    }

    private void FadeAndLoad(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;

        AudioManager.Play(Sfx.Whoosh);
        overlay.raycastTarget = true;
        overlay.DOKill();
        overlay.DOFade(1f, fadeOutDuration).SetDelay(0.2f).SetUpdate(true).SetLink(gameObject)
            .OnComplete(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(sceneName);
            });
    }

    private void SetAlpha(float alpha)
    {
        Color color = overlay.color;
        color.a = alpha;
        overlay.color = color;
    }
}
