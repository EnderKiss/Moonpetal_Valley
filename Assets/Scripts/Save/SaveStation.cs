using UnityEngine;

/// <summary>
/// Something the player can use to save the game on purpose (a bed, a desk, the grandmother's notebook).
/// </summary>
public class SaveStation : MonoBehaviour, IInteractable
{
    [SerializeField] string prompt = "Lưu game";

    public string Prompt => prompt;
    public bool CanInteract => true;

    public void Interact(GameObject interactor) => SaveSystem.Save();
}
