using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip clickSfx;
    [SerializeField] private AudioClip correctSfx;
    [SerializeField] private AudioClip wrongSfx;
    [SerializeField] private AudioClip liquidSfx;
    [SerializeField] private AudioClip bubblingSfx;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";
    private const string MusicEnabledKey = "MusicEnabled";
    private const string SFXEnabledKey = "SFXEnabled";
    private readonly HashSet<Button> hookedButtons = new HashSet<Button>();
    private float nextButtonScan;
    private float musicVolume = 0.5f;
    private float sfxVolume = 1f;
    private bool musicEnabled = true;
    private bool sfxEnabled = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.5f);
        sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);
        musicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) != 0;
        sfxEnabled = PlayerPrefs.GetInt(SFXEnabledKey, 1) != 0;
        ConfigureSources();
        ApplyVolumes();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (backgroundMusic != null)
            PlayMusic(backgroundMusic);
        HookSceneButtons();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextButtonScan) return;
        nextButtonScan = Time.unscaledTime + 0.25f;
        HookSceneButtons();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopSFX();
        hookedButtons.Clear();
        HookSceneButtons();
        if (musicSource != null && backgroundMusic != null && musicSource.clip != backgroundMusic)
            PlayMusic(backgroundMusic);
    }

    private void ConfigureSources()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
        }
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        musicSource.loop = true;
        sfxSource.loop = false;
    }

    private void HookSceneButtons()
    {
        Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();
        foreach (Button button in buttons)
        {
            if (button == null || !button.gameObject.activeInHierarchy || !button.gameObject.scene.IsValid()) continue;
            if (!hookedButtons.Add(button)) continue;
            if (IsLevel1Answer(button.transform)) continue;
            button.onClick.AddListener(PlayClick);
        }
    }

    private static bool IsLevel1Answer(Transform target)
    {
        for (Transform current = target; current != null; current = current.parent)
        {
            if (current.name == "Level1Flow") return target.name.StartsWith("Answer");
        }
        return false;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    public void PlayClick()
    {
        // Button click listeners can run after the interaction starts; do not cut active pour/reaction loops.
        if (sfxSource != null && sfxSource.isPlaying && sfxSource.loop) return;
        PlaySFX(clickSfx);
    }
    public void PlayCorrect() => PlaySFX(correctSfx);
    public void PlayWrong() => PlaySFX(wrongSfx);
    public void PlayLiquidLoop() => PlayLoopingSFX(liquidSfx);
    public void PlayBubblingLoop() => PlayLoopingSFX(bubblingSfx);

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.loop = false;
        sfxSource.Play();
    }

    public void PlayLoopingSFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        if (sfxSource.clip == clip && sfxSource.isPlaying) return;
        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.loop = true;
        sfxSource.Play();
    }

    public void StopSFX()
    {
        if (sfxSource == null) return;
        sfxSource.Stop();
        sfxSource.clip = null;
        sfxSource.loop = false;
    }

    public bool IsMusicEnabled => musicEnabled;
    public bool IsSFXEnabled => sfxEnabled;

    public void SetMusicEnabled(bool enabled)
    {
        musicEnabled = enabled;
        ApplyVolumes();
        PlayerPrefs.SetInt(MusicEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetSFXEnabled(bool enabled)
    {
        sfxEnabled = enabled;
        ApplyVolumes();
        PlayerPrefs.SetInt(SFXEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
        PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
        PlayerPrefs.SetFloat(SFXVolumeKey, sfxVolume);
        PlayerPrefs.Save();
    }

    private void ApplyVolumes()
    {
        if (musicSource != null) musicSource.volume = musicVolume * (musicEnabled ? 1f : 0f);
        if (sfxSource != null) sfxSource.volume = sfxVolume * (sfxEnabled ? 1f : 0f);
    }
}
