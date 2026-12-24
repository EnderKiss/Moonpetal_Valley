using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Finds the closest IInteractable in front of the player and triggers it when the
/// interact button is pressed. Other systems (dialogue, cutscenes) can set Locked to
/// pause interaction, and UI can listen to CurrentChanged to show a prompt.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerInteractor : MonoBehaviour
{
    [Tooltip("How far in front of the player the search circle is centered.")]
    [SerializeField] float reach = 0.8f;
    [Tooltip("Radius of the search circle.")]
    [SerializeField] float radius = 0.6f;
    [SerializeField] LayerMask interactableLayers = ~0;
    [Tooltip("Optional soft sound played when the player interacts with something.")]
    [SerializeField] SoundCue interactSound;
    [SerializeField] AudioSource soundSource;

    readonly Collider2D[] hits = new Collider2D[16];

    PlayerController player;
    InputAction interact;
    ContactFilter2D filter;
    bool locked;

    /// <summary>The interactable currently targeted, or null.</summary>
    public IInteractable Current { get; private set; }

    /// <summary>While true, nothing is targeted and the interact button does nothing.</summary>
    public bool Locked
    {
        get => locked;
        set
        {
            locked = value;
            if (locked)
                SetCurrent(null);
        }
    }

    /// <summary>Raised whenever the targeted interactable changes (including to null).</summary>
    public event Action<IInteractable> CurrentChanged;

    void Awake()
    {
        player = GetComponent<PlayerController>();

        interact = new InputAction();
        interact.AddBinding("<Keyboard>/e");
        interact.AddBinding("<Gamepad>/buttonSouth");

        filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(interactableLayers);
    }

    void OnEnable() => interact.Enable();

    void OnDisable()
    {
        interact.Disable();
        SetCurrent(null);
    }

    void OnDestroy() => interact.Dispose();

    void Update()
    {
        if (locked)
            return;

        SetCurrent(FindTarget());

        if (Current != null && interact.WasPressedThisFrame())
        {
            if (interactSound != null)
                interactSound.Play(soundSource);
            Current.Interact(gameObject);
        }
    }

    IInteractable FindTarget()
    {
        Vector2 center = ProbeCenter(player.Facing);
        int count = Physics2D.OverlapCircle(center, radius, filter, hits);

        IInteractable best = null;
        float bestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider2D hit = hits[i];
            if (hit.transform.IsChildOf(transform))
                continue;

            var candidate = hit.GetComponentInParent<IInteractable>();
            if (candidate == null || !candidate.CanInteract)
                continue;

            float distance = ((Vector2)hit.ClosestPoint(center) - center).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = candidate;
            }
        }

        return best;
    }

    Vector2 ProbeCenter(Vector2 facing) => (Vector2)transform.position + facing * reach;

    void SetCurrent(IInteractable value)
    {
        if (ReferenceEquals(Current, value))
            return;

        Current = value;
        CurrentChanged?.Invoke(Current);
    }

    void OnDrawGizmosSelected()
    {
        Vector2 facing = Application.isPlaying && player != null ? player.Facing : Vector2.down;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(ProbeCenter(facing), radius);
    }
}
