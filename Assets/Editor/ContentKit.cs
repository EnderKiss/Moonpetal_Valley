using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Shared helpers for writing story content in code: items, villagers, notebook pages, quests and
/// dialogue with variants. Assets are created once and rewritten on every run (GUIDs stay the same),
/// so texts can be edited in the content scripts and rebuilt. Used by RiverContent, ForestContent
/// and EndingContent.
/// </summary>
public static class ContentKit
{
    public const string ItemFolder = "Assets/Data/Items";
    public const string NpcFolder = "Assets/Data/NPCs";
    public const string DiaryFolder = "Assets/Data/Diary";
    public const string QuestFolder = "Assets/Data/Quests";
    public const string WenPortraitsPath = "Assets/Data/Characters/Elowen_Portraits.asset";

    /// <summary>One dialogue variant: when it is chosen, what it changes and its lines.</summary>
    public class V
    {
        public string Note = "";
        public List<string> Req = new List<string>();
        public List<string> Forbid = new List<string>();
        public List<(ItemData item, int amount)> Items = new List<(ItemData, int)>();
        public List<string> Set = new List<string>();
        public List<(ItemData item, int amount)> Take = new List<(ItemData, int)>();
        public List<(ItemData item, int amount)> Give = new List<(ItemData, int)>();
        public List<L> Lines = new List<L>();
        /// <summary>Answers Elowen can pick after the last line (at most three fit the box). Empty for a normal dialogue.</summary>
        public List<Ch> Choices = new List<Ch>();
    }

    /// <summary>One answer: its label in the list, the lines that follow it and the flags it sets.</summary>
    public class Ch
    {
        public string Label;
        public List<string> Set = new List<string>();
        public List<L> Lines = new List<L>();
    }

    /// <summary>One line: Elowen (with a portrait), a named speaker, or narration.</summary>
    public class L
    {
        public bool IsWen;
        public string Speaker;
        public PortraitExpression Expression;
        public string Text;
    }

    public static L W(PortraitExpression e, string t) => new L { IsWen = true, Expression = e, Text = t };
    public static L S(string speaker, string t) => new L { Speaker = speaker, Text = t };
    public static L N(string t) => new L { Speaker = "", Text = $"<i>{t}</i>" };

    public class StepSpec
    {
        public string Description, Flag;
        public QuestStepKind Kind;
        public ItemData Item;
        public int Amount;

        public StepSpec(string description, QuestStepKind kind, string flag, ItemData item = null, int amount = 1)
        {
            Description = description; Kind = kind; Flag = flag; Item = item; Amount = amount;
        }
    }

    public static PortraitSet LoadWen() => AssetDatabase.LoadAssetAtPath<PortraitSet>(WenPortraitsPath);

    public static DialogueData Dialogue(string folder, string name, PortraitSet wen, params V[] variants)
    {
        return GetOrCreate<DialogueData>(folder, "Dialogue_" + name, so =>
        {
            SerializedProperty list = so.FindProperty("variants");
            list.arraySize = variants.Length;
            for (int i = 0; i < variants.Length; i++)
            {
                V v = variants[i];
                SerializedProperty p = list.GetArrayElementAtIndex(i);
                p.FindPropertyRelative("note").stringValue = v.Note;
                SetStrings(p.FindPropertyRelative("requiredFlags"), v.Req);
                SetStrings(p.FindPropertyRelative("forbiddenFlags"), v.Forbid);
                SetStrings(p.FindPropertyRelative("flagsToSet"), v.Set);
                SetItems(p.FindPropertyRelative("requiredItems"), v.Items);
                SetItems(p.FindPropertyRelative("itemsToTake"), v.Take);
                SetItems(p.FindPropertyRelative("itemsToGive"), v.Give);

                SetLines(p.FindPropertyRelative("lines"), v.Lines, wen);

                p.FindPropertyRelative("chooser").objectReferenceValue = v.Choices.Count > 0 ? wen : null;
                SerializedProperty choices = p.FindPropertyRelative("choices");
                choices.arraySize = v.Choices.Count;
                for (int j = 0; j < v.Choices.Count; j++)
                {
                    SerializedProperty c = choices.GetArrayElementAtIndex(j);
                    c.FindPropertyRelative("label").stringValue = v.Choices[j].Label;
                    SetStrings(c.FindPropertyRelative("flagsToSet"), v.Choices[j].Set);
                    SetLines(c.FindPropertyRelative("lines"), v.Choices[j].Lines, wen);
                }
            }
        });
    }

