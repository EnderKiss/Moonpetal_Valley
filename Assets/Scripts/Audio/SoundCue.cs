using UnityEngine;

/// <summary>
/// One sound effect: one or more clips (a random one plays each time), a volume and a pitch range,
/// so repeated sounds like footsteps or dialogue blips do not sound mechanical.
/// Create via Assets > Create > Moonpetal > Sound Cue.
/// </summary>
[CreateAssetMenu(fileName = "SoundCue", menuName = "Moonpetal/Sound Cue")]
public class SoundCue : ScriptableObject
{
    [SerializeField] AudioClip[] clips;
    [SerializeField, Range(0f, 1f)] float volume = 1f;
    [SerializeField, Range(0.5f, 2f)] float minPitch = 1f;
    [SerializeField, Range(0.5f, 2f)] float maxPitch = 1f;

    /// <summary>Plays a random clip once on the given source (it can overlap other one-shots).</summary>
    public void Play(AudioSource source, float volumeScale = 1f)
    {
        if (source == null || clips == null || clips.Length == 0)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null)
            return;

        source.pitch = Random.Range(Mathf.Min(minPitch, maxPitch), Mathf.Max(minPitch, maxPitch));
        source.PlayOneShot(clip, volume * volumeScale * GameSettings.SfxVolume);
    }
}
