using System;
using System.Collections.Generic;
using UnityEngine;

public enum QuestStepKind
{
    Talk,
    Collect,
    Plant,
    Puzzle,
    ReadDiary,
    Explore,
    Other
}

/// <summary>
/// A quest: an ordered list of steps. A step is finished when its completion flag is set
/// and/or the player carries the required items, so any system (dialogue, planting, puzzles,
/// pickups) can finish a step just by setting a story flag.
/// Create via Assets > Create > Moonpetal > Quest.
/// </summary>
[CreateAssetMenu(fileName = "Quest", menuName = "Moonpetal/Quest")]
public class QuestData : ScriptableObject
{
    [Serializable]
    public class Step
    {
        [Tooltip("What the player sees in the journal for this step.")]
        [SerializeField, TextArea(1, 3)] string description;
        [Tooltip("Kind of action. For designers and future icons; it does not change how the step completes.")]
        [SerializeField] QuestStepKind kind;
        [Tooltip("The step is finished once this story flag is set. Leave empty to only check the item below.")]
        [SerializeField] string completionFlag;
        [Tooltip("The step is finished once the player has this item. Leave empty to only check the flag above.")]
        [SerializeField] ItemData requiredItem;
        [SerializeField, Min(1)] int requiredAmount = 1;

        public string Description => description;
        public QuestStepKind Kind => kind;
        public string CompletionFlag => completionFlag;
        public ItemData RequiredItem => requiredItem;
        public int RequiredAmount => requiredAmount;

        /// <summary>A step needs a flag or an item; a step with neither can never complete.</summary>
        public bool HasCondition => !string.IsNullOrEmpty(completionFlag) || requiredItem != null;

        public bool IsMet(StoryFlags flags, Inventory inventory)
        {
            if (!HasCondition)
                return false;
            if (!string.IsNullOrEmpty(completionFlag) && !flags.Has(completionFlag))
                return false;
            if (requiredItem != null && !inventory.Has(requiredItem, requiredAmount))
                return false;
            return true;
        }
    }

    [Serializable]
    public class ItemReward
    {
        [SerializeField] ItemData item;
        [SerializeField, Min(1)] int amount = 1;

        public ItemData Item => item;
        public int Amount => amount;
    }

    [Tooltip("Stable id used in save files. Leave empty to use the asset name. Do not change once the game has saves.")]
    [SerializeField] string id;
    [SerializeField] string title;
    [SerializeField, TextArea(2, 5)] string summary;
    [Tooltip("The quest starts when this story flag is set (for example by a dialogue). Leave empty to start it from code.")]
    [SerializeField] string startFlag;
    [SerializeField] List<Step> steps = new List<Step>();

    [Header("Rewards when the quest is completed")]
    [SerializeField] List<string> rewardFlags = new List<string>();
    [SerializeField] List<ItemReward> rewardItems = new List<ItemReward>();
    [SerializeField] List<DiaryPageData> rewardDiaryPages = new List<DiaryPageData>();

    public string Id => string.IsNullOrEmpty(id) ? name : id;
    public string Title => string.IsNullOrEmpty(title) ? name : title;
    public string Summary => summary;
    public string StartFlag => startFlag;
    public IReadOnlyList<Step> Steps => steps;
    public IReadOnlyList<string> RewardFlags => rewardFlags;
    public IReadOnlyList<ItemReward> RewardItems => rewardItems;
    public IReadOnlyList<DiaryPageData> RewardDiaryPages => rewardDiaryPages;

    // Progress is stored as story flags, so it is saved and loaded with them.
    public string StartedFlag => $"quest:{Id}:started";
    public string DoneFlag => $"quest:{Id}:done";
    public string StepFlag(int index) => $"quest:{Id}:step:{index}";
}
