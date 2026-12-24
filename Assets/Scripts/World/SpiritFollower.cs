using UnityEngine;

/// <summary>
/// Bông, the little flower spirit: floats beside the player, a bit behind and above, drifting
/// gently and shimmering through its frames. Snaps next to the player when a scene starts.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpiritFollower : MonoBehaviour
{
    [SerializeField] Sprite[] frames;
    [SerializeField, Min(0.1f)] float framesPerSecond = 6f;
    [Tooltip("Where Bông floats relative to the player (world units).")]
    [SerializeField] Vector2 offset = new Vector2(-0.45f, 0.55f);
    [SerializeField, Min(0.01f)] float smoothTime = 0.35f;
    [SerializeField] float bobAmplitude = 0.06f;

    SpriteRenderer spriteRenderer;
    Transform player;
    Vector3 velocity;
    float timer;

    void Awake() => spriteRenderer = GetComponent<SpriteRenderer>();

    void OnEnable()
    {
        var controller = FindAnyObjectByType<PlayerController>();
        player = controller != null ? controller.transform : null;
        if (player != null)
            transform.position = Goal(0f);
    }

    Vector3 Goal(float time)
    {
        Vector3 basePosition = player.position + (Vector3)offset;
        return basePosition + new Vector3(0f, Mathf.Sin(time * 2.2f) * bobAmplitude, 0f);
    }

    void LateUpdate()
    {
        timer += Time.deltaTime;
        if (frames != null && frames.Length > 0)
            spriteRenderer.sprite = frames[Mathf.FloorToInt(timer * framesPerSecond) % frames.Length];

        if (player == null)
            return;

        transform.position = Vector3.SmoothDamp(transform.position, Goal(timer), ref velocity, smoothTime);
    }
}
