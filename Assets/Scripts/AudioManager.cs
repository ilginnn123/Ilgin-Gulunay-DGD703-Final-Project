using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class AudioManager : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private float musicVolume = 0.45f;

    [Header("Sound Effects (same order as the Sfx enum)")]
    [SerializeField] private AudioClip[] sfxClips;

    private static AudioManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        AudioListener.volume = GameSettings.Volume;
        musicSource.mute = !GameSettings.Music;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetMusicSpeed(1f);
        PlayMusic(scene.name == "Game" ? gameMusic : menuMusic);
    }

    private void PlayMusic(AudioClip clip)
    {
        musicSource.DOKill();
        if (musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.volume = 0f;
            musicSource.Play();
        }
        musicSource.DOFade(musicVolume, 0.8f).SetUpdate(true).SetLink(gameObject);
    }

    public static void Play(Sfx sfx, float pitch = 1f)
    {
        if (instance == null) return;
        instance.sfxSource.pitch = pitch;
        instance.sfxSource.PlayOneShot(instance.sfxClips[(int)sfx]);
    }

    public static void MuteMusic(bool mute)
    {
        if (instance != null) instance.musicSource.mute = mute;
    }

    public static void SetMusicSpeed(float pitch)
    {
        if (instance == null) return;
        DOTween.To(() => instance.musicSource.pitch, value => instance.musicSource.pitch = value, pitch, 0.4f)
            .SetUpdate(true).SetLink(instance.gameObject);
    }

    public static void DuckMusic(bool duck)
    {
        if (instance == null) return;
        AudioSource source = instance.musicSource;
        source.DOKill();
        source.DOFade(duck ? instance.musicVolume * 0.35f : instance.musicVolume, 0.3f)
            .SetUpdate(true).SetLink(instance.gameObject);
    }
}
