using UnityEngine;

/// <summary>Frame 6: the yard around the broken greenhouse, grandmother's old garden.</summary>
public class ValleyGreenhouseYardArea : ValleyArea
{
    const string GreenhouseSprite = "Assets/Art/Environment/Valley/Shared/Props/greenhouse.png";

    public override string Id => "GreenhouseYard";
    public override int Width => 36;
    public override int Height => 26;
    public override Exit[] Exits => new[]
    {
        new Exit("OvergrownLane", Side.Left, 16),
        new Exit("Greenhouse", Side.Inside, 18, 9),
        new Exit("Square", Side.Bottom, 26),
    };

    public override void Populate(ValleyFrameBuilder.Frame frame)
    {
        frame.Door("Greenhouse", "Greenhouse", "door", "Vào nhà kính", true);
        frame.LockUntil("Square", ValleyContent.EnteredGreenhouse);
        frame.Flowerbeds();

        // Temporary layouts have no buildings; stand the old greenhouse picture behind its door.
        if (!frame.Level.Props.ContainsKey("Greenhouse"))
        {
            Vector3 door = frame.Level.M("exit_Greenhouse").Position;
            GameObject house = LevelBuilder.SpriteObject("Greenhouse", frame.Logic, LevelBuilder.LoadSprite(GreenhouseSprite),
                door + new Vector3(0f, 4f / LevelBuilder.PixelsPerUnit, 0f), 0);
            LevelBuilder.AddFootprint(house, 136, 40, 0, 4, false);
        }
    }
}
