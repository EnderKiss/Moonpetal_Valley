using System;
using System.Collections.Generic;

/// <summary>What is written to the save file (JSON). Public fields because JsonUtility needs them.</summary>
[Serializable]
public class SaveData
{
    [Serializable]
    public class ItemEntry
    {
        public string id;
        public int count;
    }

    public int version = 1;
    public string savedAtUtc;
    public string sceneName;
    public bool hasPlayerPosition;
    public float playerX;
    public float playerY;
    public List<string> flags = new List<string>();
    public List<ItemEntry> items = new List<ItemEntry>();
}
