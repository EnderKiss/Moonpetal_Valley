using UnityEngine;

/// <summary>
/// River frame 3: the ford far to the south, the only way across while the bridge is broken. When Elowen
/// comes to its east side after Mrs Man agreed to help, the scene of the fish crate carried across plays.
/// Layout: Tools/ArtScripts/river_ford_map.py.
/// </summary>
public class RiverFordArea : RiverArea
{
    public override string Id => "Ford";
    public override int Width => 48;
    public override int Height => 26;
    public override Exit[] Exits => new[]
    {
        new Exit("EastBank", Side.Top, 38),
        new Exit("WestLane", Side.Top, 10),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, RiverContent.Assets r)
    {
        Talk(frame, "FordSignE", "Đọc biển", r.Dialogues["FordSign"]);
        Talk(frame, "FordSignW", "Đọc biển", r.Dialogues["FordSign"]);

        // Plays by itself when a variant of the dialogue matches (the crate is ready and a helper was found).
        GameObject carry = LevelBuilder.TriggerAt("FordCarryZone", frame.Logic, frame.Level.M("ford_e"), Vector2.one);
        ValleySceneBuilder.Set(carry.AddComponent<AutoDialogueZone>(), "dialogue", r.Dialogues["FordCarry"]);
    }
}
