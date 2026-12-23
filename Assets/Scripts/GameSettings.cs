using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "Volume";
    private const string MusicKey = "Music";
    private const string QualityKey = "Quality";

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 0.7f);
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, value);
            AudioListener.volume = value;
        }
    }

    public static bool Music
    {
        get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(MusicKey, value ? 1 : 0);
            AudioManager.MuteMusic(!value);
        }
    }

    // 0 = Low, 1 = Medium, 2 = High
    public static int Quality
    {
        get => PlayerPrefs.GetInt(QualityKey, 2);
        set
        {
            PlayerPrefs.SetInt(QualityKey, value);
            int maxLevel = QualitySettings.names.Length - 1;
            QualitySettings.SetQualityLevel(Mathf.RoundToInt(value / 2f * maxLevel), true);
        }
    }
}
