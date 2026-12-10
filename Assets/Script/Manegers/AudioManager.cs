using UnityEngine;
using UnityEngine.SceneManagement;

// One AudioManager survives across scenes (drop the AudioManager prefab in every scene, extras destroy themselves).
// Plays the menu track in the main menu, the game track everywhere else, and one-shot sound effects.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Drop your audio clips here (on the AudioManager prefab)")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioClip gunshot;

    [Tooltip("Build index of the main menu scene")]
    [SerializeField] private int mainMenuSceneIndex = 0;

    public float MasterVolume { get; private set; } = 1f;
    public float MusicVolume { get; private set; } = 1f;
    public float SfxVolume { get; private set; } = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject); // we already have one from an earlier scene
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        sfxSource = gameObject.AddComponent<AudioSource>();

        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyVolumes();
        PlayMusicForScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.buildIndex);
    }

    private void PlayMusicForScene(int buildIndex)
    {
        AudioClip clip = buildIndex == mainMenuSceneIndex ? menuMusic : gameMusic;

        // Same track already playing (for example after a restart): let it keep going.
        if (clip == musicSource.clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        if (clip != null) musicSource.Play();
        else musicSource.Stop();
    }

    public void PlayGunshot()
    {
        if (gunshot != null) sfxSource.PlayOneShot(gunshot, MasterVolume * SfxVolume);
    }

    // Volume setters, values from 0 to 1 (used by the options sliders).
    public void SetMasterVolume(float value) { MasterVolume = value; ApplyVolumes(); }
    public void SetMusicVolume(float value) { MusicVolume = value; ApplyVolumes(); }
    public void SetSfxVolume(float value) { SfxVolume = value; ApplyVolumes(); }

    private void ApplyVolumes()
    {
        musicSource.volume = MasterVolume * MusicVolume;
    }
}
