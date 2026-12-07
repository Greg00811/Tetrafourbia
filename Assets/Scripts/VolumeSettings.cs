using UnityEngine;

/// <summary>
/// Global master volume. Scales every AudioSource in every scene, and is saved between launches.
/// No need to put this on a GameObject: it applies the saved volume automatically at startup.
/// </summary>
public static class VolumeSettings
{
    private const string Key = "MasterVolume";

    /// <summary>0 to 1. Setting it changes all game audio immediately and saves it.</summary>
    public static float Master
    {
        get => PlayerPrefs.GetFloat(Key, 1f);
        set
        {
            value = Mathf.Clamp01(value);
            AudioListener.volume = value;
            PlayerPrefs.SetFloat(Key, value);
        }
    }

    // Runs once when the game launches, before the first scene loads.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedVolume()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(Key, 1f);
    }
}
