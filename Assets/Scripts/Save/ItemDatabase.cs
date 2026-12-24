using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lookup of every ItemData by id, so a save file can name items by id and get the assets back.
/// The asset lives at Assets/Resources/ItemDatabase.asset and is kept up to date automatically
/// by an editor script whenever an item is created or deleted.
/// </summary>
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Moonpetal/Item Database")]
public class ItemDatabase : ScriptableObject
{
    static ItemDatabase instance;

    [SerializeField] List<ItemData> items = new List<ItemData>();

    Dictionary<string, ItemData> byId;

    public static ItemDatabase Instance
    {
        get
        {
            if (instance == null)
                instance = Resources.Load<ItemDatabase>("ItemDatabase");
            return instance;
        }
    }

    // Keeps statics clean when "Enter Play Mode Options" skips domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => instance = null;

    void OnEnable() => byId = null;

    public ItemData Find(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;

        if (byId == null)
        {
            byId = new Dictionary<string, ItemData>();
            foreach (ItemData item in items)
            {
                if (item != null)
                    byId[item.Id] = item;
            }
        }

        byId.TryGetValue(id, out ItemData found);
        return found;
    }
}
