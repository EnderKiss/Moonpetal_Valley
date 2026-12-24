using System;
using System.Collections.Generic;
using UnityEngine;

public enum QuestState
{
    NotStarted,
    Active,
    Completed
}

/// <summary>
/// Starts quests, finishes their steps when the conditions are met and hands out rewards.
/// It has no state of its own: progress lives in story flags, so it survives scene changes
/// and saving. One manager per scene that needs quests; it re-checks everything when it loads.
/// </summary>
public class QuestManager : MonoBehaviour
{
    [Tooltip("Every quest in the game. Right-click this component's header > Collect All Quests In Project.")]
    [SerializeField] List<QuestData> quests = new List<QuestData>();

    GameSession session;
    bool refreshing;

    public IReadOnlyList<QuestData> Quests => quests;

    /// <summary>Raised after any quest started, advanced or completed.</summary>
    public event Action Changed;
    public event Action<QuestData> QuestStarted;
    /// <summary>Arguments: quest, index of the step that was just finished.</summary>
    public event Action<QuestData, int> StepCompleted;
    public event Action<QuestData> QuestCompleted;

    void OnEnable()
    {
        session = GameSession.Current;
        session.Flags.Changed += OnFlagChanged;
        session.Inventory.Changed += OnItemChanged;
        Refresh();
    }

    void OnDisable()
    {
        if (session == null)
            return;

        session.Flags.Changed -= OnFlagChanged;
        session.Inventory.Changed -= OnItemChanged;
        session = null;
    }

    void OnFlagChanged(string id, bool value) => Refresh();
    void OnItemChanged(ItemData item, int count) => Refresh();

    public QuestState GetState(QuestData quest)
    {
        if (quest == null || session == null)
            return QuestState.NotStarted;
        if (session.Flags.Has(quest.DoneFlag))
            return QuestState.Completed;
        return session.Flags.Has(quest.StartedFlag) ? QuestState.Active : QuestState.NotStarted;
    }

    /// <summary>Index of the step the player is working on; equals the step count when all are finished.</summary>
    public int CurrentStep(QuestData quest)
    {
        int index = 0;
        while (index < quest.Steps.Count && session.Flags.Has(quest.StepFlag(index)))
            index++;
        return index;
    }

    /// <summary>Starts a quest from code. Quests with a Start Flag start by themselves when it is set.</summary>
    public void StartQuest(QuestData quest)
    {
        if (quest == null || session == null || GetState(quest) != QuestState.NotStarted)
            return;

        Begin(quest);
        Refresh();
    }

    void Refresh()
    {
        if (refreshing || session == null)
            return;

        refreshing = true;
        bool anyProgress = false;
        try
        {
            bool progressed;
            do
            {
                progressed = false;
                foreach (QuestData quest in quests)
                {
                    if (Advance(quest))
                        progressed = true;
                }
                anyProgress |= progressed;
            }
            while (progressed);
        }
        finally
        {
            refreshing = false;
        }

        if (anyProgress)
            Changed?.Invoke();
    }

    // Does at most one piece of progress for the quest and returns whether it did anything.
    bool Advance(QuestData quest)
    {
        if (quest == null)
            return false;

        StoryFlags flags = session.Flags;
        if (flags.Has(quest.DoneFlag))
            return false;

        if (!flags.Has(quest.StartedFlag))
        {
            if (string.IsNullOrEmpty(quest.StartFlag) || !flags.Has(quest.StartFlag))
                return false;

            Begin(quest);
            return true;
        }

        int step = CurrentStep(quest);
        if (step >= quest.Steps.Count)
        {
            Complete(quest);
            return true;
        }

        if (!quest.Steps[step].IsMet(flags, session.Inventory))
            return false;

        flags.Set(quest.StepFlag(step));
        StepCompleted?.Invoke(quest, step);
        return true;
    }

    void Begin(QuestData quest)
    {
        session.Flags.Set(quest.StartedFlag);
        Debug.Log($"[Quest] Started '{quest.Title}'");
        QuestStarted?.Invoke(quest);
    }

    void Complete(QuestData quest)
    {
        // Mark done first so the rewards below cannot trigger a second completion.
        session.Flags.Set(quest.DoneFlag);

        foreach (string flag in quest.RewardFlags)
            session.Flags.Set(flag);
        foreach (QuestData.ItemReward reward in quest.RewardItems)
            session.Inventory.Add(reward.Item, reward.Amount);
        foreach (DiaryPageData page in quest.RewardDiaryPages)
        {
            if (page != null)
                page.Unlock(session.Flags);
        }

        Debug.Log($"[Quest] Completed '{quest.Title}'");
        QuestCompleted?.Invoke(quest);
    }

#if UNITY_EDITOR
    [ContextMenu("Collect All Quests In Project")]
    void CollectQuests()
    {
        UnityEditor.Undo.RecordObject(this, "Collect quests");
        quests.Clear();
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:QuestData"))
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            quests.Add(UnityEditor.AssetDatabase.LoadAssetAtPath<QuestData>(path));
        }
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
