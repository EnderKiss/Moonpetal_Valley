using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// A small scene for trying the stair feel: a piece of the Square around the main steps (painted by
/// Tools/ArtScripts/stair_test.py), walls as colliders, a StairZone over the steps and the player above them.
/// Not part of the game and not added to Build Settings.
/// Menu: Moonpetal > Tests > Create Stair Test Scene
/// </summary>
public static class StairTestSceneBuilder
{
    const string ArtFolder = "Assets/Art/Environment/Tests/StairTest";
    const string ScenePath = "Assets/Scenes/Tests/StairTest.unity";
    const float Unit = LevelBuilder.PixelsPerUnit;

    // stair_test.json, read with JsonUtility (tile units, y counted down from the top of the picture)
    [System.Serializable] class TileXY { public int x, y; }
    [System.Serializable] class Flight { public int x, y, w, h, steps; }
    [System.Serializable] class PointXY { public float x, y; }
    [System.Serializable] class Layout { public int tile, width, height; public TileXY[] solid; public Flight[] stairs; public PointXY spawn; }

    [MenuItem("Moonpetal/Tests/Create Stair Test Scene")]
    static void Create()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(SoundSetup.PlayerPrefabPath) == null)
        {
            Debug.LogError("[StairTest] The player prefab is missing. Build the prologue scene first (Moonpetal > Story > Create Prologue City Scene).");
            return;
        }
        string jsonPath = $"{ArtFolder}/stair_test.json";
        if (!File.Exists(jsonPath))
        {
            Debug.LogError($"[StairTest] {jsonPath} is missing. Run: python stair_test.py (in Tools/ArtScripts).");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        var layout = JsonUtility.FromJson<Layout>(File.ReadAllText(jsonPath));
        float tile = layout.tile / Unit;                         // 16 px = 0.5 units
        float width = layout.width * tile, height = layout.height * tile;

        ValleySceneBuilder.UseSortingByHeight();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var global = new GameObject("Global Light 2D", typeof(Light2D)).GetComponent<Light2D>();
        global.lightType = Light2D.LightType.Global;
        global.intensity = 1f;

        // Ground: one picture, bottom-left corner at the origin (its pivot is the centre).
        Sprite ground = LevelBuilder.LoadSprite($"{ArtFolder}/stair_test_ground.png");
        LevelBuilder.SpriteObject("Ground", null, ground, new Vector3(width / 2f, height / 2f), -100)
            .GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;

        // Walls: one box per wall tile, plus the edges of the picture.
        var walls = new GameObject("Walls");
        foreach (TileXY t in layout.solid)
        {
            var box = walls.AddComponent<BoxCollider2D>();
            box.size = new Vector2(tile, tile);
            box.offset = TileCentre(t.x, t.y, tile, height);
        }
        var edge = walls.AddComponent<EdgeCollider2D>();
        edge.points = new[] { Vector2.zero, new Vector2(0f, height), new Vector2(width, height), new Vector2(width, 0f), Vector2.zero };

        // Stairs: a trigger over each flight with the step count the art was painted with.
        foreach (Flight f in layout.stairs)
        {
            var go = new GameObject($"Stairs ({f.steps} steps)");
            go.transform.position = new Vector3((f.x + f.w / 2f) * tile, height - (f.y + f.h / 2f) * tile);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(f.w * tile, f.h * tile);
            box.isTrigger = true;
            go.AddComponent<StairZone>().Setup(f.steps);
        }

        // Player (with footsteps and the StairWalker), above the steps on the road.
        SoundSetup.Cues sounds = SoundSetup.LoadOrCreate();
        SoundSetup.ApplyToPlayerPrefab(SoundSetup.PlayerPrefabPath, sounds);
        var player = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(SoundSetup.PlayerPrefabPath));
        player.transform.position = new Vector3(layout.spawn.x * tile, height - layout.spawn.y * tile);
        var controller = new SerializedObject(player.GetComponent<PlayerController>());
        controller.FindProperty("speed").floatValue = 3.5f;          // same as the valley scenes
        controller.ApplyModifiedPropertiesWithoutUndo();
        foreach (SpriteRenderer renderer in player.GetComponentsInChildren<SpriteRenderer>())
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;

        ValleySceneBuilder.PixelCamera(new Rect(0f, 0f, width, height));

        UIBuildKit.EnsureFolder(Path.GetDirectoryName(ScenePath).Replace('\\', '/'));
        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log($"[StairTest] Saved {ScenePath}: {layout.stairs.Length} flight(s), {layout.solid.Length} wall tiles. Press Play and walk down the steps.");
    }

    static Vector2 TileCentre(int x, int y, float tile, float height) =>
        new Vector2((x + 0.5f) * tile, height - (y + 0.5f) * tile);
}
