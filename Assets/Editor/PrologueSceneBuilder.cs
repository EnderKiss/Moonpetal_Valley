using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

/// <summary>
/// Builds the prologue: Wen's small apartment in the city on a rainy morning.
/// The room is painted on Tilemaps (floor, rug, walls with collision); furniture are separate sprites.
/// Creates the content (two cutscenes, grandma's letter, the brass key, Wen's lines), the
/// cutscene and letter screens (saved as prefabs), and the scene Assets/Scenes/Prologue_City.unity
/// with the room, its furniture, the player, the dialogue box and the game UI.
/// The scene goes right after MainMenu in Build Settings and "Bắt đầu" on the title screen starts here.
/// Running it again rebuilds everything from scratch (texts included), so edit the texts here.
/// Menu: Moonpetal > Story > Create Prologue City Scene
/// </summary>
public static class PrologueSceneBuilder
{
    const string SceneName = "Prologue_City";
    const string ScenePath = "Assets/Scenes/" + SceneName + ".unity";
    const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    const string NextScene = "Valley_BusStop";
    const string NextSpawn = "bus_stop";
    const string NextScenePath = "Assets/Scenes/" + NextScene + ".unity";

    const string EnvFolder = EnvironmentArtImporter.Folder + "/Prologue";
    const string TileFolder = EnvironmentArtImporter.Folder + "/Tiles/Apartment";
    const string TilePrefix = "tile_apartment_";
    const string StoryFolder = PixelUIImporter.StoryFolder;
    const string DataFolder = "Assets/Data/Story/Prologue";
    const string DialogueFolder = "Assets/Data/Dialogue/Prologue";
    const string ItemFolder = "Assets/Data/Items";

    const string PlayerPrefabPath = "Assets/Prefabs/Characters/Player.prefab";
    const string DialoguePrefabPath = "Assets/Prefabs/UI/DialogueCanvas.prefab";
    const string GameUIPrefabPath = "Assets/Prefabs/UI/GameUI.prefab";
    const string CutscenePrefabPath = "Assets/Prefabs/UI/CutsceneCanvas.prefab";
    const string LetterPrefabPath = "Assets/Prefabs/UI/LetterCanvas.prefab";
    const string ElowenPortraitsPath = "Assets/Data/Characters/Elowen_Portraits.asset";
    const string ElowenSheetPath = "Assets/Art/Characters/Elowen/Elowen_Idle.png";
    const string ElowenControllerPath = "Assets/Art/Characters/Elowen/Animations/Elowen.controller";
    const string ArrowPath = DialogueFrameImporter.ArtFolder + "/dialog_continue_arrow.png";
    const string LetterRustlePath = SoundSetup.SfxFolder + "/letter_rustle.wav";
    const float CutsceneAmbienceVolume = 0.55f;
    const float RoomRainVolume = 0.3f;
    const string UndoName = "Create Prologue City Scene";

    // Rain loops: 8 frames each; the streaks fall a fixed number of pixels per frame.
    const int RainFrames = 8;
    const float RainFramesPerSecond = 12f;

    // The room picture is 320x224 pixels; 32 pixels = 1 unit, centered on the world origin.
    const float PixelsPerUnit = EnvironmentArtImporter.PixelsPerUnit;
    const float RoomWidth = 320f;
    const float RoomHeight = 224f;

    // The room is a 20x14 grid of 16-pixel tiles (half a unit each).
    const int Columns = 20;
    const int Rows = 14;
    const float CellSize = 16f / PixelsPerUnit;

    static readonly string[] WallTileNames =
    {
        "wall_top", "wall_top_left", "wall_top_right", "wall_mid", "wall_mid_left", "wall_mid_right",
        "wall_base", "wall_base_left", "wall_base_right",
        "edge_left", "edge_right", "edge_bottom", "edge_corner_left", "edge_corner_right",
    };

    static readonly string[] GroundTileNames =
    {
        "floor_0", "floor_1", "floor_2", "floor_3", "floor_shadow_0", "floor_shadow_1",
        "rug_tl", "rug_t", "rug_tr", "rug_l", "rug_c", "rug_r", "rug_bl", "rug_b", "rug_br",
    };

    enum PropCollision { None, Solid, Trigger }

    // Furniture and wall decorations as separate sprites: file name, top-left pixel in the room,
    // and how it collides. Solid and Trigger colliders follow the sprite's pixel outline exactly.
    static readonly (string name, int x, int y, PropCollision collision)[] Props =
    {
        ("bed", 12, 32, PropCollision.Solid), ("nightstand", 62, 33, PropCollision.Solid),
        ("calendar", 86, 13, PropCollision.None), ("window", 102, 10, PropCollision.Trigger),
        ("radiator", 112, 56, PropCollision.Solid), ("desk", 158, 46, PropCollision.Solid),
        ("bookshelf", 206, 12, PropCollision.Solid), ("door", 250, 10, PropCollision.Solid),
        ("doormat", 250, 64, PropCollision.None), ("coat_umbrella", 287, 16, PropCollision.None),
        ("kitchenette", 282, 94, PropCollision.Solid), ("plant", 280, 172, PropCollision.Solid),
        ("boxes", 12, 166, PropCollision.Solid), ("armchair", 80, 130, PropCollision.Solid),
        ("side_table", 62, 148, PropCollision.Solid), ("window_light", 96, 58, PropCollision.None),
    };

    static readonly Color Cream = new Color32(0xF6, 0xEE, 0xDC, 0xFF);
    static readonly Color LetterInk = new Color32(0x46, 0x3E, 0x6E, 0xFF);

    // ------------------------------------------------------------------ menu

