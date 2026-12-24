using UnityEngine;

/// <summary>
/// A round stone mirror on a pedestal. Interacting turns it a quarter turn (North, East, South, West).
/// Part of a MoonBeam puzzle: the beam only travels on when the mirror faces the right way.
/// </summary>
public class MoonMirror : MonoBehaviour, IInteractable
{
    public enum Direction { North, East, South, West }

    [Tooltip("One sprite per direction: North, East, South, West.")]
    [SerializeField] Sprite[] sprites = new Sprite[4];
    [SerializeField] Direction facing = Direction.North;
    [Tooltip("The direction that sends the moonlight on to the next mirror (or the moonstone).")]
    [SerializeField] Direction correct = Direction.East;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] SoundCue turnSound;
    [SerializeField] AudioSource soundSource;

    bool locked;

    public bool IsCorrect => facing == correct;
    public string Prompt => "Xoay gương";
    public bool CanInteract => !locked;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        Refresh();
    }

    public void Interact(GameObject interactor)
    {
        if (locked)
            return;
        facing = (Direction)(((int)facing + 1) % 4);
        if (turnSound != null)
            turnSound.Play(soundSource);
        Refresh();
    }

    /// <summary>Puts the mirror in its solved position and stops it from turning (puzzle done).</summary>
    public void LockCorrect()
    {
        facing = correct;
        locked = true;
        Refresh();
    }

    void Refresh()
    {
        if (spriteRenderer != null && sprites != null && sprites.Length == 4 && sprites[(int)facing] != null)
            spriteRenderer.sprite = sprites[(int)facing];
    }
}
