using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MainMenuController : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private PopupPanel quitPanel;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button quitYesButton;
    [SerializeField] private Button quitNoButton;

    [Header("Entrance")]
    [SerializeField] private RectTransform[] entranceItems;

    [SerializeField] private string gameScene = "Game";

    private void Start()
    {
        GameSettings.Quality = GameSettings.Quality;

        playButton.onClick.AddListener(() => SceneFader.Load(gameScene));
        settingsButton.onClick.AddListener(() => settingsPanel.Open());
        quitButton.onClick.AddListener(quitPanel.Show);
        quitYesButton.onClick.AddListener(Quit);
        quitNoButton.onClick.AddListener(() => quitPanel.Hide());

        PlayEntrance();
    }

    private void PlayEntrance()
    {
        for (int i = 0; i < entranceItems.Length; i++)
        {
            RectTransform item = entranceItems[i];
            float targetY = item.anchoredPosition.y;
            item.anchoredPosition += Vector2.down * 900f;
            item.DOAnchorPosY(targetY, 0.65f).SetEase(Ease.OutBack, 1.1f).SetDelay(0.15f + i * 0.1f)
                .SetLink(item.gameObject);
        }
    }

    private void Quit()
    {
        DOVirtual.DelayedCall(0.25f, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
    }
}
