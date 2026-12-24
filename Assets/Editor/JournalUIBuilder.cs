using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the journal (an open notebook: bookmark tabs, a list page and a details page), a
/// QuestManager and a JournalController in the open scene and connects them. If the scene already has a journal
/// panel it is replaced (Undo works).
/// Menu: Moonpetal > Journal > Build Journal UI In Scene
/// </summary>
public static class JournalUIBuilder
{

    static readonly Vector2 ReferenceResolution = new Vector2(320f, 180f);

    [MenuItem("Moonpetal/Journal/Build Journal UI In Scene")]
    static void Build()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Journal UI",
                "TextMeshPro resources are not imported yet.\n\nRun Window > TextMeshPro > Import TMP Essential Resources, then use this menu again.",
                "OK");
            return;
        }

        UIBuildKit.Kit kit = UIBuildKit.Kit.Load(out string missing);
        if (!string.IsNullOrEmpty(missing))
        {
            EditorUtility.DisplayDialog("Journal UI", $"Some UI sprites are missing:\n{missing}", "OK");
            return;
        }

        JournalView existing = Object.FindAnyObjectByType<JournalView>(FindObjectsInactive.Include);
        if (existing != null)
        {
            bool replace = EditorUtility.DisplayDialog("Journal UI",
                $"This scene already has a journal ('{existing.gameObject.name}'). Replace it?",
                "Replace", "Cancel");
            if (!replace)
                return;

            Undo.DestroyObjectImmediate(existing.gameObject);
        }

        JournalView view = CreateView(kit);

        QuestManager quests = Object.FindAnyObjectByType<QuestManager>(FindObjectsInactive.Include);
        if (quests == null)
        {
            var questObject = new GameObject("QuestManager");
            Undo.RegisterCreatedObjectUndo(questObject, "Build Journal UI");
            quests = questObject.AddComponent<QuestManager>();
        }

        JournalController controller = Object.FindAnyObjectByType<JournalController>(FindObjectsInactive.Include);
        if (controller == null)
        {
            var controllerObject = new GameObject("JournalController");
            Undo.RegisterCreatedObjectUndo(controllerObject, "Build Journal UI");
            controller = controllerObject.AddComponent<JournalController>();
        }

        var controllerSerialized = new SerializedObject(controller);
        controllerSerialized.FindProperty("view").objectReferenceValue = view;
        controllerSerialized.FindProperty("quests").objectReferenceValue = quests;
        controllerSerialized.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
        Selection.activeGameObject = controller.gameObject;
        Debug.Log("[Journal] Built the journal. Next: right-click QuestManager > Collect All Quests In Project, and JournalController > Collect All Diary Pages In Project.");
    }

    const int ListRows = 7;
    const int StepRows = 5;

    internal static JournalView CreateView(UIBuildKit.Kit kit)
    {
        var canvasObject = new GameObject("JournalCanvas", typeof(Canvas), typeof(CanvasScaler));
        Undo.RegisterCreatedObjectUndo(canvasObject, "Build Journal UI");

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        canvas.sortingOrder = 110;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceResolution;
        // Expand: the whole 320x180 layout always fits on screen, whatever the aspect ratio.
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 1f;

        RectTransform root = UIBuildKit.CreateChild("Journal", canvasObject.transform);
        UIBuildKit.Stretch(root);
        UIBuildKit.AddDim(root, 0.55f);

        // Bookmark tabs first, so the cover overlaps their lower edge.
        RectTransform book = UIBuildKit.CreateChild("Book", root);
        UIBuildKit.PlaceCentered(book, new Vector2(0f, -6f), new Vector2(296f, 156f));

        var tabImages = new List<Image>();
        var tabLabels = new List<TMP_Text>();
        string[] tabs = { "Nhiệm vụ", "Sổ của bà" };
        for (int i = 0; i < tabs.Length; i++)
        {
            RectTransform tab = UIBuildKit.CreateChild($"Tab{i}", book);
            UIBuildKit.PlaceTopLeft(tab, new Vector2(12f + i * 60f, 10f), new Vector2(56f, 15f));
            tabImages.Add(UIBuildKit.AddSliced(tab, kit.Buttons.Normal));
            RectTransform label = UIBuildKit.CreateChild("Label", tab);
            UIBuildKit.Stretch(label);
            label.offsetMin = new Vector2(0f, 4f);
            tabLabels.Add(UIBuildKit.AddText(label, tabs[i], 6.5f, UIBuildKit.Ink, true, TextAlignmentOptions.Center));
        }

        RectTransform cover = UIBuildKit.CreateChild("Cover", book);
        UIBuildKit.Stretch(cover);
        UIBuildKit.AddSliced(cover, kit.Book);

        RectTransform left = Page(book, kit, "LeftPage", 6f);
        RectTransform right = Page(book, kit, "RightPage", 150f);

        // Spine: the page edges meet in a shaded fold with a dark crease in the middle.
        RectTransform spine = UIBuildKit.CreateChild("Spine", book);
        UIBuildKit.PlaceTopLeft(spine, new Vector2(144f, -5f), new Vector2(8f, 146f));
        UIBuildKit.AddImage(spine, null).color = new Color32(0xC7, 0xA3, 0x73, 0xFF);
        RectTransform crease = UIBuildKit.CreateChild("Crease", spine);
        UIBuildKit.PlaceTopLeft(crease, new Vector2(3f, 0f), new Vector2(2f, 146f));
        UIBuildKit.AddImage(crease, null).color = new Color32(0x6D, 0x4A, 0x3F, 0xFF);

        // Left page: header, list rows with a highlight bar and moonpetal, footer (finished quests).
        TextMeshProUGUI listHeader = UIBuildKit.AddTextAt(left, "Header", new Vector2(10f, -7f), new Vector2(120f, 11f),
            "Đang làm", 7f, UIBuildKit.Accent, true);
        var rows = new List<JournalView.ListRow>();
        for (int i = 0; i < ListRows; i++)
        {
            RectTransform row = UIBuildKit.CreateChild($"Row{i}", left);
            UIBuildKit.PlaceTopLeft(row, new Vector2(5f, -20f - i * 14f), new Vector2(128f, 13f));
            RectTransform bar = UIBuildKit.CreateChild("Highlight", row);
            UIBuildKit.Stretch(bar);
            UIBuildKit.AddSliced(bar, kit.Buttons.Selected);
            UIBuildKit.AddIcon(bar, "Petal", kit.Petal, new Vector2(3f, -2f));
            bar.gameObject.SetActive(false);
            TextMeshProUGUI label = UIBuildKit.AddTextAt(row, "Label", new Vector2(15f, 0f), new Vector2(110f, 12f), string.Empty,
                7f, UIBuildKit.Ink, false, TextAlignmentOptions.Left);
            label.overflowMode = TextOverflowModes.Ellipsis;
            rows.Add(new JournalView.ListRow { root = row.gameObject, highlight = bar.gameObject, label = label });
        }
        UIBuildKit.AddIcon(left, "Divider", kit.Divider, new Vector2(6f, -120f));
        TextMeshProUGUI listFooter = UIBuildKit.AddTextAt(left, "Footer", new Vector2(10f, -126f), new Vector2(120f, 14f),
            string.Empty, 6f, UIBuildKit.Muted, false, TextAlignmentOptions.TopLeft, wrap: true);
        listFooter.enableAutoSizing = true;
        listFooter.fontSizeMin = 5f;
        listFooter.fontSizeMax = 6f;

        // Right page: title, body, tick-box steps, key hints.
        TextMeshProUGUI title = UIBuildKit.AddTextAt(right, "Title", new Vector2(9f, -7f), new Vector2(122f, 14f),
            string.Empty, 8.5f, UIBuildKit.Ink, true);
        title.overflowMode = TextOverflowModes.Ellipsis;
        TextMeshProUGUI body = UIBuildKit.AddTextAt(right, "Body", new Vector2(9f, -22f), new Vector2(122f, 104f),
            string.Empty, 6.8f, UIBuildKit.Ink, false, TextAlignmentOptions.TopLeft, wrap: true);
        body.enableAutoSizing = true;
        body.fontSizeMin = 5.5f;
        body.fontSizeMax = 6.8f;
        body.lineSpacing = 6f;

        var steps = new List<JournalView.StepRow>();
        for (int i = 0; i < StepRows; i++)
        {
            RectTransform row = UIBuildKit.CreateChild($"Step{i}", right);
            UIBuildKit.PlaceTopLeft(row, new Vector2(9f, -70f - i * 12f), new Vector2(122f, 11f));
            Image box = UIBuildKit.AddIcon(row, "Box", kit.CheckOff, new Vector2(0f, -1f));
            TextMeshProUGUI label = UIBuildKit.AddTextAt(row, "Label", new Vector2(13f, 0f), new Vector2(109f, 11f), string.Empty,
                6.5f, UIBuildKit.Ink, false, TextAlignmentOptions.Left);
            label.overflowMode = TextOverflowModes.Ellipsis;
            steps.Add(new JournalView.StepRow { root = row.gameObject, box = box, label = label });
        }

        TextMeshProUGUI footer = UIBuildKit.AddTextAt(right, "Keys", new Vector2(4f, -132f), new Vector2(130f, 10f),
            string.Empty, 5.5f, UIBuildKit.Muted, false, TextAlignmentOptions.Right);

        var view = canvasObject.AddComponent<JournalView>();
        var serialized = new SerializedObject(view);
        serialized.FindProperty("root").objectReferenceValue = root.gameObject;
        SetList(serialized.FindProperty("tabImages"), tabImages);
        SetList(serialized.FindProperty("tabLabels"), tabLabels);
        serialized.FindProperty("tabActive").objectReferenceValue = kit.Buttons.Selected;
        serialized.FindProperty("tabInactive").objectReferenceValue = kit.Buttons.Normal;
        serialized.FindProperty("tabActiveColor").colorValue = UIBuildKit.SelectedInk;
        serialized.FindProperty("tabInactiveColor").colorValue = UIBuildKit.Muted;
        serialized.FindProperty("listHeader").objectReferenceValue = listHeader;
        serialized.FindProperty("rowColor").colorValue = UIBuildKit.Ink;
        serialized.FindProperty("rowSelectedColor").colorValue = UIBuildKit.SelectedInk;
        serialized.FindProperty("listFooter").objectReferenceValue = listFooter;
        serialized.FindProperty("detailTitle").objectReferenceValue = title;
        serialized.FindProperty("detailBody").objectReferenceValue = body;
        serialized.FindProperty("bodyHeightWithSteps").floatValue = 44f;
        serialized.FindProperty("checkOn").objectReferenceValue = kit.CheckOn;
        serialized.FindProperty("checkOff").objectReferenceValue = kit.CheckOff;
        serialized.FindProperty("stepDoneColor").colorValue = UIBuildKit.Muted;
        serialized.FindProperty("stepTodoColor").colorValue = UIBuildKit.Ink;
        serialized.FindProperty("footerText").objectReferenceValue = footer;

        SerializedProperty rowList = serialized.FindProperty("rows");
        rowList.arraySize = rows.Count;
        for (int i = 0; i < rows.Count; i++)
        {
            SerializedProperty element = rowList.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("root").objectReferenceValue = rows[i].root;
            element.FindPropertyRelative("highlight").objectReferenceValue = rows[i].highlight;
            element.FindPropertyRelative("label").objectReferenceValue = rows[i].label;
        }

        SerializedProperty stepList = serialized.FindProperty("steps");
        stepList.arraySize = steps.Count;
        for (int i = 0; i < steps.Count; i++)
        {
            SerializedProperty element = stepList.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("root").objectReferenceValue = steps[i].root;
            element.FindPropertyRelative("box").objectReferenceValue = steps[i].box;
            element.FindPropertyRelative("label").objectReferenceValue = steps[i].label;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();

        root.gameObject.SetActive(false);
        return view;
    }

    // A paper page inside the cover, 138 x 146.
    static RectTransform Page(RectTransform book, UIBuildKit.Kit kit, string name, float x)
    {
        RectTransform page = UIBuildKit.CreateChild(name, book);
        UIBuildKit.PlaceTopLeft(page, new Vector2(x, -5f), new Vector2(140f, 146f));
        UIBuildKit.AddSliced(page, kit.Card);
        return page;
    }

    static void SetList<T>(SerializedProperty list, List<T> values) where T : Object
    {
        list.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    static TextMeshProUGUI AddText(string name, RectTransform parent, Vector2 position, Vector2 size,
        float fontSize, Color color, TextWrappingModes wrapping, TextOverflowModes overflow)
    {
        RectTransform rect = CreateChild(name, parent);
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset font = fontSize >= 11f ? DialogueFontAssets.Name : DialogueFontAssets.Body;
        if (font != null)
            text.font = font;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.textWrappingMode = wrapping;
        text.overflowMode = overflow;
        text.raycastTarget = false;
        return text;
    }

    static Sprite LoadSprite(string path)
    {
        if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path)))
            return null;

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static RectTransform CreateChild(string name, Transform parent)
    {
        var child = new GameObject(name, typeof(RectTransform));
        child.transform.SetParent(parent, false);
        return (RectTransform)child.transform;
    }
}
