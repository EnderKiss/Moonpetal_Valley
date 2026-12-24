using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the valley's frames (one scene each: six outdoor frames and the storehouse room), the river's five frames
/// and the forest's three frames from their layouts: the shared scene setup
/// (player, UI, quests, camera), walk-in edges between frames with their spawn points, story-driven
/// lighting (TimeOfDay), merged colliders for trees, bushes, fences and rocks, then each frame's
/// own content from its ValleyArea class. A missing layout gets a temporary one (ValleyTempLayout).
/// Menu: Moonpetal > World > Create Valley Frames
/// </summary>
public static class ValleyFrameBuilder
{
    /// <summary>Tiles/ and Props/ used by every frame (drawn by vterrain.py, vlprops.py and vframe.py).</summary>
    public const string SharedArt = "Assets/Art/Environment/Valley/Shared";
    const string ArtFolder = SharedArt;
    const string ProfilePath = "Assets/Settings/ValleyTimeOfDay.asset";
    static readonly string[] RequiredPrefabs =
    {
        "Assets/Prefabs/Characters/Player.prefab",
        "Assets/Prefabs/UI/DialogueCanvas.prefab",
        "Assets/Prefabs/UI/GameUI.prefab",
    };
    static readonly string[] MergedSprites = { "tree_", "bush_", "fence_", "rock", "hedge_" };

    /// <summary>An offset in layout pixels (x to the right, y down), in world units.</summary>
    public static Vector3 Px(float x, float y) => new Vector3(x, -y, 0f) / LevelBuilder.PixelsPerUnit;

    public static readonly ValleyArea[] Areas =
    {
        new ValleyBusStopArea(),
        new ValleyOldRoadArea(),
        new ValleySquareArea(),
        new ValleyFieldsArea(),
        new ValleyOvergrownLaneArea(),
        new ValleyGreenhouseYardArea(),
        new ValleyStorehouseArea(),
    };

    /// <summary>The river bank (Quest 2), split into frames like the valley.</summary>
    public static readonly ValleyArea[] RiverAreas =
    {
        new RiverEastBankArea(),
        new RiverBridgeArea(),
        new RiverFordArea(),
        new RiverWestLaneArea(),
        new RiverWestBankArea(),
    };

    /// <summary>The moonlit forest (Quest 3 and the ending), split into frames like the valley.</summary>
    public static readonly ValleyArea[] ForestAreas =
    {
        new ForestEntranceArea(),
        new ForestGladeArea(),
        new ForestRuinsArea(),
    };

    static IEnumerable<ValleyArea> AllAreas => Areas.Concat(RiverAreas).Concat(ForestAreas);

    /// <summary>What an area gets to work with while its frame is being built.</summary>
    public class Frame
    {
        public ValleyArea Area;
        public LevelBuilder.Level Level;
        public Transform Logic;
        public GameContent.All Content;
        public readonly Dictionary<string, GameObject> Exits = new Dictionary<string, GameObject>();

        public ValleyContent.Assets Valley => Content.Valley;
        public Vector3 At(string markerId) => Level.M(markerId).Position;
        /// <summary>A prop picture from Valley/Shared/Props.</summary>
        public Sprite Shared(string name) => ValleySceneBuilder.Prop(ArtFolder, name);
        /// <summary>A small story sprite (pickup, cat, planting spot) from Valley/Shared/Props.</summary>
        public Sprite Item(string name) => Shared(name);
        /// <summary>A prop picture from the frame's own region (River/Props...), or from the valley's shared props.</summary>
        public Sprite Art(string name) => ValleySceneBuilder.Prop(Area.ArtFolder, name) ?? Shared(name);

        /// <summary>Turns the exit_{target} marker into a door to another scene.</summary>
        public GameObject Door(string target, string scene, string spawnId, string prompt, bool interact)
        {
            GameObject go = LevelBuilder.TriggerAt($"Exit to {target}", Logic, Level.M("exit_" + target), Vector2.one);
            ValleySceneBuilder.Door(go, scene, spawnId, prompt, interact);
            Exits[target] = go;
            return go;
        }

