using System;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class PopupPanel : MonoBehaviour
{
    [SerializeField] private RectTransform window;
    [SerializeField] private RectTransform[] items;
    [SerializeField] private float openDuration = 0.4f;
    [SerializeField] private float closeDuration = 0.18f;

    private CanvasGroup group;

    public bool IsOpen { get; private set; }

    public void Show()
    {
        if (IsOpen) return;
        IsOpen = true;
        gameObject.SetActive(true);
        if (group == null) group = GetComponent<CanvasGroup>();

        KillTweens();
        AudioManager.Play(Sfx.Open);
        group.interactable = true;
        group.alpha = 0f;
        window.localScale = Vector3.one * 0.6f;
        group.DOFade(1f, 0.2f).SetUpdate(true).SetLink(gameObject);
        window.DOScale(1f, openDuration).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);

        for (int i = 0; i < items.Length; i++)
        {
            items[i].localScale = Vector3.zero;
            items[i].DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetDelay(0.12f + i * 0.07f)
                .SetUpdate(true).SetLink(gameObject);
        }
    }

    public void Hide(Action onHidden = null)
    {
        if (!IsOpen) return;
        IsOpen = false;

        KillTweens();
        AudioManager.Play(Sfx.Close);
        group.interactable = false;
        group.DOFade(0f, closeDuration).SetUpdate(true).SetLink(gameObject);
        window.DOScale(0.75f, closeDuration).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
                onHidden?.Invoke();
            });
    }

    private void KillTweens()
    {
        group.DOKill();
        window.DOKill();
        foreach (RectTransform item in items) item.DOKill();
    }
}
