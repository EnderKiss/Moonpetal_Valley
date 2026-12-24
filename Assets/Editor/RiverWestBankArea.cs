using UnityEngine;

/// <summary>
/// River frame 5: the west bank hamlet. The west chief's house with half a lantern under its eaves, his
/// nails and rope, and Loc's fishing hut with the crates he cannot sell. East leads to the west end of
/// the broken bridge, south down the lane to the ford.
/// Layout: Tools/ArtScripts/river_westbank_map.py.
/// </summary>
public class RiverWestBankArea : RiverArea
{
    public override string Id => "WestBank";
    public override int Width => 44;
    public override int Height => 26;
    public override Exit[] Exits => new[]
    {
        new Exit("WestLane", Side.Bottom, 30),
        new Exit("Bridge", Side.Right, 13),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, RiverContent.Assets r)
    {
        Talk(frame, "FishCrates", "Xem thùng cá", r.Dialogues["FishCrates"]);
        GameObject lantern = LevelBuilder.TriggerAt("WestLantern", frame.Logic, frame.Level.M("west_lantern"), Vector2.one);
        ValleySceneBuilder.Talk(lantern, "Xem chiếc đèn", r.Dialogues["WestLantern"]);

        // The house loses its hanging lantern half once Elowen borrows it.
        frame.SwapWhen("WestHouse", frame.Art("west_house_empty"), RiverContent.HalfWest, "lantern borrowed");

        GameObject chief = Npc(frame, "WestChief", "west_chief", r.Dialogues["WestChief"], NPCActor.Facing.South);
        LeavesForTheBridge(frame, chief);
        Npc(frame, "Fishmonger", "fishmonger", r.Dialogues["Fishmonger"], NPCActor.Facing.South);
    }
}
