using UnityEngine;
using DG.Tweening;

public class TitleBreathing : MonoBehaviour
{
    void Start()
    {
        transform.DOScale(1.06f, 1.6f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}