using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class FallingItem : MonoBehaviour
{
    [SerializeField] private bool isBomb;
    [SerializeField] private Color burstColor = Color.white;

    private static readonly List<FallingItem> Items = new List<FallingItem>();

    private float speed;
    private float spin;
    private float groundY;
    private bool isDone;

    private void OnEnable()
    {
        Items.Add(this);
    }

    private void OnDisable()
    {
        Items.Remove(this);
    }

    public static FallingItem FindClosestCandy(Vector3 position)
    {
        FallingItem closest = null;
        float closestDistance = float.MaxValue;
        foreach (FallingItem item in Items)
        {
            if (item.isBomb || item.isDone) continue;
            float distance = (item.transform.position - position).sqrMagnitude;
            if (distance >= closestDistance) continue;
            closest = item;
            closestDistance = distance;
        }
        return closest;
    }

    public static void ClearAll()
    {
        foreach (FallingItem item in Items)
        {
            if (!item.isDone) item.Vanish();
        }
    }

    // Removes every bomb inside the radius and returns where they were.
    public static List<Vector3> ClearBombs(Vector3 center, float radius)
    {
        List<Vector3> positions = new List<Vector3>();
        foreach (FallingItem item in Items)
        {
            if (!item.isBomb || item.isDone || Vector2.Distance(item.transform.position, center) > radius) continue;
            positions.Add(item.transform.position);
            item.Vanish();
        }
        return positions;
    }

    public void Launch(float fallSpeed, float ground)
    {
        speed = fallSpeed;
        groundY = ground;
        spin = isBomb ? 0f : Random.Range(-160f, 160f);

        Vector3 scale = transform.localScale;
        transform.localScale = Vector3.zero;
        transform.DOScale(scale, 0.25f).SetEase(Ease.OutBack).SetLink(gameObject);
        if (isBomb)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, -12f);
            transform.DORotate(new Vector3(0f, 0f, 12f), 0.35f).SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }
    }

    private void Update()
    {
        if (isDone) return;

        transform.position += Vector3.down * speed * Time.deltaTime;
        transform.Rotate(0f, 0f, spin * Time.deltaTime);

        if (GameManager.Instance.HasEnded) Vanish();
        else if (transform.position.y < groundY + 0.3f) Land();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDone || !GameManager.Instance.IsPlaying || !other.CompareTag("Player")) return;

        if (isBomb) GameManager.Instance.HitBomb(transform.position);
        else GameManager.Instance.CollectCandy(transform.position, burstColor);

        isDone = true;
        Destroy(gameObject);
    }

    private void Land()
    {
        isDone = true;
        if (!isBomb) GameManager.Instance.MissCandy();
        transform.DOKill();
        transform.DORotate(Vector3.zero, 0.08f).SetLink(gameObject);
        Vector3 scale = transform.localScale;
        DOTween.Sequence().SetLink(gameObject)
            .Append(transform.DOScale(new Vector3(scale.x * 1.35f, scale.y * 0.5f, 1f), 0.09f))
            .Append(transform.DOScale(0f, 0.22f).SetEase(Ease.InBack))
            .OnComplete(() => Destroy(gameObject));
    }

    private void Vanish()
    {
        isDone = true;
        transform.DOKill();
        transform.DOScale(0f, 0.2f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
            .OnComplete(() => Destroy(gameObject));
    }
}