        /// <summary>Blocks the exit to target with a wall until the flag is set.</summary>
        public void LockUntil(string target, string flag)
        {
            GameObject wall = ValleySceneBuilder.Solid(Logic, $"Blocked: {target}", Level.M("exit_" + target));
            ValleySceneBuilder.Gate(Logic, $"Way to {target} opens", new[] { flag }, null, new[] { Exits[target] }, new[] { wall });
        }

        /// <summary>A spawn point with the given id at a layout marker.</summary>
        public void Spawn(string id, string markerId) => ValleySceneBuilder.Spawn(Logic, id, Level.M(markerId).Position);

        /// <summary>Makes a layout prop say a ValleyContent dialogue when the player interacts with it.</summary>
        public GameObject Talk(string propId, string prompt, string dialogue)
        {
            GameObject go = Level.P(propId);
            ValleySceneBuilder.Talk(go, prompt, Valley.Dialogues[dialogue]);
            return go;
        }

        /// <summary>A villager at a layout marker (npc_*), talking with a ValleyContent dialogue.</summary>
        public GameObject Npc(string sheet, string markerId, string dialogue, NPCActor.Facing facing, string sheetName = null) =>
            ValleySceneBuilder.Npc(Logic, sheet, At(markerId), Valley.Dialogues[dialogue], facing, sheetName);

        /// <summary>An item to pick up at a marker; hidden until a gate shows it.</summary>
        public GameObject Pickup(string name, string sprite, string markerId, ItemData item, string uniqueId, DiaryPageData page = null) =>
            ValleySceneBuilder.Pickup(Logic, name, Item(sprite), At(markerId), item, uniqueId, page);

        /// <summary>Shows some objects and hides others while all the required flags are set.</summary>
        public void Gate(string name, string flag, GameObject[] shown, GameObject[] hidden = null) =>
            ValleySceneBuilder.Gate(Logic, name, new[] { flag }, null, shown, hidden);

        /// <summary>A copy of a layout prop with another picture, shown in its place once the flag is set.</summary>
        public GameObject SwapWhen(string propId, Sprite sprite, string flag, string suffix)
        {
            GameObject before = Level.P(propId);
            GameObject after = Object.Instantiate(before, before.transform.parent);
            after.name = $"{propId} ({suffix})";
            after.GetComponent<SpriteRenderer>().sprite = sprite;
            Gate($"{propId} {suffix}", flag, new[] { after }, new[] { before });
            return after;
        }

        /// <summary>Shows some objects and hides others while every required flag is set and no forbidden one is.</summary>
        public void Gate(string name, string[] required, string[] forbidden, GameObject[] shown, GameObject[] hidden = null) =>
            ValleySceneBuilder.Gate(Logic, name, required, forbidden, shown, hidden);

        /// <summary>A villager at a position (not a marker), drawn from the given sprite sheet.</summary>
        public GameObject NpcAt(string name, Vector3 position, string dialogue, NPCActor.Facing facing, string sheet) =>
            ValleySceneBuilder.Npc(Logic, name, position, Valley.Dialogues[dialogue], facing, sheet);

        /// <summary>A picture from Valley/Shared/Props at a position, sorted by its feet like the layout props.</summary>
        public GameObject Thing(string name, string sprite, Vector3 position) =>
            LevelBuilder.SpriteObject(name, Logic, Shared(sprite), position, 0);

        /// <summary>
        /// Something to look at that is not a layout prop: an object with a trigger box at its feet
        /// (size in pixels) that says a ValleyContent dialogue. Give it a sprite name to draw it too.
        /// </summary>
        public GameObject TalkSpot(string name, Vector3 position, float width, float height, string prompt, string dialogue, string sprite = null)
        {
            GameObject go = sprite != null ? Thing(name, sprite, position) : new GameObject(name);
            go.transform.SetParent(Logic, false);
            go.transform.position = position;
            LevelBuilder.AddFootprint(go, width, height, 0f, 0f, true);
            ValleySceneBuilder.Talk(go, prompt, Valley.Dialogues[dialogue]);
            return go;
        }

        /// <summary>Every Flowerbed* prop: something to look at now, glowing once the Moonlight Tree wakes.</summary>
        public void Flowerbeds()
        {
            foreach (string id in Level.Props.Keys.Where(k => k.StartsWith("Flowerbed")).ToList())
            {
                Talk(id, "Xem luống hoa", "Flowerbed");
                GameObject glow = SwapWhen(id, Shared("flowerbed_glow"), EndingContent.TreeRevived, "blooming");
                ValleySceneBuilder.Glow(glow, new Color(0.78f, 0.72f, 1f), 0.6f, 1.4f, 0.2f);
            }
        }
    }

