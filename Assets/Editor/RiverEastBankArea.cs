using UnityEngine;

/// <summary>
/// River frame 1: the east bank hamlet. Elowen arrives here from the valley's fields. The east chief's
/// house and wood store, the market stall, little Na, and the path into the forest (opens with Quest 3).
/// West leads to the broken bridge, south to the ford.
/// Layout: Tools/ArtScripts/river_eastbank_map.py.
/// </summary>
public class RiverEastBankArea : RiverArea
{
    public override string Id => "EastBank";
    public override int Width => 48;
    public override int Height => 30;
    public override Exit[] Exits => new[]
    {
        new Exit("Fields", Side.Top, 34),
        new Exit("Bridge", Side.Left, 15),
        new Exit("Ford", Side.Bottom, 14),
        new Exit("Forest", Side.Right, 7),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, RiverContent.Assets r)
    {
        frame.Door("Fields", "Valley_Fields", "from_River", "Về làng", false);
        // The forest path opens when Quest 3 starts.
        frame.Door("Forest", ForestArea.EntryScene, "from_River", "Vào rừng", false);
        frame.LockUntil("Forest", ForestContent.Quest3Start);

        GameObject arrival = LevelBuilder.TriggerAt("ArrivalZone", frame.Logic, frame.Level.M("arrival_zone"), Vector2.one);
        ValleySceneBuilder.Set(arrival.AddComponent<AutoDialogueZone>(), "dialogue", r.Dialogues["Arrival"]);

        Talk(frame, "Woodshed", "Xem kho gỗ", r.Dialogues["Woodshed"]);
        Talk(frame, "MarketStall", "Xem quầy chợ", r.Dialogues["Market"]);

        GameObject chief = Npc(frame, "EastChief", "east_chief", r.Dialogues["EastChief"], NPCActor.Facing.South);
        GameObject girl = Npc(frame, "Girl", "girl", r.Dialogues["Girl"], NPCActor.Facing.East);
        LeavesForTheBridge(frame, chief, girl);

        KiteInTheSky(frame);

        // The stall sells river fish again once the crate has been carried across the ford.
        GameObject fish = LevelBuilder.SpriteObject("Fish on the stall", frame.Logic, frame.Art("fish_crate"),
            frame.Level.P("MarketStall").transform.position + new Vector3(0.75f, 0f, 0f), 0);
        fish.SetActive(false);
        frame.Gate("Fish at the east market", RiverContent.FishDone, new[] { fish });
    }
}
