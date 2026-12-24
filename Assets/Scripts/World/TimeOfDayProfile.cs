using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shared settings for story-driven lighting: which time of day the story flags select,
/// and what the global light looks like at each time. One asset is used by every valley frame,
/// so the colours are tuned in one place.
/// </summary>
[CreateAssetMenu(menuName = "Moonpetal/Time Of Day Profile", fileName = "TimeOfDayProfile")]
public class TimeOfDayProfile : ScriptableObject
{
    [Serializable]
    public class Rule
    {
        public DayPhase phase;
        [Tooltip("Every one of these flags must be set.")]
        public List<string> requiredFlags = new List<string>();
        [Tooltip("None of these flags may be set.")]
        public List<string> forbiddenFlags = new List<string>();
    }

    [Serializable]
    public class Look
    {
        public DayPhase phase;
        public Color color = Color.white;
        public float intensity = 1f;
    }

    [Tooltip("Checked top to bottom; the first rule whose flags match picks the time of day.")]
    [SerializeField] List<Rule> rules = new List<Rule>();
    [Tooltip("Used when no rule matches.")]
    [SerializeField] DayPhase fallback = DayPhase.Day;
    [SerializeField] List<Look> looks = new List<Look>();

    public DayPhase Pick(StoryFlags flags)
    {
        foreach (Rule rule in rules)
        {
            if (Matches(rule, flags))
                return rule.phase;
        }
        return fallback;
    }

    public bool TryGetLook(DayPhase phase, out Look look)
    {
        look = looks.Find(l => l.phase == phase);
        return look != null;
    }

    static bool Matches(Rule rule, StoryFlags flags)
    {
        foreach (string id in rule.requiredFlags)
        {
            if (!flags.Has(id))
                return false;
        }
        foreach (string id in rule.forbiddenFlags)
        {
            if (flags.Has(id))
                return false;
        }
        return true;
    }
}
