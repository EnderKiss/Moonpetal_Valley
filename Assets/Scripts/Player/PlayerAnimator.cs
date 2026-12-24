using UnityEngine;

/// <summary>
/// Drives the player's 8-direction Animator from the Rigidbody2D velocity.
/// Keeps the last facing direction while standing still so the idle
/// animation faces where the player last walked.
/// </summary>
[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    static readonly int MoveXHash = Animator.StringToHash("MoveX");
    static readonly int MoveYHash = Animator.StringToHash("MoveY");
    static readonly int SpeedHash = Animator.StringToHash("Speed");

    [SerializeField] float moveThreshold = 0.01f;

    Animator animator;
    Rigidbody2D body;
    Vector2 facing = Vector2.down;

    void Awake()
    {
        animator = GetComponent<Animator>();
        body = GetComponentInParent<Rigidbody2D>();
    }

    void Update()
    {
        Vector2 velocity = body != null ? body.linearVelocity : Vector2.zero;
        float speed = velocity.magnitude;

        if (speed > moveThreshold)
            facing = velocity / speed;

        animator.SetFloat(MoveXHash, facing.x);
        animator.SetFloat(MoveYHash, facing.y);
        animator.SetFloat(SpeedHash, speed);
    }
}
