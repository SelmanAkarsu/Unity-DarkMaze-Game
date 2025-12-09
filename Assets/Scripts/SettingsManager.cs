using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    // UI Referanslarý
    public Slider sliderVolume;
    public Toggle toggleMusic;
    public Slider sliderMouseSensitivity;

    // Müzik kaynaðý
    public AudioSource musicSource;

    // Global hassasiyet
    public static float mouseSensitivity = 1.5f;

    private void Start()
    {
        // --- SES AYARLARI ---
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        bool musicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;

        sliderVolume.value = savedVolume;
        toggleMusic.isOn = musicOn;

        sliderVolume.onValueChanged.AddListener(OnVolumeChanged);
        toggleMusic.onValueChanged.AddListener(OnToggleChanged);

        ApplyVolume(savedVolume);
        ApplyMusicToggle(musicOn);

        // --- MOUSE HASSASÝYETÝ ---
        float savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1.5f);
        sliderMouseSensitivity.value = savedSensitivity;
        sliderMouseSensitivity.onValueChanged.AddListener(OnSensitivityChanged);
        mouseSensitivity = savedSensitivity;
    }

    // Ses kontrolü
    public void OnVolumeChanged(float volume)
    {
        ApplyVolume(volume);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void OnToggleChanged(bool isOn)
    {
        ApplyMusicToggle(isOn);
        PlayerPrefs.SetInt("MusicOn", isOn ? 1 : 0);
    }

    private void ApplyVolume(float volume)
    {
        if (musicSource != null)
            musicSource.volume = volume;
    }

    private void ApplyMusicToggle(bool isOn)
    {
        if (musicSource != null)
            musicSource.mute = !isOn;
    }

    // Hassasiyet kontrolü
    public void OnSensitivityChanged(float value)
    {
        mouseSensitivity = value;
        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }
}
