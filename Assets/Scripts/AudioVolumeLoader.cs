using UnityEngine;
using UnityEngine.Audio;

public class AudioVolumeLoader : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    void Start()
    {
        // Applies the volumes saved in the previous session
        SettingsMenu.ApplySavedVolumes(audioMixer);
    }
}