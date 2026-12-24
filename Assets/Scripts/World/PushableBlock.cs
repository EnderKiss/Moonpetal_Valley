using System.Collections;
using UnityEngine;

/// <summary>
/// A boulder the player can push one step at a time (interact while facing it). It slides away
/// from the player if the spot behind it is free. Once it no longer blocks its "block zone"
/// (the stretch of path it was sitting in), a story flag is set; after that, loading the scene
/// puts it straight at its "cleared position", so the puzzle never has to be solved twice.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class PushableBlock : MonoBehaviour, IInteractable
{
    [Tooltip("Flag set once the boulder no longer blocks the path.")]
    [SerializeField] string clearedFlag;
    [Tooltip("Area (world units) the boulder blocks. The flag is set once its centre leaves this area.")]
    [SerializeField] Rect blockZone;
    [Tooltip("Where the boulder rests when the scene loads after the path was cleared.")]
    [SerializeField] Vector2 clearedPosition;
    [SerializeField, Min(0.1f)] float step = 0.5f;
    [SerializeField, Min(0.01f)] float slideSeconds = 0.2f;
    [SerializeField] SoundCue pushSound;
    [SerializeField] AudioSource soundSource;

    BoxCollider2D box;
    bool moving;

    public string Prompt => "Đẩy tảng đá";
    public bool CanInteract => !moving;

    void Awake() => box = GetComponent<BoxCollider2D>();

    void Start()
    {
        if (!string.IsNullOrEmpty(clearedFlag) && GameSession.Current.Flags.Has(clearedFlag))
            transform.position = new Vector3(clearedPosition.x, clearedPosition.y, transform.position.z);
    }

    public void Interact(GameObject interactor)
    {
        if (moving || interactor == null)
            return;

        Vector2 away = (Vector2)(transform.position - interactor.transform.position);
        Vector2 direction = Mathf.Abs(away.x) > Mathf.Abs(away.y)
            ? new Vector2(Mathf.Sign(away.x), 0f)
            : new Vector2(0f, Mathf.Sign(away.y));
        Vector2 target = (Vector2)transform.position + direction * step;

        if (!IsFree(target))
        {
            Debug.Log("[Puzzle] The boulder will not budge that way.");
            return;
        }
        StartCoroutine(Slide(target));
    }

    bool IsFree(Vector2 target)
    {
        Vector2 center = target + box.offset;
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, box.size * 0.9f, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit == box || hit.isTrigger)
                continue;
            return false;
        }
        return true;
    }

    IEnumerator Slide(Vector2 target)
    {
        moving = true;
        if (pushSound != null)
            pushSound.Play(soundSource);

        Vector3 start = transform.position;
        Vector3 end = new Vector3(target.x, target.y, start.z);
        for (float t = 0f; t < slideSeconds; t += Time.deltaTime)
        {
            transform.position = Vector3.Lerp(start, end, t / slideSeconds);
            yield return null;
        }
        transform.position = end;
        moving = false;

        if (!string.IsNullOrEmpty(clearedFlag) && !blockZone.Contains((Vector2)end))
        {
            if (!GameSession.Current.Flags.Has(clearedFlag))
                GameSession.Current.Flags.Set(clearedFlag);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0.2f, 0.6f);
        Gizmos.DrawWireCube(blockZone.center, blockZone.size);
        Gizmos.DrawWireSphere(clearedPosition, 0.15f);
    }
}
