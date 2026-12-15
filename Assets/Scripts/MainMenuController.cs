using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

public class MainMenuController : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private RectTransform settingsWindow;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;

    [Header("Settings Controls")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private AudioSource musicSource;

    [SerializeField] private string gameScene = "Game";

    private const string VolumeKey = "Volume";
    private const string MusicKey = "Music";
    private const string QualityKey = "Quality";

    private void Start()
    {
        float volume = PlayerPrefs.GetFloat(VolumeKey, 0.7f);
        bool music = PlayerPrefs.GetInt(MusicKey, 1) == 1;
        int quality = PlayerPrefs.GetInt(QualityKey, 2);

        volumeSlider.SetValueWithoutNotify(volume);
        musicToggle.SetIsOnWithoutNotify(music);
        qualityDropdown.SetValueWithoutNotify(quality);
        ApplyVolume(volume);
        ApplyMusic(music);
        ApplyQuality(quality);

        volumeSlider.onValueChanged.AddListener(v =>
        {
            ApplyVolume(v);
            PlayerPrefs.SetFloat(VolumeKey, v);
        });
        musicToggle.onValueChanged.AddListener(on =>
        {
            ApplyMusic(on);
            PlayerPrefs.SetInt(MusicKey, on ? 1 : 0);
        });
        qualityDropdown.onValueChanged.AddListener(i =>
        {
            ApplyQuality(i);
            PlayerPrefs.SetInt(QualityKey, i);
        });

        playButton.onClick.AddListener(Play);
        settingsButton.onClick.AddListener(OpenSettings);
        backButton.onClick.AddListener(CloseSettings);
        quitButton.onClick.AddListener(Quit);

        settingsPanel.SetActive(false);
    }

    private void OpenSettings()
    {
        settingsPanel.SetActive(true);
        panelGroup.DOKill();
        settingsWindow.DOKill();
        panelGroup.alpha = 0f;
        settingsWindow.localScale = Vector3.one * 0.7f;
        panelGroup.DOFade(1f, 0.25f);
        settingsWindow.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
    }

    private void CloseSettings()
    {
        panelGroup.DOKill();
        settingsWindow.DOKill();
        panelGroup.DOFade(0f, 0.15f);
        settingsWindow.DOScale(0.8f, 0.15f).SetEase(Ease.InBack)
            .OnComplete(() => settingsPanel.SetActive(false));
    }

    private void Play()
    {
        DOVirtual.DelayedCall(0.25f, () => SceneManager.LoadScene(gameScene));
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

    private void ApplyVolume(float v) { AudioListener.volume = v; }

    private void ApplyMusic(bool on)
    {
        if (musicSource != null) musicSource.mute = !on;
    }

    private void ApplyQuality(int index)
    {
        int max = QualitySettings.names.Length - 1;
        int level = Mathf.RoundToInt(index / 2f * max);
        QualitySettings.SetQualityLevel(level, true);
    }
}