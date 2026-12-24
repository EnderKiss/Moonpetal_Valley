using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Keeps Assets/Resources/ItemDatabase.asset in sync with every ItemData in the project,
/// so the save system can turn item ids back into assets. Runs by itself when items are
/// created, moved or deleted. Menu: Moonpetal > Save > Rebuild Item Database
/// </summary>
public class ItemDatabaseUpdater : AssetPostprocessor
{
    const string DatabaseFolder = "Assets/Resources";
    const string DatabasePath = DatabaseFolder + "/ItemDatabase.asset";

    static bool queued;

    [InitializeOnLoadMethod]
    static void OnEditorLoad() => Queue();

    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (TouchesItems(imported) || TouchesItems(moved) || TouchesAnyAsset(deleted))
            Queue();
    }

    static bool TouchesItems(string[] paths)
    {
        foreach (string path in paths)
        {
            if (path.EndsWith(".asset") && AssetDatabase.GetMainAssetTypeAtPath(path) == typeof(ItemData))
                return true;
        }
        return false;
    }

    // A deleted asset can no longer be asked for its type, so any deleted .asset triggers a (cheap) check.
    static bool TouchesAnyAsset(string[] paths)
    {
        foreach (string path in paths)
        {
            if (path.EndsWith(".asset"))
                return true;
        }
        return false;
    }

    static void Queue()
    {
        if (queued)
            return;

        queued = true;
        EditorApplication.delayCall += () =>
        {
            queued = false;
            Rebuild();
        };
    }

    [MenuItem("Moonpetal/Save/Rebuild Item Database")]
    public static void Rebuild()
    {
        var items = new List<ItemData>();
        foreach (string guid in AssetDatabase.FindAssets("t:ItemData"))
        {
            var item = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));
            if (item != null)
                items.Add(item);
        }
        items.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

        var database = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DatabasePath);
        if (database == null)
        {
            if (items.Count == 0)
                return;

            if (!AssetDatabase.IsValidFolder(DatabaseFolder))
                AssetDatabase.CreateFolder("Assets", "Resources");

            database = ScriptableObject.CreateInstance<ItemDatabase>();
            AssetDatabase.CreateAsset(database, DatabasePath);
        }

        var serialized = new SerializedObject(database);
        SerializedProperty list = serialized.FindProperty("items");
        if (IsSame(list, items))
            return;

        list.arraySize = items.Count;
        for (int i = 0; i < items.Count; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(database);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Save] Item database updated: {items.Count} item(s).");
    }

    static bool IsSame(SerializedProperty list, List<ItemData> items)
    {
        if (list.arraySize != items.Count)
            return false;

        for (int i = 0; i < items.Count; i++)
        {
            if (list.GetArrayElementAtIndex(i).objectReferenceValue != items[i])
                return false;
        }
        return true;
    }
}
