using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Testing aid: puts a few sample interactables around the player (two NPCs, item pickups,
/// a seed bag with a notebook page, a save point) under an object named "_UITest", so the
/// prompt, dialogue, notices, bag and journal can be tried in Play mode.
/// Delete "_UITest" (or don't save the scene) when you are done.
/// Menu: Moonpetal > Tests > Add UI Test Objects
/// </summary>
public static class UITestObjects
{
    const string RootName = "_UITest";
    const string UndoName = "Add UI Test Objects";

    [MenuItem("Moonpetal/Tests/Add UI Test Objects")]
    static void Add()
    {
        var player = Object.FindAnyObjectByType<PlayerController>();
        if (player == null)
        {
            EditorUtility.DisplayDialog("UI Test", "This scene has no player (PlayerController).", "OK");
            return;
        }

        GameObject old = GameObject.Find(RootName);
        if (old != null)
            Undo.DestroyObjectImmediate(old);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, UndoName);

        Vector3 origin = player.transform.position;
        Sprite square = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        var baker = Load<DialogueData>("Dialogue_Baker");
        var gardener = Load<DialogueData>("Dialogue_Gardener");
        var weed = Load<ItemData>("Weed");
        var seedBag = Load<ItemData>("LostSeedBag");
        var page = Load<DiaryPageData>("DiaryNote_RainyDay");

        Make(root, "Baker (talk)", origin + new Vector3(0f, -1.2f), square, new Color(0.85f, 0.55f, 0.35f),
            go => Set(go.AddComponent<DialogueTrigger>(), "dialogue", baker));

        Make(root, "Gardener (talk)", origin + new Vector3(-1.8f, 0f), square, new Color(0.45f, 0.6f, 0.35f),
            go => Set(go.AddComponent<DialogueTrigger>(), "dialogue", gardener));

        Make(root, "Weed", origin + new Vector3(1.8f, 0f), square, new Color(0.35f, 0.75f, 0.3f),
            go => Set(go.AddComponent<ItemPickup>(), "item", weed));

        Make(root, "Weed 2", origin + new Vector3(1.8f, 1.4f), square, new Color(0.35f, 0.75f, 0.3f),
            go => Set(go.AddComponent<ItemPickup>(), "item", weed));

        Make(root, "Lost seed bag + page", origin + new Vector3(0f, 1.6f), square, new Color(0.75f, 0.6f, 0.4f),
            go =>
            {
                var pickup = go.AddComponent<ItemPickup>();
                Set(pickup, "item", seedBag);
                Set(pickup, "diaryPageOnPickup", page);
            });

        Make(root, "Save point", origin + new Vector3(-1.8f, 1.4f), square, new Color(0.45f, 0.55f, 0.85f),
            go => go.AddComponent<SaveStation>());

        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;
        Debug.Log("[UI Test] Added test objects around the player. Delete '_UITest' when done.");
    }

    static T Load<T>(string assetName) where T : Object
    {
        foreach (string guid in AssetDatabase.FindAssets($"t:{typeof(T).Name} {assetName}"))
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null && asset.name == assetName)
                return asset;
        }

        Debug.LogWarning($"[UI Test] Could not find {typeof(T).Name} '{assetName}'.");
        return null;
    }

    static void Make(GameObject root, string name, Vector3 position, Sprite sprite, Color color, Action<GameObject> setup)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        go.transform.position = position;
        go.transform.localScale = Vector3.one * 2f;

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;

        var collider = go.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;

        setup(go);
    }

    static void Set(Object target, string property, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
