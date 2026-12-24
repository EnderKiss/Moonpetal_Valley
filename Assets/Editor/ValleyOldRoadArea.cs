/// <summary>Frame 2: the old dirt road sloping down from the bus stop to the village.</summary>
public class ValleyOldRoadArea : ValleyArea
{
    public override string Id => "OldRoad";
    public override int Width => 26;
    public override int Height => 30;
    public override Exit[] Exits => new[]
    {
        new Exit("BusStop", Side.Top, 13),
        new Exit("Square", Side.Bottom, 13),
    };
}
