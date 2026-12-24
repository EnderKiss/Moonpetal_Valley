using UnityEngine;

/// <summary>
/// A notebook page lying in the world (under a bridge, on a stone painting...).
/// Interacting unlocks the page in the journal.
/// </summary>
public class DiaryPagePickup : MonoBehaviour, IInteractable
{
    [SerializeField] DiaryPageData page;
    [Tooltip("Hide the object after the page is found. Turn off for things that stay in the world, like a wall painting.")]
    [SerializeField] bool hideAfterPickup = true;

    public string Prompt => page != null ? $"Đọc {page.Title}" : "Đọc";
    public bool CanInteract => page != null && !page.IsUnlocked(GameSession.Current.Flags);

    void Start()
    {
        if (hideAfterPickup && page != null && page.IsUnlocked(GameSession.Current.Flags))
            gameObject.SetActive(false);
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract)
            return;

        page.Unlock(GameSession.Current.Flags);
        Debug.Log($"[Diary] Found page '{page.Title}'");

        if (hideAfterPickup)
            gameObject.SetActive(false);
    }
}
