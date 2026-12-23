using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(PopupPanel))]
public class SettingsPanel : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeValueText;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private RectTransform toggleKnob;
    [SerializeField] private Image toggleTrack;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Button backButton;

    [Header("Toggle Colours")]
    [SerializeField] private Color onColor;
    [SerializeField] private Color offColor;
    [SerializeField] private float knobOffset = 32f;

    private PopupPanel popup;
    private Action onClosed;
    private bool isReady;

    public bool IsOpen => popup != null && popup.IsOpen;

    public void Open(Action closed = null)
    {
        Setup();
        onClosed = closed;
        popup.Show();
    }

    public void Close()
    {
        popup.Hide(onClosed);
    }

    private void Setup()
    {
        if (isReady) return;
        isReady = true;
        popup = GetComponent<PopupPanel>();

        volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        musicToggle.SetIsOnWithoutNotify(GameSettings.Music);
        qualityDropdown.SetValueWithoutNotify(GameSettings.Quality);
        ShowVolume(GameSettings.Volume);
        ShowToggle(GameSettings.Music, 0f);

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        musicToggle.onValueChanged.AddListener(OnMusicChanged);
        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        backButton.onClick.AddListener(Close);
    }

    private void OnVolumeChanged(float value)
    {
        GameSettings.Volume = value;
        ShowVolume(value);
        volumeValueText.transform.DOComplete();
        volumeValueText.transform.DOPunchScale(Vector3.one * 0.12f, 0.15f, 4)
            .SetUpdate(true).SetLink(gameObject);
    }

    private void OnMusicChanged(bool isOn)
    {
        GameSettings.Music = isOn;
        AudioManager.Play(Sfx.Pop);
        ShowToggle(isOn, 0.25f);
    }

    private void OnQualityChanged(int index)
    {
        GameSettings.Quality = index;
        AudioManager.Play(Sfx.Pop);
    }

    private void ShowVolume(float value)
    {
        volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    private void ShowToggle(bool isOn, float duration)
    {
        toggleKnob.DOKill();
        toggleTrack.DOKill();
        toggleKnob.DOAnchorPosX(isOn ? knobOffset : -knobOffset, duration)
            .SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        toggleTrack.DOColor(isOn ? onColor : offColor, duration).SetUpdate(true).SetLink(gameObject);
    }
}
