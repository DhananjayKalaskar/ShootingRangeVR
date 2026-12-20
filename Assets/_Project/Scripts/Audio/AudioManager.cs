using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Global audio manager - singleton that persists across scenes
// Handles SFX, music volume, and player preference persistence via PlayerPrefs
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Common Clips")]
    [SerializeField] private AudioClip uiClickClip;

    private const string MusicVolKey = "MusicVolume";
    private const string SfxVolKey = "SFXVolume";

    public float MusicVolume { get; private set; } = 0.7f;
    public float SfxVolume { get; private set; } = 0.8f;

    private void Awake()
    {
        // Singleton pattern with DontDestroyOnLoad so music continues between scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Persist across scene loads

        // Load saved volume preferences, fall back to defaults if first time
        MusicVolume = PlayerPrefs.GetFloat(MusicVolKey, 0.7f);
        SfxVolume = PlayerPrefs.GetFloat(SfxVolKey, 0.8f);
        ApplyVolumes();
    }

    // Settings sliders call these when user adjusts volume
    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolKey, MusicVolume);
        PlayerPrefs.Save(); // Save to PlayerPrefs for persistence
        ApplyVolumes();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolKey, SfxVolume);
        PlayerPrefs.Save(); // Save to PlayerPrefs for persistence
        ApplyVolumes();
    }

    // Central SFX playback - scale is for one-shots like hit sounds that might play multiple times
    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, SfxVolume * volumeScale);
        }
    }

    // Convenience method for UI buttons
    public void PlayUIClick()
    {
        PlaySFX(uiClickClip);
    }

    // Apply both music and SFX volumes to their respective sources
    private void ApplyVolumes()
    {
        if (musicSource != null) musicSource.volume = MusicVolume;
        if (sfxSource != null) sfxSource.volume = SfxVolume;
    }
}
