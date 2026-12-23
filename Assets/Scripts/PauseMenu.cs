using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private PopupPanel pausePanel;
    [SerializeField] private SettingsPanel settingsPanel;

    [Header("Buttons")]
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;

    private void Start()
    {
        pauseButton.onClick.AddListener(Pause);
        resumeButton.onClick.AddListener(Resume);
        settingsButton.onClick.AddListener(OpenSettings);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (settingsPanel.IsOpen) settingsPanel.Close();
        else if (pausePanel.IsOpen) Resume();
        else Pause();
    }

    private void Pause()
    {
        if (GameManager.Instance.IsPaused || !GameManager.Instance.CanPause) return;
        GameManager.Instance.SetPaused(true);
        pausePanel.Show();
    }

    private void Resume()
    {
        pausePanel.Hide(() => GameManager.Instance.SetPaused(false));
    }

    private void OpenSettings()
    {
        pausePanel.Hide(() => settingsPanel.Open(pausePanel.Show));
    }
}
