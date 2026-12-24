using System;
using System.Collections.Generic;

/// <summary>
/// The set of story flags that are currently true. A flag is either set or not set;
/// dialogue, quests and world objects read these to decide what to show.
/// </summary>
public class StoryFlags
{
    readonly HashSet<string> flags = new HashSet<string>();

    /// <summary>Raised when a flag changes. Arguments: flag id, new value.</summary>
    public event Action<string, bool> Changed;

    /// <summary>All flags that are currently set (for saving).</summary>
    public IReadOnlyCollection<string> All => flags;

    public bool Has(string id) => !string.IsNullOrEmpty(id) && flags.Contains(id);

    public void Set(string id)
    {
        if (string.IsNullOrEmpty(id))
            return;

        if (flags.Add(id))
            Changed?.Invoke(id, true);
    }

    public void Clear(string id)
    {
        if (string.IsNullOrEmpty(id))
            return;

        if (flags.Remove(id))
            Changed?.Invoke(id, false);
    }

    /// <summary>Replaces all flags with the given ones (for loading a save).</summary>
    public void Load(IEnumerable<string> ids)
    {
        flags.Clear();
        if (ids == null)
            return;

        foreach (string id in ids)
        {
            if (!string.IsNullOrEmpty(id))
                flags.Add(id);
        }
    }
}
