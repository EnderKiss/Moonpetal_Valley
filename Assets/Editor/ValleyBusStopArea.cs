/// <summary>Frame 1: the abandoned bus stop on the hill, where the bus drops Elowen off.</summary>
public class ValleyBusStopArea : ValleyArea
{
    public override string Id => "BusStop";
    public override int Width => 32;
    public override int Height => 20;
    public override Exit[] Exits => new[]
    {
        new Exit("Bus", Side.Top, 16),
        new Exit("OldRoad", Side.Bottom, 16),
    };

    public override void Populate(ValleyFrameBuilder.Frame frame)
    {
        // The prologue drops the player at spawn "bus_stop"; there is no way back onto the bus.
        frame.Spawn("bus_stop", "from_Bus");
        frame.Talk("BusShelter", "Xem bảng giờ", "BusStop");

        // Elowen's first thoughts when she steps off the bus.
        var arrival = LevelBuilder.TriggerAt("ArrivalZone", frame.Logic, frame.Level.M("arrival_zone"), UnityEngine.Vector2.one);
        ValleySceneBuilder.Set(arrival.AddComponent<AutoDialogueZone>(), "dialogue", frame.Valley.Dialogues["Arrival"]);
    }
}
