using UnityEngine;

/// <summary>
/// Starts a dialogue by itself when the player walks into this trigger (an arrival line, a thought
/// when seeing something). It only fires when one of the dialogue's variants matches the story
/// flags, so give the variant a "forbidden" flag that it also sets, and it plays only once.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class AutoDialogueZone : MonoBehaviour
{
    [SerializeField] DialogueData dialogue;
    [Tooltip("Seconds to wait after entering (lets a scene fade in first).")]
    [SerializeField, Min(0f)] float delay = 0.4f;

    float enteredAt = -1f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            enteredAt = Time.time;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            enteredAt = -1f;
    }

    void Update()
    {
        if (enteredAt < 0f || Time.time - enteredAt < delay || dialogue == null || SceneLoader.IsLoading || ModalMenu.IsOpen)
            return;

        DialogueRunner runner = DialogueRunner.Instance;
        if (runner == null || runner.IsRunning)
            return;

        enteredAt = -1f;
        if (dialogue.Select(GameSession.Current.Flags) != null)
            runner.Begin(dialogue);
    }
}
