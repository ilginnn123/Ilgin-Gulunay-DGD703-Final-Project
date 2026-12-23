using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

// Throws jelly on the screen; it sticks, slides down and fades.
public class JellySplatter : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private int count = 3;
    [SerializeField] private Vector2 sizeRange = new Vector2(230f, 400f);

    public void Play()
    {
        for (int i = 0; i < count; i++) SpawnSplat(i);
    }

    private void SpawnSplat(int index)
    {
        GameObject splat = new GameObject("Splat", typeof(RectTransform), typeof(Image));
        RectTransform rect = (RectTransform)splat.transform;
        rect.SetParent(transform, false);

        // Left, right, then anywhere: the middle stays clear so the player can still see.
        float x = index % 2 == 0 ? Random.Range(0.06f, 0.3f) : Random.Range(0.7f, 0.94f);
        rect.anchorMin = rect.anchorMax = new Vector2(x, Random.Range(0.45f, 0.85f));
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.one * Random.Range(sizeRange.x, sizeRange.y);
        rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-14f, 14f));
        rect.localScale = Vector3.zero;

        Image image = splat.GetComponent<Image>();
        image.sprite = sprites[index % sprites.Length];
        image.raycastTarget = false;

        float delay = index * 0.06f;
        DOTween.Sequence().SetLink(splat)
            .AppendInterval(delay)
            .Append(rect.DOScale(1f, 0.22f).SetEase(Ease.OutBack))
            .AppendInterval(0.35f)
            .Append(rect.DOAnchorPosY(-Random.Range(160f, 260f), 1.5f).SetEase(Ease.InQuad))
            .Join(rect.DOScale(new Vector3(0.86f, 1.3f, 1f), 1.5f).SetEase(Ease.InSine))
            .Join(image.DOFade(0f, 0.7f).SetDelay(0.8f))
            .OnComplete(() => Destroy(splat));
    }
}
