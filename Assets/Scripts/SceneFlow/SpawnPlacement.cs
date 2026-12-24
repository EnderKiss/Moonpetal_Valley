using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Puts the player where the game says after a scene loads: at the saved position when
/// continuing a game, or at the SpawnPoint a SceneTransition asked for. Runs by itself;
/// scenes need no extra object. When neither applies the player stays where the scene put it.
/// </summary>
public static class SpawnPlacement
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Place();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Place();

    static void Place()
    {
        GameSession session = GameSession.Current;

        string spawnId = session.NextSpawnId;
        Vector2? savedPosition = session.PendingPlayerPosition;
        if (savedPosition == null && string.IsNullOrEmpty(spawnId))
            return;

        var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        if (player == null)
            return;

        if (savedPosition.HasValue)
        {
            MovePlayer(player, savedPosition.Value);
        }
        else
        {
            foreach (SpawnPoint spawn in UnityEngine.Object.FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None))
            {
                if (spawn.Id == spawnId)
                {
                    MovePlayer(player, spawn.transform.position);
                    break;
                }
            }
        }

        session.NextSpawnId = null;
        session.PendingPlayerPosition = null;
    }

    static void MovePlayer(PlayerController player, Vector2 position)
    {
        player.transform.position = position;

        var body = player.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
        }

        // Snap the camera so it does not glide across the map.
        Camera cam = Camera.main;
        if (cam != null)
            cam.transform.position = new Vector3(position.x, position.y, cam.transform.position.z);

        Physics2D.SyncTransforms();
    }
}
