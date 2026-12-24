using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates or refreshes one PortraitSet per character folder:
///   Assets/Art/Portraits/Gardener/Gardener_Happy.png  ->  Assets/Data/Characters/Gardener_Portraits.asset
/// File names are &lt;Folder&gt;_&lt;Expression&gt;.png, with Expression matching PortraitExpression.
/// A missing expression falls back to Neutral at runtime. Character id and display name are only
/// filled in when empty, so names edited in the Inspector are kept.
/// Menu: Moonpetal > Portraits > Build Portrait Sets
/// </summary>
public static class PortraitSetBuilder
{
    public const string AssetFolder = "Assets/Data/Characters";

    [MenuItem("Moonpetal/Portraits/Build Portrait Sets")]
    static void BuildAll()
    {
        if (!AssetDatabase.IsValidFolder(PortraitImporter.PortraitFolder))
        {
            Debug.LogWarning($"[Portraits] {PortraitImporter.PortraitFolder} does not exist.");
            return;
        }

        string[] characterFolders = AssetDatabase.GetSubFolders(PortraitImporter.PortraitFolder);
        if (characterFolders.Length == 0)
        {
            Debug.LogWarning($"[Portraits] Put each character's portraits in its own folder inside {PortraitImporter.PortraitFolder}, e.g. Gardener/Gardener_Neutral.png.");
            return;
        }

        EnsureFolder(AssetFolder);

        PortraitSet last = null;
        foreach (string folder in characterFolders)
            last = Build(folder);

        AssetDatabase.SaveAssets();

        if (last != null)
        {
            Selection.activeObject = last;
            EditorGUIUtility.PingObject(last);
        }
    }

    static PortraitSet Build(string characterFolder)
    {
        string characterName = Path.GetFileName(characterFolder);
        string assetPath = $"{AssetFolder}/{characterName}_Portraits.asset";

        var set = AssetDatabase.LoadAssetAtPath<PortraitSet>(assetPath);
        if (set == null)
        {
            set = ScriptableObject.CreateInstance<PortraitSet>();
            AssetDatabase.CreateAsset(set, assetPath);
        }

        var serialized = new SerializedObject(set);

        SerializedProperty id = serialized.FindProperty("characterId");
        if (string.IsNullOrEmpty(id.stringValue))
            id.stringValue = characterName.ToLowerInvariant();

        SerializedProperty displayName = serialized.FindProperty("displayName");
        if (string.IsNullOrEmpty(displayName.stringValue))
            displayName.stringValue = characterName;

        SerializedProperty list = serialized.FindProperty("portraits");
        list.arraySize = 0;
        int found = 0;

        foreach (PortraitExpression expression in Enum.GetValues(typeof(PortraitExpression)))
        {
            string spritePath = $"{characterFolder}/{characterName}_{expression}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (sprite == null)
            {
                if (expression == PortraitExpression.Neutral)
                    Debug.LogWarning($"[Portraits] {characterName} has no {spritePath}; lines without a matching expression will show no portrait.");
                continue;
            }

            int index = list.arraySize;
            list.InsertArrayElementAtIndex(index);
            SerializedProperty element = list.GetArrayElementAtIndex(index);
            element.FindPropertyRelative("expression").enumValueIndex = (int)expression;
            element.FindPropertyRelative("sprite").objectReferenceValue = sprite;
            found++;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(set);

        Debug.Log($"[Portraits] {assetPath} now holds {found} expression(s).");
        return set;
    }

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
            return;

        string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
    }
}
