using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Saves and loads the game as a JSON file in Application.persistentDataPath.
/// A save holds the story flags (which also carry quest, diary and planting progress),
/// the inventory, the current scene and the player's position.
/// </summary>
public static class SaveSystem
{
    /// <summary>Raised after a successful save. Arguments: slot, whether it was an automatic save.</summary>
    public static event Action<int, bool> Saved;

    // Keeps statics clean when "Enter Play Mode Options" skips domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Saved = null;

    public static string PathFor(int slot) => Path.Combine(Application.persistentDataPath, $"save_{slot}.json");

    public static bool HasSave(int slot = 0) => File.Exists(PathFor(slot));

    public static void Delete(int slot = 0)
    {
        string path = PathFor(slot);
        if (File.Exists(path))
            File.Delete(path);
    }

    /// <param name="autosave">True for saves the player did not ask for (scene changes, quitting); no notice is shown.</param>
    public static bool Save(int slot = 0, bool autosave = false)
    {
        GameSession session = GameSession.Current;

        var data = new SaveData
        {
            sceneName = SceneManager.GetActiveScene().name,
            savedAtUtc = DateTime.UtcNow.ToString("o")
        };

        var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            data.hasPlayerPosition = true;
            data.playerX = player.transform.position.x;
            data.playerY = player.transform.position.y;
        }

        data.flags.AddRange(session.Flags.All);
        foreach (var pair in session.Inventory.Items)
        {
            if (pair.Key != null)
                data.items.Add(new SaveData.ItemEntry { id = pair.Key.Id, count = pair.Value });
        }

        string path = PathFor(slot);
        string temp = path + ".tmp";
        try
        {
            // Write to a temp file first so a crash cannot leave a half-written save.
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (File.Exists(path))
                File.Replace(temp, path, null);
            else
                File.Move(temp, path);

            Debug.Log($"[Save] Saved slot {slot} ({data.sceneName}) to {path}");
            Saved?.Invoke(slot, autosave);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[Save] Could not save: {e.Message}");
            return false;
        }
    }

    /// <summary>Restores the saved state and loads the saved scene. Returns false if there is nothing to load.</summary>
    public static bool Load(int slot = 0)
    {
        string path = PathFor(slot);
        if (!File.Exists(path))
            return false;

        SaveData data;
        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        }
        catch (Exception e)
        {
            Debug.LogError($"[Save] Could not read {path}: {e.Message}");
            return false;
        }

        if (data == null || string.IsNullOrEmpty(data.sceneName))
        {
            Debug.LogError($"[Save] {path} is empty or damaged.");
            return false;
        }

        GameSession session = GameSession.Current;
        session.Flags.Load(data.flags);
        session.Inventory.Load(ResolveItems(data));
        session.NextSpawnId = null;
        session.PendingPlayerPosition = data.hasPlayerPosition ? new Vector2(data.playerX, data.playerY) : (Vector2?)null;

        SceneLoader.Load(data.sceneName, null, autosave: false);
        return true;
    }

    static System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<ItemData, int>> ResolveItems(SaveData data)
    {
        var resolved = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<ItemData, int>>();
        ItemDatabase database = ItemDatabase.Instance;
        if (database == null)
        {
            if (data.items.Count > 0)
                Debug.LogError("[Save] Assets/Resources/ItemDatabase.asset is missing, so the inventory could not be restored. Use Moonpetal > Save > Rebuild Item Database.");
            return resolved;
        }

        foreach (SaveData.ItemEntry entry in data.items)
        {
            ItemData item = database.Find(entry.id);
            if (item == null)
                Debug.LogWarning($"[Save] Unknown item id '{entry.id}' in save file; skipped.");
            else
                resolved.Add(new System.Collections.Generic.KeyValuePair<ItemData, int>(item, entry.count));
        }

        return resolved;
    }
}
