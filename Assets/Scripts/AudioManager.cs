using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    [SerializeField] private AudioSource menuButtonSound;
    [SerializeField] private AudioSource backgroundSound;
    [SerializeField] private AudioSource slotButtonSound;
    [SerializeField] private AudioSource successWordSound;

    private const string MENU_BTN_KEY = "MENU_BTN_ENABLED";
    private const string BACKGROUND_KEY = "BACKGROUND_ENABLED";

    public bool menuButtonSoundEnabled { get; private set; }
    public bool backgroundSoundEnabled { get; private set; }
    public bool slotButtonSoundEnabled { get; private set; }
    public bool successWordSoundEnabled { get; private set; }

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
        menuButtonSoundEnabled = PlayerPrefs.GetInt(MENU_BTN_KEY, 1) == 1;
        backgroundSoundEnabled = PlayerPrefs.GetInt(BACKGROUND_KEY, 1) == 1;
        slotButtonSoundEnabled = PlayerPrefs.GetInt(MENU_BTN_KEY, 1) == 1;
        successWordSoundEnabled = PlayerPrefs.GetInt(MENU_BTN_KEY, 1) == 1;
    }

    void ApplySettings()
    {
        menuButtonSound.mute = !menuButtonSoundEnabled;
        backgroundSound.mute = !backgroundSoundEnabled;
        slotButtonSound.mute = !slotButtonSoundEnabled;
        successWordSound.mute = !successWordSoundEnabled;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (!menuButtonSoundEnabled || clip == null) return;
        menuButtonSound.PlayOneShot(clip);
    }

    public void SetSfxEnabled(bool enabled)
    {
        menuButtonSoundEnabled = enabled;
        menuButtonSound.mute = !enabled;

        slotButtonSoundEnabled = enabled;
        slotButtonSound.mute = !enabled;

        successWordSoundEnabled = enabled;
        successWordSound.mute = !enabled;
        PlayerPrefs.SetInt(MENU_BTN_KEY, enabled ? 1 : 0);
    }

    public void SetMusicEnabled(bool enabled)
    {
        backgroundSoundEnabled = enabled;
        backgroundSound.mute = !enabled;
        PlayerPrefs.SetInt(BACKGROUND_KEY, enabled ? 1 : 0);
    }
}
