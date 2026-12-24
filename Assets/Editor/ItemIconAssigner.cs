using UnityEditor;
using UnityEngine;

/// <summary>
/// Gives every ItemData without an icon the sprite Assets/Art/Items/&lt;ItemAssetName&gt;.png, if it exists.
/// Icons already set by hand are left alone.
/// Menu: Moonpetal > Items > Assign Item Icons
/// </summary>
public static class ItemIconAssigner
{
    [MenuItem("Moonpetal/Items/Assign Item Icons")]
    static void AssignFromMenu()
    {
        int assigned = AssignMissingIcons();
        Debug.Log($"[Items] Assigned {assigned} icon(s) from {PixelUIImporter.ItemFolder}.");
    }

    /// <summary>Returns how many items got an icon.</summary>
    public static int AssignMissingIcons()
    {
        int assigned = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:ItemData"))
        {
            var item = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));
            if (item == null || item.Icon != null)
                continue;

            var icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{PixelUIImporter.ItemFolder}/{item.name}.png");
            if (icon == null)
                continue;

            var serialized = new SerializedObject(item);
            serialized.FindProperty("icon").objectReferenceValue = icon;
            serialized.ApplyModifiedProperties();
            assigned++;
        }

        if (assigned > 0)
            AssetDatabase.SaveAssets();
        return assigned;
    }
}
