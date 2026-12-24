using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the options screen (SettingsMenu) inside a canvas: a wooden panel with a "Cài đặt"
/// ribbon, three volume rows with ten pips each, a full-screen row and a back button.
/// Used by the title screen and the in-game UI builders.
/// </summary>
public static class SettingsUIBuilder
{
    const float RowPitch = 18f;

    public static SettingsMenu Build(RectTransform canvas, UIBuildKit.Kit kit)
    {
        RectTransform holder = UIBuildKit.CreateChild("Settings", canvas);
        UIBuildKit.Stretch(holder);

        RectTransform root = UIBuildKit.CreateChild("Root", holder);
        UIBuildKit.Stretch(root);
        UIBuildKit.AddDim(root, 0.55f);

        RectTransform panel = UIBuildKit.CreateChild("Panel", root);
        UIBuildKit.PlaceCentered(panel, new Vector2(0f, -4f), new Vector2(184f, 128f));
        UIBuildKit.AddFrame(panel, kit.Panel);
        UIBuildKit.AddRibbon(panel, kit, "Cài đặt", 74f);

        OptionStepper master = VolumeRow(panel, kit, 0, "Âm lượng chung");
        OptionStepper sfx = VolumeRow(panel, kit, 1, "Hiệu ứng");
        OptionStepper ambience = VolumeRow(panel, kit, 2, "Âm nền");
        OptionStepper fullscreen = WordRow(panel, kit, 3, "Toàn màn hình", new[] { "Tắt", "Bật" });

        Button back = UIBuildKit.CreateButton(panel, "Back", "Quay lại", new Vector2(42f, -92f), new Vector2(100f, 17f),
            kit.Buttons, kit.Petal);

        UIBuildKit.AddTextAt(panel, "Hint", new Vector2(0f, -112f), new Vector2(184f, 10f),
            "A/D: chỉnh   Esc: quay lại", 6f, UIBuildKit.Muted, false, TextAlignmentOptions.Top);

        var menu = holder.gameObject.AddComponent<SettingsMenu>();
        var serialized = new SerializedObject(menu);
        serialized.FindProperty("root").objectReferenceValue = root.gameObject;
        serialized.FindProperty("masterVolume").objectReferenceValue = master;
        serialized.FindProperty("sfxVolume").objectReferenceValue = sfx;
        serialized.FindProperty("ambienceVolume").objectReferenceValue = ambience;
        serialized.FindProperty("fullscreen").objectReferenceValue = fullscreen;
        serialized.FindProperty("backButton").objectReferenceValue = back;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        root.gameObject.SetActive(false);
        return menu;
    }

    static RectTransform Row(RectTransform panel, UIBuildKit.Kit kit, int index, string label, out TextMeshProUGUI text, out GameObject highlight)
    {
        RectTransform row = UIBuildKit.CreateChild($"Row {label}", panel);
        UIBuildKit.PlaceTopLeft(row, new Vector2(10f, -16f - index * RowPitch), new Vector2(164f, 15f));
        Image hit = UIBuildKit.AddImage(row, null);
        hit.color = new Color(1f, 1f, 1f, 0f);
        hit.raycastTarget = true;

        RectTransform bar = UIBuildKit.CreateChild("Highlight", row);
        UIBuildKit.Stretch(bar);
        UIBuildKit.AddSliced(bar, kit.Buttons.Selected);
        UIBuildKit.AddIcon(bar, "Petal", kit.Petal, new Vector2(3f, -3f));
        highlight = bar.gameObject;
        highlight.SetActive(false);

        text = UIBuildKit.AddTextAt(row, "Label", new Vector2(15f, 0f), new Vector2(80f, 15f), label, 7f,
            UIBuildKit.Ink, false, TextAlignmentOptions.Left);
        return row;
    }

    static OptionStepper Stepper(RectTransform row, UIBuildKit.Kit kit, TextMeshProUGUI text, GameObject highlight)
    {
        // Arrows either side of the value: the left one is the right one mirrored.
        Image left = UIBuildKit.AddIcon(row, "ArrowLeft", kit.ArrowSmall, new Vector2(101f, -4f));
        left.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        UIBuildKit.AddIcon(row, "ArrowRight", kit.ArrowSmall, new Vector2(157f, -4f));

        var stepper = row.gameObject.AddComponent<OptionStepper>();
        stepper.transition = Selectable.Transition.None;
        stepper.navigation = new Navigation { mode = Navigation.Mode.Vertical };
        row.gameObject.AddComponent<UISelectOnHover>();
        UIBuildKit.AddSelectionMarker(row.gameObject, highlight, text, UIBuildKit.Ink, UIBuildKit.SelectedInk, UIBuildKit.Muted, 0f);
        return stepper;
    }

    static OptionStepper VolumeRow(RectTransform panel, UIBuildKit.Kit kit, int index, string label)
    {
        RectTransform row = Row(panel, kit, index, label, out TextMeshProUGUI text, out GameObject highlight);
        OptionStepper stepper = Stepper(row, kit, text, highlight);

        var pips = new List<Image>();
        // Ten 5 px pips side by side make a segmented bar from x = 104 to 154.
        for (int i = 0; i < 10; i++)
            pips.Add(UIBuildKit.AddIcon(row, $"Pip{i}", kit.PipOn, new Vector2(104f + i * 5f, -4f)));

        var serialized = new SerializedObject(stepper);
        serialized.FindProperty("minValue").intValue = 0;
        serialized.FindProperty("maxValue").intValue = 10;
        serialized.FindProperty("value").intValue = 10;
        serialized.FindProperty("pipOn").objectReferenceValue = kit.PipOn;
        serialized.FindProperty("pipOff").objectReferenceValue = kit.PipOff;
        SerializedProperty list = serialized.FindProperty("pips");
        list.arraySize = pips.Count;
        for (int i = 0; i < pips.Count; i++)
            list.GetArrayElementAtIndex(i).objectReferenceValue = pips[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return stepper;
    }

    static OptionStepper WordRow(RectTransform panel, UIBuildKit.Kit kit, int index, string label, string[] words)
    {
        RectTransform row = Row(panel, kit, index, label, out TextMeshProUGUI text, out GameObject highlight);
        OptionStepper stepper = Stepper(row, kit, text, highlight);

        TextMeshProUGUI value = UIBuildKit.AddTextAt(row, "Value", new Vector2(104f, 0f), new Vector2(50f, 15f), words[words.Length - 1],
            7f, UIBuildKit.Ink, true, TextAlignmentOptions.Center);

        var serialized = new SerializedObject(stepper);
        serialized.FindProperty("minValue").intValue = 0;
        serialized.FindProperty("maxValue").intValue = words.Length - 1;
        serialized.FindProperty("value").intValue = words.Length - 1;
        serialized.FindProperty("valueText").objectReferenceValue = value;
        SerializedProperty labels = serialized.FindProperty("valueLabels");
        labels.arraySize = words.Length;
        for (int i = 0; i < words.Length; i++)
            labels.GetArrayElementAtIndex(i).stringValue = words[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return stepper;
    }
}
