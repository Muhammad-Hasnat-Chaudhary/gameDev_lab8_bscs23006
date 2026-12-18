using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer audioMixer;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource uiSource;

    [Header("Background Music")]
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;

    [Header("Gameplay Sounds")]
    public AudioClip pickupSound;
    public AudioClip damageSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    [Header("UI Sounds")]
    public AudioClip clickSound;
    public AudioClip hoverSound;
    public AudioClip backSound;
    public AudioClip panelSound;
    public AudioClip pauseSound;
    public AudioClip resumeSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource.ignoreListenerPause = true;
        uiSource.ignoreListenerPause = true;
        sfxSource.ignoreListenerPause = false;
    }

    private void OnEnable()
    {
        if (Instance != this) return;

        Collectible.OnCollected += PlayPickup;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        Collectible.OnCollected -= PlayPickup;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
        SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 1f));
        SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 1f));
        SetUIVolume(PlayerPrefs.GetFloat("UIVolume", 1f));

        UpdateMusic(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateMusic(scene.name);
    }

    private void UpdateMusic(string sceneName)
    {
        if (sceneName == "GameplayScene")
            PlayMusic(gameplayMusic);
        else
            PlayMusic(menuMusic);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.pitch = Random.Range(0.95f, 1.05f);
        sfxSource.PlayOneShot(clip);
    }

    public void PlayUI(AudioClip clip)
    {
        if (clip == null) return;

        uiSource.PlayOneShot(clip);
    }

    private void PlayPickup(Vector3 position)
    {
        PlaySFX(pickupSound);
    }

    public void PlayDamage() => PlaySFX(damageSound);
    public void PlayWin() => PlaySFX(winSound);
    public void PlayLose() => PlaySFX(loseSound);

    public void PlayClick() => PlayUI(clickSound);
    public void PlayHover() => PlayUI(hoverSound);
    public void PlayBack() => PlayUI(backSound);
    public void PlayPanel() => PlayUI(panelSound);
    public void PlayPause() => PlayUI(pauseSound);
    public void PlayResume() => PlayUI(resumeSound);

    public void SetPaused(bool paused)
    {
        AudioListener.pause = paused;
    }

    private void SetVolume(string parameter, float value)
    {
        value = Mathf.Clamp01(value);

        float decibels = value <= 0.0001f
            ? -80f
            : 20f * Mathf.Log10(value);

        audioMixer.SetFloat(parameter, decibels);

        PlayerPrefs.SetFloat(parameter, value);
        PlayerPrefs.Save();
    }

    public void SetMasterVolume(float value)
    {
        SetVolume("MasterVolume", value);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        SetVolume("SFXVolume", value);
    }

    public void SetUIVolume(float value)
    {
        SetVolume("UIVolume", value);
    }
}