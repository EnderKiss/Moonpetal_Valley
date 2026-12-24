using UnityEngine;

/// <summary>
/// Follows the player smoothly and stays inside the level's bounds. Finds the player by itself.
///
/// Smoothness:
/// - Follows in LateUpdate with frame-rate independent easing, so it moves every rendered frame
///   (the player's Rigidbody2D interpolates between physics steps, see PlayerController).
/// - Rounds to whole SCREEN pixels, not whole art pixels. Rounding to art pixels (1/32 unit) made the
///   camera jump several screen pixels at a time while the player moved in between, which looked like shaking.
///   Turn "Snap To Art Pixels" on only if the game is rendered at an exact integer zoom.
/// </summary>
[RequireComponent(typeof(Camera))]
public class PixelCameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [Tooltip("The level's area in world units; the camera never shows anything outside it.")]
    [SerializeField] Rect bounds = new Rect(-10f, -10f, 20f, 20f);
    [Tooltip("How quickly the camera catches up with the player. Higher = tighter. About 8-12 feels soft but steady.")]
    [SerializeField, Min(0.1f)] float followSharpness = 10f;
    [Tooltip("The player can move this far (world units) from the centre before the camera starts following.")]
    [SerializeField] Vector2 deadZone = new Vector2(0.05f, 0.05f);
    [Tooltip("Round to whole art pixels instead of whole screen pixels (only for exact integer zoom).")]
    [SerializeField] bool snapToArtPixels;
    [SerializeField] float pixelsPerUnit = 32f;

    Camera cam;
    Vector3 position;
    Vector3 lastApplied;

    void Awake() => cam = GetComponent<Camera>();

    void Start()
    {
        if (target == null)
        {
            var player = FindAnyObjectByType<PlayerController>();
            if (player != null)
                target = player.transform;
        }
        JumpToTarget();
    }

    /// <summary>Puts the camera on the player at once (scene start, teleports).</summary>
    public void JumpToTarget()
    {
        position = transform.position;
        if (target != null)
            position = Clamp(new Vector3(target.position.x, target.position.y, transform.position.z));
        Apply();
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        // Something else moved the camera (a spawn point after a scene change): continue from there.
        if ((transform.position - lastApplied).sqrMagnitude > 0.0001f)
            position = transform.position;

        // A long jump (spawn, debug teleport) should not slide across the whole map.
        Vector3 goal = new Vector3(target.position.x, target.position.y, position.z);
        if ((goal - position).sqrMagnitude > 16f)
        {
            JumpToTarget();
            return;
        }

        // Dead zone: small steps of the player do not move the camera at all.
        Vector3 offset = goal - position;
        offset.x = Mathf.Sign(offset.x) * Mathf.Max(0f, Mathf.Abs(offset.x) - deadZone.x);
        offset.y = Mathf.Sign(offset.y) * Mathf.Max(0f, Mathf.Abs(offset.y) - deadZone.y);

        float t = 1f - Mathf.Exp(-followSharpness * Time.unscaledDeltaTime);
        position += offset * t;
        position = Clamp(position);
        Apply();
    }

    void Apply()
    {
        transform.position = Snap(position);
        lastApplied = transform.position;
    }

    Vector3 Clamp(Vector3 p)
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float minX = bounds.xMin + halfWidth, maxX = bounds.xMax - halfWidth;
        float minY = bounds.yMin + halfHeight, maxY = bounds.yMax - halfHeight;
        p.x = minX > maxX ? bounds.center.x : Mathf.Clamp(p.x, minX, maxX);
        p.y = minY > maxY ? bounds.center.y : Mathf.Clamp(p.y, minY, maxY);
        return p;
    }

    Vector3 Snap(Vector3 p)
    {
        float unitsPerPixel = snapToArtPixels || cam.pixelHeight <= 0
            ? 1f / pixelsPerUnit
            : cam.orthographicSize * 2f / cam.pixelHeight;
        return new Vector3(Mathf.Round(p.x / unitsPerPixel) * unitsPerPixel,
            Mathf.Round(p.y / unitsPerPixel) * unitsPerPixel, p.z);
    }
}
