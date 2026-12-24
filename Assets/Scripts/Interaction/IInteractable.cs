using UnityEngine;

/// <summary>
/// Anything the player can interact with: NPCs, signs, doors, planting spots, items on the ground.
/// </summary>
public interface IInteractable
{
    /// <summary>Short text for the on-screen prompt, e.g. "Talk" or "Pick up".</summary>
    string Prompt { get; }

    /// <summary>False while the object should be ignored by the player (e.g. already used).</summary>
    bool CanInteract { get; }

    /// <summary>Called when the player presses the interact button while targeting this object.</summary>
    void Interact(GameObject interactor);
}
