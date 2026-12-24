using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds every scene of the world: the valley, river and forest frames (ValleyFrameBuilder; the
/// Valley*Area classes hold the village, the fields and Quest 1, the River*Area classes hold Quest 2,
/// the Forest*Area classes hold Quest 3 and the ending) and Assets/Scenes/Greenhouse.unity (inside).
/// Also holds the shared scene setup (player, Bông,
/// dialogue box, game UI, journal and quests) and the small helpers the other builders use.
/// Running it again rebuilds all scenes from scratch.
/// Menu: Moonpetal > World > Create Valley Scenes
/// </summary>
public static class ValleySceneBuilder
{
    const string ValleyArt = "Assets/Art/Environment/Valley/Shared";
    const string GreenhouseArt = "Assets/Art/Environment/Greenhouse";
    const string NpcArt = NPCSpriteImporter.Folder;
    const string GreenhouseScenePath = "Assets/Scenes/Greenhouse.unity";
    const string PlayerPrefabPath = "Assets/Prefabs/Characters/Player.prefab";
    const string DialoguePrefabPath = "Assets/Prefabs/UI/DialogueCanvas.prefab";
    const string GameUIPrefabPath = "Assets/Prefabs/UI/GameUI.prefab";
    const string UndoName = "Create Valley Scenes";

    const float CameraSize = 180f / 2f / LevelBuilder.PixelsPerUnit;   // 320x180 pixels on screen

    [MenuItem("Moonpetal/World/Create Valley Scenes")]
    static void Create()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Valley", "TextMeshPro resources are not imported yet.", "OK");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) == null ||
            AssetDatabase.LoadAssetAtPath<GameObject>(DialoguePrefabPath) == null ||
            AssetDatabase.LoadAssetAtPath<GameObject>(GameUIPrefabPath) == null)
        {
            EditorUtility.DisplayDialog("Valley", "Build the prologue, the dialogue box and the game UI first (Player, DialogueCanvas and GameUI prefabs are needed).", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        UseSortingByHeight();

        GameContent.All content = GameContent.Create();
        BuildGreenhouse(content);
        ValleyFrameBuilder.BuildFrames();

        AddToBuildSettings(GreenhouseScenePath);
        EditorSceneManager.OpenScene(ValleyFrameBuilder.Areas[0].ScenePath);
        Debug.Log("[Valley] Built the valley frames, the river frames, the forest frames and Greenhouse.unity. The prologue leads to Valley_BusStop.");
    }

    // ------------------------------------------------------------------ the greenhouse

    static void BuildGreenhouse(GameContent.All content)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        content = GameContent.Create();   // reload: assets from the previous scene may have been unloaded
        ValleyContent.Assets c = content.Valley;
        LevelBuilder.Level level = LevelBuilder.Build(GreenhouseArt, "Greenhouse.json");
        Transform logic = new GameObject("Story").transform;

        Common(level, content, new Color(1f, 0.95f, 0.86f), 0.95f);
        Spawn(logic, "door", level.M("spawn_door").Position);
        PlacePlayer(level.M("spawn_door").Position);

        var enter = LevelBuilder.TriggerAt("EnterThoughts", logic, level.M("spawn_door"), new Vector2(2f, 1f));
        Set(enter.AddComponent<AutoDialogueZone>(), "dialogue", c.Dialogues["GreenhouseEnter"]);

        // The ending: next spring, the first Seed Festival in the greenhouse.
        var spring = LevelBuilder.TriggerAt("SpringThoughts", logic, level.M("spawn_door"), new Vector2(2f, 1f));
        Set(spring.AddComponent<AutoDialogueZone>(), "dialogue", content.Ending.Dialogues["Spring"]);
        Vector2[] festivalSpots = { new Vector2(100, 112), new Vector2(128, 150), new Vector2(200, 112), new Vector2(214, 166), new Vector2(290, 118),
            new Vector2(36, 118), new Vector2(72, 132), new Vector2(236, 110), new Vector2(296, 178), new Vector2(126, 178) };
        var guests = new List<GameObject>();
        for (int i = 0; i < ForestContent.Visitors.Length && i < festivalSpots.Length; i++)
        {
            string id = ForestContent.Visitors[i];
            guests.Add(Npc(logic, $"{id} (at the festival)", LevelBuilder.World(festivalSpots[i].x, festivalSpots[i].y),
                content.Forest.Dialogues[$"Visit_{id}"], NPCActor.Facing.South, id));
        }
        Gate(logic, "Seed Festival guests", new[] { EndingContent.TreeRevived }, null, guests.ToArray(), null);
        BuildEndingScreen();

        var exit = LevelBuilder.TriggerAt("ExitDoor", logic, level.M("exit_door"), Vector2.one);
        Door(exit, "Valley_GreenhouseYard", "from_Greenhouse", "Ra ngoài", false);

        Talk(LevelBuilder.TriggerAt("SeedBox", logic, level.M("seed_box"), Vector2.one), "Xem hộp gỗ", c.Dialogues["SeedBox"]);
        Talk(LevelBuilder.TriggerAt("Notebook", logic, level.M("notebook"), Vector2.one), "Đọc sổ tay", c.Dialogues["Notebook"]);
        Talk(LevelBuilder.TriggerAt("Pot", logic, level.M("pot"), Vector2.one), "Xem chậu đất", c.Dialogues["Pot"]);
        Talk(LevelBuilder.TriggerAt("Bed", logic, level.M("bed"), Vector2.one), "Gieo hạt", c.Dialogues["Bed"]);

        // The seed glows in the pot once Bông is born; the box on the shelf is empty after the seed is taken.
        GameObject shelf = level.P("Shelf");
        GameObject shelfEmpty = Object.Instantiate(shelf, shelf.transform.parent);
        shelfEmpty.name = "Shelf (box opened)";
        shelfEmpty.GetComponent<SpriteRenderer>().sprite = Prop(GreenhouseArt, "gh_shelf_empty");
        Gate(logic, "Seed taken", new[] { ValleyContent.FoundSeed }, null, new[] { shelfEmpty }, new[] { shelf });

        var lamp = new GameObject("WarmLight", typeof(Light2D));
        lamp.transform.position = level.M("pot").Position + new Vector3(0f, 0.8f, 0f);
        var light = lamp.GetComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = new Color(1f, 0.85f, 0.6f);
        light.intensity = 0.6f;
        light.pointLightOuterRadius = 4f;

        PixelCamera(level.Bounds);
        EditorSceneManager.SaveScene(scene, GreenhouseScenePath);
    }

    // ------------------------------------------------------------------ shared scene setup

    internal static void Common(LevelBuilder.Level level, GameContent.All content, Color lightColor, float intensity)
    {
        var global = new GameObject("Global Light 2D", typeof(Light2D)).GetComponent<Light2D>();
        global.lightType = Light2D.LightType.Global;
        global.color = lightColor;
        global.intensity = intensity;

        SoundSetup.Cues sounds = SoundSetup.LoadOrCreate();
        SoundSetup.ApplyToPlayerPrefab(PlayerPrefabPath, sounds);
        var player = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath));
        var controller = new SerializedObject(player.GetComponent<PlayerController>());
        controller.FindProperty("speed").floatValue = 3.5f;
        controller.ApplyModifiedPropertiesWithoutUndo();
        foreach (SpriteRenderer renderer in player.GetComponentsInChildren<SpriteRenderer>())
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;

        // Dialogue box and its runner.
        var dialogueCanvas = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DialoguePrefabPath));
        var runner = new GameObject("DialogueRunner").AddComponent<DialogueRunner>();
        var runnerSo = new SerializedObject(runner);
        runnerSo.FindProperty("view").objectReferenceValue = dialogueCanvas.GetComponent<DialogueView>();
        runnerSo.FindProperty("player").objectReferenceValue = player.GetComponent<PlayerController>();
        runnerSo.FindProperty("interactor").objectReferenceValue = player.GetComponent<PlayerInteractor>();
        runnerSo.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(GameUIPrefabPath));
        UIBuildKit.EnsureEventSystem(UndoName);

        // Quests and the journal.
        var quests = new GameObject("QuestManager").AddComponent<QuestManager>();
        var questSo = new SerializedObject(quests);
        SetList(questSo.FindProperty("quests"), content.Quests);
        questSo.ApplyModifiedPropertiesWithoutUndo();

        UIBuildKit.Kit kit = UIBuildKit.Kit.Load(out _);
        JournalView journal = JournalUIBuilder.CreateView(kit);
        var journalController = new GameObject("JournalController").AddComponent<JournalController>();
        var journalSo = new SerializedObject(journalController);
        journalSo.FindProperty("view").objectReferenceValue = journal;
        journalSo.FindProperty("quests").objectReferenceValue = quests;
        SetList(journalSo.FindProperty("pages"), content.Pages);
        journalSo.ApplyModifiedPropertiesWithoutUndo();

        // Bông, once born, floats beside Elowen in every scene.
        var frames = new Sprite[4];
        for (int i = 0; i < 4; i++)
            frames[i] = Prop(ValleyArt, $"spirit_{i}");
        GameObject bong = LevelBuilder.SpriteObject("Bông", null, frames[0], player.transform.position, 10);
        Set(bong.AddComponent<SpiritFollower>(), "frames", frames);
        var bongLight = new GameObject("Glow", typeof(Light2D));
        bongLight.transform.SetParent(bong.transform, false);
        var bl = bongLight.GetComponent<Light2D>();
        bl.lightType = Light2D.LightType.Point;
        bl.color = new Color(0.8f, 0.75f, 1f);
        bl.intensity = 0.7f;
        bl.pointLightOuterRadius = 1.2f;
        bl.pointLightInnerRadius = 0.1f;
        bong.SetActive(false);
        Gate(new GameObject("Bông Gate").transform, "Bông is awake", new[] { ValleyContent.BongAwake }, new[] { EndingContent.TreeRevived }, new[] { bong }, null);
    }

    /// <summary>The closing screen shown after grandmother's last page (see EndingScreen).</summary>
    static void BuildEndingScreen()
    {
        Canvas canvas = UIBuildKit.CreateCanvas("EndingCanvas", 200, UndoName);
        var root = UIBuildKit.CreateChild("Ending", canvas.transform);
        UIBuildKit.Stretch(root);
        var group = root.gameObject.AddComponent<CanvasGroup>();
        var background = root.gameObject.AddComponent<UnityEngine.UI.Image>();
        background.color = UIBuildKit.Night;

        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Fonts/BeVietnamPro/BeVietnamPro-Medium SDF.asset");
        var bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Fonts/BeVietnamPro/BeVietnamPro-Bold SDF.asset") ?? font;
        TMP_Text Line(string name, string text, float y, float size, Color color, TMP_FontAsset face)
        {
            RectTransform rect = UIBuildKit.CreateChild(name, root);
            UIBuildKit.PlaceCentered(rect, new Vector2(0f, y), new Vector2(300f, 24f));
            var tmp = rect.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.font = face;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }

        TMP_Text title = Line("Title", "Moonpetal Valley", 34f, 20f, UIBuildKit.Moon, bold);
        TMP_Text line1 = Line("Line 1", "Hoa không bao giờ nở cho một người.", 4f, 10f, UIBuildKit.Cream, font);
        TMP_Text line2 = Line("Line 2", "Cảm ơn bạn đã cùng chăm vườn.", -14f, 10f, UIBuildKit.MoonDim, font);
        TMP_Text hint = Line("Hint", "Nhấn phím bất kỳ để về màn hình chính", -62f, 7f, UIBuildKit.MoonFaint, font);

        var ending = canvas.gameObject.AddComponent<EndingScreen>();
        var so = new SerializedObject(ending);
        so.FindProperty("triggerFlag").stringValue = EndingContent.GameEnd;
        so.FindProperty("group").objectReferenceValue = group;
        SetList(so.FindProperty("lines"), new[] { title, line1, line2 });
        so.FindProperty("hint").objectReferenceValue = hint;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void PixelCamera(Rect bounds)
    {
        var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        go.tag = "MainCamera";
        var cam = go.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = CameraSize;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(0x1D, 0x1A, 0x27, 0xFF);
        var player = Object.FindAnyObjectByType<PlayerController>();
        go.transform.position = new Vector3(player != null ? player.transform.position.x : 0f, player != null ? player.transform.position.y : 0f, -10f);
        var follow = go.AddComponent<PixelCameraFollow>();
        var so = new SerializedObject(follow);
        so.FindProperty("bounds").rectValue = bounds;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void PlacePlayer(Vector3 position)
    {
        var player = Object.FindAnyObjectByType<PlayerController>();
        if (player != null)
            player.transform.position = position;
    }

    internal static void Spawn(Transform parent, string id, Vector3 position)
    {
        var go = new GameObject($"Spawn {id}");
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        Set(go.AddComponent<SpawnPoint>(), "id", id);
    }

    internal static void Door(GameObject go, string scene, string spawn, string prompt, bool interact)
    {
        var door = go.AddComponent<SceneTransition>();
        var so = new SerializedObject(door);
        so.FindProperty("targetScene").stringValue = scene;
        so.FindProperty("targetSpawnId").stringValue = spawn;
        so.FindProperty("interactToUse").boolValue = interact;
        so.FindProperty("prompt").stringValue = prompt;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static GameObject Npc(Transform parent, string sheet, Vector3 position, DialogueData dialogue, NPCActor.Facing facing, string sheetName = null)
    {
        string file = sheetName ?? sheet;
        Dictionary<string, Sprite> sprites = LevelBuilder.LoadSheet($"{NpcArt}/{file}.png");
        var frames = new Sprite[6];
        string[] keys = { "S_0", "S_1", "N_0", "N_1", "E_0", "E_1" };
        for (int i = 0; i < 6; i++)
            sprites.TryGetValue($"{file}_{keys[i]}", out frames[i]);

        GameObject go = LevelBuilder.SpriteObject(sheet, parent, frames[0], position, 0);
        LevelBuilder.AddFootprint(go, 14, 8, 0, 0, false);
        var actor = go.AddComponent<NPCActor>();
        var so = new SerializedObject(actor);
        SerializedProperty list = so.FindProperty("frames");
        list.arraySize = 6;
        for (int i = 0; i < 6; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        so.FindProperty("defaultFacing").enumValueIndex = (int)facing;
        so.ApplyModifiedPropertiesWithoutUndo();
        Talk(go, "Nói chuyện", dialogue);
        return go;
    }

    internal static GameObject Pickup(Transform parent, string name, Sprite sprite, Vector3 position, ItemData item, string uniqueId, DiaryPageData page = null)
    {
        GameObject go = LevelBuilder.SpriteObject(name, parent, sprite, position, 0);
        LevelBuilder.AddFootprint(go, 14, 12, 0, 0, true);
        var pickup = go.AddComponent<ItemPickup>();
        var so = new SerializedObject(pickup);
        so.FindProperty("item").objectReferenceValue = item;
        so.FindProperty("amount").intValue = 1;
        so.FindProperty("uniqueId").stringValue = uniqueId;
        so.FindProperty("diaryPageOnPickup").objectReferenceValue = page;
        so.ApplyModifiedPropertiesWithoutUndo();
        go.SetActive(false);
        return go;
    }

    internal static void Talk(GameObject target, string prompt, DialogueData dialogue)
    {
        var trigger = target.AddComponent<DialogueTrigger>();
        var so = new SerializedObject(trigger);
        so.FindProperty("prompt").stringValue = prompt;
        so.FindProperty("dialogue").objectReferenceValue = dialogue;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static GameObject Solid(Transform parent, string name, LevelBuilder.Marker marker)
    {
        GameObject go = LevelBuilder.TriggerAt(name, parent, marker, Vector2.one);
        go.GetComponent<BoxCollider2D>().isTrigger = false;
        return go;
    }

    internal static void Gate(Transform parent, string name, string[] required, string[] forbidden, GameObject[] shown, GameObject[] hidden)
    {
        var go = new GameObject($"Gate: {name}");
        go.transform.SetParent(parent, false);
        var gate = go.AddComponent<FlagGate>();
        var so = new SerializedObject(gate);
        SetStrings(so.FindProperty("requiredFlags"), required);
        SetStrings(so.FindProperty("forbiddenFlags"), forbidden);
        SetList(so.FindProperty("shown"), shown);
        SetList(so.FindProperty("hidden"), hidden);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static Sprite Prop(string folder, string name) => LevelBuilder.LoadSprite($"{folder}/Props/{name}.png");

    /// <summary>A soft point light on a child of the target, raised by height (units) above its feet.</summary>
    internal static Light2D Glow(GameObject target, Color color, float intensity, float radius, float height)
    {
        var go = new GameObject("Glow", typeof(Light2D));
        go.transform.SetParent(target.transform, false);
        go.transform.localPosition = new Vector3(0f, height, 0f);
        var light = go.GetComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightOuterRadius = radius;
        light.pointLightInnerRadius = 0.1f;
        return light;
    }

    /// <summary>Sets the result flag once every required flag is set (FlagCombiner).</summary>
    internal static void Combine(Transform parent, string result, params string[] required)
    {
        var go = new GameObject($"Flag: {result}");
        go.transform.SetParent(parent, false);
        var combiner = go.AddComponent<FlagCombiner>();
        var so = new SerializedObject(combiner);
        SetStrings(so.FindProperty("requiredFlags"), required);
        so.FindProperty("resultFlag").stringValue = result;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ------------------------------------------------------------------ small helpers

    internal static void Set(Object target, string property, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(property).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void Set(Object target, string property, string value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(property).stringValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void Set(Object target, string property, Sprite[] values)
    {
        var so = new SerializedObject(target);
        SetList(so.FindProperty(property), values);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void SetList<T>(SerializedProperty list, IList<T> values) where T : Object
    {
        list.arraySize = values?.Count ?? 0;
        for (int i = 0; i < list.arraySize; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    internal static void SetStrings(SerializedProperty list, string[] values)
    {
        list.arraySize = values?.Length ?? 0;
        for (int i = 0; i < list.arraySize; i++)
            list.GetArrayElementAtIndex(i).stringValue = values[i];
    }

    /// <summary>Adds a scene to Build Settings and drops entries whose scene file no longer exists.</summary>
    internal static void AddToBuildSettings(string path)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => !System.IO.File.Exists(s.path));
        if (!scenes.Exists(s => s.path == path))
            scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    /// <summary>
    /// Sprites on the same sorting order are drawn by their height on screen, so walking behind a
    /// house or a tree looks right (set on the project's 2D renderer).
    /// </summary>
    internal static void UseSortingByHeight()
    {
        GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
        GraphicsSettings.transparencySortAxis = new Vector3(0f, 1f, 0f);

        // The project assigns URP per quality level, so the Graphics default is empty; use the active one.
        var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (pipeline == null)
        {
            Debug.LogWarning("[Sorting] No active URP asset found; sprites will not sort by height.");
            return;
        }
        var pipelineSo = new SerializedObject(pipeline);
        SerializedProperty list = pipelineSo.FindProperty("m_RendererDataList");
        for (int i = 0; list != null && i < list.arraySize; i++)
        {
            Object data = list.GetArrayElementAtIndex(i).objectReferenceValue;
            if (data == null)
                continue;
            var so = new SerializedObject(data);
            SerializedProperty mode = so.FindProperty("m_TransparencySortMode");
            SerializedProperty axis = so.FindProperty("m_TransparencySortAxis");
            if (mode == null || axis == null)
                continue;
            mode.intValue = (int)TransparencySortMode.CustomAxis;
            axis.vector3Value = new Vector3(0f, 1f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
    }
}