    static void SetLines(SerializedProperty lines, List<L> source, PortraitSet wen)
    {
        lines.arraySize = source.Count;
        for (int j = 0; j < source.Count; j++)
        {
            L line = source[j];
            SerializedProperty e = lines.GetArrayElementAtIndex(j);
            bool portrait = line.IsWen && wen != null;
            e.FindPropertyRelative("speaker").objectReferenceValue = portrait ? wen : null;
            e.FindPropertyRelative("speakerName").stringValue = line.IsWen ? (portrait ? "" : "Elowen") : line.Speaker;
            e.FindPropertyRelative("expression").enumValueIndex = (int)line.Expression;
            e.FindPropertyRelative("text").stringValue = line.Text;
        }
    }

    public static ItemData Item(string asset, string displayName, string description, ItemCategory category)
    {
        var icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{PixelUIImporter.ItemFolder}/{asset}.png");
        return GetOrCreate<ItemData>(ItemFolder, asset, so =>
        {
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("description").stringValue = description;
            so.FindProperty("category").enumValueIndex = (int)category;
            if (icon != null)
                so.FindProperty("icon").objectReferenceValue = icon;
        });
    }

    public static NPCData Npc(string asset, string displayName, string area)
    {
        return GetOrCreate<NPCData>(NpcFolder, asset, so =>
        {
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("area").stringValue = area;
        });
    }

    public static DiaryPageData Page(string asset, string title, string body, string foundAt)
    {
        return GetOrCreate<DiaryPageData>(DiaryFolder, asset, so =>
        {
            so.FindProperty("title").stringValue = title;
            so.FindProperty("body").stringValue = body;
            so.FindProperty("foundAt").stringValue = foundAt;
        });
    }

    public static QuestData Quest(string asset, string id, string title, string summary, string startFlag, params StepSpec[] steps)
    {
        return GetOrCreate<QuestData>(QuestFolder, asset, so =>
        {
            if (string.IsNullOrEmpty(so.FindProperty("id").stringValue))
                so.FindProperty("id").stringValue = id;
            so.FindProperty("title").stringValue = title;
            so.FindProperty("summary").stringValue = summary;
            so.FindProperty("startFlag").stringValue = startFlag;
            SerializedProperty list = so.FindProperty("steps");
            list.arraySize = steps.Length;
            for (int i = 0; i < steps.Length; i++)
            {
                SerializedProperty e = list.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("description").stringValue = steps[i].Description;
                e.FindPropertyRelative("kind").enumValueIndex = (int)steps[i].Kind;
                e.FindPropertyRelative("completionFlag").stringValue = steps[i].Flag ?? "";
                e.FindPropertyRelative("requiredItem").objectReferenceValue = steps[i].Item;
                e.FindPropertyRelative("requiredAmount").intValue = steps[i].Amount;
            }
        });
    }

    /// <summary>Flags, an item and a notebook page given when the quest is completed (item and page may be null).</summary>
    public static void SetQuestRewards(QuestData quest, string[] flags, ItemData item, DiaryPageData page)
    {
        var so = new SerializedObject(quest);
        SetStrings(so.FindProperty("rewardFlags"), new List<string>(flags));
        SerializedProperty items = so.FindProperty("rewardItems");
        items.arraySize = item != null ? 1 : 0;
        if (item != null)
        {
            items.GetArrayElementAtIndex(0).FindPropertyRelative("item").objectReferenceValue = item;
            items.GetArrayElementAtIndex(0).FindPropertyRelative("amount").intValue = 1;
        }
        SerializedProperty pages = so.FindProperty("rewardDiaryPages");
        pages.arraySize = page != null ? 1 : 0;
        if (page != null)
            pages.GetArrayElementAtIndex(0).objectReferenceValue = page;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(quest);
    }

    public static void SetItems(SerializedProperty list, List<(ItemData item, int amount)> items)
    {
        list.arraySize = items.Count;
        for (int i = 0; i < items.Count; i++)
        {
            SerializedProperty e = list.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("item").objectReferenceValue = items[i].item;
            e.FindPropertyRelative("amount").intValue = items[i].amount;
        }
    }

    public static void SetStrings(SerializedProperty list, List<string> values)
    {
        list.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++)
            list.GetArrayElementAtIndex(i).stringValue = values[i];
    }

    public static T GetOrCreate<T>(string folder, string assetName, Action<SerializedObject> fill) where T : ScriptableObject
    {
        UIBuildKit.EnsureFolder(folder);
        string path = $"{folder}/{assetName}.asset";
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        var so = new SerializedObject(asset);
        fill(so);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
        return asset;
    }
}
