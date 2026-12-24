using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// General-purpose interactable. Put it on any object that has a Collider2D and hook up
/// what should happen in the On Interact event. Specific objects (NPC, item pickup, planting spot)
/// can implement IInteractable themselves instead.
/// </summary>
public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] string prompt = "Tương tác";
    [SerializeField] bool canInteract = true;
    [SerializeField] UnityEvent onInteract;

    public string Prompt => prompt;
    public bool CanInteract => canInteract;

    /// <summary>The object that last interacted with this one (usually the Player).</summary>
    public GameObject LastInteractor { get; private set; }

    public void SetCanInteract(bool value) => canInteract = value;

    public void Interact(GameObject interactor)
    {
        if (!canInteract)
            return;

        LastInteractor = interactor;
        onInteract?.Invoke();
    }
}
