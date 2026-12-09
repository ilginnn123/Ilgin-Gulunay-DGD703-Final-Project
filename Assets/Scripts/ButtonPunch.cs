using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            transform.DOComplete();
            transform.DOPunchScale(Vector3.one * 0.25f, 0.3f, 8, 0.8f);
        });
    }
}