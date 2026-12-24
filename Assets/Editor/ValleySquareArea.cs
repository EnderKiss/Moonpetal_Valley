using UnityEngine;

/// <summary>
/// Frame 3: the village square (dry well, notice board, bakery, postman's house, Cu Tí's house).
/// Most of chapter 1 passes through here: the gardener standing by the double bench, the baker's second
/// loaf left on that bench, the postman's undelivered letters, the cat on the roof and Cu Tí's pot.
/// The baker's flour and the ladder are in the storehouse room (ValleyStorehouseArea).
/// Things that belong to a layout prop (the bench, Cu Tí's house) are placed from that prop's position,
/// so they follow it when the layout is edited by hand.
/// </summary>
public class ValleySquareArea : ValleyArea
{
    public override string Id => "Square";
    public override int Width => 44;
    public override int Height => 28;
    public override Exit[] Exits => new[]
    {
        new Exit("OldRoad", Side.Top, 22),
        new Exit("Fields", Side.Right, 14),
        new Exit("GreenhouseYard", Side.Bottom, 10),
        new Exit("Storehouse", Side.Inside, 4, 12, "Vào nhà kho"),
    };

    public override void Populate(ValleyFrameBuilder.Frame frame)
    {
        // The back way to the greenhouse yard opens after the first visit to the greenhouse.
        frame.LockUntil("GreenhouseYard", ValleyContent.EnteredGreenhouse);

        // Things to look at.
        frame.Talk("VillageSign", "Đọc biển", "VillageSign");
        frame.Talk("PosterWall", "Xem áp phích", "Poster");
        frame.Talk("NoticeBoard", "Xem bảng tin", "NoticeBoard");
        frame.Flowerbeds();
        BuildBench(frame);

        // Villagers.
        frame.Npc("Baker", "npc_baker", "Baker", NPCActor.Facing.South);
        frame.Npc("Kid", "npc_kid", "Kid", NPCActor.Facing.South);
        GameObject postman = frame.Npc("Postman", "npc_postman", "Postman", NPCActor.Facing.South);
        // Once the flower has bloomed he is out in the fields with the gardener's letter until he has handed it over.
        frame.Gate("Postman is out with the last letter", new[] { ValleyContent.GardenPlanted, ValleyContent.MailDelivered },
            new[] { ValleyContent.MailDone }, null, new[] { postman });
        // Both of grandmother's letters are handed over in this frame.
        ValleySceneBuilder.Combine(frame.Logic, ValleyContent.MailDelivered, ValleyContent.LetterBakerGiven, ValleyContent.LetterKidGiven);

        BuildCat(frame);
        BuildKidPot(frame);
    }

    /// <summary>
    /// The double bench: the gardener beside it until Elowen has met him, the loaf she leaves on the seat,
    /// the pressed flower that takes its place, and a fresh loaf every morning once the baker knows.
    /// </summary>
    static void BuildBench(ValleyFrameBuilder.Frame frame)
    {
        frame.Talk("DoubleBench", "Xem ghế đôi", "Bench");
        frame.SwapWhen("DoubleBench", frame.Shared("bench_clean"), ValleyContent.ReadToGardener, "clean");
        Vector3 bench = frame.Level.P("DoubleBench").transform.position;

        GameObject gardener = frame.NpcAt("Gardener (by the bench)", bench + ValleyFrameBuilder.Px(-28f, 7f), "Gardener", NPCActor.Facing.East, "Gardener");
        frame.Gate("Gardener stands by the bench", new[] { ValleyContent.Quest1Start }, new[] { ValleyContent.MetGardener }, new[] { gardener });

        // One pixel in front of the bench so they sort over it; the pictures have empty rows below, which lifts them onto the seat.
        Vector3 seat = bench + ValleyFrameBuilder.Px(-2f, 1f);
        GameObject loaf = frame.Thing("Loaf on the bench", "bread_bench", seat);
        frame.Gate("Loaf waits on the bench", new[] { ValleyContent.BreadPlaced }, new[] { ValleyContent.BreadEaten }, new[] { loaf });
        GameObject flower = frame.Thing("Pressed flower on the bench", "flower_bench", seat);
        frame.Gate("Pressed flower in place of the loaf", new[] { ValleyContent.BreadEaten }, new[] { ValleyContent.FlowerTaken }, new[] { flower });
        GameObject dailyLoaf = frame.Thing("Loaf on the bench (every morning)", "bread_bench", seat);
        frame.Gate("A loaf on the bench every morning", ValleyContent.BakerDone, new[] { dailyLoaf });
    }

