using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Shared helpers for the editor scripts that build UI: canvases on the 320x180 pixel grid,
/// the Moonpetal UI kit (wooden panels, paper cards, night tags, title ribbons, buttons with a
/// moonpetal cursor, key caps), texts in the game font, folders and prefabs.
/// Style: wood frame + cream paper for menus, dark night tags for things drawn over the world,
/// lavender for whatever is selected.
/// </summary>
public static class UIBuildKit
{
    public const string PanelPath = PixelUIImporter.CommonFolder + "/ui_panel_9slice.png";
    public const string FramePath = DialogueFrameImporter.ArtFolder + "/dialog_frame_9slice.png";
    public const string OrnamentPath = DialogueFrameImporter.ArtFolder + "/dialog_ornament_top.png";
    public const string ArrowPath = DialogueFrameImporter.ArtFolder + "/dialog_continue_arrow.png";

    public static readonly Vector2 ReferenceResolution = new Vector2(320f, 180f);
    /// <summary>Text on paper.</summary>
    public static readonly Color Ink = new Color32(0x4A, 0x2E, 0x28, 0xFF);
    /// <summary>Headings on paper.</summary>
    public static readonly Color Accent = new Color32(0x4A, 0x43, 0x5F, 0xFF);
    /// <summary>Hints and secondary text on paper.</summary>
    public static readonly Color Muted = new Color32(0x96, 0x7C, 0x68, 0xFF);
    /// <summary>Text on a selected (lavender) button.</summary>
    public static readonly Color SelectedInk = new Color32(0x2A, 0x25, 0x3B, 0xFF);
    /// <summary>Light text on night tags and ribbons.</summary>
    public static readonly Color Cream = new Color32(0xFA, 0xF5, 0xDA, 0xFF);
    public static readonly Color Moon = new Color32(0xE7, 0xCE, 0xFA, 0xFF);
    public static readonly Color MoonDim = new Color32(0xC0, 0xAB, 0xDB, 0xFF);
    public static readonly Color MoonFaint = new Color32(0x8E, 0x82, 0xA9, 0xFF);
    public static readonly Color Night = new Color32(0x1D, 0x1A, 0x27, 0xFF);

    /// <summary>The sprites of the UI kit.</summary>
    public class Kit
    {
        public Sprite Panel, Card, Tag, Ribbon, Key, Slot, Cursor, Petal, Petal16, Divider, Pointer;
        public Sprite CheckOn, CheckOff, PipOn, PipOff, ArrowSmall, Book, DialogueFrame, ContinueArrow;
        public ButtonSprites Buttons;

        public static Kit Load(out string missing)
        {
            var list = new System.Collections.Generic.List<string>();
            Sprite Get(string path)
            {
                Sprite sprite = LoadSprite(path);
                if (sprite == null)
                    list.Add(path);
                return sprite;
            }
            string c = PixelUIImporter.CommonFolder + "/";
            var kit = new Kit
            {
                Panel = Get(PanelPath),
                Card = Get(c + "ui_card_9slice.png"),
                Tag = Get(c + "ui_tag_9slice.png"),
                Ribbon = Get(c + "ui_ribbon_9slice.png"),
                Key = Get(c + "ui_key_9slice.png"),
                Slot = Get(c + "ui_slot.png"),
                Cursor = Get(c + "ui_slot_cursor.png"),
                Petal = Get(c + "ui_petal.png"),
                Petal16 = Get(c + "ui_petal_16.png"),
                Divider = Get(c + "ui_divider.png"),
                Pointer = Get(c + "ui_pointer.png"),
                CheckOn = Get(c + "ui_check_on.png"),
                CheckOff = Get(c + "ui_check_off.png"),
                PipOn = Get(c + "ui_pip_on.png"),
                PipOff = Get(c + "ui_pip_off.png"),
                ArrowSmall = Get(c + "ui_arrow_small.png"),
                Book = Get(c + "ui_book_9slice.png"),
                DialogueFrame = Get(FramePath),
                ContinueArrow = Get(ArrowPath),
                Buttons = ButtonSprites.Load(),
            };
            if (!kit.Buttons.IsComplete)
                list.Add(c + "ui_button_*.png");
            missing = string.Join("\n", list);
            return kit;
        }
    }

