using UnityEngine;

/// <summary>
/// Plays a footstep every time the character has walked a stride's distance, so faster walking
/// gives faster steps. Reads the Rigidbody2D's velocity; put it on the player (or any walker).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class FootstepSounds : MonoBehaviour
{
    [SerializeField] SoundCue footstep;
    [Tooltip("Played once per step on stairs (a StairWalker calls PlayStairStep). Falls back to the footstep.")]
    [SerializeField] SoundCue stairStep;
    [Tooltip("World units walked between two steps.")]
    [SerializeField, Min(0.05f)] float strideDistance = 0.55f;
    [SerializeField, Min(0f)] float minimumSpeed = 0.2f;

    Rigidbody2D body;
    AudioSource source;
    float walked;
    bool wasMoving;

    /// <summary>While true the stride footsteps stop; the stairs play one step per stair instead.</summary>
    public bool OnStairs { get; set; }

    /// <summary>One footstep on a stair (stone), in time with the step the sprite lands on.</summary>
    public void PlayStairStep()
    {
        SoundCue cue = stairStep != null ? stairStep : footstep;
        if (cue != null && source != null)
            cue.Play(source);
    }

    void Awake()
    {
        body = GetComponentInParent<Rigidbody2D>();
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    void Update()
    {
        float speed = body != null ? body.linearVelocity.magnitude : 0f;
        bool moving = speed > minimumSpeed && Time.timeScale > 0f && !OnStairs;

        if (!moving)
        {
            wasMoving = false;
            return;
        }

        // The first step lands as soon as the character starts walking.
        if (!wasMoving)
            walked = strideDistance;
        wasMoving = true;

        walked += speed * Time.deltaTime;
        if (walked >= strideDistance)
        {
            walked -= strideDistance;
            if (footstep != null)
                footstep.Play(source);
        }
    }
}
