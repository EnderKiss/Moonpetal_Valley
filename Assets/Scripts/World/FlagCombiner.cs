using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sets one story flag as soon as a group of other flags are all set, e.g. "both banks helped"
/// once the east and west side quests are done, or "bridge repaired" once both chiefs agreed.
/// Checks when the scene starts and every time a flag changes. Put it on an object that stays active.
/// </summary>
public class FlagCombiner : MonoBehaviour
{
    [Tooltip("Every one of these flags must be set.")]
    [SerializeField] List<string> requiredFlags = new List<string>();
    [Tooltip("Set once all the flags above are set.")]
    [SerializeField] string resultFlag;

    StoryFlags flags;

    void OnEnable()
    {
        flags = GameSession.Current.Flags;
        flags.Changed += OnFlagChanged;
        Check();
    }

    void OnDisable()
    {
        if (flags != null)
            flags.Changed -= OnFlagChanged;
        flags = null;
    }

    void OnFlagChanged(string id, bool value)
    {
        if (id != resultFlag)
            Check();
    }

    void Check()
    {
        if (flags == null || string.IsNullOrEmpty(resultFlag) || flags.Has(resultFlag))
            return;
        foreach (string id in requiredFlags)
        {
            if (!flags.Has(id))
                return;
        }
        flags.Set(resultFlag);
        Debug.Log($"[Story] '{resultFlag}' is now set.");
    }
}
