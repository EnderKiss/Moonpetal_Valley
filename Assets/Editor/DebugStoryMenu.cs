using UnityEditor;
using UnityEngine;

/// <summary>
/// Shortcuts for testing the story in Play mode: jump to a point in Quest 1 by setting the flags
/// and items the game would have by then. Only works while playing; nothing is saved by itself.
/// Menu: Moonpetal > Debug
/// </summary>
public static class DebugStoryMenu
{
    const string Items = "Assets/Data/Items/";

    [MenuItem("Moonpetal/Debug/Quest 1 - Start (after the greenhouse)", false, 1)]
    static void Quest1Start()
    {
        Flags(ValleyContent.Arrived, ValleyContent.EnteredGreenhouse, ValleyContent.FoundSeed, ValleyContent.ReadNotebook,
            ValleyContent.BongAwake, ValleyContent.TriedPlanting, ValleyContent.Quest1Start, "diary:DiaryPage_Notebook", "diary:DiaryPage_TwoHands");
        Give("GlowSeed", 1);
    }

    [MenuItem("Moonpetal/Debug/Quest 1 - Gardener met", false, 2)]
    static void GardenerMet()
    {
        Quest1Start();
        Flags(ValleyContent.AskedVillagers, ValleyContent.AskedBaker, ValleyContent.AskedKid, ValleyContent.MetGardener);
    }

    [MenuItem("Moonpetal/Debug/Quest 1 - Beds cleared, letters in the bag", false, 3)]
    static void LettersInHand()
    {
        GardenerMet();
        Flags(ValleyContent.Bed0, ValleyContent.Bed1, ValleyContent.Bed2, ValleyContent.WeedsGiven, ValleyContent.BakerWaiting,
            ValleyContent.MailDodged, ValleyContent.MailStart,
            ValleyContent.BakerStart, ValleyContent.FlourDone,
            ValleyContent.CatStart, ValleyContent.CatLadderFound, ValleyContent.CatLadderPlaced, ValleyContent.CatTriedLadder,
            ValleyContent.CatAskedKid, ValleyContent.CatGotFish, ValleyContent.CatFishGrilled, ValleyContent.CatDone, "helper:Kid");
        Give("LetterBaker", 1);
        Give("LetterKid", 1);
    }

    [MenuItem("Moonpetal/Debug/Quest 1 - Three seed bags in the bag", false, 3)]
    static void ReadyToRead()
    {
        GardenerMet();
        Flags(ValleyContent.Bed0, ValleyContent.Bed1, ValleyContent.Bed2, ValleyContent.WeedsGiven, ValleyContent.BakerWaiting,
            ValleyContent.MailDodged, ValleyContent.MailStart, ValleyContent.LetterBakerGiven, ValleyContent.LetterKidGiven, ValleyContent.MailDelivered,
            ValleyContent.Bag1, ValleyContent.Bag2, ValleyContent.Bag3,
            "diary:DiaryNote_SilverDaisy", "diary:DiaryNote_Bench", "diary:DiaryNote_Stubborn",
            ValleyContent.BakerStart, ValleyContent.FlourDone,
            ValleyContent.CatStart, ValleyContent.CatLadderFound, ValleyContent.CatLadderPlaced, ValleyContent.CatTriedLadder,
            ValleyContent.CatAskedKid, ValleyContent.CatGotFish, ValleyContent.CatFishGrilled, ValleyContent.CatDone,
            "helper:Baker", "helper:Kid");
        Give("LostSeedBag", 3);
    }

    [MenuItem("Moonpetal/Debug/Move Player Next To Selected Object", false, 0)]
    static void MovePlayerToSelection()
    {
        GameObject target = Selection.activeGameObject;
        var controller = Object.FindAnyObjectByType<PlayerController>();
        GameObject player = controller != null ? controller.gameObject : null;
        if (target == null || player == null)
        {
            Debug.LogWarning("[Debug] Select an object in the Hierarchy first (and make sure the Player is in the scene).");
            return;
        }
        // Stand just below the target, so the player faces it from the front.
        Vector3 position = target.transform.position + new Vector3(0f, -0.6f, 0f);
        var body = player.GetComponent<Rigidbody2D>();
        if (body != null)
            body.position = position;
        player.transform.position = position;
        Debug.Log($"[Debug] Moved the player next to '{target.name}'.");
    }

