using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    // PlayerPrefs keys
    private const string MusicPrefKey = "MusicVolume";
    private const string SfxPrefKey = "SFXVolume";

    // Names of the exposed parameters in the AudioMixer (must match exactly)
    private const string MusicMixerParam = "MusicVolume";
    private const string SfxMixerParam = "SFXVolume";

    [Header("Audio")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("UI")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Navigation")]
    [SerializeField] private string menuSceneName = "MainMenu";

    void Start()
    {
        // Sliders go from almost 0 to 1 (a true 0 would break the decibel conversion)
        musicSlider.minValue = 0.0001f;
        musicSlider.maxValue = 1f;
        sfxSlider.minValue = 0.0001f;
        sfxSlider.maxValue = 1f;

        // Load the saved values (default: full volume)
        float musicVolume = PlayerPrefs.GetFloat(MusicPrefKey, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SfxPrefKey, 1f);

        // Set the slider handles without triggering the listeners below
        musicSlider.SetValueWithoutNotify(musicVolume);
        sfxSlider.SetValueWithoutNotify(sfxVolume);

        // Apply to the mixer
        SetMixerVolume(audioMixer, MusicMixerParam, musicVolume);
        SetMixerVolume(audioMixer, SfxMixerParam, sfxVolume);

        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    private void OnMusicChanged(float value)
    {
        SetMixerVolume(audioMixer, MusicMixerParam, value);
        PlayerPrefs.SetFloat(MusicPrefKey, value);
    }

    private void OnSfxChanged(float value)
    {
        SetMixerVolume(audioMixer, SfxMixerParam, value);
        PlayerPrefs.SetFloat(SfxPrefKey, value);
    }

    // Hook this to the Back button's OnClick
    public void OnBackPressed()
    {
        // Make sure the values are written to disk before leaving
        PlayerPrefs.Save();

        // In case the settings were opened while the game was paused
        Time.timeScale = 1f;

        SceneManager.LoadScene(menuSceneName);
    }

    // Applies the volumes saved in PlayerPrefs to the mixer (used at game start)
    public static void ApplySavedVolumes(AudioMixer mixer)
    {
        SetMixerVolume(mixer, MusicMixerParam, PlayerPrefs.GetFloat(MusicPrefKey, 1f));
        SetMixerVolume(mixer, SfxMixerParam, PlayerPrefs.GetFloat(SfxPrefKey, 1f));
    }

    // The mixer works in decibels, so the 0-1 slider value is converted logarithmically.
    // This makes the slider feel natural to the ear instead of changing only at the start.
    private static void SetMixerVolume(AudioMixer mixer, string parameter, float value)
    {
        float decibels = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        mixer.SetFloat(parameter, decibels);
    }
}