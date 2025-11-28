using UnityEngine;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    // 1. Singleton Instance
    private static SoundManager _instance;
    // 2. Public Static Property (Global Access Point)

    public static SoundManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("SoundManager instance is null! Is it in the scene?");
            }
            return _instance;
        }
    }

    [Header("Audio Sources")]
    // Audio Source (Looping)
    public AudioSource musicSource;
    // Audio Source (Non-Looping)
    public AudioSource sfxSource;

    [Header("Default Audio Clips")]
    public AudioClip defaultButtonClick;
    public AudioClip defaultBackgroundMusic;

    private float maxMusicVolume = 0.3f;
    private float maxSFXVolume = 1.0f; 
    public bool isMusicPlaying { get; private set; } = true; 
    public bool isSFXPlaying { get; private set; } = true;

    // 3. Singleton Initialization
    private void Awake()
    {
        if (musicSource != null)
        {
            maxMusicVolume = musicSource.volume;
        }

        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
            if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;

            maxMusicVolume = 0.3f;
            maxSFXVolume = 1.0f;   
            SetMusicVolume(maxMusicVolume);
            SetSFXVolume(maxSFXVolume);

            PlayMusic(defaultBackgroundMusic);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ------------------- Music Controls -------------------
    public void PlayMusic(AudioClip clip)

    {
        if (clip == null || musicSource == null) return;
        musicSource.clip = clip;
        musicSource.volume = isMusicPlaying ? maxMusicVolume : 0f;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)

        {
            musicSource.Stop();
        }
    }

    // ------------------- SFX Controls -------------------
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null || !isSFXPlaying)
        {
            if (!isSFXPlaying) Debug.Log("SFX is currently muted.");
            return;
        }
        if (!sfxSource.enabled)
        {
            sfxSource.enabled = true;
        }

        sfxSource.volume = maxSFXVolume;
        sfxSource.PlayOneShot(clip);
    }

    // ------------------- Volume Controls -------------------
    public void SetMusicVolume(float volume)
    {
        maxMusicVolume = volume; 
        if (musicSource != null && isMusicPlaying)
        {
            musicSource.volume = maxMusicVolume; 
        }
    }

    public void SetSFXVolume(float volume)
    {
        maxSFXVolume = volume; 
        if (sfxSource != null && isSFXPlaying)
        {
            sfxSource.volume = maxSFXVolume; 
        }
    }
    public void PlayOneShotIgnoringTimeScale(AudioClip clip)
    {
        if (clip == null || !isSFXPlaying) return;

        AudioSource tempSource = gameObject.AddComponent<AudioSource>();
        tempSource.clip = clip;
        tempSource.volume = maxSFXVolume; 
        tempSource.ignoreListenerPause = true;
        tempSource.Play();
        Destroy(tempSource, clip.length);
    }

    public void StopAllMusicAndSFX()
    {
        if (musicSource != null) musicSource.Stop();
        if (sfxSource != null) sfxSource.Stop();
    }

    public void ToggleMusic()
    {
        isMusicPlaying = !isMusicPlaying;
        if (musicSource != null)
        {
            musicSource.volume = isMusicPlaying ? maxMusicVolume : 0f;
            Debug.Log($"Background Music is {(isMusicPlaying ? "ON" : "OFF")}.");
        }
    }
    public void ToggleSFX()
    {
        isSFXPlaying = !isSFXPlaying;
        if (sfxSource != null)
        {
            sfxSource.volume = isSFXPlaying ? maxSFXVolume : 0f;
            Debug.Log($"SFX is {(isSFXPlaying ? "ON" : "OFF")}.");
        }
    }

    public void PlayDefaultButtonClick()
    {
        if (defaultButtonClick != null)
        {
            PlaySFX(defaultButtonClick);
        }
        else
        {
            Debug.LogWarning("Default Button Click sound clip is missing in SoundManager!");
        }
    }
}
