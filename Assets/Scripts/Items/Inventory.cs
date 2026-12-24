using System;
using System.Collections.Generic;

/// <summary>
/// What the player is carrying: how many of each ItemData. No slot limit (cozy game).
/// </summary>
public class Inventory
{
    readonly Dictionary<ItemData, int> counts = new Dictionary<ItemData, int>();

    /// <summary>Raised when a count changes. Arguments: item, new count (0 means removed).</summary>
    public event Action<ItemData, int> Changed;

    /// <summary>Every item the player has, with its count (for UI and saving).</summary>
    public IEnumerable<KeyValuePair<ItemData, int>> Items => counts;

    public int Count(ItemData item)
        => item != null && counts.TryGetValue(item, out int count) ? count : 0;

    public bool Has(ItemData item, int amount = 1) => Count(item) >= amount;

    public void Add(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return;

        int total = Count(item) + amount;
        counts[item] = total;
        Changed?.Invoke(item, total);
    }

    /// <summary>Removes the amount if the player has enough. Returns false and changes nothing otherwise.</summary>
    public bool Remove(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0 || !Has(item, amount))
            return false;

        int total = Count(item) - amount;
        if (total == 0)
            counts.Remove(item);
        else
            counts[item] = total;

        Changed?.Invoke(item, total);
        return true;
    }

    /// <summary>Replaces the whole inventory (used when loading a save). Raises no events.</summary>
    public void Load(IEnumerable<KeyValuePair<ItemData, int>> entries)
    {
        counts.Clear();
        if (entries == null)
            return;

        foreach (KeyValuePair<ItemData, int> entry in entries)
        {
            if (entry.Key != null && entry.Value > 0)
                counts[entry.Key] = entry.Value;
        }
    }
}