    [MenuItem("Moonpetal/World/Create Valley Frames")]
    static void CreateAll()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Valley", "TextMeshPro resources are not imported yet.", "OK");
            return;
        }
        if (RequiredPrefabs.Any(p => AssetDatabase.LoadAssetAtPath<GameObject>(p) == null))
        {
            EditorUtility.DisplayDialog("Valley", "Build the prologue, the dialogue box and the game UI first (Player, DialogueCanvas and GameUI prefabs are needed).", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        ValleySceneBuilder.UseSortingByHeight();
        BuildFrames();
        EditorSceneManager.OpenScene(Areas[0].ScenePath);
        Debug.Log($"[Valley] Built {AllAreas.Count()} frames: {string.Join(", ", AllAreas.Select(a => a.SceneName))}.");
    }

    /// <summary>Builds the frame scenes and adds them to Build Settings (also run by Create Valley Scenes).</summary>
    internal static void BuildFrames()
    {
        foreach (ValleyArea area in AllAreas)
        {
            if (!File.Exists(area.LayoutFile))
                ValleyTempLayout.Write(area, area.LayoutFile);
            Build(area);
            ValleySceneBuilder.AddToBuildSettings(area.ScenePath);
        }
        AssetDatabase.Refresh();
    }

    [MenuItem("Moonpetal/World/Rewrite Temporary Valley Layouts")]
    static void RewriteTempLayouts()
    {
        if (!EditorUtility.DisplayDialog("Valley", "Overwrite every valley frame layout with temporary ones? Real layouts from the art scripts will be lost.", "Overwrite", "Cancel"))
            return;
        foreach (ValleyArea area in Areas)
            ValleyTempLayout.Write(area, area.LayoutFile);
        AssetDatabase.Refresh();
        Debug.Log("[Valley] Wrote temporary layouts. Run Moonpetal > World > Create Valley Frames to rebuild the scenes.");
    }

    static void Build(ValleyArea area)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // Loaded again for every scene: opening a new scene unloads the assets loaded for the last one,
        // and a reference to an unloaded asset is saved as empty.
        GameContent.All content = GameContent.Create();
        TimeOfDayProfile profile = LoadOrCreateProfile();
        LevelBuilder.Level level = LevelBuilder.Build(area.ArtFolder, area.LayoutFile, SharedArt);
        var frame = new Frame { Area = area, Level = level, Logic = new GameObject("Story").transform, Content = content };

        Color? fixedLight = area.FixedLight;
        if (fixedLight.HasValue)
        {
            ValleySceneBuilder.Common(level, content, fixedLight.Value, area.FixedLightIntensity);
        }
        else
        {
            profile.TryGetLook(profile.Pick(new StoryFlags()), out TimeOfDayProfile.Look look);
            ValleySceneBuilder.Common(level, content, look != null ? look.color : Color.white, look != null ? look.intensity : 1f);
        }

        // Spawn points for every way in, and walk-in edges to the neighbouring frames.
        foreach (string id in level.Markers.Keys.Where(k => k.StartsWith("from_")).ToList())
            frame.Spawn(id, id);
        foreach (ValleyArea.Exit exit in area.Exits)
        {
            ValleyArea next = AllAreas.FirstOrDefault(a => a.Region == area.Region && a.Id == exit.Target);
            if (next != null)
                frame.Door(exit.Target, next.SceneName, "from_" + area.Id, exit.Prompt ?? "Đi tiếp", exit.Prompt != null);
        }

        area.Populate(frame);
        // The loaf Elowen leaves on the bench in the Square is gone the next time she comes back from anywhere else.
        if (area.Id != "Square")
            ValleySceneBuilder.Combine(frame.Logic, ValleyContent.BreadEaten, ValleyContent.BreadPlaced);
        MergeDecorColliders(level.Root);
        if (!fixedLight.HasValue)
            AddTimeOfDay(profile);

        ValleySceneBuilder.PlacePlayer(level.M("from_" + area.Exits[0].Target).Position);
        ValleySceneBuilder.PixelCamera(level.Bounds);
        EditorSceneManager.SaveScene(scene, area.ScenePath);
    }

    static void AddTimeOfDay(TimeOfDayProfile profile)
    {
        var timeOfDay = new GameObject("TimeOfDay").AddComponent<TimeOfDay>();
        var so = new SerializedObject(timeOfDay);
        so.FindProperty("profile").objectReferenceValue = profile;
        GameObject global = GameObject.Find("Global Light 2D");
        so.FindProperty("globalLight").objectReferenceValue = global != null ? global.GetComponent<Light2D>() : null;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>
    /// Trees, bushes, fences and rocks that nobody talks to share one composite collider instead of
    /// one box each. Things with an interaction keep their own collider so the player can still find them.
    /// </summary>
    static void MergeDecorColliders(Transform root)
    {
        Transform props = root.Find("Props");
        if (props == null)
            return;

        bool any = false;
        foreach (Transform child in props)
        {
            var renderer = child.GetComponent<SpriteRenderer>();
            var box = child.GetComponent<BoxCollider2D>();
            if (renderer == null || renderer.sprite == null || box == null || box.isTrigger)
                continue;
            if (child.GetComponent<IInteractable>() != null || !MergedSprites.Any(p => renderer.sprite.name.StartsWith(p)))
                continue;
            box.compositeOperation = Collider2D.CompositeOperation.Merge;
            any = true;
        }
        if (!any)
            return;

        props.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        props.gameObject.AddComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons;
    }

    /// <summary>The shared time-of-day colours. Made once with defaults; after that it is tuned by hand and never overwritten.</summary>
    static TimeOfDayProfile LoadOrCreateProfile()
    {
        var profile = AssetDatabase.LoadAssetAtPath<TimeOfDayProfile>(ProfilePath);
        if (profile != null)
            return profile;

        profile = ScriptableObject.CreateInstance<TimeOfDayProfile>();
        AssetDatabase.CreateAsset(profile, ProfilePath);
        var so = new SerializedObject(profile);

        SerializedProperty rules = so.FindProperty("rules");
        (DayPhase phase, string[] required, string[] forbidden)[] ruleData =
        {
            (DayPhase.MoonNight, new[] { EndingContent.TreeRevived }, new[] { EndingContent.Spring }),
            (DayPhase.Day, new[] { ValleyContent.GardenPlanted }, null),
            (DayPhase.Morning, new[] { ValleyContent.Quest1Start }, null),
            (DayPhase.Night, new[] { ValleyContent.EnteredGreenhouse }, null),
        };
        rules.arraySize = ruleData.Length;
        for (int i = 0; i < ruleData.Length; i++)
        {
            SerializedProperty rule = rules.GetArrayElementAtIndex(i);
            rule.FindPropertyRelative("phase").enumValueIndex = (int)ruleData[i].phase;
            ValleySceneBuilder.SetStrings(rule.FindPropertyRelative("requiredFlags"), ruleData[i].required);
            ValleySceneBuilder.SetStrings(rule.FindPropertyRelative("forbiddenFlags"), ruleData[i].forbidden);
        }
        so.FindProperty("fallback").enumValueIndex = (int)DayPhase.Dusk;

        SerializedProperty looks = so.FindProperty("looks");
        (DayPhase phase, Color color, float intensity)[] lookData =
        {
            (DayPhase.Dusk, new Color(1f, 0.74f, 0.56f), 0.85f),
            (DayPhase.Night, new Color(0.46f, 0.52f, 0.86f), 0.45f),
            (DayPhase.Morning, new Color(1f, 0.93f, 0.82f), 0.95f),
            (DayPhase.Day, new Color(1f, 0.97f, 0.9f), 1f),
            (DayPhase.Evening, new Color(1f, 0.8f, 0.65f), 0.85f),
            (DayPhase.MoonNight, new Color(0.62f, 0.62f, 1f), 0.55f),
        };
        looks.arraySize = lookData.Length;
        for (int i = 0; i < lookData.Length; i++)
        {
            SerializedProperty entry = looks.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("phase").enumValueIndex = (int)lookData[i].phase;
            entry.FindPropertyRelative("color").colorValue = lookData[i].color;
            entry.FindPropertyRelative("intensity").floatValue = lookData[i].intensity;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return profile;
    }
}
