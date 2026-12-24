using UnityEngine;

/// <summary>
/// A flight of steps that runs north-south: a trigger box over the steps, split evenly into a number of
/// steps from the top edge down. A <see cref="StairWalker"/> inside it walks a little slower, its sprite
/// drops (or rises) step by step, and each step lands with a stone footstep and a puff of dust.
/// The level builders size the box to the stair tiles and set the step count the art was painted with.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class StairZone : MonoBehaviour
{
    [Tooltip("How many steps the flight has (the art paints about one step every 7 pixels).")]
    [SerializeField, Min(1)] int steps = 5;
    [Tooltip("Walking speed on the steps, relative to normal.")]
    [SerializeField, Range(0.3f, 1f)] float speedMultiplier = 0.65f;
    [Tooltip("Walk animation speed on the steps, relative to normal.")]
    [SerializeField, Range(0.3f, 1f)] float animationSpeed = 0.85f;

    BoxCollider2D box;

    public float SpeedMultiplier => speedMultiplier;
    public float AnimationSpeed => animationSpeed;
    public int Steps => steps;

    /// <summary>World Y of the top edge of the flight.</summary>
    public float Top => Box.bounds.max.y;

    /// <summary>Height of one step in world units.</summary>
    public float StepHeight => Box.bounds.size.y / steps;

    BoxCollider2D Box => box != null ? box : box = GetComponent<BoxCollider2D>();

    void Reset() => GetComponent<BoxCollider2D>().isTrigger = true;

    void Awake() => Box.isTrigger = true;

    /// <summary>Which step a point at world height y stands on: 0 at the top, Steps - 1 at the bottom.</summary>
    public int StepAt(float y) => Mathf.Clamp(Mathf.FloorToInt((Top - y) / StepHeight), 0, steps - 1);

    /// <summary>Configures the zone from code (used by the scene builders).</summary>
    public void Setup(int stepCount, float speed = 0.65f, float animation = 0.85f)
    {
        steps = Mathf.Max(1, stepCount);
        speedMultiplier = speed;
        animationSpeed = animation;
    }

    void OnDrawGizmos()
    {
        var b = GetComponent<BoxCollider2D>();
        if (b == null)
            return;
        Bounds bounds = b.bounds;
        Gizmos.color = new Color(1f, 0.8f, 0.3f, 0.8f);
        Gizmos.DrawWireCube(bounds.center, bounds.size);
        for (int i = 1; i < steps; i++)
        {
            float y = bounds.max.y - bounds.size.y * i / steps;
            Gizmos.DrawLine(new Vector3(bounds.min.x, y), new Vector3(bounds.max.x, y));
        }
    }
}
