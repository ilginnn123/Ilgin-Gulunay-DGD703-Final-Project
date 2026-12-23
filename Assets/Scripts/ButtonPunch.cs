using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float punchStrength = 0.2f;
    [SerializeField] private float hoverScale = 1.06f;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Punch);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;
        AudioManager.Play(Sfx.Hover);
        ScaleTo(hoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ScaleTo(1f);
    }

    private void ScaleTo(float scale)
    {
        transform.DOKill();
        transform.DOScale(scale, 0.18f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }

    private void Punch()
    {
        // Without this, Space would press the last clicked button again during the game.
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        AudioManager.Play(Sfx.Click);
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(Vector3.one * punchStrength, 0.3f, 8, 0.8f)
            .SetUpdate(true).SetLink(gameObject);
    }
}
