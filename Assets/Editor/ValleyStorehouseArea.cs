using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The bakery's store room, behind the storehouse door in the Square. One small room smaller than the
/// screen (the camera holds still on it). The three flour sacks for the baker's side quest are here,
/// shown once she has asked for them, and Cu Ti's ladder for the cat's side quest.
/// Layout: Tools/ArtScripts/valley_storehouse_map.py.
/// </summary>
public class ValleyStorehouseArea : ValleyArea
{
    public override string Id => "Storehouse";
    public override int Width => 14;
    public override int Height => 9;
    public override Exit[] Exits => new[]
    {
        new Exit("Square", Side.Bottom, 7),
    };

    public override void Populate(ValleyFrameBuilder.Frame frame)
    {
        ValleyContent.Assets c = frame.Valley;

        // Same unique ids as when the sacks stood in the Square, so old saves keep what was picked up.
        var flour = new List<GameObject>();
        for (int i = 0; i < 3; i++)
            flour.Add(frame.Pickup($"Flour {i}", "flour_sack", $"flour_{i}", c.Flour, $"valley_flour_{i}"));
        frame.Gate("Flour appears", ValleyContent.BakerStart, flour.ToArray());

        // Cu Ti's ladder, borrowed by the baker and left against the back wall (side quest: the cat).
        GameObject ladder = frame.Pickup("Ladder", "ladder", "ladder", c.WoodenLadder, ValleyContent.CatLadderId);
        frame.Gate("Ladder appears", ValleyContent.CatStart, new[] { ladder });
    }
}