    /// <summary>Side quest: the cat on the roof, the ladder against the woodshed and the plate of grilled fish.</summary>
    static void BuildCat(ValleyFrameBuilder.Frame frame)
    {
        Sprite cat = frame.Item("cat");
        GameObject catRoof = LevelBuilder.SpriteObject("Cat (on the roof)", frame.Logic, cat, frame.At("cat_roof"), 5);
        GameObject catGround = LevelBuilder.SpriteObject("Cat", frame.Logic, cat, frame.At("cat_ground"), 0);
        // The ladder (borrowed by the baker, found in the storehouse) leans on the woodshed once put up; it is placed here,
        // not in the layout, so the layout's random border trees keep their ids.
        GameObject ladderArt = frame.Thing("Ladder (art)", "ladder", frame.At("ladder") + ValleyFrameBuilder.Px(-1f, -4f));
        LevelBuilder.AddFootprint(ladderArt, 8f, 3f, 0f, 0f, false);
        frame.Gate("Ladder put up", ValleyContent.CatLadderPlaced, new[] { ladderArt });
        // The emptied plate stays at the foot of the ladder once the grilled fish has brought the cat down.
        GameObject fishPlate = frame.Thing("Fish plate", "fish_plate", frame.At("ladder") + ValleyFrameBuilder.Px(-8f, 13f));
        frame.Gate("Cat comes down", ValleyContent.CatDone, new[] { catGround, fishPlate }, new[] { catRoof });
        GameObject ladder = LevelBuilder.TriggerAt("Ladder", frame.Logic, frame.Level.M("ladder"), new Vector2(0.6f, 0.6f));
        ValleySceneBuilder.Talk(ladder, "Xem chái củi", frame.Valley.Dialogues["Ladder"]);
    }

    /// <summary>
    /// Cu Tí's pot under his window, there once he has grandmother's letter. The seed sprouts when the two of them
    /// water it together, and the sprout grows a little with every part of the valley that revives.
    /// </summary>
    static void BuildKidPot(ValleyFrameBuilder.Frame frame)
    {
        Vector3 at = frame.Level.P("KidHouse").transform.position + ValleyFrameBuilder.Px(-28f, 6f);
        GameObject pot = frame.TalkSpot("Cu Ti's pot", at, 14f, 10f, "Xem chậu", "KidPot");
        LevelBuilder.AddFootprint(pot, 8f, 4f, 0f, 0f, false);
        frame.Gate("Cu Ti plants grandmother's seed", ValleyContent.LetterKidGiven, new[] { pot });

        (string sprite, string[] required, string[] forbidden)[] stages =
        {
            ("pot_soil", null, new[] { ValleyContent.PotSprout }),
            ("pot_sprout_0", new[] { ValleyContent.PotSprout }, new[] { FlagIds.PetalUnity }),
            ("pot_sprout_1", new[] { ValleyContent.PotSprout, FlagIds.PetalUnity }, new[] { FlagIds.PetalKindness }),
            ("pot_sprout_2", new[] { ValleyContent.PotSprout, FlagIds.PetalKindness }, new[] { EndingContent.TreeRevived }),
            ("pot_bloom", new[] { ValleyContent.PotSprout, EndingContent.TreeRevived }, null),
        };
        foreach ((string sprite, string[] required, string[] forbidden) in stages)
        {
            GameObject picture = LevelBuilder.SpriteObject(sprite, pot.transform, frame.Shared(sprite), at, 0);
            frame.Gate($"Pot shows {sprite}", required, forbidden, new[] { picture });
        }
    }
}
