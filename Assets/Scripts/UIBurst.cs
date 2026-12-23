using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UIBurst : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Color[] colors;
    [SerializeField] private int count = 24;
    [SerializeField] private float radius = 320f;
    [SerializeField] private float gravity = 260f;
    [SerializeField] private float duration = 1.1f;
    [SerializeField] private Vector2 sizeRange = new Vector2(22f, 46f);

    public void Play()
    {
        for (int i = 0; i < count; i++) SpawnPiece();
    }

    private void SpawnPiece()
    {
        GameObject piece = new GameObject("BurstPiece", typeof(RectTransform), typeof(Image));
        RectTransform rect = (RectTransform)piece.transform;
        rect.SetParent(transform, false);
        rect.sizeDelta = Vector2.one * Random.Range(sizeRange.x, sizeRange.y);
        rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        Image image = piece.GetComponent<Image>();
        image.sprite = sprites[Random.Range(0, sprites.Length)];
        image.color = colors[Random.Range(0, colors.Length)];
        image.preserveAspect = true;
        image.raycastTarget = false;

        Vector2 direction = Random.insideUnitCircle.normalized * radius * Random.Range(0.4f, 1f);
        float time = duration * Random.Range(0.7f, 1f);
        rect.DOAnchorPosX(direction.x, time).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(piece);
        DOTween.Sequence().SetUpdate(true).SetLink(piece)
            .Append(rect.DOAnchorPosY(direction.y + radius * 0.3f, time * 0.4f).SetEase(Ease.OutQuad))
            .Append(rect.DOAnchorPosY(-gravity, time * 0.6f).SetRelative().SetEase(Ease.InQuad));
        rect.DORotate(new Vector3(0f, 0f, Random.Range(-540f, 540f)), time, RotateMode.LocalAxisAdd)
            .SetUpdate(true).SetLink(piece);
        rect.DOScale(0f, time * 0.35f).SetDelay(time * 0.65f).SetUpdate(true).SetLink(piece)
            .OnComplete(() => Destroy(piece));
    }
}
