using System.Collections;
using UnityEngine;

/// <summary>
/// A piece of mail that is not there at first and arrives later: Deliver() plays a rustle
/// (paper pushed through the mail slot) and slides the object from under the door to where it rests.
/// While hidden, its sprite and colliders are off, so the player can neither see nor use it.
/// The object stays active the whole time so its AudioSource can play.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class MailDelivery : MonoBehaviour
{
    [SerializeField] AudioClip arrivalSound;
    [Tooltip("Where the mail starts, relative to where it rests (world units). Up = towards the door.")]
    [SerializeField] Vector2 startOffset = new Vector2(-0.12f, 0.55f);
    [Tooltip("Time between the start of the sound and the mail coming out under the door.")]
    [SerializeField, Min(0f)] float appearDelay = 0.45f;
    [SerializeField, Min(0.01f)] float slideSeconds = 0.5f;
    [Tooltip("Quiet moment after the mail stops, before the story goes on.")]
    [SerializeField, Min(0f)] float settleSeconds = 0.5f;

    SpriteRenderer spriteRenderer;
    Collider2D[] colliders;
    AudioSource audioSource;
    Vector3 restPosition;
    bool restPositionKnown;

    public bool Delivered { get; private set; } = true;

    void Awake() => Cache();

    void Cache()
    {
        if (audioSource != null)
            return;

        spriteRenderer = GetComponent<SpriteRenderer>();
        colliders = GetComponents<Collider2D>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // plain 2D sound, same volume wherever the camera is

        if (!restPositionKnown)
        {
            restPosition = transform.position;
            restPositionKnown = true;
        }
    }

    /// <summary>Hides the mail until Deliver() is called.</summary>
    public void Hide()
    {
        Cache();
        Delivered = false;
        SetVisible(false);
    }

    /// <summary>Plays the rustle and slides the mail in. Ends once it has settled.</summary>
    public IEnumerator Deliver()
    {
        Cache();
        if (arrivalSound != null)
            audioSource.PlayOneShot(arrivalSound);

        for (float t = 0f; t < appearDelay; t += Time.deltaTime)
            yield return null;

        Vector3 start = restPosition + (Vector3)startOffset;
        transform.position = start;
        SetAlpha(0f);
        SetVisible(true);

        for (float t = 0f; t < slideSeconds; t += Time.deltaTime)
        {
            float k = t / slideSeconds;
            float eased = 1f - (1f - k) * (1f - k) * (1f - k); // fast out of the slot, slows to a stop
            transform.position = Vector3.LerpUnclamped(start, restPosition, eased);
            SetAlpha(Mathf.Clamp01(k * 3f));
            yield return null;
        }

        transform.position = restPosition;
        SetAlpha(1f);
        Delivered = true;

        for (float t = 0f; t < settleSeconds; t += Time.deltaTime)
            yield return null;
    }

    void SetVisible(bool visible)
    {
        if (spriteRenderer != null)
            spriteRenderer.enabled = visible;
        foreach (Collider2D c in colliders)
            c.enabled = visible;
    }

    void SetAlpha(float alpha)
    {
        if (spriteRenderer == null)
            return;
        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }
}
