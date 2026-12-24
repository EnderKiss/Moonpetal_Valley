using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the pixel-art dialogue box (wooden frame with moonpetal corners, portrait standing on
/// the left, the speaker's name on a lavender ribbon, text, continue arrow) in the open scene
/// and connects it to the DialogueRunner.
/// If the scene already has a dialogue box, it is replaced (Undo works).
/// The box is saved as Assets/Prefabs/UI/DialogueCanvas.prefab, so other scenes can reuse it
/// and rebuilding updates every scene that uses the prefab.
/// Layout numbers are pixels of a 320x180 reference screen, so the art scales by whole numbers
/// (x4 at 1280x720, x6 at 1920x1080).
/// Menu: Moonpetal > Dialogue > Build Dialogue UI In Scene
/// </summary>
public static class DialogueUIBuilder
{
    const string ArtFolder = DialogueFrameImporter.ArtFolder + "/";
    const string PrefabPath = "Assets/Prefabs/UI/DialogueCanvas.prefab";

    static readonly Vector2 ReferenceResolution = new Vector2(320f, 180f);

    [MenuItem("Moonpetal/Dialogue/Build Dialogue UI In Scene")]
    static void Build()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Dialogue UI",
                "TextMeshPro resources are not imported yet.\n\nRun Window > TextMeshPro > Import TMP Essential Resources, then use this menu again.",
                "OK");
            return;
        }

        UIBuildKit.Kit kit = UIBuildKit.Kit.Load(out string missing);
        if (!string.IsNullOrEmpty(missing))
        {
            EditorUtility.DisplayDialog("Dialogue UI", $"Some UI sprites are missing:\n{missing}", "OK");
            return;
        }

        DialogueView existingView = Object.FindAnyObjectByType<DialogueView>(FindObjectsInactive.Include);
        if (existingView != null)
        {
            if (existingView.GetComponent<DialogueRunner>() != null)
            {
                EditorUtility.DisplayDialog("Dialogue UI",
                    $"'{existingView.gameObject.name}' holds both the DialogueView and the DialogueRunner. Move the runner to its own object first.",
                    "OK");
                return;
            }

            bool replace = EditorUtility.DisplayDialog("Dialogue UI",
                $"This scene already has a dialogue box ('{existingView.gameObject.name}'). Replace it with the pixel-art box?",
                "Replace", "Cancel");
            if (!replace)
                return;

            Undo.DestroyObjectImmediate(existingView.gameObject);
        }

        DialogueView view = CreateView(kit);

        EnsureFolder(Path.GetDirectoryName(PrefabPath).Replace('\\', '/'));
        PrefabUtility.SaveAsPrefabAssetAndConnect(view.gameObject, PrefabPath, InteractionMode.UserAction);

        DialogueRunner runner = Object.FindAnyObjectByType<DialogueRunner>(FindObjectsInactive.Include);
        if (runner == null)
        {
            var runnerObject = new GameObject("DialogueRunner");
            Undo.RegisterCreatedObjectUndo(runnerObject, "Build Dialogue UI");
            runner = runnerObject.AddComponent<DialogueRunner>();
        }

        var runnerSerialized = new SerializedObject(runner);
        runnerSerialized.FindProperty("view").objectReferenceValue = view;
        runnerSerialized.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
        Selection.activeGameObject = view.gameObject;
        Debug.Log($"[Dialogue] Built the dialogue box, saved it as {PrefabPath} and connected it to the DialogueRunner.");
    }

    static DialogueView CreateView(UIBuildKit.Kit kit)
    {
        var canvasObject = new GameObject("DialogueCanvas", typeof(Canvas), typeof(CanvasScaler));
        Undo.RegisterCreatedObjectUndo(canvasObject, "Build Dialogue UI");

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        canvas.sortingOrder = 100;

        // 1 sprite pixel = 1 canvas unit on a 320x180 reference screen.
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceResolution;
        // Expand: the whole 320x180 layout always fits on screen, whatever the aspect ratio.
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 1f;

        RectTransform panel = UIBuildKit.CreateChild("Panel", canvasObject.transform);
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0f);
        panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0f, 4f);
        panel.sizeDelta = new Vector2(308f, 72f);
        UIBuildKit.AddFrame(panel, kit.DialogueFrame);

        // Portrait stands in front of the frame and rises above its top edge.
        // 54x100 matches the portrait art (340x628), so Preserve Aspect leaves no gap.
        RectTransform portraitRect = UIBuildKit.CreateChild("Portrait", panel);
        UIBuildKit.PlaceTopLeft(portraitRect, new Vector2(16f, 34f), new Vector2(54f, 100f));
        Image portraitImage = UIBuildKit.AddImage(portraitRect, null);
        portraitImage.preserveAspect = true;
        portraitImage.enabled = false;

        // Name on a ribbon that sits across the frame's top edge, above the text column.
        RectTransform plate = UIBuildKit.CreateChild("NamePlate", panel);
        UIBuildKit.PlaceTopLeft(plate, new Vector2(76f, 7f), new Vector2(66f, 14f));
        UIBuildKit.AddSliced(plate, kit.Ribbon);
        RectTransform nameRect = UIBuildKit.CreateChild("Name", plate);
        UIBuildKit.Stretch(nameRect);
        nameRect.offsetMin = new Vector2(0f, 3f);
        TextMeshProUGUI nameText = UIBuildKit.AddText(nameRect, string.Empty, 7.5f, UIBuildKit.Cream, true, TextAlignmentOptions.Center);

        RectTransform bodyRect = UIBuildKit.CreateChild("Text", panel);
        UIBuildKit.PlaceTopLeft(bodyRect, new Vector2(82f, -14f), new Vector2(212f, 46f));
        var bodyText = bodyRect.gameObject.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset bodyFont = DialogueFontAssets.Body;
        if (bodyFont != null)
            bodyText.font = bodyFont;
        // Long lines shrink to fit the box instead of spilling over the frame.
        bodyText.enableAutoSizing = true;
        bodyText.fontSizeMin = 7f;
        bodyText.fontSizeMax = 8.5f;
        bodyText.fontSize = 8.5f;
        bodyText.lineSpacing = 8f;
        bodyText.color = UIBuildKit.Ink;
        bodyText.alignment = TextAlignmentOptions.TopLeft;
        bodyText.textWrappingMode = TextWrappingModes.Normal;
        bodyText.raycastTarget = false;

        RectTransform arrowRect = UIBuildKit.CreateChild("ContinueMarker", panel);
        UIBuildKit.PlaceTopLeft(arrowRect, new Vector2(287f, -58f), new Vector2(9f, 6f));
        UIBuildKit.AddImage(arrowRect, kit.ContinueArrow);
        arrowRect.gameObject.AddComponent<ContinueIndicatorBob>();
        arrowRect.gameObject.SetActive(false);

        var view = canvasObject.AddComponent<DialogueView>();
        var viewSerialized = new SerializedObject(view);
        viewSerialized.FindProperty("root").objectReferenceValue = panel.gameObject;
        viewSerialized.FindProperty("nameText").objectReferenceValue = nameText;
        viewSerialized.FindProperty("namePlate").objectReferenceValue = plate;
        viewSerialized.FindProperty("bodyText").objectReferenceValue = bodyText;
        viewSerialized.FindProperty("portraitImage").objectReferenceValue = portraitImage;
        viewSerialized.FindProperty("continueIndicator").objectReferenceValue = arrowRect.gameObject;
        viewSerialized.FindProperty("textLeftWithoutPortrait").floatValue = 16f;
        viewSerialized.ApplyModifiedPropertiesWithoutUndo();

        panel.gameObject.SetActive(false);
        return view;
    }

    static Sprite LoadSprite(string path)
    {
        if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path)))
            return null;

        // Re-import so DialogueFrameImporter's settings apply even if the PNG was imported before it existed.
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Image AddImage(RectTransform rect, Sprite sprite)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    static void PlaceTopLeft(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
            return;

        string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
    }

    static RectTransform CreateChild(string name, Transform parent)
    {
        var child = new GameObject(name, typeof(RectTransform));
        child.transform.SetParent(parent, false);
        return (RectTransform)child.transform;
    }
}
