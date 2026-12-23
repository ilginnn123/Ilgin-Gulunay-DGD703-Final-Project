using TMPro;
using UnityEngine;
using DG.Tweening;

public class WorldEffects : MonoBehaviour
{
    [SerializeField] private SpriteRenderer piecePrefab;
    [SerializeField] private TextMeshPro popupPrefab;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private SpriteRenderer ringPrefab;
    [SerializeField] private Color[] explosionColors;
    [SerializeField] private Color[] jellyColors;

    public void PlayCollect(Vector3 position, Color color, string label)
    {
        Burst(position, 10, 1.6f, color, Color.white);

        ShowPopup(position, label);
    }

    public void PlayBombPop(Vector3 position, string label)
    {
        Burst(position, 14, 1.8f, explosionColors);
        ShowPopup(position, label);
    }

    // Shockwave that shows how far the burst reaches.
    public void PlayJellyBurst(Vector3 position, float radius)
    {
        Burst(position, 34, radius, jellyColors);

        SpriteRenderer ring = Instantiate(ringPrefab, position, Quaternion.identity, transform);
        float fullScale = radius / ring.sprite.bounds.extents.x;
        ring.transform.localScale = Vector3.zero;
        ring.transform.DOScale(fullScale, 0.45f).SetEase(Ease.OutCubic).SetLink(ring.gameObject);
        ring.DOFade(0f, 0.45f).SetEase(Ease.InQuad).SetLink(ring.gameObject)
            .OnComplete(() => Destroy(ring.gameObject));

        gameCamera.transform.DOComplete();
        gameCamera.transform.DOShakePosition(0.25f, new Vector3(0.12f, 0.12f, 0f), 18).SetLink(gameCamera.gameObject);
    }

    private void ShowPopup(Vector3 position, string label)
    {
        TextMeshPro popup = Instantiate(popupPrefab, position + Vector3.up * 0.6f, Quaternion.identity, transform);
        popup.text = label;
        popup.transform.localScale = Vector3.zero;
        popup.transform.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetLink(popup.gameObject);
        popup.transform.DOMoveY(1.8f, 0.8f).SetRelative().SetEase(Ease.OutCubic).SetLink(popup.gameObject);
        DOTween.To(() => popup.alpha, a => popup.alpha = a, 0f, 0.3f).SetDelay(0.5f)
            .SetLink(popup.gameObject).OnComplete(() => Destroy(popup.gameObject));
    }

    public void PlayExplosion(Vector3 position)
    {
        Burst(position, 22, 3f, explosionColors);

        Transform view = gameCamera.transform;
        view.DOComplete();
        view.DOShakePosition(0.4f, new Vector3(0.22f, 0.18f, 0f), 22).SetLink(view.gameObject);
    }

    private void Burst(Vector3 position, int count, float radius, params Color[] colors)
    {
        for (int i = 0; i < count; i++)
        {
            SpriteRenderer piece = Instantiate(piecePrefab, position, Quaternion.Euler(0f, 0f, Random.Range(0f, 90f)), transform);
            piece.color = colors[Random.Range(0, colors.Length)];
            piece.transform.localScale = Vector3.one * Random.Range(0.5f, 1.1f);

            Vector3 offset = Random.insideUnitCircle.normalized * radius * Random.Range(0.4f, 1f);
            float duration = Random.Range(0.35f, 0.6f);
            piece.transform.DOMove(position + offset, duration).SetEase(Ease.OutCubic).SetLink(piece.gameObject);
            piece.transform.DOScale(0f, duration).SetEase(Ease.InQuad).SetLink(piece.gameObject)
                .OnComplete(() => Destroy(piece.gameObject));
        }
    }
}
