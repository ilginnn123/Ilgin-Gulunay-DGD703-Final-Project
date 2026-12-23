using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BackToMenuButton : MonoBehaviour
{
    [SerializeField] private string menuScene = "MainMenu";

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(() => SceneFader.Load(menuScene));
    }
}
