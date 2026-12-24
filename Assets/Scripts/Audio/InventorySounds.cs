using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays a short chime whenever the player receives an item (a count in the bag goes up).
/// Loading a save does not raise inventory events, so it stays quiet then.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class InventorySounds : MonoBehaviour
{
    [SerializeField] SoundCue itemReceived;

    readonly Dictionary<ItemData, int> knownCounts = new Dictionary<ItemData, int>();
    AudioSource source;
    Inventory inventory;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    void OnEnable()
    {
        inventory = GameSession.Current.Inventory;
        knownCounts.Clear();
        foreach (KeyValuePair<ItemData, int> pair in inventory.Items)
            knownCounts[pair.Key] = pair.Value;
        inventory.Changed += OnChanged;
    }

    void OnDisable()
    {
        if (inventory != null)
            inventory.Changed -= OnChanged;
        inventory = null;
    }

    void OnChanged(ItemData item, int count)
    {
        knownCounts.TryGetValue(item, out int before);
        knownCounts[item] = count;
        if (count > before && itemReceived != null)
            itemReceived.Play(source);
    }
}
