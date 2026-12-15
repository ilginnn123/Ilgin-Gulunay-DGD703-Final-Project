using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

[RequireComponent(typeof(Button))]
public class BackToMenuButton : MonoBehaviour
{
    [SerializeField] private string menuScene = "MainMenu";

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(GoBack);
    }

    private void GoBack()
    {
        transform.DOComplete();
        transform.DOPunchScale(Vector3.one * 0.25f, 0.3f, 8, 0.8f)
            .SetLink(gameObject);
        DOVirtual.DelayedCall(0.35f, () => SceneManager.LoadScene(menuScene));
    }
}