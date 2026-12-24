using UnityEngine;

/// <summary>
/// A looping background sound for a scene (rain on the window, wind, a stream).
/// It fades in when the scene starts and can be faded to another volume from other scripts.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AmbientLoop : MonoBehaviour
{
    [SerializeField] AudioClip clip;
    [SerializeField, Range(0f, 1f)] float volume = 0.4f;
    [SerializeField, Min(0f)] float fadeInSeconds = 2f;

    AudioSource source;
    float level;
    float target;
    float fadeSpeed;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.clip = clip;
        source.volume = 0f;
    }

    void Start()
    {
        if (source.clip == null)
            return;

        source.Play();
        FadeTo(volume, fadeInSeconds);
    }

    /// <summary>Fades to a volume (0..1) over the given time.</summary>
    public void FadeTo(float newVolume, float seconds)
    {
        target = Mathf.Clamp01(newVolume);
        fadeSpeed = seconds > 0f ? Mathf.Abs(target - level) / seconds : float.MaxValue;
    }

    // Unscaled time, so the ambience keeps fading while the game is paused.
    // The ambience volume option scales the result.
    void Update()
    {
        level = Mathf.MoveTowards(level, target, fadeSpeed * Time.unscaledDeltaTime);
        source.volume = level * GameSettings.AmbienceVolume;
    }
}