    [MenuItem("Moonpetal/Debug/Quest 2 - Start (Quest 1 done)", false, 4)]
    static void Quest2Start()
    {
        ReadyToRead();
        Flags(ValleyContent.ReadToGardener, ValleyContent.GardenPlanted, FlagIds.PetalHope, FlagIds.KnowsKeeperRole,
            ValleyContent.MailDone, "diary:DiaryPage_WenLetter",
            "helper:Gardener", "helper:Baker", "helper:Postman", "helper:Kid", RiverContent.Quest2Start);
        Give("MoonpetalSeed", 3);
        Give("BlankLetter", 1);
    }

    [MenuItem("Moonpetal/Debug/Quest 2 - Both banks helped", false, 5)]
    static void Quest2BanksHelped()
    {
        Quest2Start();
        Flags(RiverContent.Arrived, RiverContent.MetEast, RiverContent.MetWest, RiverContent.MetBoth, RiverContent.HeardStory,
            RiverContent.GirlStart, RiverContent.GirlDelivered, RiverContent.GirlDone,
            RiverContent.FishStart, RiverContent.FishDelivered, RiverContent.FishDone,
            "helper:Girl", "helper:GrannySen", "helper:Fishmonger");
    }

    [MenuItem("Moonpetal/Debug/Quest 2 - Chiefs at the bridge", false, 6)]
    static void Quest2Meeting()
    {
        Quest2BanksHelped();
        Flags(RiverContent.BanksHelped, RiverContent.HalfEast, RiverContent.HalfWest, RiverContent.HalvesFound,
            RiverContent.ShownEast, RiverContent.ShownWest);
    }

    [MenuItem("Moonpetal/Debug/Quest 2 - Bridge repaired", false, 7)]
    static void Quest2BridgeRepaired()
    {
        Quest2Meeting();
        Flags(RiverContent.ShownBoth, RiverContent.Reconciled, "diary:DiaryPage_Festival",
            RiverContent.WoodSent, RiverContent.RopeSent, "helper:EastChief", "helper:WestChief");
    }

    [MenuItem("Moonpetal/Debug/Quest 3 - Start (Quest 2 done)", false, 8)]
    static void Quest3Start()
    {
        Quest2BridgeRepaired();
        Flags(FlagIds.BridgeRepaired, RiverContent.RiverPlanted, ForestContent.Quest3Start);
    }

    [MenuItem("Moonpetal/Debug/Quest 3 - Everyone invited", false, 9)]
    static void Quest3Invited()
    {
        Quest3Start();
        Flags(ForestContent.Entered, ForestContent.BoulderCleared, ForestContent.Moonlight,
            "diary:DiaryMural_0", "diary:DiaryMural_1", "diary:DiaryMural_2", "diary:DiaryMural_3", ForestContent.MuralsSeen,
            ForestContent.NeedEveryone, ForestContent.InvitedVillage, ForestContent.InvitedRiver);
    }

    [MenuItem("Moonpetal/Debug/Quest 3 - Start (Quest 2 done)", true)]
    [MenuItem("Moonpetal/Debug/Quest 3 - Everyone invited", true)]
    [MenuItem("Moonpetal/Debug/Quest 2 - Start (Quest 1 done)", true)]
    [MenuItem("Moonpetal/Debug/Quest 2 - Both banks helped", true)]
    [MenuItem("Moonpetal/Debug/Quest 2 - Chiefs at the bridge", true)]
    [MenuItem("Moonpetal/Debug/Quest 2 - Bridge repaired", true)]
    [MenuItem("Moonpetal/Debug/Move Player Next To Selected Object", true)]
    [MenuItem("Moonpetal/Debug/Quest 1 - Start (after the greenhouse)", true)]
    [MenuItem("Moonpetal/Debug/Quest 1 - Gardener met", true)]
    [MenuItem("Moonpetal/Debug/Quest 1 - Beds cleared, letters in the bag", true)]
    [MenuItem("Moonpetal/Debug/Quest 1 - Three seed bags in the bag", true)]
    static bool Playing() => Application.isPlaying;

    static void Flags(params string[] ids)
    {
        foreach (string id in ids)
            GameSession.Current.Flags.Set(id);
    }

    static void Give(string asset, int amount)
    {
        var item = AssetDatabase.LoadAssetAtPath<ItemData>(Items + asset + ".asset");
        int missing = amount - GameSession.Current.Inventory.Count(item);
        if (item != null && missing > 0)
            GameSession.Current.Inventory.Add(item, missing);
    }
}
