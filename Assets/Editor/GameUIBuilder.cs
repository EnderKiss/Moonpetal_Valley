using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the in-game UI in the open scene and saves it as Assets/Prefabs/UI/GameUI.prefab:
/// the interaction prompt, the notice feed (toasts), the bag (I), the pause menu (Esc) and the options screen.
/// It also adds an EventSystem if needed, gives items their icons, and turns the old English
/// interaction prompts in the scene into Vietnamese. If the scene already has the game UI it is replaced.
/// Menu: Moonpetal > UI > Build Game UI In Scene
/// </summary>
public static class GameUIBuilder
{
    const string PrefabPath = "Assets/Prefabs/UI/GameUI.prefab";
    const string UndoName = "Build Game UI";
    const int SlotColumns = 6;
    const int SlotRows = 3;
    const float SlotPitch = 22f;

    [MenuItem("Moonpetal/UI/Build Game UI In Scene")]
    static void Build()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("Game UI",
                "TextMeshPro resources are not imported yet.\n\nRun Window > TextMeshPro > Import TMP Essential Resources, then use this menu again.",
                "OK");
            return;
        }

        UIBuildKit.Kit kit = UIBuildKit.Kit.Load(out string missing);
        if (!string.IsNullOrEmpty(missing))
        {
            EditorUtility.DisplayDialog("Game UI", $"Some UI sprites are missing:\n{missing}", "OK");
            return;
        }

        GameObject existing = FindExistingRoot();
        if (existing != null)
        {
            bool replace = EditorUtility.DisplayDialog("Game UI",
                $"This scene already has the game UI ('{existing.name}'). Replace it?", "Replace", "Cancel");
            if (!replace)
                return;

            Undo.DestroyObjectImmediate(existing);
        }

        Canvas canvas = UIBuildKit.CreateCanvas("GameUICanvas", 120, UndoName);
        RectTransform root = (RectTransform)canvas.transform;

        BuildPrompt(root, kit);
        BuildToasts(root, kit);
        BuildInventory(root, kit);
        SettingsMenu settings = SettingsUIBuilder.Build(root, kit);
        BuildPause(root, kit, settings);
        // The options screen opens from the pause menu, so it is drawn above it.
        settings.transform.SetAsLastSibling();

        // Notices are drawn last so they stay visible above the bag and pause menu.
        root.Find("Toasts").SetAsLastSibling();

        UIBuildKit.EnsureEventSystem(UndoName);
        UIBuildKit.SaveAsPrefab(canvas.gameObject, PrefabPath);

        int icons = ItemIconAssigner.AssignMissingIcons();
        int prompts = TranslateScenePrompts();

        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        Selection.activeGameObject = canvas.gameObject;
        Debug.Log($"[UI] Built the game UI and saved {PrefabPath}. Item icons assigned: {icons}. Prompts translated: {prompts}.");
    }

    static GameObject FindExistingRoot()
    {
        Component found = Object.FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include);
        if (found == null) found = Object.FindAnyObjectByType<InventoryMenu>(FindObjectsInactive.Include);
        if (found == null) found = Object.FindAnyObjectByType<ToastFeed>(FindObjectsInactive.Include);
        if (found == null) found = Object.FindAnyObjectByType<InteractionPrompt>(FindObjectsInactive.Include);
        return found != null ? found.gameObject : null;
    }

    // ---------- interaction prompt ----------

    // A night tag with a key cap and the action, and a little pointer under it towards the object.
    static void BuildPrompt(RectTransform canvas, UIBuildKit.Kit kit)
    {
        RectTransform prompt = UIBuildKit.CreateChild("Prompt", canvas);
        prompt.anchorMin = prompt.anchorMax = new Vector2(0.5f, 0.5f);
        prompt.pivot = new Vector2(0.5f, 0f);
        UIBuildKit.AddSliced(prompt, kit.Tag);
        AddRow(prompt, new RectOffset(2, 6, 1, 1), 4);

        RectTransform key = UIBuildKit.CreateChild("Key", prompt);
        UIBuildKit.AddSliced(key, kit.Key);
        Fixed(key, 11f, 12f);
        RectTransform letter = UIBuildKit.CreateChild("Letter", key);
        UIBuildKit.Stretch(letter);
        letter.offsetMin = new Vector2(0f, 2f);
        UIBuildKit.AddText(letter, "E", 6f, UIBuildKit.Ink, true, TextAlignmentOptions.Center);

        RectTransform labelRect = UIBuildKit.CreateChild("Label", prompt);
        TextMeshProUGUI label = UIBuildKit.AddText(labelRect, "Nói chuyện", 6.5f, UIBuildKit.Cream, false, TextAlignmentOptions.Left);

        RectTransform pointer = UIBuildKit.CreateChild("Pointer", prompt);
        pointer.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        pointer.anchorMin = pointer.anchorMax = new Vector2(0.5f, 0f);
        pointer.pivot = new Vector2(0.5f, 1f);
        pointer.anchoredPosition = new Vector2(0f, 0f);
        pointer.sizeDelta = kit.Pointer.rect.size;
        UIBuildKit.AddImage(pointer, kit.Pointer);

        var component = canvas.gameObject.AddComponent<InteractionPrompt>();
        UIBuildKit.SetReference(component, "root", prompt);
        UIBuildKit.SetReference(component, "labelText", label);
        var serialized = new SerializedObject(component);
        serialized.FindProperty("gap").floatValue = 6f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        prompt.gameObject.SetActive(false);
    }

    // ---------- toasts ----------

    static void BuildToasts(RectTransform canvas, UIBuildKit.Kit kit)
    {
        RectTransform container = UIBuildKit.CreateChild("Toasts", canvas);
        container.anchorMin = container.anchorMax = new Vector2(1f, 1f);
        container.pivot = new Vector2(1f, 1f);
        container.anchoredPosition = new Vector2(-6f, -6f);
        container.sizeDelta = new Vector2(180f, 100f);
        var stack = container.gameObject.AddComponent<VerticalLayoutGroup>();
        stack.childAlignment = TextAnchor.UpperRight;
        stack.spacing = 3f;
        stack.childControlWidth = false;
        stack.childControlHeight = false;
        stack.childForceExpandWidth = false;
        stack.childForceExpandHeight = false;

        RectTransform toast = UIBuildKit.CreateChild("Toast", container);
        toast.pivot = new Vector2(1f, 1f);
        UIBuildKit.AddSliced(toast, kit.Tag);
        var group = toast.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        AddRow(toast, new RectOffset(3, 7, 1, 1), 3);

        RectTransform iconRect = UIBuildKit.CreateChild("Icon", toast);
        Image icon = UIBuildKit.AddImage(iconRect, null);
        icon.preserveAspect = true;
        Fixed(iconRect, 16f, 16f);

        RectTransform labelRect = UIBuildKit.CreateChild("Label", toast);
        TextMeshProUGUI label = UIBuildKit.AddText(labelRect, "+1 Túi hạt giống", 6.5f, UIBuildKit.Cream, true, TextAlignmentOptions.Left);

        var item = toast.gameObject.AddComponent<ToastItem>();
        UIBuildKit.SetReference(item, "group", group);
        UIBuildKit.SetReference(item, "icon", icon);
        UIBuildKit.SetReference(item, "label", label);
        UIBuildKit.SetReference(item, "fallbackIcon", kit.Petal16);
        toast.gameObject.SetActive(false);

        var feed = canvas.gameObject.AddComponent<ToastFeed>();
        var serialized = new SerializedObject(feed);
        serialized.FindProperty("template").objectReferenceValue = item;
        serialized.FindProperty("container").objectReferenceValue = container;
        SerializedProperty pages = serialized.FindProperty("pages");
        pages.arraySize = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:DiaryPageData"))
        {
            var page = AssetDatabase.LoadAssetAtPath<DiaryPageData>(AssetDatabase.GUIDToAssetPath(guid));
            pages.InsertArrayElementAtIndex(pages.arraySize);
            pages.GetArrayElementAtIndex(pages.arraySize - 1).objectReferenceValue = page;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- inventory ----------

    static void BuildInventory(RectTransform canvas, UIBuildKit.Kit kit)
    {
        RectTransform root = UIBuildKit.CreateChild("Inventory", canvas);
        UIBuildKit.Stretch(root);
        UIBuildKit.AddDim(root, 0.55f);

        RectTransform panel = UIBuildKit.CreateChild("Panel", root);
        UIBuildKit.PlaceCentered(panel, new Vector2(0f, -4f), new Vector2(288f, 152f));
        UIBuildKit.AddFrame(panel, kit.Panel);
        UIBuildKit.AddRibbon(panel, kit, "Túi đồ", 70f);

        RectTransform grid = UIBuildKit.CreateChild("Grid", panel);
        UIBuildKit.PlaceTopLeft(grid, new Vector2(12f, -16f), new Vector2(SlotColumns * SlotPitch, SlotRows * SlotPitch));

        var slots = new List<InventorySlotView>();
        for (int row = 0; row < SlotRows; row++)
        {
            for (int column = 0; column < SlotColumns; column++)
            {
                RectTransform slot = UIBuildKit.CreateChild($"Slot{row * SlotColumns + column:00}", grid);
                UIBuildKit.PlaceTopLeft(slot, new Vector2(column * SlotPitch, -row * SlotPitch), new Vector2(20f, 20f));
                UIBuildKit.AddImage(slot, kit.Slot);

                RectTransform iconRect = UIBuildKit.CreateChild("Icon", slot);
                UIBuildKit.PlaceTopLeft(iconRect, new Vector2(2f, -2f), new Vector2(16f, 16f));
                Image icon = UIBuildKit.AddImage(iconRect, null);
                icon.preserveAspect = true;
                icon.enabled = false;

                RectTransform countRect = UIBuildKit.CreateChild("Count", slot);
                UIBuildKit.PlaceTopLeft(countRect, new Vector2(4f, -10f), new Vector2(15f, 10f));
                TextMeshProUGUI count = UIBuildKit.AddText(countRect, string.Empty, 6f, UIBuildKit.Ink, true, TextAlignmentOptions.BottomRight);

                var view = slot.gameObject.AddComponent<InventorySlotView>();
                UIBuildKit.SetReference(view, "icon", icon);
                UIBuildKit.SetReference(view, "countText", count);
                slots.Add(view);
            }
        }

        RectTransform cursor = UIBuildKit.CreateChild("Cursor", grid);
        UIBuildKit.PlaceTopLeft(cursor, new Vector2(-2f, 2f), new Vector2(24f, 24f));
        UIBuildKit.AddImage(cursor, kit.Cursor);

        UIBuildKit.AddIcon(panel, "Divider", kit.Divider, new Vector2(12f, -85f));
        TextMeshProUGUI capacity = UIBuildKit.AddTextAt(panel, "Capacity", new Vector2(14f, -92f), new Vector2(128f, 10f),
            string.Empty, 6.5f, UIBuildKit.Muted, false);
        TextMeshProUGUI empty = UIBuildKit.AddTextAt(panel, "Empty", new Vector2(12f, -104f), new Vector2(130f, 12f),
            "Túi đồ còn trống.", 7f, UIBuildKit.Muted, false, TextAlignmentOptions.Center);

        // Details card on the right: big icon in a well, name, category tag, description.
        RectTransform card = UIBuildKit.CreateChild("Details", panel);
        UIBuildKit.PlaceTopLeft(card, new Vector2(156f, -14f), new Vector2(118f, 118f));
        UIBuildKit.AddSliced(card, kit.Card);

        RectTransform detailGroup = UIBuildKit.CreateChild("ItemParts", card);
        UIBuildKit.Stretch(detailGroup);
        RectTransform well = UIBuildKit.CreateChild("IconWell", detailGroup);
        UIBuildKit.PlaceTopLeft(well, new Vector2(8f, -8f), new Vector2(38f, 38f));
        UIBuildKit.AddSliced(well, kit.Slot);
        RectTransform bigIconRect = UIBuildKit.CreateChild("Icon", well);
        UIBuildKit.PlaceTopLeft(bigIconRect, new Vector2(3f, -3f), new Vector2(32f, 32f));
        Image bigIcon = UIBuildKit.AddImage(bigIconRect, null);

        RectTransform chip = UIBuildKit.CreateChild("CategoryTag", detailGroup);
        UIBuildKit.PlaceTopLeft(chip, new Vector2(52f, -34f), new Vector2(60f, 12f));
        UIBuildKit.AddSliced(chip, kit.Buttons.Selected);
        RectTransform categoryRect = UIBuildKit.CreateChild("Category", chip);
        UIBuildKit.Stretch(categoryRect);
        categoryRect.offsetMin = new Vector2(0f, 2f);
        TextMeshProUGUI category = UIBuildKit.AddText(categoryRect, string.Empty, 5.5f, UIBuildKit.SelectedInk, true, TextAlignmentOptions.Center);

        TextMeshProUGUI itemName = UIBuildKit.AddTextAt(card, "ItemName", new Vector2(52f, -8f), new Vector2(62f, 24f),
            string.Empty, 8f, UIBuildKit.Ink, true, TextAlignmentOptions.TopLeft, wrap: true);
        itemName.enableAutoSizing = true;
        itemName.fontSizeMin = 6.5f;
        itemName.fontSizeMax = 8f;
        itemName.lineSpacing = -10f;

        TextMeshProUGUI description = UIBuildKit.AddTextAt(card, "Description", new Vector2(8f, -52f), new Vector2(102f, 60f),
            string.Empty, 6.8f, UIBuildKit.Ink, false, TextAlignmentOptions.TopLeft, wrap: true);
        description.enableAutoSizing = true;
        description.fontSizeMin = 6f;
        description.fontSizeMax = 6.8f;

        float x = UIBuildKit.AddKeyHint(panel, kit, new Vector2(12f, -128f), "WASD", "chọn món", UIBuildKit.Muted);
        UIBuildKit.AddKeyHint(panel, kit, new Vector2(x, -128f), "I", "đóng túi", UIBuildKit.Muted);

        var menu = canvas.gameObject.AddComponent<InventoryMenu>();
        var serialized = new SerializedObject(menu);
        serialized.FindProperty("root").objectReferenceValue = root.gameObject;
        serialized.FindProperty("cursor").objectReferenceValue = cursor;
        serialized.FindProperty("nameText").objectReferenceValue = itemName;
        serialized.FindProperty("categoryText").objectReferenceValue = category;
        serialized.FindProperty("descriptionText").objectReferenceValue = description;
        serialized.FindProperty("emptyText").objectReferenceValue = empty;
        serialized.FindProperty("detailIcon").objectReferenceValue = bigIcon;
        serialized.FindProperty("detailGroup").objectReferenceValue = detailGroup.gameObject;
        serialized.FindProperty("capacityText").objectReferenceValue = capacity;
        SerializedProperty slotList = serialized.FindProperty("slots");
        slotList.arraySize = slots.Count;
        for (int i = 0; i < slots.Count; i++)
            slotList.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();

        root.gameObject.SetActive(false);
    }

    // ---------- pause menu ----------

    static void BuildPause(RectTransform canvas, UIBuildKit.Kit kit, SettingsMenu settings)
    {
        RectTransform root = UIBuildKit.CreateChild("Pause", canvas);
        UIBuildKit.Stretch(root);
        UIBuildKit.AddDim(root, 0.55f);

        RectTransform panel = UIBuildKit.CreateChild("Panel", root);
        UIBuildKit.PlaceCentered(panel, new Vector2(0f, -4f), new Vector2(128f, 124f));
        UIBuildKit.AddFrame(panel, kit.Panel);
        UIBuildKit.AddRibbon(panel, kit, "Tạm dừng", 76f);

        string[] labels = { "Tiếp tục", "Lưu game", "Cài đặt", "Về màn hình chính", "Thoát game" };
        var buttons = new Button[labels.Length];
        for (int i = 0; i < labels.Length; i++)
            buttons[i] = UIBuildKit.CreateButton(panel, $"Button{i}", labels[i], new Vector2(14f, -14f - i * 20f),
                new Vector2(100f, 17f), kit.Buttons, kit.Petal);

        var menu = canvas.gameObject.AddComponent<PauseMenu>();
        var serialized = new SerializedObject(menu);
        serialized.FindProperty("root").objectReferenceValue = root.gameObject;
        serialized.FindProperty("panel").objectReferenceValue = panel.gameObject;
        serialized.FindProperty("settings").objectReferenceValue = settings;
        serialized.FindProperty("resumeButton").objectReferenceValue = buttons[0];
        serialized.FindProperty("saveButton").objectReferenceValue = buttons[1];
        serialized.FindProperty("settingsButton").objectReferenceValue = buttons[2];
        serialized.FindProperty("mainMenuButton").objectReferenceValue = buttons[3];
        serialized.FindProperty("quitButton").objectReferenceValue = buttons[4];
        serialized.ApplyModifiedPropertiesWithoutUndo();

        root.gameObject.SetActive(false);
    }

    // ---------- helpers ----------

    static void AddRow(RectTransform rect, RectOffset padding, float spacing)
    {
        var row = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.padding = padding;
        row.spacing = spacing;
        row.childAlignment = TextAnchor.MiddleLeft;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = false;

        var fitter = rect.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    static void Fixed(RectTransform rect, float width, float height)
    {
        var element = rect.gameObject.AddComponent<LayoutElement>();
        element.minWidth = element.preferredWidth = width;
        element.minHeight = element.preferredHeight = height;
    }

    /// <summary>Turns the old English default prompts in the open scene into Vietnamese.</summary>
    static int TranslateScenePrompts()
    {
        var translations = new Dictionary<string, string>
        {
            { "Talk", "Nói chuyện" },
            { "Save game", "Lưu game" },
            { "Interact", "Tương tác" },
        };

        int changed = 0;
        foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (!(behaviour is IInteractable))
                continue;

            var serialized = new SerializedObject(behaviour);
            SerializedProperty prompt = serialized.FindProperty("prompt");
            if (prompt == null || prompt.propertyType != SerializedPropertyType.String)
                continue;

            if (translations.TryGetValue(prompt.stringValue, out string vietnamese))
            {
                prompt.stringValue = vietnamese;
                serialized.ApplyModifiedProperties();
                changed++;
            }
        }

        return changed;
    }
}
