using UnityEngine;

/// <summary>
/// An item lying in the world. The player collects it with the interact button.
/// </summary>
public class ItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] ItemData item;
    [SerializeField, Min(1)] int amount = 1;

    [Tooltip("Unique id for this pickup in the whole game. When set, it stays gone after being collected, even after a scene reload.")]
    [SerializeField] string uniqueId;

    [Tooltip("Optional story flag to set when this item is collected.")]
    [SerializeField] string flagOnPickup;

    [Tooltip("Optional notebook page unlocked when this item is collected (for example a page tucked inside a seed bag).")]
    [SerializeField] DiaryPageData diaryPageOnPickup;

    /// <summary>True once this pickup (with a unique id) has been collected in this game.</summary>
    public bool IsCollected => !string.IsNullOrEmpty(uniqueId) && GameSession.Current.Flags.Has(FlagIds.Picked(uniqueId));

    public string Prompt => item != null ? $"Nhặt {item.DisplayName}" : "Nhặt";
    public bool CanInteract => item != null && amount > 0;

    void Start()
    {
        if (!string.IsNullOrEmpty(uniqueId) && GameSession.Current.Flags.Has(FlagIds.Picked(uniqueId)))
            gameObject.SetActive(false);
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract)
            return;

        GameSession session = GameSession.Current;
        session.Inventory.Add(item, amount);

        if (!string.IsNullOrEmpty(uniqueId))
            session.Flags.Set(FlagIds.Picked(uniqueId));
        session.Flags.Set(flagOnPickup);
        if (diaryPageOnPickup != null)
            diaryPageOnPickup.Unlock(session.Flags);

        Debug.Log($"[Inventory] Picked up {item.DisplayName} x{amount} (now {session.Inventory.Count(item)})");
        gameObject.SetActive(false);
    }
}
