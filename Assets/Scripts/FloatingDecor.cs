using UnityEngine;
using DG.Tweening;

public class FloatingDecor : MonoBehaviour
{
    [SerializeField] private float height = 26f;
    [SerializeField] private float tilt = 10f;
    [SerializeField] private float duration = 2f;

    private void Start()
    {
        RectTransform rect = (RectTransform)transform;
        float startAngle = rect.localEulerAngles.z;
        rect.DOAnchorPosY(height, duration).SetRelative().SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(gameObject);
        rect.localRotation = Quaternion.Euler(0f, 0f, startAngle - tilt);
        rect.DOLocalRotate(new Vector3(0f, 0f, startAngle + tilt), duration * 1.3f).SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(gameObject);
    }
}
