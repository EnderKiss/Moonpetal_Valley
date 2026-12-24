using UnityEngine;

/// <summary>
/// Put on an NPC, sign or any object with a Collider2D: pressing interact starts the dialogue.
/// </summary>
public class DialogueTrigger : MonoBehaviour, IInteractable
{
    [SerializeField] string prompt = "Nói chuyện";
    [SerializeField] DialogueData dialogue;

    public string Prompt => prompt;
    public bool CanInteract => dialogue != null && DialogueRunner.Instance != null;

    public void Interact(GameObject interactor)
    {
        if (DialogueRunner.Instance != null)
            DialogueRunner.Instance.Begin(dialogue);
    }
}
