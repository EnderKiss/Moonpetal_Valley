using UnityEngine;

/// <summary>
/// A villager standing in the world: plays a two-frame idle and turns to face the player when
/// they come close (so a conversation feels like one). Sprites are given per facing:
/// South, North and East (West uses East mirrored).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class NPCActor : MonoBehaviour
{
    public enum Facing { South, North, East, West }

    [Tooltip("Idle frames: South 0, South 1, North 0, North 1, East 0, East 1.")]
    [SerializeField] Sprite[] frames = new Sprite[6];
    [SerializeField] Facing defaultFacing = Facing.South;
    [SerializeField, Min(0.1f)] float framesPerSecond = 1.6f;
    [Tooltip("The villager looks at the player inside this distance (world units).")]
    [SerializeField, Min(0f)] float lookRadius = 1.8f;

    SpriteRenderer spriteRenderer;
    Transform player;
    float timer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = Random.value;   // villagers do not breathe in sync
    }

    void Start()
    {
        var controller = FindAnyObjectByType<PlayerController>();
        if (controller != null)
            player = controller.transform;
    }

    void Update()
    {
        timer += Time.deltaTime;
        int frame = Mathf.FloorToInt(timer * framesPerSecond) % 2;

        Facing facing = defaultFacing;
        if (player != null)
        {
            Vector2 toPlayer = player.position - transform.position;
            if (toPlayer.sqrMagnitude < lookRadius * lookRadius)
                facing = Mathf.Abs(toPlayer.x) > Mathf.Abs(toPlayer.y)
                    ? (toPlayer.x > 0f ? Facing.East : Facing.West)
                    : (toPlayer.y > 0f ? Facing.North : Facing.South);
        }

        int row = facing == Facing.South ? 0 : facing == Facing.North ? 1 : 2;
        int index = row * 2 + frame;
        if (frames != null && index < frames.Length && frames[index] != null)
            spriteRenderer.sprite = frames[index];
        spriteRenderer.flipX = facing == Facing.West;
    }
}