    [MenuItem("Moonpetal/Story/Create Prologue City Scene")]
    static void Create()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Prologue", "TextMeshPro resources are not imported yet.\n\nRun Window > TextMeshPro > Import TMP Essential Resources first.", "OK");
            return;
        }

        var dialoguePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DialoguePrefabPath);
        var gameUIPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GameUIPrefabPath);
        if (dialoguePrefab == null || gameUIPrefab == null)
        {
            EditorUtility.DisplayDialog("Prologue",
                "The dialogue box or the game UI prefab is missing.\n\nRun Moonpetal > Dialogue > Build Dialogue UI In Scene and Moonpetal > UI > Build Game UI In Scene once, then try again.",
                "OK");
            return;
        }

        var art = Art.Load();
        if (!art.IsComplete(out string missing))
        {
            EditorUtility.DisplayDialog("Prologue", $"Some prologue pictures are missing:\n\n{missing}", "OK");
            return;
        }

        if (File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog("Prologue", $"{ScenePath} already exists. Rebuild it from scratch?", "Rebuild", "Cancel"))
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        // Opening a new scene unloads unused assets, so anything loaded or created before this
        // line would turn into empty references. Load the art and build the content afterwards.
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        art = Art.Load();
        dialoguePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DialoguePrefabPath);
        gameUIPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GameUIPrefabPath);
        SoundSetup.Cues sounds = SoundSetup.LoadOrCreate();
        Content content = CreateContent(art, sounds);
        BuildCamera();
        BuildLights();
        Room room = BuildRoom(art, content);
        BuildRoomAmbience(sounds);
        GameObject player = BuildPlayer(sounds);
        SoundSetup.ApplyToDialoguePrefab(DialoguePrefabPath, sounds);
        DialogueView dialogueView = BuildDialogue(dialoguePrefab, player);
        PrefabUtility.InstantiatePrefab(gameUIPrefab);
        UIBuildKit.EnsureEventSystem(UndoName);
        CutscenePlayer cutscenes = BuildCutsceneCanvas();
        LetterView letterView = BuildLetterCanvas(art, sounds);
        BuildWindowView(room.Window, cutscenes, content);
        BuildDirector(content, room, player, cutscenes, letterView, sounds);

        EditorSceneManager.SaveScene(scene, ScenePath);
        UpdateBuildSettings();
        bool menuUpdated = PointMainMenuToPrologue();

        Debug.Log($"[Prologue] Built {ScenePath}. It loads '{NextScene}' at the end." +
                  (menuUpdated ? " 'Bắt đầu' on the title screen now starts here." : " MainMenu.unity was not found, so the title screen was not changed."));
    }

    // ------------------------------------------------------------------ art

    struct Art
    {
        public Sprite Envelope, Backpack, PaperSheet, CityRain, NightBus, KeyIcon, Arrow;
        public Sprite[] Rain, CityRainOverlay;
        public Dictionary<string, Sprite> Tiles, PropSprites;

        public static Art Load()
        {
            var art = new Art
            {
                Envelope = UIBuildKit.LoadSprite(EnvFolder + "/envelope.png"),
                Backpack = UIBuildKit.LoadSprite(EnvFolder + "/backpack.png"),
                PaperSheet = UIBuildKit.LoadSprite(StoryFolder + "/letter_paper.png"),
                CityRain = UIBuildKit.LoadSprite(StoryFolder + "/panel_city_rain.png"),
                NightBus = UIBuildKit.LoadSprite(StoryFolder + "/panel_night_bus.png"),
                KeyIcon = UIBuildKit.LoadSprite(PixelUIImporter.ItemFolder + "/BrassKey.png"),
                Arrow = UIBuildKit.LoadSprite(ArrowPath),
                Rain = new Sprite[RainFrames],
                CityRainOverlay = new Sprite[RainFrames],
            };
            for (int i = 0; i < RainFrames; i++)
            {
                art.Rain[i] = UIBuildKit.LoadSprite($"{EnvFolder}/window_rain_{i}.png");
                art.CityRainOverlay[i] = UIBuildKit.LoadSprite($"{StoryFolder}/panel_city_rain_overlay_{i}.png");
            }

            art.Tiles = new Dictionary<string, Sprite>();
            foreach (string name in WallTileNames.Concat(GroundTileNames))
                art.Tiles[name] = UIBuildKit.LoadSprite($"{TileFolder}/{TilePrefix}{name}.png");

            art.PropSprites = new Dictionary<string, Sprite>();
            foreach (var prop in Props)
                art.PropSprites[prop.name] = UIBuildKit.LoadSprite($"{EnvFolder}/prop_{prop.name}.png");
            return art;
        }

        public bool IsComplete(out string missing)
        {
            var names = new List<string>();
            names.AddRange(Tiles.Where(pair => pair.Value == null).Select(pair => $"{TileFolder}/{TilePrefix}{pair.Key}.png"));
            names.AddRange(PropSprites.Where(pair => pair.Value == null).Select(pair => $"{EnvFolder}/prop_{pair.Key}.png"));
            if (Envelope == null) names.Add(EnvFolder + "/envelope.png");
            if (Backpack == null) names.Add(EnvFolder + "/backpack.png");
            if (Rain.Any(s => s == null)) names.Add(EnvFolder + "/window_rain_0..7.png");
            if (CityRainOverlay.Any(s => s == null)) names.Add(StoryFolder + "/panel_city_rain_overlay_0..7.png");
            if (PaperSheet == null) names.Add(StoryFolder + "/letter_paper.png");
            if (CityRain == null) names.Add(StoryFolder + "/panel_city_rain.png");
            if (NightBus == null) names.Add(StoryFolder + "/panel_night_bus.png");
            if (KeyIcon == null) names.Add(PixelUIImporter.ItemFolder + "/BrassKey.png");
            if (Arrow == null) names.Add(ArrowPath);
            missing = string.Join("\n", names);
            return names.Count == 0;
        }
    }

    // ------------------------------------------------------------------ content

    class Content
    {
        public CutsceneData Opening, Closing, WindowView, WindowViewAfterLetter;
        public LetterData Letter;
        public ItemData BrassKey;
        public DialogueData WakeUp, MailArrived, LetterFound, AfterLetter, Packing;
        public DialogueData Window, Bed, Photo, Shelf, Kitchen, Plant, Boxes, Armchair;
    }

    struct LineSpec
    {
        public bool IsWen;
        public PortraitExpression Expression;
        public string Text;
    }

    struct VariantSpec
    {
        public string Note;
        public string[] Required;
        public string[] Set;
        public LineSpec[] Lines;
    }

    static LineSpec Wen(PortraitExpression expression, string text)
        => new LineSpec { IsWen = true, Expression = expression, Text = text };

    static LineSpec Narration(string text)
        => new LineSpec { IsWen = false, Expression = PortraitExpression.Neutral, Text = $"<i>{text}</i>" };

    static Content CreateContent(Art art, SoundSetup.Cues sounds)
    {
        var wen = AssetDatabase.LoadAssetAtPath<PortraitSet>(ElowenPortraitsPath);
        if (wen == null)
            Debug.LogWarning($"[Prologue] {ElowenPortraitsPath} not found; Wen's lines will show without a portrait.");

        var content = new Content();

        content.Opening = Cutscene("Cutscene_PrologueOpening",
            (art.CityRain, art.CityRainOverlay, sounds.RainCity, "Thành phố chưa bao giờ thật sự yên tĩnh."),
            (null, null, null, "Ba tuần sau đám tang của bà, sáng nào trời cũng mưa."),
            (null, null, null, "Và vào một buổi sáng như thế, có một lá thư gửi đến."));

        // Looking out of the window in the room shows the rainy city picture with one of Wen's thoughts.
        content.WindowView = Cutscene("Cutscene_WindowView",
            (art.CityRain, art.CityRainOverlay, sounds.RainCity, "“Thành phố lúc nào cũng xám. Mưa, đèn xe, rồi lại mưa.”"));
        content.WindowViewAfterLetter = Cutscene("Cutscene_WindowViewAfterLetter",
            (art.CityRain, art.CityRainOverlay, sounds.RainCity, "“Không biết ở thung lũng bây giờ có mưa không nhỉ.”"));

        content.Closing = Cutscene("Cutscene_PrologueClosing",
            (art.NightBus, null, sounds.NightBus, "Một tuần sau, Elowen xếp vài bộ quần áo vào ba lô."),
            (null, null, null, "Cô lên chuyến xe cuối cùng rời thành phố, đi về phía những ngọn đồi."),
            (null, null, null, "Ở đâu đó phía trước, một thung lũng đang chờ."));

        content.Letter = GetOrCreate<LetterData>(DataFolder, "Letter_GrandmaInheritance", so =>
        {
            so.FindProperty("greeting").stringValue = "Wen yêu quý của bà,";
            so.FindProperty("body").stringValue =
                "Bà để lại cho cháu nhà kính ở Moonpetal Valley. Cháu hãy làm cho nhà kính xanh trở lại nhé. Mọi thứ cháu cần đều ở trong đó.";
            so.FindProperty("signature").stringValue = "Thương cháu,\nBà.";
            so.FindProperty("attachment").objectReferenceValue = art.KeyIcon;
            so.FindProperty("attachmentNote").stringValue = "Kèm theo thư: một chiếc chìa khóa đồng.";
        });

        content.BrassKey = GetOrCreate<ItemData>(ItemFolder, "BrassKey", so =>
        {
            so.FindProperty("id").stringValue = "brass_key";
            so.FindProperty("displayName").stringValue = "Chìa khóa đồng";
            so.FindProperty("description").stringValue =
                "Bà gửi kèm trong lá thư cuối cùng. Tay cầm đã xỉn màu vì được nắm quá nhiều lần.";
            so.FindProperty("icon").objectReferenceValue = art.KeyIcon;
            so.FindProperty("category").enumValueIndex = (int)ItemCategory.Key;
        });

        string read = FlagIds.PrologueLetterRead;

        content.WakeUp = Dialogue("Dialogue_Prologue_WakeUp", wen, new VariantSpec
        {
            Note = "Mở đầu, ngay sau tranh thành phố mưa",
            Lines = new[]
            {
                Wen(PortraitExpression.Sad, "Lại mưa nữa rồi."),
                Wen(PortraitExpression.Neutral, "Ba tuần rồi... Mình vẫn chưa quen với việc không còn thư của bà.")
            }
        });

        content.MailArrived = Dialogue("Dialogue_Prologue_MailArrived", wen, new VariantSpec
        {
            Note = "Ngay sau tiếng sột soạt, khi phong bì trượt vào dưới khe cửa",
            Lines = new[]
            {
                Narration("Sột... soạt. Có ai đó vừa nhét một thứ gì qua khe thư."),
                Wen(PortraitExpression.Surprised, "Thư à? Giờ này còn ai gửi thư nhỉ?")
            }
        });

        content.LetterFound = Dialogue("Dialogue_Prologue_LetterFound", wen, new VariantSpec
        {
            Note = "Nhặt phong bì ở cửa",
            Lines = new[]
            {
                Narration("Một phong bì màu kem. Nét chữ nghiêng nghiêng, hơi run ở cuối mỗi dòng."),
                Wen(PortraitExpression.Surprised, "Chữ này... là chữ của bà.")
            }
        });

        content.AfterLetter = Dialogue("Dialogue_Prologue_AfterLetter", wen, new VariantSpec
        {
            Note = "Sau khi đọc thư",
            Lines = new[]
            {
                Narration("Trong phong bì còn một chiếc chìa khóa đồng, tay cầm đã xỉn màu vì được nắm quá nhiều lần."),
                Wen(PortraitExpression.Sad, "Moonpetal Valley... Cái thung lũng có hoa phát sáng dưới trăng mà bà hay kể."),
                Wen(PortraitExpression.Neutral, "Mình cứ tưởng đó chỉ là chuyện cổ tích bà bịa ra cho mình ngủ ngon."),
                Wen(PortraitExpression.Happy, "Bà muốn mình làm cho nhà kính xanh trở lại. Vậy thì... mình sẽ đi."),
                Wen(PortraitExpression.Neutral, "Phải xếp đồ vào ba lô thôi.")
            }
        });

        content.Packing = Dialogue("Dialogue_Prologue_Packing", wen, new VariantSpec
        {
            Note = "Xếp ba lô, ngay trước tranh chuyến xe đêm",
            Lines = new[]
            {
                Wen(PortraitExpression.Neutral, "Vài bộ quần áo, cuốn sổ phác thảo, hộp thư cũ của bà..."),
                Wen(PortraitExpression.Happy, "Và chiếc chìa khóa đồng. Xong rồi.")
            }
        });

        content.Window = Flavor("Dialogue_Prologue_Window", wen, read,
            new[] { Wen(PortraitExpression.Sad, "Thành phố lúc nào cũng xám. Mưa, đèn xe, rồi lại mưa.") },
            new[] { Wen(PortraitExpression.Neutral, "Không biết ở thung lũng bây giờ có mưa không nhỉ.") });

        content.Bed = Flavor("Dialogue_Prologue_Bed", wen, read,
            new[] { Wen(PortraitExpression.Neutral, "Đêm qua mình lại thức gần sáng.") },
            new[] { Wen(PortraitExpression.Happy, "Đêm nay chắc cũng khó ngủ. Nhưng là kiểu khó ngủ khác.") });

        content.Photo = Flavor("Dialogue_Prologue_Photo", wen, read,
            new[]
            {
                Wen(PortraitExpression.Sad, "Ảnh mình chụp với bà, mùa hè năm mình bảy tuổi."),
                Wen(PortraitExpression.Neutral, "Đằng sau là một nhà kính. Mình chẳng nhớ nó ở đâu nữa.")
            },
            new[] { Wen(PortraitExpression.Surprised, "Nhà kính trong ảnh... Chẳng lẽ là nhà kính ở Moonpetal Valley?") });

        content.Shelf = Flavor("Dialogue_Prologue_Shelf", wen, read,
            new[]
            {
                Wen(PortraitExpression.Neutral, "Hộp thư cũ của bà. Lá nào cũng kẹp một cánh hoa ép."),
                Wen(PortraitExpression.Shy, "Có cánh hoa vẫn còn ánh lên chút màu bạc, dù đã khô từ lâu.")
            },
            new[] { Wen(PortraitExpression.Happy, "Mình sẽ mang cả hộp thư theo. Biết đâu lại cần đến.") });

        content.Kitchen = Flavor("Dialogue_Prologue_Kitchen", wen, read,
            new[] { Wen(PortraitExpression.Sad, "Ấm trà nguội từ tối qua. Bà bảo trà để nguội thì buồn lắm.") },
            new[] { Wen(PortraitExpression.Happy, "Lần tới pha trà, chắc là ở nhà kính của bà rồi.") });

        content.Plant = Flavor("Dialogue_Prologue_Plant", wen, read,
            new[] { Wen(PortraitExpression.Shy, "Cái cây duy nhất mình nuôi được... gần như vậy.") },
            new[] { Wen(PortraitExpression.Neutral, "Mình sẽ nhờ chị hàng xóm tưới giúp cậu nhé.") });

        content.Boxes = Flavor("Dialogue_Prologue_Boxes", wen, read,
            new[] { Wen(PortraitExpression.Neutral, "Thùng đồ từ hồi chuyển đến đây. Hai năm rồi vẫn chưa mở hết.") },
            new[] { Wen(PortraitExpression.Shy, "Có khi lần tới mở chúng ra là ở một nơi khác.") });

        content.Armchair = Flavor("Dialogue_Prologue_Armchair", wen, read,
            new[] { Wen(PortraitExpression.Neutral, "Chỗ mình hay cuộn tròn đọc sách mỗi tối mưa.") },
            new[] { Wen(PortraitExpression.Happy, "Ở thung lũng chắc cũng có một chỗ như thế này.") });

        AssetDatabase.SaveAssets();
        ItemIconAssigner.AssignMissingIcons();
        ItemDatabaseUpdater.Rebuild();
        return content;
    }

    static CutsceneData Cutscene(string assetName, params (Sprite image, Sprite[] overlay, AudioClip ambience, string caption)[] pages)
    {
        return GetOrCreate<CutsceneData>(DataFolder, assetName, so =>
        {
            SerializedProperty list = so.FindProperty("pages");
            list.arraySize = pages.Length;
            for (int i = 0; i < pages.Length; i++)
            {
                SerializedProperty page = list.GetArrayElementAtIndex(i);
                page.FindPropertyRelative("image").objectReferenceValue = pages[i].image;
                page.FindPropertyRelative("caption").stringValue = pages[i].caption;
                page.FindPropertyRelative("ambience").objectReferenceValue = pages[i].ambience;
                page.FindPropertyRelative("ambienceVolume").floatValue = CutsceneAmbienceVolume;
                page.FindPropertyRelative("overlayFramesPerSecond").floatValue = RainFramesPerSecond;
                SerializedProperty frames = page.FindPropertyRelative("overlayFrames");
                Sprite[] overlay = pages[i].overlay ?? new Sprite[0];
                frames.arraySize = overlay.Length;
                for (int j = 0; j < overlay.Length; j++)
                    frames.GetArrayElementAtIndex(j).objectReferenceValue = overlay[j];
            }
        });
    }

    /// <summary>A two-variant dialogue for an object in the room: one line before the letter, another after.</summary>
    static DialogueData Flavor(string assetName, PortraitSet wen, string letterReadFlag, LineSpec[] before, LineSpec[] after)
    {
        return Dialogue(assetName, wen,
            new VariantSpec { Note = "Sau khi đọc thư của bà", Required = new[] { letterReadFlag }, Lines = after },
            new VariantSpec { Note = "Trước khi đọc thư (mặc định)", Lines = before });
    }

    static DialogueData Dialogue(string assetName, PortraitSet wen, params VariantSpec[] variants)
    {
        return GetOrCreate<DialogueData>(DialogueFolder, assetName, so =>
        {
            SerializedProperty list = so.FindProperty("variants");
            list.arraySize = variants.Length;
            for (int i = 0; i < variants.Length; i++)
            {
                VariantSpec spec = variants[i];
                SerializedProperty variant = list.GetArrayElementAtIndex(i);
                variant.FindPropertyRelative("note").stringValue = spec.Note ?? string.Empty;
                SetStrings(variant.FindPropertyRelative("requiredFlags"), spec.Required);
                SetStrings(variant.FindPropertyRelative("forbiddenFlags"), null);
                SetStrings(variant.FindPropertyRelative("flagsToSet"), spec.Set);

                SerializedProperty lines = variant.FindPropertyRelative("lines");
                lines.arraySize = spec.Lines.Length;
                for (int j = 0; j < spec.Lines.Length; j++)
                {
                    LineSpec line = spec.Lines[j];
                    SerializedProperty element = lines.GetArrayElementAtIndex(j);
                    bool usePortrait = line.IsWen && wen != null;
                    element.FindPropertyRelative("speaker").objectReferenceValue = usePortrait ? wen : null;
                    element.FindPropertyRelative("speakerName").stringValue = line.IsWen && !usePortrait ? "Elowen" : string.Empty;
                    element.FindPropertyRelative("expression").enumValueIndex = (int)line.Expression;
                    element.FindPropertyRelative("text").stringValue = line.Text;
                }
            }
        });
    }

    /// <summary>Loads the asset or creates it, then (re)writes its fields. Existing assets keep their GUID.</summary>
    static T GetOrCreate<T>(string folder, string assetName, System.Action<SerializedObject> fill) where T : ScriptableObject
    {
        UIBuildKit.EnsureFolder(folder);
        string path = $"{folder}/{assetName}.asset";

        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }

        var serialized = new SerializedObject(asset);
        fill(serialized);
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
        return asset;
    }

    static void SetStrings(SerializedProperty list, string[] values)
    {
        values ??= new string[0];
        list.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            list.GetArrayElementAtIndex(i).stringValue = values[i];
    }

    // ------------------------------------------------------------------ scene: camera and light

    static void BuildCamera()
    {
        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        var cam = cameraObject.GetComponent<Camera>();
        cam.orthographic = true;
        // 8 units tall: the 7-unit room fits with a little dark margin.
        cam.orthographicSize = 4f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(0x1C, 0x1A, 0x22, 0xFF);
    }

    static void BuildLights()
    {
        var global = new GameObject("Global Light 2D").AddComponent<Light2D>();
        global.lightType = Light2D.LightType.Global;
        global.color = new Color(0.84f, 0.87f, 1f); // grey rainy morning
        global.intensity = 0.85f;

        var lamp = new GameObject("Lamp Light").AddComponent<Light2D>();
        lamp.lightType = Light2D.LightType.Point;
        lamp.color = new Color(1f, 0.82f, 0.55f);
        lamp.intensity = 0.8f;
        lamp.pointLightInnerRadius = 0.2f;
        lamp.pointLightOuterRadius = 2.4f;
        lamp.transform.position = World(72f, 40f);
    }

    // ------------------------------------------------------------------ scene: room

    class Room
    {
        public Interactable Envelope;
        public Interactable Backpack;
        public GameObject Window;
    }

    static Room BuildRoom(Art art, Content content)
    {
        var root = new GameObject("Apartment").transform;

        BuildTilemaps(root, art);

        // Furniture and wall decorations, drawn above the tiles and below the player.
        // Their hitboxes are traced from the sprites, so they match the picture pixel for pixel.
        var talk = new Dictionary<string, (string prompt, DialogueData dialogue)>
        {
            { "bed", ("Xem giường", content.Bed) },
            { "desk", ("Xem ảnh", content.Photo) },
            { "bookshelf", ("Xem kệ sách", content.Shelf) },
            { "kitchenette", ("Xem góc bếp", content.Kitchen) },
            { "plant", ("Xem chậu cây", content.Plant) },
            { "boxes", ("Xem thùng đồ", content.Boxes) },
            { "armchair", ("Xem ghế bành", content.Armchair) },
        };

        GameObject windowObject = null;
        Transform props = new GameObject("Props").transform;
        props.SetParent(root, false);
        foreach (var prop in Props)
        {
            Sprite sprite = art.PropSprites[prop.name];
            Vector3 center = World(prop.x + sprite.rect.width / 2f, prop.y + sprite.rect.height / 2f);
            // The soft light from the window lies on the floor, under the furniture.
            int order = prop.name == "window_light" ? -97 : -50;
            GameObject go = SpriteObject(prop.name, props, sprite, center, order);

            if (prop.collision != PropCollision.None)
                FitCollider(go, sprite, prop.collision == PropCollision.Trigger);
            if (talk.TryGetValue(prop.name, out var line))
                Talkable(go, line.prompt, line.dialogue);
            if (prop.name == "window")
                windowObject = go;
        }

        GameObject rain = SpriteObject("WindowRain", root, art.Rain[0], World(130f, 31f), -45);
        var animator = rain.AddComponent<SpriteFrameAnimator>();
        var animatorSerialized = new SerializedObject(animator);
        SerializedProperty frames = animatorSerialized.FindProperty("frames");
        frames.arraySize = art.Rain.Length;
        for (int i = 0; i < art.Rain.Length; i++)
            frames.GetArrayElementAtIndex(i).objectReferenceValue = art.Rain[i];
        animatorSerialized.FindProperty("framesPerSecond").floatValue = RainFramesPerSecond;
        animatorSerialized.ApplyModifiedPropertiesWithoutUndo();

        var room = new Room { Window = windowObject };

        GameObject envelope = SpriteObject("Envelope", root, art.Envelope, World(269f, 84f), -40);
        FitCollider(envelope, art.Envelope, true);
        room.Envelope = AddInteractable(envelope, "Nhặt lá thư", true);
        // Hidden when the scene opens; it slides in under the door after the rustle.
        var mail = envelope.AddComponent<MailDelivery>();
        var mailSerialized = new SerializedObject(mail);
        mailSerialized.FindProperty("arrivalSound").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(LetterRustlePath);
        SoundSetup.EnsureSource(envelope);
        mailSerialized.ApplyModifiedPropertiesWithoutUndo();
        if (mailSerialized.FindProperty("arrivalSound").objectReferenceValue == null)
            Debug.LogWarning($"[Prologue] Sound not found: {LetterRustlePath}. The letter will arrive silently.");

        // On open floor by the bookshelf, away from other furniture, so it is easy to face.
        GameObject backpack = SpriteObject("Backpack", root, art.Backpack, World(236f, 100f), -40);
        FitCollider(backpack, art.Backpack, false);
        room.Backpack = AddInteractable(backpack, "Xếp ba lô", false);

        return room;
    }

    /// <summary>
    /// Creates the Tile assets (once) and paints three tilemaps: Floor, Rug and Walls.
    /// Walls carry the collision: back wall tiles are solid, and the thin side/bottom wall strips
    /// only collide where they are drawn (sprite physics shape). Repaint by hand with the Tile Palette.
    /// </summary>
    static void BuildTilemaps(Transform root, Art art)
    {
        var tiles = new Dictionary<string, TileBase>();
        foreach (string name in WallTileNames)
            tiles[name] = GetOrCreateTile(name, art.Tiles[name], Tile.ColliderType.Sprite);
        foreach (string name in GroundTileNames)
            tiles[name] = GetOrCreateTile(name, art.Tiles[name], Tile.ColliderType.None);

        var gridObject = new GameObject("Grid", typeof(Grid));
        gridObject.transform.SetParent(root, false);
        // Cell (0,0) is the bottom-left tile of the room.
        gridObject.transform.position = World(0f, RoomHeight);
        gridObject.GetComponent<Grid>().cellSize = new Vector3(CellSize, CellSize, 0f);

        Tilemap floor = CreateTilemap("Floor", gridObject.transform, -100);
        Tilemap rug = CreateTilemap("Rug", gridObject.transform, -99);
        Tilemap walls = CreateTilemap("Walls", gridObject.transform, -98);

        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                var cell = new Vector3Int(column, Rows - 1 - row, 0);
                string side = column == 0 ? "_left" : column == Columns - 1 ? "_right" : string.Empty;

                if (row <= 3)
                {
                    string wall = row == 0 ? "wall_top" : row == 3 ? "wall_base" : "wall_mid";
                    walls.SetTile(cell, tiles[wall + side]);
                    continue;
                }

                // Floor everywhere below the wall; a soft shadow along the baseboard.
                string floorTile = row == 4 ? $"floor_shadow_{column % 2}" : $"floor_{(column * 7 + row * 13) % 4}";
                floor.SetTile(cell, tiles[floorTile]);

                bool bottom = row == Rows - 1;
                if (bottom && column == 0) walls.SetTile(cell, tiles["edge_corner_left"]);
                else if (bottom && column == Columns - 1) walls.SetTile(cell, tiles["edge_corner_right"]);
                else if (bottom) walls.SetTile(cell, tiles["edge_bottom"]);
                else if (column == 0) walls.SetTile(cell, tiles["edge_left"]);
                else if (column == Columns - 1) walls.SetTile(cell, tiles["edge_right"]);
            }
        }

        // Rug: columns 7-12, rows 8-10.
        for (int row = 8; row <= 10; row++)
        {
            for (int column = 7; column <= 12; column++)
            {
                string vertical = row == 8 ? "t" : row == 10 ? "b" : string.Empty;
                string horizontal = column == 7 ? "l" : column == 12 ? "r" : string.Empty;
                string name = vertical + horizontal;
                rug.SetTile(new Vector3Int(column, Rows - 1 - row, 0), tiles["rug_" + (name.Length == 0 ? "c" : name)]);
            }
        }

        var body = walls.gameObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Static;
        var tilemapCollider = walls.gameObject.AddComponent<TilemapCollider2D>();
        tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
        walls.gameObject.AddComponent<CompositeCollider2D>();
        AssetDatabase.SaveAssets();
    }

    static Tilemap CreateTilemap(string name, Transform grid, int order)
    {
        var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(grid, false);
        go.GetComponent<TilemapRenderer>().sortingOrder = order;
        return go.GetComponent<Tilemap>();
    }

    static Tile GetOrCreateTile(string name, Sprite sprite, Tile.ColliderType colliderType)
    {
        string path = $"{TileFolder}/{TilePrefix}{name}.asset";
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, path);
        }

        tile.sprite = sprite;
        tile.colliderType = colliderType;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    static Vector3 World(float pixelX, float pixelY)
        => new Vector3((pixelX - RoomWidth / 2f) / PixelsPerUnit, (RoomHeight / 2f - pixelY) / PixelsPerUnit, 0f);

    static GameObject SpriteObject(string name, Transform parent, Sprite sprite, Vector3 position, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        return go;
    }

    /// <summary>Adds a PolygonCollider2D that follows the sprite's pixel outline.</summary>
    static void FitCollider(GameObject go, Sprite sprite, bool isTrigger)
    {
        var collider = go.AddComponent<PolygonCollider2D>();
        SpriteOutlineCollider.Fit(collider, sprite);
        collider.isTrigger = isTrigger;
    }

    /// <summary>A solid box collider covering a pixel rectangle of the room picture.</summary>
    static GameObject Solid(string name, Transform parent, float left, float top, float right, float bottom)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = World((left + right) / 2f, (top + bottom) / 2f);
        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2((right - left) / PixelsPerUnit, (bottom - top) / PixelsPerUnit);
        return go;
    }

    static void Talkable(GameObject target, string prompt, DialogueData dialogue)
    {
        var trigger = target.AddComponent<DialogueTrigger>();
        var serialized = new SerializedObject(trigger);
        serialized.FindProperty("prompt").stringValue = prompt;
        serialized.FindProperty("dialogue").objectReferenceValue = dialogue;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    static Interactable AddInteractable(GameObject target, string prompt, bool canInteract)
    {
        var interactable = target.AddComponent<Interactable>();
        var serialized = new SerializedObject(interactable);
        serialized.FindProperty("prompt").stringValue = prompt;
        serialized.FindProperty("canInteract").boolValue = canInteract;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return interactable;
    }

    /// <summary>Makes the Interactable's On Interact event call the given method (saved with the scene).</summary>
    static void AddListener(Interactable target, UnityAction action)
    {
        FieldInfo field = typeof(Interactable).GetField("onInteract", BindingFlags.Instance | BindingFlags.NonPublic);
        var unityEvent = (UnityEvent)field.GetValue(target);
        if (unityEvent == null)
        {
            unityEvent = new UnityEvent();
            field.SetValue(target, unityEvent);
        }

        UnityEventTools.AddPersistentListener(unityEvent, action);
        EditorUtility.SetDirty(target);
    }

    // ------------------------------------------------------------------ scene: sound

    /// <summary>Muffled rain on the window, fading in as the room appears.</summary>
    static void BuildRoomAmbience(SoundSetup.Cues sounds)
    {
        var go = new GameObject("RoomAmbience");
        AudioSource source = SoundSetup.EnsureSource(go);
        source.loop = true;
        var loop = go.AddComponent<AmbientLoop>();
        var serialized = new SerializedObject(loop);
        serialized.FindProperty("clip").objectReferenceValue = sounds.RainIndoor;
        serialized.FindProperty("volume").floatValue = RoomRainVolume;
        serialized.FindProperty("fadeInSeconds").floatValue = 3f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // ------------------------------------------------------------------ scene: player and dialogue

    static GameObject BuildPlayer(SoundSetup.Cues sounds)
    {
        GameObject prefab = LoadOrCreatePlayerPrefab();
        SoundSetup.ApplyToPlayerPrefab(PlayerPrefabPath, sounds);
        var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        player.transform.position = World(100f, 100f);

        // The room is small, so Wen walks a little slower here than outdoors.
        var controller = new SerializedObject(player.GetComponent<PlayerController>());
        controller.FindProperty("speed").floatValue = 3.5f;
        controller.ApplyModifiedPropertiesWithoutUndo();
        return player;
    }

    static GameObject LoadOrCreatePlayerPrefab()
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        if (existing != null)
            return existing;

        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(ElowenSheetPath).OfType<Sprite>().ToArray();
        Sprite idle = sprites.FirstOrDefault(s => s.name.EndsWith("_S_0")) ?? sprites.FirstOrDefault();
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ElowenControllerPath);

        // Same setup as the player in SampleScene.
        var go = new GameObject("Player");
        go.AddComponent<SpriteRenderer>().sprite = idle;

        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.5f, 0.25f);
        box.offset = new Vector2(0f, 0.125f);

        var body = go.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        go.AddComponent<PlayerController>();
        go.AddComponent<Animator>().runtimeAnimatorController = controller;
        go.AddComponent<PlayerAnimator>();
        go.AddComponent<PlayerInteractor>();

        UIBuildKit.EnsureFolder(Path.GetDirectoryName(PlayerPrefabPath).Replace('\\', '/'));
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PlayerPrefabPath);
        Object.DestroyImmediate(go);
        Debug.Log($"[Prologue] Created {PlayerPrefabPath} (Elowen with movement, animation and interaction).");
        return prefab;
    }

    static DialogueView BuildDialogue(GameObject dialoguePrefab, GameObject player)
    {
        var canvas = (GameObject)PrefabUtility.InstantiatePrefab(dialoguePrefab);
        var view = canvas.GetComponent<DialogueView>();

        var runner = new GameObject("DialogueRunner").AddComponent<DialogueRunner>();
        var serialized = new SerializedObject(runner);
        serialized.FindProperty("view").objectReferenceValue = view;
        serialized.FindProperty("player").objectReferenceValue = player.GetComponent<PlayerController>();
        serialized.FindProperty("interactor").objectReferenceValue = player.GetComponent<PlayerInteractor>();
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return view;
    }

    // ------------------------------------------------------------------ UI: cutscene and letter

    static CutscenePlayer BuildCutsceneCanvas()
    {
        // Above the game UI and the dialogue box, below the ScreenFader (1000).
        Canvas canvas = UIBuildKit.CreateCanvas("CutsceneCanvas", 900, UndoName);
        var canvasRect = (RectTransform)canvas.transform;

        RectTransform root = UIBuildKit.CreateChild("Root", canvasRect);
        UIBuildKit.Stretch(root);
        Image black = UIBuildKit.AddImage(root, null);
        black.color = Color.black;
        black.raycastTarget = true;

        RectTransform pictureRect = UIBuildKit.CreateChild("Picture", root);
        UIBuildKit.PlaceCentered(pictureRect, Vector2.zero, UIBuildKit.ReferenceResolution);
        Image picture = UIBuildKit.AddImage(pictureRect, null);
        picture.preserveAspect = true;

        // Overlay animation (rain on the window) exactly on top of the picture.
        RectTransform overlayRect = UIBuildKit.CreateChild("Overlay", pictureRect);
        UIBuildKit.Stretch(overlayRect);
        Image overlay = UIBuildKit.AddImage(overlayRect, null);
        overlay.preserveAspect = true;
        overlay.enabled = false;

        RectTransform band = UIBuildKit.CreateChild("Caption", root);
        UIBuildKit.PlaceCentered(band, new Vector2(0f, -73f), new Vector2(320f, 34f));
        Image bandImage = UIBuildKit.AddImage(band, null);
        bandImage.color = new Color(0.07f, 0.07f, 0.11f, 0.72f);
        var captionGroup = band.gameObject.AddComponent<CanvasGroup>();
        captionGroup.alpha = 0f;
        captionGroup.blocksRaycasts = false;

        RectTransform textRect = UIBuildKit.CreateChild("Text", band);
        UIBuildKit.Stretch(textRect);
        textRect.offsetMin = new Vector2(24f, 3f);
        textRect.offsetMax = new Vector2(-24f, -3f);
        TextMeshProUGUI caption = UIBuildKit.AddText(textRect, string.Empty, 9f, Cream, false, TextAlignmentOptions.Center, true);

        RectTransform marker = UIBuildKit.CreateChild("ContinueMarker", band);
        marker.anchorMin = marker.anchorMax = new Vector2(1f, 0f);
        marker.pivot = new Vector2(1f, 0f);
        marker.anchoredPosition = new Vector2(-10f, 5f);
        marker.sizeDelta = new Vector2(9f, 6f);
        UIBuildKit.AddImage(marker, UIBuildKit.LoadSprite(ArrowPath));
        marker.gameObject.AddComponent<ContinueIndicatorBob>();
        marker.gameObject.SetActive(false);

        // Looping sounds of the pictures (rain over the city, the bus engine).
        AudioSource ambience = SoundSetup.EnsureSource(canvas.gameObject);
        ambience.loop = true;

        var player = canvas.gameObject.AddComponent<CutscenePlayer>();
        var serialized = new SerializedObject(player);
        serialized.FindProperty("ambienceSource").objectReferenceValue = ambience;
        serialized.FindProperty("root").objectReferenceValue = root.gameObject;
        serialized.FindProperty("picture").objectReferenceValue = picture;
        serialized.FindProperty("overlay").objectReferenceValue = overlay;
        serialized.FindProperty("captionGroup").objectReferenceValue = captionGroup;
        serialized.FindProperty("captionText").objectReferenceValue = caption;
        serialized.FindProperty("continueMarker").objectReferenceValue = marker.gameObject;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        root.gameObject.SetActive(false);
        UIBuildKit.SaveAsPrefab(canvas.gameObject, CutscenePrefabPath);
        return player;
    }

    static LetterView BuildLetterCanvas(Art art, SoundSetup.Cues sounds)
    {
        // Above the game UI (120) and the dialogue box (100).
        Canvas canvas = UIBuildKit.CreateCanvas("LetterCanvas", 150, UndoName);
        var canvasRect = (RectTransform)canvas.transform;

        RectTransform root = UIBuildKit.CreateChild("Root", canvasRect);
        UIBuildKit.Stretch(root);
        var group = root.gameObject.AddComponent<CanvasGroup>();
        UIBuildKit.AddDim(root, 0.6f);

        RectTransform paper = UIBuildKit.CreateChild("Paper", root);
        UIBuildKit.PlaceCentered(paper, new Vector2(0f, 6f), new Vector2(184f, 140f));
        UIBuildKit.AddImage(paper, art.PaperSheet);

        RectTransform greetingRect = UIBuildKit.CreateChild("Greeting", paper);
        UIBuildKit.PlaceTopLeft(greetingRect, new Vector2(16f, -12f), new Vector2(136f, 14f));
        TextMeshProUGUI greeting = UIBuildKit.AddText(greetingRect, string.Empty, 9f, LetterInk, true);

        RectTransform bodyRect = UIBuildKit.CreateChild("Body", paper);
        UIBuildKit.PlaceTopLeft(bodyRect, new Vector2(16f, -30f), new Vector2(150f, 54f));
        TextMeshProUGUI body = UIBuildKit.AddText(bodyRect, string.Empty, 8f, LetterInk, false, TextAlignmentOptions.TopLeft, true);
        body.enableAutoSizing = true;
        body.fontSizeMin = 7f;
        body.fontSizeMax = 8f;
        body.lineSpacing = 6f;

        RectTransform signatureRect = UIBuildKit.CreateChild("Signature", paper);
        UIBuildKit.PlaceTopLeft(signatureRect, new Vector2(92f, -88f), new Vector2(74f, 26f));
        TextMeshProUGUI signature = UIBuildKit.AddText(signatureRect, string.Empty, 8f, LetterInk, false, TextAlignmentOptions.TopRight, true);

        RectTransform keyRect = UIBuildKit.CreateChild("Attachment", paper);
        UIBuildKit.PlaceTopLeft(keyRect, new Vector2(14f, -96f), new Vector2(32f, 32f));
        Image key = UIBuildKit.AddImage(keyRect, art.KeyIcon);
        key.preserveAspect = true;

        RectTransform noteRect = UIBuildKit.CreateChild("AttachmentNote", paper);
        UIBuildKit.PlaceTopLeft(noteRect, new Vector2(48f, -104f), new Vector2(50f, 24f));
        TextMeshProUGUI note = UIBuildKit.AddText(noteRect, string.Empty, 6f, UIBuildKit.Muted, false, TextAlignmentOptions.TopLeft, true);

        RectTransform hintRect = UIBuildKit.CreateChild("Hint", root);
        UIBuildKit.PlaceCentered(hintRect, new Vector2(0f, -76f), new Vector2(200f, 12f));
        UIBuildKit.AddText(hintRect, "Nhấn E để gấp thư lại", 7f, Cream, false, TextAlignmentOptions.Center);

        var view = canvas.gameObject.AddComponent<LetterView>();
        var serialized = new SerializedObject(view);
        serialized.FindProperty("root").objectReferenceValue = root.gameObject;
        serialized.FindProperty("group").objectReferenceValue = group;
        serialized.FindProperty("greetingText").objectReferenceValue = greeting;
        serialized.FindProperty("bodyText").objectReferenceValue = body;
        serialized.FindProperty("signatureText").objectReferenceValue = signature;
        serialized.FindProperty("attachmentImage").objectReferenceValue = key;
        serialized.FindProperty("attachmentText").objectReferenceValue = note;
        serialized.FindProperty("closeHint").objectReferenceValue = hintRect.gameObject;
        serialized.FindProperty("soundSource").objectReferenceValue = SoundSetup.EnsureSource(canvas.gameObject);
        serialized.FindProperty("openSound").objectReferenceValue = sounds.PaperOpen;
        serialized.FindProperty("closeSound").objectReferenceValue = sounds.PaperClose;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        root.gameObject.SetActive(false);
        UIBuildKit.SaveAsPrefab(canvas.gameObject, LetterPrefabPath);
        return view;
    }

    /// <summary>Interacting with the window shows the rainy city cutscene instead of a line of dialogue.</summary>
    static void BuildWindowView(GameObject window, CutscenePlayer cutscenes, Content content)
    {
        if (window == null)
            return;

        var trigger = window.AddComponent<CutsceneTrigger>();
        var serialized = new SerializedObject(trigger);
        serialized.FindProperty("prompt").stringValue = "Nhìn ra cửa sổ";
        serialized.FindProperty("cutscenePlayer").objectReferenceValue = cutscenes;
        serialized.FindProperty("cutscene").objectReferenceValue = content.WindowView;
        serialized.FindProperty("alternateFlag").stringValue = FlagIds.PrologueLetterRead;
        serialized.FindProperty("alternateCutscene").objectReferenceValue = content.WindowViewAfterLetter;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // ------------------------------------------------------------------ director

    static void BuildDirector(Content content, Room room, GameObject player, CutscenePlayer cutscenes, LetterView letterView, SoundSetup.Cues sounds)
    {
        var director = new GameObject("PrologueDirector").AddComponent<PrologueDirector>();
        var serialized = new SerializedObject(director);
        serialized.FindProperty("soundSource").objectReferenceValue = SoundSetup.EnsureSource(director.gameObject);
        serialized.FindProperty("packSound").objectReferenceValue = sounds.BagZip;
        serialized.FindProperty("roomAmbience").objectReferenceValue = Object.FindAnyObjectByType<AmbientLoop>();
        serialized.FindProperty("player").objectReferenceValue = player.GetComponent<PlayerController>();
        serialized.FindProperty("interactor").objectReferenceValue = player.GetComponent<PlayerInteractor>();
        serialized.FindProperty("cutscenes").objectReferenceValue = cutscenes;
        serialized.FindProperty("letterView").objectReferenceValue = letterView;
        serialized.FindProperty("envelope").objectReferenceValue = room.Envelope;
        serialized.FindProperty("backpack").objectReferenceValue = room.Backpack;
        serialized.FindProperty("openingCutscene").objectReferenceValue = content.Opening;
        serialized.FindProperty("closingCutscene").objectReferenceValue = content.Closing;
        serialized.FindProperty("grandmaLetter").objectReferenceValue = content.Letter;
        serialized.FindProperty("brassKey").objectReferenceValue = content.BrassKey;
        serialized.FindProperty("wakeUpDialogue").objectReferenceValue = content.WakeUp;
        serialized.FindProperty("mailArrivedDialogue").objectReferenceValue = content.MailArrived;
        serialized.FindProperty("letterFoundDialogue").objectReferenceValue = content.LetterFound;
        serialized.FindProperty("afterLetterDialogue").objectReferenceValue = content.AfterLetter;
        serialized.FindProperty("packingDialogue").objectReferenceValue = content.Packing;
        serialized.FindProperty("nextScene").stringValue = NextScene;
        serialized.FindProperty("nextSpawnId").stringValue = NextSpawn;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        AddListener(room.Envelope, director.PickUpLetter);
        AddListener(room.Backpack, director.PackBackpack);
    }

    // ------------------------------------------------------------------ build settings and title screen

    static void UpdateBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == ScenePath);

        int menuIndex = scenes.FindIndex(s => s.path == MainMenuPath);
        scenes.Insert(menuIndex >= 0 ? menuIndex + 1 : 0, new EditorBuildSettingsScene(ScenePath, true));

        if (File.Exists(NextScenePath) && !scenes.Exists(s => s.path == NextScenePath))
            scenes.Add(new EditorBuildSettingsScene(NextScenePath, true));

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    /// <summary>Makes "Bắt đầu" on the title screen start in the prologue. Returns false if there is no title screen.</summary>
    static bool PointMainMenuToPrologue()
    {
        if (!File.Exists(MainMenuPath))
            return false;

        Scene menu = EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Additive);
        bool changed = false;
        foreach (GameObject rootObject in menu.GetRootGameObjects())
        {
            var controller = rootObject.GetComponentInChildren<MainMenuController>(true);
            if (controller == null)
                continue;

            var serialized = new SerializedObject(controller);
            serialized.FindProperty("firstScene").stringValue = SceneName;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            changed = true;
            break;
        }

        if (changed)
            EditorSceneManager.SaveScene(menu);
        EditorSceneManager.CloseScene(menu, true);
        return changed;
    }
}
