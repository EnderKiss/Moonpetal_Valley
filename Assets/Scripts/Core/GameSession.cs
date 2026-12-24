using UnityEngine;

/// <summary>
/// Holds the game state that must survive scene changes: story flags and inventory.
/// Created automatically the first time something asks for GameSession.Current,
/// so scenes do not need to contain it.
/// </summary>
public class GameSession : MonoBehaviour
{
    static GameSession current;

    public static GameSession Current
    {
        get
        {
            if (current == null)
                current = new GameObject("GameSession").AddComponent<GameSession>();
            return current;
        }
    }

    public StoryFlags Flags { get; } = new StoryFlags();
    public Inventory Inventory { get; } = new Inventory();

    /// <summary>Id of the SpawnPoint the player should appear at after the next scene load.</summary>
    public string NextSpawnId { get; set; }

    /// <summary>Exact position to place the player at after loading a save (overrides NextSpawnId).</summary>
    public Vector2? PendingPlayerPosition { get; set; }

    // Keeps statics clean when "Enter Play Mode Options" skips domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => current = null;

    void Awake()
    {
        if (current != null && current != this)
        {
            Destroy(gameObject);
            return;
        }

        current = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (current == this)
            current = null;
    }
}
