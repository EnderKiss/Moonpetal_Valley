using System.Collections.Generic;
using UnityEngine;
using static ValleySceneBuilder;

/// <summary>
/// One frame (scene) of the moonlit forest, Quest 3 and the ending. The forest is split into three
/// frames built like the valley's (ValleyFrameBuilder): Forest_Entrance, Forest_Glade, Forest_Ruins.
/// Layout: Assets/Art/Environment/Forest/{Id}/{Id}.json (from Tools/ArtScripts/forest_{id}_map.py).
/// It is always night here, so the frames keep one fixed light instead of the story's time of day.
/// </summary>
public abstract class ForestArea : ValleyArea
{
    /// <summary>The frame Elowen arrives in from the river's east bank.</summary>
    public const string EntryScene = "Forest_Entrance";

    protected static readonly Color PetalGlow = new Color(0.78f, 0.72f, 1f);

    public override string Region => "Forest";
    public override string ArtFolder => "Assets/Art/Environment/Forest";
    public override Color? FixedLight => new Color(0.62f, 0.68f, 1f);
    public override float FixedLightIntensity => 0.8f;

    public sealed override void Populate(ValleyFrameBuilder.Frame frame)
    {
        // Set wherever Elowen is when the second invitation is given.
        Combine(frame.Logic, ForestContent.EveryoneComing, ForestContent.InvitedVillage, ForestContent.InvitedRiver);
        Build(frame, frame.Content.Forest);
        PathFlowers(frame);
    }

    /// <summary>Adds the frame's own content.</summary>
    protected abstract void Build(ValleyFrameBuilder.Frame frame, ForestContent.Assets f);

    /// <summary>Moonpetals along the path (bloom_{i} markers) once the ancient flower blooms.</summary>
    static void PathFlowers(ValleyFrameBuilder.Frame frame)
    {
        var petals = new List<GameObject>();
        for (int i = 0; frame.Level.Markers.ContainsKey($"bloom_{i}"); i++)
        {
            GameObject p = LevelBuilder.SpriteObject($"Path flowers {i}", frame.Logic, frame.Art($"petals_{i % 3}"), frame.At($"bloom_{i}"), -10);
            Glow(p, PetalGlow, 0.6f, 1.4f, 0.2f);
            p.SetActive(false);
            petals.Add(p);
        }
        if (petals.Count > 0)
            frame.Gate("Flowers along the forest path", ForestContent.ForestPlanted, petals.ToArray());
    }
}
