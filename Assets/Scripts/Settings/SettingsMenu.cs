using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Toggle sfxToggle;
    [SerializeField] private Toggle musicToggle;

    void Start()
    {
        sfxToggle.isOn = AudioManager.Instance.menuButtonSoundEnabled;
        musicToggle.isOn = AudioManager.Instance.backgroundSoundEnabled;

        sfxToggle.onValueChanged.AddListener(OnSfxChanged);
        musicToggle.onValueChanged.AddListener(OnMusicChanged);
    }

    void OnSfxChanged(bool value)
    {
        AudioManager.Instance.SetSfxEnabled(value);
    }

    void OnMusicChanged(bool value)
    {
        AudioManager.Instance.SetMusicEnabled(value);
    }
}
