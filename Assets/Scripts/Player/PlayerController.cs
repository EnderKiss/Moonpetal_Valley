using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 5f;

    Rigidbody2D body;
    InputAction move;

    /// <summary>Last non-zero movement direction (normalized). Used for interaction and similar.</summary>
    public Vector2 Facing { get; private set; } = Vector2.down;

    /// <summary>While true the player cannot move (during dialogue, cutscenes, menus).</summary>
    public bool Locked { get; set; }

    /// <summary>Scales the walking speed (for example a little slower on stairs). 1 = normal.</summary>
    public float SpeedMultiplier { get; set; } = 1f;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        // Physics moves the body 50 times a second, but the screen draws 60-144+ times a second.
        // Interpolation draws the player between physics steps, so walking (and the camera
        // following it) looks smooth instead of stepping.
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        move = new InputAction();
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        move.AddBinding("<Gamepad>/leftStick");
    }

    void OnEnable() => move.Enable();
    void OnDisable() => move.Disable();

    void FixedUpdate()
    {
        Vector2 input = Locked ? Vector2.zero : move.ReadValue<Vector2>();
        body.linearVelocity = input * speed * SpeedMultiplier;

        if (input.sqrMagnitude > 0.0001f)
            Facing = input.normalized;
    }
}
