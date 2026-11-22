using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    [Header("Scenes")]
    [Tooltip("Scene names (exactly as in Build Settings) where the menu music keeps playing")]
    [SerializeField] private string[] scenesWithMusic = { "MainMenu", "LevelSelect", "Settings" };

    private void Awake()
    {
        // Only one MusicManager can exist. If we come back to the first scene,
        // the new copy is destroyed so the music keeps playing without restarting
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource.clip = menuMusic;
        audioSource.loop = true;
        audioSource.volume = volume;
        audioSource.playOnAwake = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        // The first scene is already loaded, so handle it manually
        if (Instance == this)
            HandleScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HandleScene(scene.name);
    }

    private void HandleScene(string sceneName)
    {
        if (System.Array.IndexOf(scenesWithMusic, sceneName) >= 0)
        {
            // Only start if it is not already playing, so it never restarts
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            // Gameplay scenes have their own music
            audioSource.Stop();
        }
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        audioSource.volume = volume;
    }
}