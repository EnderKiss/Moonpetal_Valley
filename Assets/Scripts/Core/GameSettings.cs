using System;
using UnityEngine;

/// <summary>
/// Player options that live outside save files: master, effects and ambience volume, and full screen.
/// Stored in PlayerPrefs and applied when the game starts. Sound scripts read the volumes from here.
/// </summary>
public static class GameSettings
{
    const string MasterKey = "settings.volume.master";
    const string SfxKey = "settings.volume.sfx";
    const string AmbienceKey = "settings.volume.ambience";
    const string FullscreenKey = "settings.fullscreen";

    public static float MasterVolume { get; private set; } = 1f;
    public static float SfxVolume { get; private set; } = 1f;
    public static float AmbienceVolume { get; private set; } = 1f;
    public static bool Fullscreen { get; private set; } = true;

    /// <summary>Raised after any option changed.</summary>
    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Load()
    {
        Changed = null;
        MasterVolume = PlayerPrefs.GetFloat(MasterKey, 1f);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, 1f);
        AmbienceVolume = PlayerPrefs.GetFloat(AmbienceKey, 1f);
        Fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        AudioListener.volume = MasterVolume;
    }

    public static void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
        AudioListener.volume = MasterVolume;
        Save();
    }

    public static void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
        Save();
    }

    public static void SetAmbienceVolume(float value)
    {
        AmbienceVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(AmbienceKey, AmbienceVolume);
        Save();
    }

    public static void SetFullscreen(bool value)
    {
        Fullscreen = value;
        PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
        Screen.fullScreen = value;
        Save();
    }

    static void Save()
    {
        PlayerPrefs.Save();
        Changed?.Invoke();
    }
}
