using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public static event Action<bool> OnNarrationPlaybackChanged;

    [Header("Music")] public AudioClip backgroundMusic;
    public float musicVolume = 0.6f;
    private AudioSource musicSource;

    [Header("SFX")] public AudioClip clickClip;
    public float sfxVolume = 1f;
    private AudioSource sfxSource;
    private AudioSource narrationSource;
    private bool narrationIsPlaying;

    public AudioSource NarrationSource => narrationSource;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.volume = sfxVolume;

        narrationSource = gameObject.AddComponent<AudioSource>();
        narrationSource.playOnAwake = false;
        narrationSource.loop = false;
        narrationSource.spatialBlend = 0f;
        narrationSource.ignoreListenerPause = true;
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.None)
            PlayOneShot(clickClip);

        if (narrationIsPlaying && narrationSource != null && !narrationSource.isPlaying)
            SetNarrationPlayback(false);
    }

    void Start()
    {
        VolumeManager.OnVolumesChanged += ApplySettingsFromSettingsManager;
        ApplySettingsFromSettingsManager();

        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    void OnDestroy()
    {
        VolumeManager.OnVolumesChanged -= ApplySettingsFromSettingsManager;
    }

    void ApplySettingsFromSettingsManager()
    {
        float master = 1f, music = musicVolume, sfx = sfxVolume;
        if (VolumeManager.Instance != null)
        {
            master = VolumeManager.Instance.masterVolume;
            music = VolumeManager.Instance.musicVolume;
            sfx = VolumeManager.Instance.sfxVolume;
        }

        if (musicSource != null) musicSource.volume = narrationIsPlaying ? 0f : master * music;
        if (sfxSource != null) sfxSource.volume = narrationIsPlaying ? 0f : master * sfx;
        if (narrationSource != null) narrationSource.volume = master;
    }

    public void TogglePlayMusic()
    {
        if (musicSource.isPlaying)
            musicSource.Pause();
        else
            musicSource.Play();
    }

    public void PlayOneShot(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayNarration(AudioClip clip)
    {
        if (narrationSource == null || clip == null)
            return;

        narrationSource.Stop();
        narrationSource.clip = clip;
        narrationSource.Play();
        SetNarrationPlayback(true);
    }

    public void StopNarration()
    {
        if (narrationSource != null)
            narrationSource.Stop();

        SetNarrationPlayback(false);
    }

    private void SetNarrationPlayback(bool isPlaying)
    {
        if (narrationIsPlaying == isPlaying)
            return;

        narrationIsPlaying = isPlaying;
        AudioListener.pause = isPlaying;
        ApplySettingsFromSettingsManager();
        OnNarrationPlaybackChanged?.Invoke(isPlaying);
    }
}
