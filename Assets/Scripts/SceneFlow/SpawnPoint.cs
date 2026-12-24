using UnityEngine;

/// <summary>
/// A place in the scene where the player can appear, identified by an id.
/// A SceneTransition in another scene names this id as its target spawn.
/// </summary>
public class SpawnPoint : MonoBehaviour
{
    [SerializeField] string id = "default";

    public string Id => id;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.4f);
    }
}
