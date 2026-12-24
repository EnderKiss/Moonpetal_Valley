/// <summary>Frame 5: the narrow lane between overgrown hedges, leading on to the greenhouse.</summary>
public class ValleyOvergrownLaneArea : ValleyArea
{
    public override string Id => "OvergrownLane";
    public override int Width => 40;
    public override int Height => 18;
    public override Exit[] Exits => new[]
    {
        new Exit("Fields", Side.Left, 9),
        new Exit("GreenhouseYard", Side.Right, 9),
    };
}
