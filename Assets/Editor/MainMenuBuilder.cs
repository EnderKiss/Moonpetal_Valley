using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Creates the title screen scene (Assets/Scenes/MainMenu.unity): the valley at night with the moon,
/// the glowing greenhouse and Moonpetals, the outlined title, and a text menu with a moonpetal cursor
/// (New game / Continue / Options / Quit) plus the options screen. The scene is put first in Build
/// Settings; "New game" starts in the prologue if it exists, otherwise in the scene that was open.
/// Menu: Moonpetal > UI > Create Main Menu Scene
/// </summary>
public static class MainMenuBuilder
{
    const string ScenePath = "Assets/Scenes/MainMenu.unity";
    const string BackgroundPath = PixelUIImporter.MenuFolder + "/bg_main_menu.png";
    const string ShadePath = PixelUIImporter.MenuFolder + "/ui_shade_left.png";
    const string PrologueScenePath = "Assets/Scenes/Prologue_City.unity";
    const string UndoName = "Create Main Menu";

    static readonly Color LavenderColor = new Color32(0xCD, 0xC2, 0xEA, 0xFF);

    [MenuItem("Moonpetal/UI/Create Main Menu Scene")]
    static void Create()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Main Menu",
                "TextMeshPro resources are not imported yet.\n\nRun Window > TextMeshPro > Import TMP Essential Resources, then use this menu again.",
                "OK");
            return;
        }

        Sprite background = UIBuildKit.LoadSprite(BackgroundPath);
        UIBuildKit.Kit kit = UIBuildKit.Kit.Load(out string missing);
        if (background == null || !string.IsNullOrEmpty(missing))
        {
            EditorUtility.DisplayDialog("Main Menu",
                $"Some menu sprites are missing:\n{BackgroundPath}\n{missing}",
                "OK");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("Main Menu", $"{ScenePath} already exists. Replace it?", "Replace", "Cancel"))
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        // A new game starts in the prologue when it exists, otherwise in the scene that was open.
        Scene previous = SceneManager.GetActiveScene();
        string firstScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(PrologueScenePath) != null ? "Prologue_City"
            : string.IsNullOrEmpty(previous.path) || previous.path == ScenePath ? "SampleScene" : previous.name;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        background = UIBuildKit.LoadSprite(BackgroundPath);
        kit = UIBuildKit.Kit.Load(out _);
        Material outlinedBold = UIBuildKit.OutlinedMaterial(true);
        Material outlinedBody = UIBuildKit.OutlinedMaterial(false, 0.2f);

        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = UIBuildKit.Night;
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Canvas canvas = UIBuildKit.CreateCanvas("MainMenuCanvas", 0, UndoName);
        RectTransform root = (RectTransform)canvas.transform;

        // Background fills the screen and keeps its 16:9 shape (crops on other aspect ratios).
        RectTransform backgroundRect = UIBuildKit.CreateChild("Background", root);
        UIBuildKit.Stretch(backgroundRect);
        UIBuildKit.AddImage(backgroundRect, background);
        var fitter = backgroundRect.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f / 9f;

        // Soft shade on the left so the title and the menu read well over the night sky.
        RectTransform shade = UIBuildKit.CreateChild("Shade", root);
        shade.anchorMin = new Vector2(0f, 0f);
        shade.anchorMax = new Vector2(0f, 1f);
        shade.pivot = new Vector2(0f, 0.5f);
        shade.anchoredPosition = Vector2.zero;
        shade.sizeDelta = new Vector2(150f, 0f);
        UIBuildKit.AddImage(shade, UIBuildKit.LoadSprite(ShadePath));

        RectTransform menuGroup = UIBuildKit.CreateChild("Menu", root);
        UIBuildKit.Stretch(menuGroup);

        TextMeshProUGUI title = UIBuildKit.AddTextAt(menuGroup, "Title", new Vector2(18f, -12f), new Vector2(200f, 32f),
            "Moonpetal", 24f, UIBuildKit.Cream, true);
        title.fontSharedMaterial = outlinedBold;
        TextMeshProUGUI valley = UIBuildKit.AddTextAt(menuGroup, "Title Valley", new Vector2(74f, -38f), new Vector2(120f, 22f),
            "Valley", 16f, UIBuildKit.Moon, true);
        valley.fontSharedMaterial = outlinedBold;
        TextMeshProUGUI subtitle = UIBuildKit.AddTextAt(menuGroup, "Subtitle", new Vector2(20f, -64f), new Vector2(160f, 10f),
            "Thung lũng hoa trăng", 7f, LavenderColor, false);
        subtitle.fontSharedMaterial = outlinedBody;

        Vector2 entrySize = new Vector2(110f, 13f);
        Button newGame = UIBuildKit.CreateTextEntry(menuGroup, "NewGame", "Bắt đầu", new Vector2(20f, -90f), entrySize, kit.Petal, outlinedBold);
        Button continueGame = UIBuildKit.CreateTextEntry(menuGroup, "Continue", "Chơi tiếp", new Vector2(20f, -105f), entrySize, kit.Petal, outlinedBold);
        Button settingsButton = UIBuildKit.CreateTextEntry(menuGroup, "Settings", "Cài đặt", new Vector2(20f, -120f), entrySize, kit.Petal, outlinedBold);
        Button quit = UIBuildKit.CreateTextEntry(menuGroup, "Quit", "Thoát", new Vector2(20f, -135f), entrySize, kit.Petal, outlinedBold);

        float x = UIBuildKit.AddKeyHint(menuGroup, kit, new Vector2(18f, -163f), "W", string.Empty, UIBuildKit.MoonDim) - 9f;
        x = UIBuildKit.AddKeyHint(menuGroup, kit, new Vector2(x, -163f), "S", "chọn", UIBuildKit.MoonDim);
        UIBuildKit.AddKeyHint(menuGroup, kit, new Vector2(x, -163f), "Enter", "xác nhận", UIBuildKit.MoonDim);
        foreach (TextMeshProUGUI hint in menuGroup.GetComponentsInChildren<TextMeshProUGUI>())
        {
            if (hint.name.StartsWith("Hint"))
                hint.fontSharedMaterial = outlinedBody;
        }

        SettingsMenu settings = SettingsUIBuilder.Build(root, kit);

        var controller = canvas.gameObject.AddComponent<MainMenuController>();
        var serialized = new SerializedObject(controller);
        serialized.FindProperty("newGameButton").objectReferenceValue = newGame;
        serialized.FindProperty("continueButton").objectReferenceValue = continueGame;
        serialized.FindProperty("settingsButton").objectReferenceValue = settingsButton;
        serialized.FindProperty("quitButton").objectReferenceValue = quit;
        serialized.FindProperty("settings").objectReferenceValue = settings;
        serialized.FindProperty("menuGroup").objectReferenceValue = menuGroup.gameObject;
        serialized.FindProperty("firstScene").stringValue = firstScene;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        UIBuildKit.EnsureEventSystem(UndoName);

        UIBuildKit.EnsureFolder("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        PutFirstInBuildSettings(ScenePath);

        Debug.Log($"[UI] Created {ScenePath} (first in Build Settings). 'Bắt đầu' starts in '{firstScene}'; change it on MainMenuCanvas > Main Menu Controller.");
    }

    static void TopCenter(RectTransform rect, float y, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, y);
        rect.sizeDelta = size;
    }

    static void PutFirstInBuildSettings(string path)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == path);
        scenes.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
