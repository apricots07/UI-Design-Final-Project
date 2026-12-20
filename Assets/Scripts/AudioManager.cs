using UnityEngine;

/// <summary>
/// Plays the background music and the UI / game sound effects.
/// Lives in the Splash scene and survives scene changes (DontDestroyOnLoad).
/// Volumes are read from PlayerPrefs, so the Settings screen controls them.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public const string MasterVolumeKey = "MasterVolume";
    public const string MusicVolumeKey = "MusicVolume";
    public const string SfxVolumeKey = "SfxVolume";
    public const string MusicOnKey = "MusicOn";

    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private AudioClip musicClip;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioClip loseLifeClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip gameOverClip;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.clip = musicClip;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        ApplySavedSettings();

        if (musicClip != null)
            musicSource.Play();
    }

    public void ApplySavedSettings()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        SetMusicVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 0.6f));
        SetSfxVolume(PlayerPrefs.GetFloat(SfxVolumeKey, 0.8f));
        SetMusicOn(PlayerPrefs.GetInt(MusicOnKey, 1) == 1);
    }

    public void SetMusicVolume(float value)
    {
        if (musicSource != null) musicSource.volume = value;
    }

    public void SetSfxVolume(float value)
    {
        if (sfxSource != null) sfxSource.volume = value;
    }

    public void SetMusicOn(bool isOn)
    {
        if (musicSource != null) musicSource.mute = !isOn;
    }

    // Static helpers: safe to call even if there is no AudioManager in the scene
    // (for example when you press Play directly in the Game scene).
    public static void PlayClick() => Play(Instance != null ? Instance.clickClip : null);
    public static void PlayPickup() => Play(Instance != null ? Instance.pickupClip : null);
    public static void PlayLoseLife() => Play(Instance != null ? Instance.loseLifeClip : null);
    public static void PlayWin() => Play(Instance != null ? Instance.winClip : null);
    public static void PlayGameOver() => Play(Instance != null ? Instance.gameOverClip : null);

    private static void Play(AudioClip clip)
    {
        if (Instance == null || clip == null) return;
        Instance.sfxSource.PlayOneShot(clip);
    }
}
