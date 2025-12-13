using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    private const string SFX_KEY = "SFX_ENABLED";
    private const string MUSIC_KEY = "MUSIC_ENABLED";

    public bool SfxEnabled { get; private set; }
    public bool MusicEnabled { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
        ApplySettings();
    }

    void LoadSettings()
    {
        SfxEnabled = PlayerPrefs.GetInt(SFX_KEY, 1) == 1;
        MusicEnabled = PlayerPrefs.GetInt(MUSIC_KEY, 1) == 1;
    }

    void ApplySettings()
    {
        sfxSource.mute = !SfxEnabled;
        musicSource.mute = !MusicEnabled;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (!SfxEnabled || clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void SetSfxEnabled(bool enabled)
    {
        SfxEnabled = enabled;
        sfxSource.mute = !enabled;
        PlayerPrefs.SetInt(SFX_KEY, enabled ? 1 : 0);
    }

    public void SetMusicEnabled(bool enabled)
    {
        MusicEnabled = enabled;
        musicSource.mute = !enabled;
        PlayerPrefs.SetInt(MUSIC_KEY, enabled ? 1 : 0);
    }
}
