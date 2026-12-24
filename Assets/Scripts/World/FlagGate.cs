using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows or hides objects depending on story flags, and keeps doing so while the flags change.
/// "Shown" objects are active when the condition is met, "Hidden" objects when it is not
/// (for example a dusty bench before and a clean bench after). Put it on an object that stays active.
/// </summary>
public class FlagGate : MonoBehaviour
{
    [Tooltip("Every one of these flags must be set.")]
    [SerializeField] List<string> requiredFlags = new List<string>();
    [Tooltip("None of these flags may be set.")]
    [SerializeField] List<string> forbiddenFlags = new List<string>();
    [Tooltip("Active while the condition is met.")]
    [SerializeField] List<GameObject> shown = new List<GameObject>();
    [Tooltip("Active while the condition is NOT met.")]
    [SerializeField] List<GameObject> hidden = new List<GameObject>();

    StoryFlags flags;

    void OnEnable()
    {
        flags = GameSession.Current.Flags;
        flags.Changed += OnFlagChanged;
        Apply();
    }

    void OnDisable()
    {
        if (flags != null)
            flags.Changed -= OnFlagChanged;
        flags = null;
    }

    void OnFlagChanged(string id, bool value) => Apply();

    public bool IsMet
    {
        get
        {
            StoryFlags current = GameSession.Current.Flags;
            foreach (string id in requiredFlags)
            {
                if (!current.Has(id))
                    return false;
            }
            foreach (string id in forbiddenFlags)
            {
                if (current.Has(id))
                    return false;
            }
            return true;
        }
    }

    void Apply()
    {
        bool met = IsMet;
        foreach (GameObject target in shown)
        {
            // A pickup that was already collected stays gone.
            var pickup = target != null ? target.GetComponent<ItemPickup>() : null;
            bool show = met && (pickup == null || !pickup.IsCollected);
            if (target != null && target.activeSelf != show)
                target.SetActive(show);
        }
        foreach (GameObject target in hidden)
        {
            if (target != null && target.activeSelf == met)
                target.SetActive(!met);
        }
    }
}
