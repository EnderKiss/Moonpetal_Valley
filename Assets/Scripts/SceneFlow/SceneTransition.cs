using UnityEngine;

/// <summary>
/// A door, path edge or staircase that leads to another scene. Give it a Collider2D.
/// By default it fires when the player walks into it (set the collider to Is Trigger);
/// with Interact To Use the player has to press the interact button instead.
/// </summary>
public class SceneTransition : MonoBehaviour, IInteractable
{
    [SerializeField] string targetScene;
    [Tooltip("Id of the SpawnPoint in the target scene where the player appears.")]
    [SerializeField] string targetSpawnId = "default";
    [SerializeField] bool interactToUse;
    [SerializeField] string prompt = "Enter";

    public string Prompt => prompt;
    public bool CanInteract => interactToUse && !SceneLoader.IsLoading;

    public void Interact(GameObject interactor)
    {
        if (CanInteract)
            SceneLoader.Load(targetScene, targetSpawnId);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (interactToUse || SceneLoader.IsLoading)
            return;

        if (other.GetComponentInParent<PlayerController>() != null)
            SceneLoader.Load(targetScene, targetSpawnId);
    }
}
