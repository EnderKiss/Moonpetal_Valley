using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What an NPC (or sign, or narrator) says. It holds several variants; the first variant whose
/// flag conditions match the current story state is the one that plays. Put the most specific
/// variants first and a variant with no conditions last as the default.
/// Create via Assets > Create > Moonpetal > Dialogue.
/// </summary>
[CreateAssetMenu(fileName = "Dialogue", menuName = "Moonpetal/Dialogue")]
public class DialogueData : ScriptableObject
{
    [Serializable]
    public class Line
    {
        [Tooltip("Who speaks. Gives the name and the portrait. Leave empty for narration or an NPC without portraits.")]
        [SerializeField] PortraitSet speaker;
        [Tooltip("Name shown when there is no Speaker portrait set.")]
        [SerializeField] string speakerName;
        [SerializeField] PortraitExpression expression;
        [SerializeField, TextArea(2, 5)] string text;

        public PortraitSet Speaker => speaker;
        public string SpeakerName => speakerName;
        public PortraitExpression Expression => expression;
        public string Text => text;
    }

    [Serializable]
    public class ItemAmount
    {
        [SerializeField] ItemData item;
        [SerializeField, Min(1)] int amount = 1;

        public ItemData Item => item;
        public int Amount => amount;
    }

    /// <summary>
    /// One answer the player can pick at the end of a variant. Picking it plays its own lines and
    /// sets its own flags; the variant's flags and items are applied whichever answer is picked.
    /// </summary>
    [Serializable]
    public class Choice
    {
        [Tooltip("The short text shown in the list of answers.")]
        [SerializeField] string label;
        [Tooltip("Lines played after this answer is picked.")]
        [SerializeField] List<Line> lines = new List<Line>();
        [Tooltip("Flags set when this answer is picked (on top of the variant's own flags).")]
        [SerializeField] List<string> flagsToSet = new List<string>();

        public string Label => label;
        public IReadOnlyList<Line> Lines => lines;
        public IReadOnlyList<string> FlagsToSet => flagsToSet;
    }

    [Serializable]
    public class Variant
    {
        [Tooltip("Only for you: what this variant is, e.g. 'After the bridge is repaired'.")]
        [SerializeField] string note;
        [Tooltip("Every one of these flags must be set for this variant to play.")]
        [SerializeField] List<string> requiredFlags = new List<string>();
        [Tooltip("None of these flags may be set for this variant to play.")]
        [SerializeField] List<string> forbiddenFlags = new List<string>();
        [Tooltip("The player must carry all of these for this variant to play.")]
        [SerializeField] List<ItemAmount> requiredItems = new List<ItemAmount>();
        [SerializeField] List<Line> lines = new List<Line>();
        [Tooltip("Flags set when the player reaches the end of this variant.")]
        [SerializeField] List<string> flagsToSet = new List<string>();
        [Tooltip("Taken from the player at the end of this variant (handing something over).")]
        [SerializeField] List<ItemAmount> itemsToTake = new List<ItemAmount>();
        [Tooltip("Given to the player at the end of this variant.")]
        [SerializeField] List<ItemAmount> itemsToGive = new List<ItemAmount>();
        [Tooltip("Optional. Answers offered after the last line; leave empty for a normal dialogue. Up to three fit the box.")]
        [SerializeField] List<Choice> choices = new List<Choice>();
        [Tooltip("Who is choosing (name and portrait shown above the answers). Usually Elowen.")]
        [SerializeField] PortraitSet chooser;

        public IReadOnlyList<Choice> Choices => choices;
        public PortraitSet Chooser => chooser;
        public IReadOnlyList<Line> Lines => lines;
        public IReadOnlyList<string> FlagsToSet => flagsToSet;
        public IReadOnlyList<ItemAmount> ItemsToTake => itemsToTake;
        public IReadOnlyList<ItemAmount> ItemsToGive => itemsToGive;

        public bool Matches(StoryFlags flags)
        {
            foreach (string id in requiredFlags)
            {
                if (!flags.Has(id))
                    return false;
            }

            foreach (string id in forbiddenFlags)
            {
                if (flags.Has(id))
                    return false;
            }

            Inventory inventory = GameSession.Current.Inventory;
            foreach (ItemAmount need in requiredItems)
            {
                if (need.Item != null && !inventory.Has(need.Item, need.Amount))
                    return false;
            }

            return true;
        }
    }

    [SerializeField] List<Variant> variants = new List<Variant>();

    /// <summary>Returns the first variant that matches the current flags, or null if none does.</summary>
    public Variant Select(StoryFlags flags)
    {
        foreach (Variant variant in variants)
        {
            if (variant.Matches(flags))
                return variant;
        }

        return null;
    }
}