    public struct ButtonSprites
    {
        public Sprite Normal;
        public Sprite Selected;
        public Sprite Pressed;
        public Sprite Disabled;

        public bool IsComplete => Normal != null && Selected != null && Pressed != null && Disabled != null;

        public static ButtonSprites Load()
        {
            return new ButtonSprites
            {
                Normal = LoadSprite(PixelUIImporter.CommonFolder + "/ui_button_normal.png"),
                Selected = LoadSprite(PixelUIImporter.CommonFolder + "/ui_button_selected.png"),
                Pressed = LoadSprite(PixelUIImporter.CommonFolder + "/ui_button_pressed.png"),
                Disabled = LoadSprite(PixelUIImporter.CommonFolder + "/ui_button_disabled.png"),
            };
        }
    }

    /// <summary>Loads a sprite after re-importing it, so the pixel import settings are applied. Null if missing.</summary>
    public static Sprite LoadSprite(string path)
    {
        if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets)))
            return null;

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    /// <summary>A screen-space canvas where 1 sprite pixel = 1 unit on a 320x180 reference screen.</summary>
    public static Canvas CreateCanvas(string name, int sortingOrder, string undoName)
    {
        var canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasObject, undoName);

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        canvas.sortingOrder = sortingOrder;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceResolution;
        // Expand: the whole 320x180 layout always fits on screen, whatever the aspect ratio.
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 1f;
        return canvas;
    }

    public static RectTransform CreateChild(string name, Transform parent)
    {
        var child = new GameObject(name, typeof(RectTransform));
        child.transform.SetParent(parent, false);
        return (RectTransform)child.transform;
    }

    /// <summary>Anchors and pivots the rect at its parent's top-left corner (y goes negative downwards).</summary>
    public static void PlaceTopLeft(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    public static void PlaceCentered(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static Image AddImage(RectTransform rect, Sprite sprite, Image.Type type = Image.Type.Simple)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = type;
        image.pixelsPerUnitMultiplier = 1f;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>A 9-slice frame whose edges and centre repeat (wood grain stays the same size).</summary>
    public static Image AddFrame(RectTransform rect, Sprite sprite) => AddImage(rect, sprite, Image.Type.Tiled);

    /// <summary>A 9-slice sprite stretched to the rect (buttons, cards, tags, ribbons).</summary>
    public static Image AddSliced(RectTransform rect, Sprite sprite) => AddImage(rect, sprite, Image.Type.Sliced);

    /// <summary>An image at the sprite's own pixel size, top-left at the given position.</summary>
    public static Image AddIcon(RectTransform parent, string name, Sprite sprite, Vector2 position)
    {
        RectTransform rect = CreateChild(name, parent);
        Vector2 size = sprite != null ? sprite.rect.size : new Vector2(8f, 8f);
        PlaceTopLeft(rect, position, size);
        return AddImage(rect, sprite);
    }

    /// <summary>A full-screen dark overlay behind a menu.</summary>
    public static Image AddDim(RectTransform parent, float alpha)
    {
        RectTransform dim = CreateChild("Dim", parent);
        Stretch(dim);
        Image image = AddImage(dim, null);
        image.color = new Color(0.08f, 0.06f, 0.13f, alpha);
        image.raycastTarget = true; // stops clicks reaching anything behind the menu
        return image;
    }

    /// <summary>Text in the game font (Be Vietnam Pro): bold uses the name font, regular the body font.</summary>
    public static TextMeshProUGUI AddText(RectTransform rect, string text, float size, Color color, bool bold,
        TextAlignmentOptions alignment = TextAlignmentOptions.TopLeft, bool wrap = false)
    {
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset font = bold ? DialogueFontAssets.Name : DialogueFontAssets.Body;
        if (font != null)
            label.font = font;
        else if (bold)
            label.fontStyle = FontStyles.Bold;

        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        label.raycastTarget = false;
        return label;
    }

    /// <summary>A text box at a top-left position (size is the box, text may wrap inside it).</summary>
    public static TextMeshProUGUI AddTextAt(RectTransform parent, string name, Vector2 position, Vector2 size, string text,
        float fontSize, Color color, bool bold, TextAlignmentOptions alignment = TextAlignmentOptions.TopLeft, bool wrap = false)
    {
        RectTransform rect = CreateChild(name, parent);
        PlaceTopLeft(rect, position, size);
        return AddText(rect, text, fontSize, color, bold, alignment, wrap);
    }

    /// <summary>
    /// A copy of the font's material with a dark outline and a soft drop shadow, for text drawn
    /// straight over pictures (the title screen). Saved once next to the font.
    /// </summary>
    public static Material OutlinedMaterial(bool bold, float outline = 0.32f)
    {
        TMP_FontAsset font = bold ? DialogueFontAssets.Name : DialogueFontAssets.Body;
        if (font == null)
            return null;

        string path = $"{DialogueFontAssets.FontFolder}/{font.name} Outline.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(font.material) { name = font.name + " Outline" };
            AssetDatabase.CreateAsset(material, path);
        }

        material.EnableKeyword(ShaderUtilities.Keyword_Outline);
        material.SetFloat(ShaderUtilities.ID_OutlineWidth, outline);
        material.SetColor(ShaderUtilities.ID_OutlineColor, Night);
        material.EnableKeyword(ShaderUtilities.Keyword_Underlay);
        material.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(Night.r, Night.g, Night.b, 0.9f));
        material.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.9f);
        material.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.9f);
        material.SetFloat(ShaderUtilities.ID_UnderlayDilate, outline * 2f);
        EditorUtility.SetDirty(material);
        return material;
    }

    /// <summary>A title ribbon centred at the top edge of a panel (half above it), with a cream title.</summary>
    public static RectTransform AddRibbon(RectTransform panel, Kit kit, string title, float width)
    {
        RectTransform ribbon = CreateChild("Ribbon", panel);
        ribbon.anchorMin = ribbon.anchorMax = new Vector2(0.5f, 1f);
        ribbon.pivot = new Vector2(0.5f, 1f);
        ribbon.anchoredPosition = new Vector2(0f, 7f);
        ribbon.sizeDelta = new Vector2(width, 14f);
        AddSliced(ribbon, kit.Ribbon);

        RectTransform label = CreateChild("Title", ribbon);
        Stretch(label);
        label.offsetMin = new Vector2(0f, 3f);
        AddText(label, title, 8f, Cream, true, TextAlignmentOptions.Center);
        return ribbon;
    }

    /// <summary>A key cap with its key and a short label after it, e.g. [I] đóng túi. Returns the x after the label.</summary>
    public static float AddKeyHint(RectTransform parent, Kit kit, Vector2 position, string key, string label, Color labelColor)
    {
        float keyWidth = Mathf.Max(11f, 5f + key.Length * 5f);
        RectTransform cap = CreateChild($"Key {key}", parent);
        PlaceTopLeft(cap, position, new Vector2(keyWidth, 12f));
        AddSliced(cap, kit.Key);
        RectTransform letter = CreateChild("Letter", cap);
        Stretch(letter);
        letter.offsetMin = new Vector2(0f, 2f);
        AddText(letter, key, 5.5f, Ink, true, TextAlignmentOptions.Center);

        TextMeshProUGUI text = AddTextAt(parent, $"Hint {key}", new Vector2(position.x + keyWidth + 3f, position.y - 1f),
            new Vector2(80f, 12f), label, 6.5f, labelColor, false);
        return position.x + keyWidth + 3f + text.GetPreferredValues().x + 8f;
    }

    /// <summary>
    /// A wooden-kit button with a centred label. Selected turns lavender and shows the moonpetal
    /// cursor on its left; pressed sinks by a pixel.
    /// </summary>
    public static Button CreateButton(RectTransform parent, string name, string label, Vector2 position, Vector2 size,
        ButtonSprites sprites, Sprite petal = null)
    {
        RectTransform rect = CreateChild(name, parent);
        PlaceTopLeft(rect, position, size);

        Image image = AddImage(rect, sprites.Normal, Image.Type.Sliced);
        image.raycastTarget = true;

        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.SpriteSwap;
        SpriteState state = button.spriteState;
        state.highlightedSprite = sprites.Selected;
        state.selectedSprite = sprites.Selected;
        state.pressedSprite = sprites.Pressed;
        state.disabledSprite = sprites.Disabled;
        button.spriteState = state;
        button.navigation = new Navigation { mode = Navigation.Mode.Vertical };
        rect.gameObject.AddComponent<UISelectOnHover>();

        RectTransform labelRect = CreateChild("Label", rect);
        Stretch(labelRect);
        labelRect.offsetMin = new Vector2(0f, 2f); // keep the text above the button's bottom shading
        TextMeshProUGUI text = AddText(labelRect, label, 7.5f, Ink, false, TextAlignmentOptions.Center);

        GameObject marker = null;
        if (petal != null)
        {
            Image cursor = AddIcon(rect, "Petal", petal, new Vector2(4f, -Mathf.Floor((size.y - 2f - petal.rect.height) / 2f)));
            marker = cursor.gameObject;
            marker.SetActive(false);
        }

        AddSelectionMarker(rect.gameObject, marker, text, Ink, SelectedInk, Muted, 0f);
        return button;
    }

    /// <summary>
    /// A menu entry that is only text (for the title screen): a moonpetal appears on its left and
    /// the text slides right and brightens when it is selected.
    /// </summary>
    public static Button CreateTextEntry(RectTransform parent, string name, string label, Vector2 position, Vector2 size,
        Sprite petal, Material outlined)
    {
        RectTransform rect = CreateChild(name, parent);
        PlaceTopLeft(rect, position, size);
        Image hit = AddImage(rect, null);
        hit.color = new Color(1f, 1f, 1f, 0f);
        hit.raycastTarget = true;

        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = hit;
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.Vertical };
        rect.gameObject.AddComponent<UISelectOnHover>();

        Image cursor = AddIcon(rect, "Petal", petal, new Vector2(0f, -Mathf.Floor((size.y - petal.rect.height) / 2f)));
        cursor.gameObject.SetActive(false);

        RectTransform labelRect = CreateChild("Label", rect);
        PlaceTopLeft(labelRect, new Vector2(12f, 0f), new Vector2(size.x - 12f, size.y));
        TextMeshProUGUI text = AddText(labelRect, label, 8.5f, MoonDim, true, TextAlignmentOptions.Left);
        if (outlined != null)
            text.fontSharedMaterial = outlined;

        AddSelectionMarker(rect.gameObject, cursor.gameObject, text, MoonDim, Cream, MoonFaint, 2f);
        return button;
    }

    public static SelectionMarker AddSelectionMarker(GameObject target, GameObject marker, TMP_Text label,
        Color normal, Color selected, Color disabled, float offset)
    {
        var component = target.AddComponent<SelectionMarker>();
        var serialized = new SerializedObject(component);
        serialized.FindProperty("marker").objectReferenceValue = marker;
        serialized.FindProperty("label").objectReferenceValue = label;
        serialized.FindProperty("normalColor").colorValue = normal;
        serialized.FindProperty("selectedColor").colorValue = selected;
        serialized.FindProperty("disabledColor").colorValue = disabled;
        serialized.FindProperty("selectedOffset").floatValue = offset;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return component;
    }

    /// <summary>Adds an EventSystem using the Input System if the scene has none (needed for buttons).</summary>
    public static void EnsureEventSystem(string undoName)
    {
        if (Object.FindAnyObjectByType<EventSystem>(FindObjectsInactive.Include) != null)
            return;

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        Undo.RegisterCreatedObjectUndo(eventSystem, undoName);
    }

    public static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
            return;

        string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
    }

    /// <summary>Saves the object as a prefab (overwriting the old one) and links the scene object to it.</summary>
    public static void SaveAsPrefab(GameObject root, string path)
    {
        EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
        PrefabUtility.SaveAsPrefabAssetAndConnect(root, path, InteractionMode.UserAction);
    }

    public static void SetReference(Object target, string property, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
