using UnityEngine;

/// <summary>
/// Makes walking on a <see cref="StairZone"/> feel like steps. Put it on the player (the object with the
/// Rigidbody2D, the SpriteRenderer and the Animator). While on the steps:
///  - the body moves smoothly, but the sprite is drawn one step at a time: it holds on a step, then drops
///    to the next with a small dip as the foot lands (or pops up a step when climbing),
///  - walking and the walk animation slow down a little,
///  - every step plays a stone footstep (instead of the normal stride footsteps) and kicks up a little dust.
/// The sprite is drawn by a child copy of the player's SpriteRenderer only while the offset is needed,
/// so the physics body is never moved (sorting shifts by at most half a step).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class StairWalker : MonoBehaviour
{
    const float PixelsPerUnit = 32f;

    [Tooltip("How fast the sprite settles onto a new step (higher = snappier).")]
    [SerializeField, Min(1f)] float settleSpeed = 40f;
    [Tooltip("Extra drop in pixels as the foot lands on a lower step.")]
    [SerializeField, Min(0f)] float landingDipPixels = 1f;
    [SerializeField, Min(0.01f)] float landingDipSeconds = 0.09f;
    [Tooltip("A footstep (and dust) every this many steps: the steps are smaller than a stride.")]
    [SerializeField, Min(1)] int stepsPerFootfall = 2;
    [Tooltip("Dust colour kicked up by each footfall.")]
    [SerializeField] Color dustColor = new Color32(0xC9, 0xB2, 0x8A, 0xE6);

    SpriteRenderer source;
    SpriteRenderer copy;
    PlayerController controller;
    Animator animator;
    FootstepSounds footsteps;

    StairZone zone;
    int zoneCount;
    int step = -1;
    float carry;      // offset left over from the last step change; eases to zero
    float dipTimer;
    float offset;     // what is drawn this frame, in world units
    int stepsTaken;

    void Awake()
    {
        source = GetComponent<SpriteRenderer>();
        controller = GetComponent<PlayerController>();
        animator = GetComponent<Animator>();
        footsteps = GetComponentInChildren<FootstepSounds>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var found = other.GetComponent<StairZone>();
        if (found == null)
            return;
        zoneCount++;
        if (zone != found)
        {
            zone = found;
            step = -1;      // LateUpdate picks the step and eases the sprite onto it
            SetOnStairs(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var found = other.GetComponent<StairZone>();
        if (found == null)
            return;
        zoneCount = Mathf.Max(0, zoneCount - 1);
        if (zoneCount == 0)
        {
            carry = offset;   // keep the sprite where it is and let it settle onto the ground
            zone = null;
            step = -1;
            SetOnStairs(false);
        }
    }

    void OnDisable()
    {
        zone = null;
        zoneCount = 0;
        carry = 0f;
        offset = 0f;
        SetOnStairs(false);
        ShowCopy(false);
    }

    void SetOnStairs(bool on)
    {
        if (controller != null)
            controller.SpeedMultiplier = on && zone != null ? zone.SpeedMultiplier : 1f;
        if (animator != null)
            animator.speed = on && zone != null ? zone.AnimationSpeed : 1f;
        if (footsteps != null)
            footsteps.OnStairs = on;
    }

    void LateUpdate()
    {
        float target = 0f;
        if (zone != null)
        {
            float feet = transform.position.y;          // interpolated, matches what is drawn
            int now = zone.StepAt(feet);
            target = StepOffset(now, feet);            // the sprite holds on the middle of its step
            if (step < 0)
            {
                carry = offset - target;
                stepsTaken = 0;
            }               // just stepped on: start from where the sprite was
            else if (now != step)
            {
                carry += StepOffset(step, feet) - target;   // no jump: ease from the old step to the new one
                if (now > step)
                    dipTimer = landingDipSeconds;      // going down: the foot lands
                if (stepsTaken++ % stepsPerFootfall == 0)
                {
                    if (now > step)
                        Dust();
                    if (footsteps != null)
                        footsteps.PlayStairStep();
                }
            }
            step = now;
        }

        carry *= Mathf.Exp(-settleSpeed * Time.deltaTime);
        if (Mathf.Abs(carry) < 0.5f / PixelsPerUnit)
            carry = 0f;

        float dip = 0f;
        if (dipTimer > 0f)
        {
            dipTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(dipTimer / landingDipSeconds);
            dip = -landingDipPixels / PixelsPerUnit * Mathf.Sin(t * Mathf.PI);
        }

        offset = target + carry + dip;
        float snapped = Mathf.Round(offset * PixelsPerUnit) / PixelsPerUnit;
        bool needed = zone != null || snapped != 0f;
        ShowCopy(needed);
        if (needed && copy != null)
        {
            copy.transform.localPosition = new Vector3(0f, snapped, 0f);
            Mirror();
        }
    }

    /// <summary>Offset that draws the feet on the middle of the given step instead of where they really are.</summary>
    float StepOffset(int stepIndex, float feet) => zone.Top - (stepIndex + 0.5f) * zone.StepHeight - feet;

    void ShowCopy(bool show)
    {
        if (show && copy == null && source != null)
        {
            var go = new GameObject("StairBody");
            go.transform.SetParent(transform, false);
            copy = go.AddComponent<SpriteRenderer>();
        }
        if (copy == null || source == null)
            return;
        if (copy.enabled != show)
        {
            copy.enabled = show;
            source.forceRenderingOff = show;   // the copy draws the player while it is offset
        }
    }

    void Mirror()
    {
        copy.sprite = source.sprite;
        copy.flipX = source.flipX;
        copy.flipY = source.flipY;
        copy.color = source.color;
        copy.sharedMaterial = source.sharedMaterial;
        copy.sortingLayerID = source.sortingLayerID;
        copy.sortingOrder = source.sortingOrder;
        copy.spriteSortPoint = source.spriteSortPoint;
        copy.maskInteraction = source.maskInteraction;
    }

    void Dust()
    {
        Vector3 feet = transform.position;
        StepDust.Puff(feet + new Vector3(-0.12f, 0.02f), -1, dustColor, source);
        StepDust.Puff(feet + new Vector3(0.12f, 0.02f), 1, dustColor, source);
    }
}
