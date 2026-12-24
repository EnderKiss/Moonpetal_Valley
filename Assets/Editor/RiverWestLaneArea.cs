/// <summary>
/// River frame 4: the quiet lane behind the west bank, between the ford (south) and the west bank hamlet
/// (north). Granny Sen's house and the porch where old Nhan knits.
/// Layout: Tools/ArtScripts/river_westlane_map.py.
/// </summary>
public class RiverWestLaneArea : RiverArea
{
    public override string Id => "WestLane";
    public override int Width => 40;
    public override int Height => 28;
    public override Exit[] Exits => new[]
    {
        new Exit("Ford", Side.Bottom, 30),
        new Exit("WestBank", Side.Top, 30),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, RiverContent.Assets r)
    {
        UnityEngine.GameObject granny = Npc(frame, "GrannySen", "granny", r.Dialogues["GrannySen"], NPCActor.Facing.South);
        LeavesForTheBridge(frame, granny);
        Npc(frame, "Knitter", "knitter", r.Dialogues["Knitter"], NPCActor.Facing.South);
    }
}
