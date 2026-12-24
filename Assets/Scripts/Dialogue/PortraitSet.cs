using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Facial expressions a dialogue line can ask for.</summary>
public enum PortraitExpression
{
    Neutral,
    Happy,
    Surprised,
    Shy,
    Sad     // new values go at the end so saved assets keep their expressions
}

/// <summary>
/// One character's dialogue portraits, looked up by expression.
/// Dialogue data references a PortraitSet and an expression instead of sprites directly.
/// </summary>
[CreateAssetMenu(fileName = "PortraitSet", menuName = "Moonpetal/Portrait Set")]
public class PortraitSet : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public PortraitExpression expression;
        public Sprite sprite;
    }

    [SerializeField] string characterId;
    [SerializeField] string displayName;
    [SerializeField] List<Entry> portraits = new List<Entry>();

    public string CharacterId => characterId;
    public string DisplayName => displayName;

    /// <summary>
    /// Returns the sprite for the expression, or the Neutral sprite when that expression is missing.
    /// </summary>
    public Sprite Get(PortraitExpression expression)
    {
        Sprite neutral = null;
        foreach (var entry in portraits)
        {
            if (entry.sprite == null)
                continue;
            if (entry.expression == expression)
                return entry.sprite;
            if (entry.expression == PortraitExpression.Neutral)
                neutral = entry.sprite;
        }
        return neutral;
    }
}
