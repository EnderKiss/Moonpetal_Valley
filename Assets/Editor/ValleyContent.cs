using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The story content of the valley's first chapter (arrival, the greenhouse, Quest 1 and the village
/// side quests): items, villagers, notebook pages, quests and every line of dialogue.
/// How the quests hang together is described in Docs/Thiet-ke-nhiem-vu.md (section 3).
/// Assets are created or rewritten each time (their GUIDs stay), so edit the texts here and rebuild.
/// Used by ValleySceneBuilder.
/// </summary>
public static class ValleyContent
{
    const string ItemFolder = "Assets/Data/Items";
    const string NpcFolder = "Assets/Data/NPCs";
    const string DiaryFolder = "Assets/Data/Diary";
    const string QuestFolder = "Assets/Data/Quests";
    const string DialogueFolder = "Assets/Data/Dialogue/Valley";
    const string WenPortraitsPath = "Assets/Data/Characters/Elowen_Portraits.asset";

    // Story flags of this chapter.
    public const string Arrived = "valley_arrived";
    public const string EnteredGreenhouse = "gh_entered";
    public const string FoundSeed = "gh_seed";
    public const string ReadNotebook = "gh_notebook";
    public const string BongAwake = "bong_awake";
    public const string TriedPlanting = "gh_tried_planting";

    // Quest 1: asking around, the gardener, his three beds, grandmother's three seed bags, reading, planting.
    public const string Quest1Start = "quest1_start";
    public const string AskedVillagers = "q1_asked_villagers", AskedBaker = "q1_asked_baker", AskedKid = "q1_asked_kid";
    public const string MetGardener = "q1_met_gardener";
    public const string Bed0 = "q1_bed_0", Bed1 = "q1_bed_1", Bed2 = "q1_bed_2";
    /// <summary>All three beds are cleared (the id is kept from the old weeding step).</summary>
    public const string WeedsGiven = "q1_weeds_given";
    public const string BakerWaiting = "q1_baker_waiting";
    public const string Bag1 = "q1_bag_bakery", Bag2 = "q1_bag_field", Bag3 = "q1_bag_bench";
    public const string ReadToGardener = "q1_read_to_gardener";
    public const string GardenPlanted = "planted:garden_hope";

    // The baker: flour from the storehouse, then the second loaf for the gardener.
    public const string BakerStart = "sq_baker_start", FlourDone = "sq_baker_flour";
    public const string BreadGiven = "sq_bread_given", BreadRefused = "sq_bread_refused", BreadPlaced = "sq_bread_placed";
    /// <summary>Set by a FlagCombiner in every frame but the Square: the loaf is gone when Elowen comes back.</summary>
    public const string BreadEaten = "sq_bread_eaten";
    public const string BreadThanked = "sq_bread_thanked", FlowerTaken = "sq_bread_flower", BakerDone = "sq_baker_done";

    // Cu Ti: the cat on the roof, then grandmother's seed in a pot.
    public const string CatStart = "sq_cat_start", CatDone = "sq_cat_done";
    public const string CatLadderId = "valley_cat_ladder", CatLadderFound = "picked:valley_cat_ladder", CatLadderPlaced = "sq_cat_ladder_placed";
    public const string CatTriedLadder = "sq_cat_tried_ladder", CatAskedKid = "sq_cat_asked_kid", CatGotFish = "sq_cat_got_fish", CatFishGrilled = "sq_cat_fish_grilled";
    public const string PotTried = "sq_pot_tried", PotSprout = "sq_pot_sprout";

    // The postman: grandmother's letters he never delivered.
    public const string MailDodged = "sq_mail_dodged", MailStart = "sq_mail_start";
    public const string LetterBakerGiven = "sq_mail_baker", LetterKidGiven = "sq_mail_kid";
    /// <summary>Both letters are handed over (set by a FlagCombiner in the Square).</summary>
    public const string MailDelivered = "sq_mail_delivered";
    public const string MailDone = "sq_mail_done";

    public class Assets
    {
        public ItemData GlowSeed, Flour, WoodenLadder, DriedFish, GrilledFish, LetterBaker, LetterKid, BlankLetter, Bread, PressedFlower, LostSeedBag, PetalOfHope, MoonpetalSeed;
        public NPCData Baker, Postman, Kid, Gardener;
        public DiaryPageData NotebookPage, TwoHandsPage, NoteSilverDaisy, NoteBench, NoteStubborn, KeeperPage, WenLetterPage;
        public QuestData Quest1, FlourQuest, BreadQuest, CatQuest, PotQuest, MailQuest;
        public readonly Dictionary<string, DialogueData> Dialogues = new Dictionary<string, DialogueData>();
        public List<QuestData> AllQuests = new List<QuestData>();
        public List<DiaryPageData> AllPages = new List<DiaryPageData>();
    }

    // ------------------------------------------------------------------ build

    public static Assets Create()
    {
        var a = new Assets();
        PortraitSet wen = AssetDatabase.LoadAssetAtPath<PortraitSet>(WenPortraitsPath);

        a.GlowSeed = Item("GlowSeed", "Hạt giống phát sáng", "Hạt giống to bằng đầu ngón tay cái, phát ra thứ ánh sáng xanh bạc rất yếu, như ánh trăng dưới đáy giếng.", ItemCategory.Key);
        a.Flour = Item("Flour", "Bao bột", "Một bao bột mì nặng trĩu từ nhà kho của tiệm bánh.", ItemCategory.Material);
        a.WoodenLadder = Item("WoodenLadder", "Cái thang gỗ", "Cái thang của nhà Cu Tí, bậc thứ ba kêu cót két. Bà bán bánh mượn để lấy bột trên gác kho rồi quên trả.", ItemCategory.Other);
        a.DriedFish = Item("DriedFish", "Xâu cá khô", "Hai con cá khô buộc chung một sợi dây. Bác đưa thư bảo người bên sông gửi biếu từ hồi cây cầu còn đứng.", ItemCategory.Other);
        a.GrilledFish = Item("GrilledFish", "Đĩa cá nướng", "Cá khô nướng lại trong lò bánh, thơm lừng cả một góc phố.", ItemCategory.Other);
        a.LetterBaker = Item("LetterBaker", "Thư gửi bà bán bánh", "Phong bì màu kem, nét chữ nghiêng của bà. Bác đưa thư đã giữ nó suốt mùa đông.", ItemCategory.Other);
        a.LetterKid = Item("LetterKid", "Thư gửi Cu Tí", "Phong bì màu kem đề tên Cu Tí. Bên trong có vật gì nhỏ và cứng, lăn qua lăn lại.", ItemCategory.Other);
        // The same asset as RiverContent.BlankLetter: handed over at the end of this chapter, opened in the next.
        a.BlankLetter = Item("BlankLetter", "Lá thư không đề tên", "Lá thư cuối cùng trong túi bác đưa thư. Nét chữ của bà, nhưng ngoài phong bì để trống.", ItemCategory.Key);
        a.Bread = Item("Bread", "Ổ bánh hạt dẻ", "Ổ bánh thứ hai của buổi sáng, còn nóng. Năm mươi năm nay nó chưa bao giờ là phần của người mua.", ItemCategory.Other);
        a.PressedFlower = Item("PressedFlower", "Bông cúc bạc ép", "Một bông cúc bạc ép khô trong tờ giấy gấp tư. Mặt ngoài có ba chữ: Trả tiền bánh.", ItemCategory.Other);
        a.LostSeedBag = Item("LostSeedBag", "Túi hạt giống của bà", "Một túi hạt bà gửi lại, kèm một mẩu giấy viết tay.", ItemCategory.Seed);
        a.MoonpetalSeed = Item("MoonpetalSeed", "Hạt Moonpetal", "Những hạt nhỏ màu bạc tím, rụng ra từ bông hoa đầu tiên nở trong vườn ông làm vườn.", ItemCategory.Seed);
        a.PetalOfHope = Item("PetalOfHope", "Cánh Hoa Hy Vọng", "Một cánh hoa trong suốt như pha lê, ấm áp như một hơi thở.", ItemCategory.Petal);

        a.Baker = Npc("Baker", "Bà bán bánh", "Village");
        a.Postman = Npc("Postman", "Bác đưa thư", "Village");
        a.Kid = Npc("Kid", "Cu Tí", "Village");
        a.Gardener = Npc("Gardener", "Ông làm vườn", "Garden");

        a.NotebookPage = Page("DiaryPage_Notebook", "Sổ tay của bà",
            "Tưới vào buổi sớm, khi đất còn mát. Hạt Moonpetal ưa ánh trăng hơn ánh nắng.\nĐừng để luống nào trống quá một mùa. Đất cũng biết buồn.",
            "Trên bàn trong nhà kính");
        a.TwoHandsPage = Page("DiaryPage_TwoHands", "Hai đôi tay",
            "...ươm trong chậu nhỏ cho đến khi hạt ấm lên, rồi mới đưa ra luống.\nHạt này cần hai đôi tay.",
            "Một trang gần cuối sổ, dòng cuối được gạch chân hai lần");
        // The three notes are a trail: each one says where the next bag is.
        a.NoteSilverDaisy = Page("DiaryNote_SilverDaisy", "Hạt cúc bạc",
            "Hạt cúc bạc. Mùa thu năm ấy ông ấy trồng sai luống, cả vườn nở hoa lệch hết một bên. Ông ấy cãi là cố ý. Bà cười suốt cả tuần.",
            "Túi hạt bà gửi ở tiệm bánh");
        a.NoteBench = Page("DiaryNote_Bench", "Ghế đôi",
            "Sáng nào ông ấy cũng ra ghế đôi trước bà, rồi giả vờ là tình cờ. Bà để ổ bánh thứ hai lên chỗ trống rồi đi. Năm mươi năm, ông ấy chưa nói cảm ơn lần nào. Ông ấy trả bằng cách khác.",
            "Túi hạt chôn ở cuối hàng cúc trồng lệch");
        a.NoteStubborn = Page("DiaryNote_Stubborn", "Ông ấy bướng lắm",
            "Nếu một ngày bà không còn ở đây, ông ấy sẽ không trồng nữa đâu. Ông ấy bướng lắm. Nhưng nếu có ai đó chịu ngồi xuống cạnh ông ấy, ông ấy sẽ lại cầm cuốc thôi. Ông ấy chưa bao giờ trồng được hoa một mình. Bà cũng vậy.",
            "Túi hạt buộc dưới gầm ghế đôi");
        a.KeeperPage = Page("DiaryPage_Keeper", "Người Giữ Vườn của Moonpetal Valley",
            "Mùa xuân nhớ ươm hạt trong nhà kính. Nhớ báo mọi người trong làng đến nhận hạt. Vườn nào cũng cần ít nhất hai đôi tay.",
            "Trang sổ bị xé, cất cùng túi hạt cuối cùng");
        a.WenLetterPage = Page("DiaryPage_WenLetter", "Thư của bà",
            "Wen của bà.\nBà biết thế nào cháu cũng đến. Bà xin lỗi vì không đợi được cháu.",
            "Bác đưa thư giữ trong túi suốt mùa đông");
        a.AllPages.AddRange(new[] { a.NotebookPage, a.TwoHandsPage, a.NoteSilverDaisy, a.NoteBench, a.NoteStubborn, a.KeeperPage, a.WenLetterPage });

        // Journal lines are clues, not directions: each one says what Elowen knows, never where to walk.
        a.Quest1 = Quest("Quest_01_ForgottenGarden", "q1", "Khu vườn bị lãng quên",
            "Trong sổ của bà có một dòng gạch chân hai lần: \"Hạt này cần hai đôi tay.\" Đôi tay thứ hai là của ai?",
            Quest1Start,
            new StepSpec("Hỏi người trong làng về bà.", QuestStepKind.Talk, AskedVillagers),
            new StepSpec("Bà mua hai ổ bánh mỗi sáng. Một ông cụ sáng nào cũng ra đứng bên ghế đôi ở quảng trường, không nói với ai.", QuestStepKind.Talk, MetGardener),
            new StepSpec("Ông cụ bỏ về vườn của mình ngoài cánh đồng. Ba luống ở đó cỏ mọc ngang gối.", QuestStepKind.Other, WeedsGiven),
            new StepSpec("Ông bảo bà hay gửi hạt giống chỗ người quen. Thử hỏi tiệm bánh.", QuestStepKind.Talk, BakerWaiting),
            new StepSpec("Bà bán bánh chỉ đưa túi hạt cho người mang thư của bà đến. Lá thư ấy chưa bao giờ tới tay bà.", QuestStepKind.Collect, Bag1),
            new StepSpec("Mẩu giấy thứ nhất: \"Mùa thu năm ấy ông ấy trồng sai luống, cả vườn nở hoa lệch hết một bên.\"", QuestStepKind.Collect, Bag2),
            new StepSpec("Mẩu giấy thứ hai: \"Sáng nào ông ấy cũng ra ghế đôi trước bà, rồi giả vờ là tình cờ.\"", QuestStepKind.Collect, Bag3),
            new StepSpec("Đọc ba mẩu giấy của bà cho ông nghe.", QuestStepKind.ReadDiary, ReadToGardener),
            new StepSpec("Gieo hạt giống phát sáng cùng ông.", QuestStepKind.Plant, GardenPlanted));
        SetQuestRewards(a.Quest1, new[] { FlagIds.PetalHope, FlagIds.KnowsKeeperRole }, a.PetalOfHope, a.KeeperPage);

        a.FlourQuest = Quest("Quest_Side_Bakery", "sq_bakery", "Bột cho mẻ bánh mới",
            "Tiệm bánh hết bột, mà lưng bà bán bánh lại đau. Ba bao bột nằm trong nhà kho cạnh tiệm.",
            BakerStart,
            new StepSpec("Mang ba bao bột từ nhà kho cạnh tiệm.", QuestStepKind.Collect, null, a.Flour, 3),
            new StepSpec("Giao bột cho bà bán bánh.", QuestStepKind.Talk, FlourDone));
        // The obvious answer (hand him the loaf) fails; the loaf goes where grandmother always left it, and what
        // comes back the next time Elowen passes is the part nobody in the village knew.
        a.BreadQuest = Quest("Quest_Side_Bread", "sq_bread", "Ổ bánh thứ hai",
            "Trong thư, bà nhờ bà bán bánh mang ổ bánh thứ hai cho ông làm vườn. Bà bán bánh không dám.",
            LetterBakerGiven,
            new StepSpec("Bà bán bánh sẽ nướng ổ thứ hai, nếu tiệm còn bột.", QuestStepKind.Talk, BreadGiven),
            new StepSpec("Ông ấy sĩ diện, chẳng nhận tận tay ai thứ gì. Ngày xưa bà cầm bánh đi ra phía quảng trường.", QuestStepKind.Other, BreadPlaced),
            new StepSpec("Ổ bánh nằm trên ghế đôi rồi. Cứ để đó, đi làm việc khác đã.", QuestStepKind.Explore, BreadEaten),
            new StepSpec("Quay lại xem chiếc ghế đôi.", QuestStepKind.Explore, FlowerTaken),
            new StepSpec("Mang thứ tìm thấy trên ghế về cho bà bán bánh.", QuestStepKind.Talk, BakerDone));
        // The obvious answer (climb up) fails, the kid knows what the cat loves, and two neighbours together
        // (the postman's fish, the baker's oven) bring it down.
        a.CatQuest = Quest("Quest_Side_Cat", "sq_cat", "Mướp và mùi cá",
            "Con mèo Mướp của Cu Tí trèo lên mái nhà được, nhưng không chịu xuống.",
            CatStart,
            new StepSpec("Mái nhà cao quá, phải có thang. Thang nhà Cu Tí hôm nay không thấy đâu. Ai mượn rồi nhỉ?", QuestStepKind.Collect, CatLadderFound),
            new StepSpec("Dựng thang vào chái củi bên hông nhà Cu Tí.", QuestStepKind.Other, CatLadderPlaced),
            new StepSpec("Thang dựng rồi. Trèo lên đón Mướp.", QuestStepKind.Other, CatTriedLadder),
            new StepSpec("Lại gần là Mướp chạy ra mép mái. Cu Tí chắc biết Mướp thích gì.", QuestStepKind.Talk, CatAskedKid),
            new StepSpec("Mướp chỉ xuống khi ngửi thấy mùi cá nướng. Trong làng ai có cá, ai có lò?", QuestStepKind.Collect, CatFishGrilled),
            new StepSpec("Đặt đĩa cá nướng dưới chân thang, rồi lùi ra chờ.", QuestStepKind.Other, CatDone));
        // The world's rule shown small, and never named: the seed stays shut for one waterer, whoever it is.
        a.PotQuest = Quest("Quest_Side_Pot", "sq_pot", "Hạt của Cu Tí",
            "Bà gửi Cu Tí một hạt giống, dặn mỗi ngày tưới một lần.",
            LetterKidGiven,
            new StepSpec("Cu Tí tưới mãi mà hạt không lên. Xem thử cái chậu dưới cửa sổ nhà Cu Tí.", QuestStepKind.Explore, PotTried),
            new StepSpec("Cu Tí tưới một mình, hạt nằm im. Mình tưới một mình, hạt cũng nằm im.", QuestStepKind.Talk, PotSprout));
        a.MailQuest = Quest("Quest_Side_Mail", "sq_mail", "Những lá thư chưa gửi",
            "Bác đưa thư giữ thư của bà suốt mùa đông vì không đủ can đảm mang đi. Bác nhờ đưa giúp hai lá.",
            MailStart,
            new StepSpec("Trao thư của bà cho bà bán bánh và cho Cu Tí.", QuestStepKind.Talk, MailDelivered),
            new StepSpec("Lá thư cho ông làm vườn vẫn nằm trong túi áo ngực của bác đưa thư. Bác bảo lá ấy bác phải tự đưa.", QuestStepKind.Other, MailDone));
        a.AllQuests.AddRange(new[] { a.Quest1, a.MailQuest, a.FlourQuest, a.BreadQuest, a.CatQuest, a.PotQuest });

        CreateDialogues(a, wen);
        AssetDatabase.SaveAssets();
        return a;
    }

    // ------------------------------------------------------------------ dialogue

    static void CreateDialogues(Assets a, PortraitSet wen)
    {
        const string Bong = "Bông", BakerName = "Bà bán bánh", PostmanName = "Bác đưa thư", KidName = "Cu Tí", GardenerName = "Ông làm vườn";

        D(a, wen, "Arrival", new V
        {
            Note = "Lần đầu đến thung lũng", Forbid = { Arrived }, Set = { Arrived },
            Lines =
            {
                N("Con đường đất dẫn vào thung lũng chạy dọc những luống hoa đã khô từ lâu."),
                W(PortraitExpression.Sad, "Moonpetal Valley... Không giống những câu chuyện của bà chút nào."),
                W(PortraitExpression.Neutral, "Nhà kính của bà ở cuối thung lũng, đi qua làng và cánh đồng. Mình đến đó trước đã."),
            }
        });

        D(a, wen, "VillageSign", new V { Lines = { N("Moonpetal Valley – Thung lũng hoa trăng."), N("Bên dưới có ai đó khắc thêm: <i>\"Chào mừng người lạ.\"</i>") } });
        D(a, wen, "BusStop", new V { Lines = { N("Trạm xe buýt. Chuyến tiếp theo về thành phố: thứ Hai tuần sau.") } });
        D(a, wen, "Poster", new V
        {
            Lines =
            {
                N("Một tấm áp phích bạc màu dán lệch trên tường đá: <i>Lễ Trao Hạt – Mùa xuân năm nay, hẹn gặp mọi người ở nhà kính.</i>"),
                W(PortraitExpression.Neutral, "Lễ Trao Hạt... Không ai buồn gỡ nó xuống."),
            }
        });
        D(a, wen, "NoticeBoard",
            new V { Note = "Bác đưa thư đi phát thư lại", Req = { MailDone }, Lines = { N("Trên bảng tin có một tờ giấy mới, mực còn ướt: <i>Từ mai, thư phát tận nhà mỗi sáng. Xin lỗi bà con vì đã để chậm.</i>") } },
            new V { Lines = { N("Bảng tin của làng. Mấy tờ giấy cũ đã bạc màu, đinh ghim gỉ hết.") } });
        D(a, wen, "RiverSign",
            new V { Note = "Đường đã mở", Req = { RiverContent.Quest2Start }, Lines = { N("Đường ra bờ sông. Dòng chữ phấn đã bị ai đó xóa đi một nửa."), W(PortraitExpression.Neutral, "Ra xem bờ sông thế nào.") } },
            new V
        {
            Lines =
            {
                N("Đường ra bờ sông. Ai đó viết thêm bằng phấn: <i>Cầu gãy, đất sạt. Tạm thời đừng đi.</i>"),
                W(PortraitExpression.Neutral, "Để sau vậy."),
            }
        });
        D(a, wen, "Flowerbed",
            new V { Note = "Sau khi Cây Ánh Trăng hồi sinh", Req = { EndingContent.TreeRevived }, Lines = { N("Luống hoa sáng lấp lánh. Ai đó đã cắm một tấm biển nhỏ: <i>Hoa của cả làng.</i>") } },
            new V { Note = "Sau khi hoa nở trong vườn", Req = { FlagIds.PetalHope }, Lines = { W(PortraitExpression.Happy, "Đất ở đây ấm hơn rồi. Có lẽ một ngày nào đó...") } },
            new V { Lines = { W(PortraitExpression.Sad, "Hoa ở đây khô hết cả rồi. Thân cây gầy guộc, lá ngả màu rơm.") } });

        // The double bench in the square: where grandmother left the second loaf, and where her last bag hangs.
        D(a, wen, "Bench",
            new V
            {
                Note = "Đặt ổ bánh lên ghế", Req = { BreadGiven }, Forbid = { BreadPlaced }, Items = { (a.Bread, 1) }, Take = { (a.Bread, 1) }, Set = { BreadPlaced },
                Lines =
                {
                    N("Elowen phủi một khoảng bụi trên ghế, đặt ổ bánh hạt dẻ vào đó, rồi đi."),
                    S(Bong, "Mình không đợi xem ạ?"),
                    W(PortraitExpression.Neutral, "Không. Có người không thích bị nhìn."),
                }
            },
            new V
            {
                Note = "Túi hạt thứ ba dưới gầm ghế", Req = { Bag2 }, Forbid = { Bag3 }, Set = { Bag3, "diary:DiaryNote_Stubborn" }, Give = { (a.LostSeedBag, 1) },
                Lines =
                {
                    N("<i>\"Sáng nào ông ấy cũng ra ghế đôi trước bà.\"</i> Elowen cúi xuống nhìn dưới gầm ghế."),
                    N("Buộc vào thanh ngang bằng một sợi dây gai là một túi giấy nhỏ, nét chữ của bà."),
                    W(PortraitExpression.Sad, "Sáng nào ông cũng đứng ngay cạnh nó, mà không biết."),
                }
            },
            new V
            {
                Note = "Bông hoa ép thay cho ổ bánh", Req = { BreadEaten }, Forbid = { FlowerTaken }, Set = { FlowerTaken }, Give = { (a.PressedFlower, 1) },
                Lines =
                {
                    N("Ổ bánh không còn trên ghế. Ở đúng chỗ đó có một tờ giấy gấp tư, chặn dưới một hòn sỏi."),
                    N("Bên trong là một bông cúc bạc ép khô. Mặt ngoài tờ giấy có ba chữ: <i>Trả tiền bánh.</i>"),
                }
            },
            new V { Note = "Ổ bánh đang nằm trên ghế", Req = { BreadPlaced }, Forbid = { BreadEaten }, Lines = { N("Ổ bánh hạt dẻ nằm trên chỗ trống của chiếc ghế. Cứ để đó đã.") } },
            new V { Note = "Sáng nào cũng có bánh", Req = { BakerDone }, Lines = { N("Trên ghế có một ổ bánh hạt dẻ còn ấm. Không phải phần của mình.") } },
            new V { Note = "Sau khi ông lau ghế", Req = { ReadToGardener }, Lines = { N("Chiếc ghế đôi đã được lau bóng. Hai chỗ ngồi, vừa đủ cho hai người.") } },
            new V { Lines = { N("Một chiếc ghế đôi bằng gỗ. Bụi phủ dày trên cả hai chỗ ngồi.") } });

        // ---------- greenhouse ----------
        D(a, wen, "GreenhouseEnter", new V
        {
            Note = "Lần đầu vào nhà kính", Forbid = { EnteredGreenhouse }, Set = { EnteredGreenhouse },
            Lines =
            {
                N("Bên trong có mùi đất khô và gỗ cũ. Kính phủ bụi mờ, ánh nắng chỉ lọt vào thành những vệt vàng nhạt."),
                W(PortraitExpression.Neutral, "\"Mọi thứ cháu cần đều ở trong đó...\" Mình thử tìm xem bà để lại gì."),
            }
        });
        D(a, wen, "SeedBox",
            new V
            {
                Note = "Trang nhật ký cuối cùng", Req = { EndingContent.Spring }, Forbid = { EndingContent.GameEnd }, Set = { EndingContent.LastPageFlag, EndingContent.GameEnd },
                Lines =
                {
                    N("Elowen nhấc chiếc hộp gỗ nhỏ lên. Bên dưới là một trang giấy gấp làm tư, nét chữ nghiêng quen thuộc."),
                    N("<i>Cháu yêu. Hơn năm mươi năm trước, bà cũng đến thung lũng này với một chiếc túi và một nắm hạt, giống hệt cháu bây giờ.</i>"),
                    N("<i>Người Giữ Vườn trước bà không nói cho bà biết điều gì cả. Ông ấy để bà tự đi gặp từng người.</i>"),
                    N("<i>Bà có thể dặn mọi người hãy cùng nhau trồng hoa. Nhưng thung lũng cần người ta thật lòng muốn ở bên nhau, và điều đó không ai ra lệnh được.</i>"),
                    N("<i>Bà không để lại nhà kính để cháu cứu thung lũng một mình. Bà để lại nó để cháu đưa mọi người quay về với nhau.</i>"),
                    W(PortraitExpression.Shy, "Người lạ trên bức tranh đá... là bà."),
                    N("Elowen đặt vào hộp một nắm hạt mới từ Cây Ánh Trăng, đóng nắp lại, rồi đặt nó về chỗ cũ trên kệ."),
                    N("Đâu đó trong thung lũng, một ngày nào đó, sẽ lại có một người lạ đến."),
                }
            },
            new V { Note = "Sau trang cuối", Req = { EndingContent.GameEnd }, Lines = { N("Chiếc hộp gỗ nhỏ đựng đầy hạt giống mới, đang chờ người tiếp theo.") } },
            new V
            {
                Note = "Tìm thấy hạt giống", Forbid = { FoundSeed }, Set = { FoundSeed }, Give = { (a.GlowSeed, 1) },
                Lines =
                {
                    N("Trên kệ cao nhất có một chiếc hộp gỗ nhỏ. Bên trong, nằm trên lớp vải lanh, là một hạt giống to bằng đầu ngón tay cái."),
                    N("Nó phát ra một thứ ánh sáng rất yếu, xanh bạc, như ánh trăng phản chiếu dưới đáy giếng."),
                    W(PortraitExpression.Surprised, "Hạt giống... phát sáng?"),
                }
            },
            new V { Lines = { N("Chiếc hộp gỗ nhỏ giờ đã trống, chỉ còn lớp vải lanh.") } });
        D(a, wen, "Notebook",
            new V { Note = "Sau khi gieo thất bại", Req = { TriedPlanting }, Lines = { N("Dòng chữ gạch chân hai lần vẫn ở đó: <i>Hạt này cần hai đôi tay.</i>") } },
            new V
            {
                Note = "Lần đầu đọc sổ", Forbid = { ReadNotebook }, Set = { ReadNotebook, "diary:DiaryPage_Notebook" },
                Lines =
                {
                    N("Cuốn sổ tay bìa da của bà. Những ghi chép về cách chăm từng loại cây, xen lẫn những câu viết dở dang."),
                    N("Rất nhiều trang đã bị xé mất, chỉ còn lại những mép giấy lởm chởm ở gáy sổ."),
                    W(PortraitExpression.Sad, "Bà ơi... những trang còn lại đâu rồi?"),
                }
            },
            new V { Lines = { N("Những trang còn lại ghi cách chăm cây bằng nét chữ nghiêng quen thuộc.") } });
        D(a, wen, "Pot",
            new V { Note = "Bông đã ra đời", Req = { BongAwake }, Lines = { N("Chiếc chậu nhỏ nơi Bông ra đời. Đất vẫn còn hơi ấm.") } },
            new V
            {
                Note = "Gieo hạt vào chậu: Bông ra đời", Req = { FoundSeed }, Set = { BongAwake },
                Lines =
                {
                    N("Elowen đặt hạt giống vào chiếc chậu nhỏ, phủ đất và tưới chút nước, như bà vẫn làm."),
                    N("Và rồi có một điều gì đó cựa quậy. Từ lớp đất ẩm, một đốm sáng nhỏ bay lên, chậm rãi như bông bồ công anh."),
                    N("Nó nở ra thành hình một bông hoa bé xíu với năm cánh mỏng như sương, chớp chớp nhìn quanh như một đứa trẻ vừa thức giấc."),
                    W(PortraitExpression.Surprised, "Cậu là ai?"),
                    S(Bong, "Ở đâu đó rất xa... mẹ đang mệt."),
                    W(PortraitExpression.Happy, "Mình gọi cậu là Bông nhé."),
                    N("Bông có vẻ thích cái tên ấy. Elowen nhặt hạt giống lên. Có lẽ nó cần được gieo xuống luống đất thật."),
                }
            },
            new V { Lines = { N("Một chiếc chậu đất nhỏ, sạch sẽ, như đang chờ ai đó.") } });
        D(a, wen, "Bed",
            new V { Note = "Đã thử gieo", Req = { TriedPlanting }, Lines = { W(PortraitExpression.Neutral, "Hạt này cần hai đôi tay. Đôi tay thứ hai là của ai nhỉ?") } },
            new V
            {
                Note = "Gieo lần đầu thất bại", Req = { BongAwake }, Set = { TriedPlanting, Quest1Start, "diary:DiaryPage_TwoHands" },
                Lines =
                {
                    N("Elowen gieo hạt giống xuống luống đất, tưới nước rồi chờ đợi. Một ngày, rồi hai ngày."),
                    N("Hạt giống vẫn nằm im dưới đất, ánh sáng không mạnh lên chút nào."),
                    N("Đêm thứ ba, cô lật cuốn sổ của bà. Ở một trang gần cuối có một dòng chữ được gạch chân hai lần:"),
                    N("<i>Hạt này cần hai đôi tay.</i>"),
                    W(PortraitExpression.Neutral, "Hai đôi tay... Đôi tay thứ hai là của ai?"),
                    S(Bong, "Mình... không biết. Nhưng dưới kia có nhiều nhà lắm."),
                    N("Elowen nhặt hạt giống lên, cất lại vào túi, rồi nhìn xuống ngôi làng dưới chân đồi."),
                }
            },
            new V { Lines = { W(PortraitExpression.Neutral, "Một luống đất trống. Mình nên tìm xem bà để lại gì trước đã.") } });

        // ---------- the baker ----------
        // Variants that hand something over come first; what she says when nothing is pending comes last.
        D(a, wen, "Baker",
            new V
            {
                Note = "Mang bông cúc ép về", Forbid = { BakerDone }, Items = { (a.PressedFlower, 1) }, Take = { (a.PressedFlower, 1) }, Set = { BakerDone },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bà ơi, trên ghế đôi có cái này. Mặt ngoài ghi \"Trả tiền bánh\"."),
                    N("Bà bán bánh mở tờ giấy gấp tư. Bông cúc bạc ép khô nằm giữa lòng bàn tay bà, nhẹ như không."),
                    S(BakerName, "Năm mươi năm, sáng nào bà ấy cũng mang về cho bà một bông thế này. Bà cứ tưởng là bà ấy hái."),
                    S(BakerName, "Hóa ra là ông ấy trả."),
                    N("Bà vừa cười vừa lau mắt bằng vạt tạp dề."),
                    S(BakerName, "Từ mai bà lại nướng hai ổ. Ổ thứ hai bà tự mang ra ghế."),
                }
            },
            new V
            {
                Note = "Nướng cá cho Mướp", Req = { CatGotFish }, Forbid = { CatFishGrilled }, Items = { (a.DriedFish, 1) },
                Set = { CatFishGrilled }, Take = { (a.DriedFish, 1) }, Give = { (a.GrilledFish, 1) },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bà ơi, cho cháu mượn lò nướng mấy con cá khô được không ạ? Để dụ Mướp xuống."),
                    S(BakerName, "Lại con Mướp! Đưa đây bà."),
                    N("Bà bán bánh gạt mẻ bánh sang một bên, đặt hai con cá lên vỉ. Chẳng mấy chốc mùi cá nướng lan ra tận quảng trường."),
                    S(BakerName, "Mẹ Cu Tí ngày trước cũng hay mang cá sang nhờ bà nướng. Hai mẹ con nó dụ con mèo ấy bao nhiêu lần rồi."),
                    S(BakerName, "Đây, để vào đĩa cho đàng hoàng. Con mèo ấy kén lắm."),
                }
            },
            new V
            {
                Note = "Trao thư của bà: nhận túi hạt thứ nhất", Items = { (a.LetterBaker, 1) }, Take = { (a.LetterBaker, 1) }, Give = { (a.LostSeedBag, 1) },
                Set = { LetterBakerGiven, Bag1, a.Baker.HelperFlag, "diary:DiaryNote_SilverDaisy" },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bà ơi, thư của bà cháu gửi bà. Nó... đến hơi muộn."),
                    N("Bà bán bánh lau tay vào tạp dề rồi mới dám cầm. Bà đọc rất chậm, môi mấp máy theo từng chữ."),
                    S(BakerName, "Vẫn cái giọng ấy. Nhờ người ta mà như ra lệnh."),
                    S(BakerName, "Túi hạt của cháu đây. Bà ấy dặn đưa cho người mang thư đến, bà giữ đúng lời."),
                    N("Một túi hạt giống, nét chữ của bà. Trong túi có một mẩu giấy gấp nhỏ."),
                    S(BakerName, "Còn việc bà ấy nhờ bà trong thư... \"Ổ thứ hai, chị mang cho ông ấy giúp em.\""),
                    S(BakerName, "Bà không dám. Từ ngày bà ấy mất, ông ấy chẳng nhìn mặt ai."),
                }
            },
            new V
            {
                Note = "Giao đủ bột", Req = { BakerStart }, Forbid = { FlourDone }, Items = { (a.Flour, 3) }, Take = { (a.Flour, 3) }, Set = { FlourDone },
                Lines =
                {
                    W(PortraitExpression.Happy, "Cháu mang đủ ba bao bột rồi ạ."),
                    S(BakerName, "Ôi, cảm ơn cháu nhiều lắm! Có bột là có bánh. Lâu rồi lò của bà chưa được đỏ lửa cả ngày."),
                    S(BakerName, "Lát nữa cháu ghé nhé. Mẻ đầu bao giờ cũng thơm nhất."),
                }
            },
            new V
            {
                Note = "Hỏi về bà (một mảnh của câu trả lời)", Req = { Quest1Start }, Forbid = { AskedBaker }, Set = { AskedBaker, AskedVillagers },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bà ơi, bà có biết bà của cháu không ạ? Bà ấy sống ở nhà kính cuối thung lũng."),
                    S(BakerName, "Bà của cháu à? Sáng nào bà ấy cũng sang mua bánh mì hạt dẻ. Lúc nào cũng hai ổ."),
                    W(PortraitExpression.Neutral, "Hai ổ ạ? Bà cháu sống có một mình mà."),
                    S(BakerName, "Ổ thứ hai có bao giờ là của bà ấy đâu."),
                    S(BakerName, "Cháu là con bé ở thành phố đấy à? Hè nào bà ấy cũng bảo: năm nay con bé về."),
                    N("Elowen không biết phải trả lời thế nào."),
                }
            },
            new V
            {
                Note = "Đưa ổ bánh thứ hai", Req = { LetterBakerGiven, FlourDone }, Forbid = { BreadGiven }, Set = { BreadGiven }, Give = { (a.Bread, 1) },
                Lines =
                {
                    S(BakerName, "Ổ thứ hai đây, còn nóng. Cháu mang cho ông ấy giúp bà nhé?"),
                    S(BakerName, "Mà này. Ông ấy sĩ diện lắm, chẳng nhận tận tay ai thứ gì đâu. Năm mươi năm, bà ấy cũng chưa đưa tận tay lần nào."),
                    W(PortraitExpression.Neutral, "Thế bà cháu đưa bằng cách nào ạ?"),
                    S(BakerName, "Bà chỉ thấy bà ấy cầm bánh đi ra phía quảng trường thôi."),
                }
            },
            new V
            {
                Note = "Muốn nướng ổ thứ hai nhưng hết bột", Req = { LetterBakerGiven }, Forbid = { FlourDone, BakerStart }, Set = { BakerStart },
                Lines =
                {
                    S(BakerName, "Bà muốn nướng ổ thứ hai cho ông ấy, mà bột trong tiệm hết nhẵn rồi."),
                    S(BakerName, "Trong nhà kho cạnh tiệm còn ba bao. Cái lưng già này khiêng không nổi. Cháu giúp bà nhé?"),
                }
            },
            new V
            {
                Note = "Hỏi túi hạt: bà chưa nhận được thư", Req = { WeedsGiven }, Forbid = { Bag1, BakerWaiting }, Set = { BakerWaiting },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bà ơi, ông làm vườn bảo bà cháu có gửi một túi hạt giống ở tiệm mình."),
                    S(BakerName, "Có đấy, gửi từ mùa đông. Nhưng bà ấy dặn kỹ lắm: chỉ đưa cho người mang thư của bà ấy đến."),
                    S(BakerName, "Mà lạ thật. Bà ấy bảo đã gửi thư cho bà rồi, vậy mà mấy tháng nay bà chưa nhận được lá nào."),
                    W(PortraitExpression.Neutral, "Thư gửi trong làng thì chỉ qua tay một người thôi..."),
                }
            },
            new V { Note = "Vẫn chưa có thư", Req = { BakerWaiting }, Forbid = { Bag1 }, Lines = { S(BakerName, "Bà vẫn chưa nhận được lá thư nào cả, cháu ạ. Túi hạt bà cất kỹ rồi, không mất đâu.") } },
            new V
            {
                Note = "Hỏi về cái thang", Req = { CatStart, AskedBaker }, Forbid = { CatLadderFound, CatLadderPlaced, BakerStart }, Set = { BakerStart },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bà ơi, bà có thấy cái thang nhà Cu Tí đâu không ạ? Mướp lại trèo lên mái rồi."),
                    S(BakerName, "Ối chết, bà mượn nó để lấy bao bột trên gác kho, rồi quên khuấy mất."),
                    S(BakerName, "Nó vẫn dựa trong nhà kho cạnh tiệm đấy. Cháu cứ vào lấy."),
                    S(BakerName, "À mà nhân tiện... tiệm hết bột rồi, trong ấy còn ba bao. Cái lưng già này khiêng không nổi."),
                    S(BakerName, "Cháu vào lấy thang thì tiện tay khiêng giúp bà luôn nhé?"),
                    W(PortraitExpression.Happy, "Dạ, một công đôi việc ạ."),
                }
            },
            new V { Note = "Đang khiêng bột", Req = { BakerStart }, Forbid = { FlourDone }, Lines = { S(BakerName, "Ba bao bột trong nhà kho cạnh tiệm ấy. Cháu khiêng giúp bà nhé.") } },
            new V { Note = "Ông ấy không nhận tận tay", Req = { BreadGiven }, Forbid = { BreadPlaced }, Lines = { S(BakerName, "Ông ấy không nhận à? Bà đã bảo mà. Bà ấy thì chưa bao giờ đưa tận tay, chỉ cầm bánh đi ra phía quảng trường thôi.") } },
            new V { Note = "Bánh đã để trên ghế", Req = { BreadPlaced }, Forbid = { FlowerTaken }, Lines = { S(BakerName, "Cháu để ở ghế đôi rồi à? Thế thì cứ kệ đấy. Ông ấy không thích bị ai nhìn đâu.") } },
            new V { Note = "Sau khi bờ sông nở hoa", Req = { FlagIds.PetalUnity }, Lines = { S(BakerName, "Lễ Trao Hạt ấy à? Ngày xưa bà nướng bánh suốt ba ngày liền, cả hai bờ sông sang lấy."), S(BakerName, "Bà của cháu đứng giữa cầu chia hạt cho từng người. Ai cũng phải nhận, không ai được từ chối. Bà ấy cười bảo: hoa không nở cho ai một mình.") } },
            new V { Note = "Sáng nào cũng hai ổ", Req = { BakerDone }, Lines = { S(BakerName, "Sáng nay ổ thứ hai lại đổi được một bông cúc. Lãi nhất làng đấy cháu ạ.") } },
            new V { Note = "Sau khi hoa nở", Req = { FlagIds.PetalHope }, Lines = { S(BakerName, "Đêm qua cả làng đều thấy ánh sáng từ khu vườn ngoài cánh đồng đấy, cháu ạ."), S(BakerName, "Lâu lắm rồi bà mới thấy ông ấy cười.") } },
            new V { Note = "Đã có bột", Req = { FlourDone }, Lines = { S(BakerName, "Bánh mì hạt dẻ hôm nay thơm lắm, nhờ cháu đấy.") } },
            new V
            {
                Note = "Nhờ khiêng bột (sau khi đã hỏi về bà)", Req = { AskedBaker }, Set = { BakerStart },
                Lines =
                {
                    S(BakerName, "À, cháu ơi. Tiệm hết bột, mà cái lưng già này đau quá..."),
                    S(BakerName, "Cháu khiêng giúp bà ba bao bột từ nhà kho bên cạnh được không?"),
                    W(PortraitExpression.Happy, "Dạ, để cháu."),
                }
            },
            new V { Lines = { S(BakerName, "Chào cháu. Cháu mới đến à? Bánh mì hạt dẻ vừa ra lò đấy.") } });

        // ---------- the postman ----------
        D(a, wen, "Postman",
            new V
            {
                Note = "NV3: nhờ đưa thư mời cả thung lũng lên rừng", Req = { ForestContent.NeedEveryone }, Forbid = { ForestContent.InvitedVillage },
                Set = { ForestContent.InvitedVillage, ForestContent.InvitedRiver },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bác ơi, trong rừng có một bông Moonpetal cổ đang tàn. Nó cần người của cả thung lũng, cả làng lẫn hai bờ sông."),
                    S(PostmanName, "Cả thung lũng à. Thế thì phải có thư mời, đưa tận tay từng nhà."),
                    N("Bác đưa thư lấy trong túi ra một xấp phong bì trắng, liếm đầu bút chì."),
                    S(PostmanName, "Cháu đọc, bác viết. Bốn mươi năm đưa thư, chưa có xấp nào bác muốn đưa bằng xấp này."),
                    S(PostmanName, "Cháu cứ lên rừng trước. Bác đi hết làng, rồi qua cầu sang hai bờ. Không sót nhà nào đâu."),
                }
            },
            new V { Note = "NV3: đang đi đưa thư mời", Req = { ForestContent.InvitedVillage }, Forbid = { ForestContent.Gathered }, Lines = { S(PostmanName, "Còn ba nhà nữa thôi. Cháu lên rừng trước đi, mọi người theo ngay sau.") } },
            new V
            {
                Note = "Xin cá khô cho Mướp", Req = { CatAskedKid }, Forbid = { CatGotFish }, Set = { CatGotFish }, Give = { (a.DriedFish, 1) },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bác ơi, bác có cá khô không ạ? Mướp nhà Cu Tí lại trèo lên mái rồi."),
                    S(PostmanName, "Con mèo ấy lại thế à? Ha ha."),
                    S(PostmanName, "Có đây. Người bên sông biếu bác từ hồi cây cầu còn đứng. Bác cất mãi, không nỡ ăn một mình."),
                    S(PostmanName, "Cá khô ăn sống thì Mướp chê đấy. Phải nướng lên cho thơm. Lò tiệm bánh lúc nào cũng nóng."),
                }
            },
            new V
            {
                Note = "Thú nhận: những lá thư chưa gửi", Req = { BakerWaiting }, Forbid = { MailStart }, Set = { MailStart, MailDodged }, Give = { (a.LetterBaker, 1), (a.LetterKid, 1) },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bác ơi. Bà cháu có gửi thư cho bà bán bánh từ mùa đông. Bà ấy bảo chưa nhận được."),
                    N("Bác đưa thư giật mình. Cái túi tuột khỏi vai, và một xấp phong bì màu kem trượt ra đất. Nét chữ nghiêng, hơi run ở cuối dòng."),
                    S(PostmanName, "...Bà cháu viết trong tuần cuối cùng. Nhờ bác mang đi từng nhà."),
                    S(PostmanName, "Bốn mươi năm bác đưa thư, chưa chậm một lá. Nhưng thư của người vừa mất thì bác không đưa nổi. Đưa lá nào là phải đứng nhìn người ta khóc lá ấy."),
                    S(PostmanName, "Cháu là cháu của bà. Cháu đưa thì khác. Hai lá này: một của bà bán bánh, một của thằng Cu Tí."),
                    S(PostmanName, "Còn lá của ông làm vườn... lá ấy bác phải tự đưa. Chỉ là chưa phải hôm nay."),
                }
            },
            new V
            {
                Note = "Hỏi về bà: lảng đi", Req = { Quest1Start }, Forbid = { MailDodged }, Set = { MailDodged },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Bác ơi, bác có biết bà của cháu không ạ?"),
                    S(PostmanName, "Bà cháu à... Biết chứ. Ở đây ai mà không biết."),
                    N("Bác đưa thư siết quai túi thư, nhìn đi chỗ khác."),
                    S(PostmanName, "Bác đang dở tay. Hôm khác nhé cháu."),
                }
            },
            new V { Note = "Đang nhờ đưa hai lá thư", Req = { MailStart }, Forbid = { MailDelivered }, Lines = { S(PostmanName, "Hai lá ấy nhờ cả vào cháu. Thằng Cu Tí thì phải lựa lúc nó chịu đứng yên mới đưa được.") } },
            new V
            {
                Note = "Hai lá đã trao, lá thứ ba còn trong túi áo", Req = { MailDelivered }, Forbid = { MailDone },
                Lines =
                {
                    S(PostmanName, "Cháu đưa xong cả rồi à. Không ai ngã quỵ cả... Vậy mà bác sợ suốt mấy tháng."),
                    S(PostmanName, "Lá của ông làm vườn bác vẫn để trong túi áo ngực. Sắp rồi. Bác hứa."),
                }
            },
            new V { Note = "Gợi ý chỗ cái thang", Req = { CatStart }, Forbid = { CatLadderFound }, Lines = { S(PostmanName, "Cái thang nhà Cu Tí à? Sáng qua bác thấy bà bán bánh vác một cái thang vào nhà kho cạnh tiệm.") } },
            new V { Note = "Vẫn lảng", Req = { MailDodged }, Forbid = { MailStart }, Lines = { N("Thấy Elowen, bác đưa thư cúi xuống lục túi thư. Bác lục rất lâu.") } },
            new V { Note = "Sau khi bờ sông nở hoa", Req = { FlagIds.PetalUnity }, Lines = { S(PostmanName, "Hồi trước bác bảo cháu đi dạo bờ sông cho đẹp... thật ra là bác không nỡ kể chuyện lễ hội."), S(PostmanName, "Nhắc đến lễ là nhắc đến bà cháu. Cả làng ai cũng sợ cháu buồn.") } },
            new V { Note = "Đi phát thư lại", Req = { MailDone }, Lines = { S(PostmanName, "Sáng nay bác phát hết thư trước giờ cơm trưa. Lâu lắm rồi mới lại thế.") } },
            new V { Lines = { S(PostmanName, "Chào cháu! Có thư cho cháu thì bác mang lên tận đồi nhé.") } });

        // After the flower blooms he walks out to the gardener's plot with the letter he could not deliver all winter.
        D(a, wen, "PostmanFields",
            new V
            {
                Note = "Tự tay đưa lá thư cuối, rồi lá thư của Elowen", Req = { GardenPlanted }, Forbid = { MailDone },
                Set = { MailDone, a.Postman.HelperFlag, "diary:DiaryPage_WenLetter" }, Give = { (a.BlankLetter, 1) },
                Lines =
                {
                    N("Bác đưa thư đứng ở mép luống, hai tay cầm một phong bì đã sờn góc."),
                    S(PostmanName, "Ông ơi. Lá này... của bà ấy. Đáng ra tôi phải mang đến từ mùa đông."),
                    N("Ông làm vườn nhìn cái phong bì rất lâu. Rồi ông chùi tay vào áo, và nhận lấy."),
                    S(GardenerName, "Anh giữ nó cẩn thận quá. Không nhàu một nếp."),
                    S(PostmanName, "Còn một lá nữa. Bác đã giấu cháu, Elowen ạ."),
                    S(PostmanName, "Lá này đề tên cháu. Bác sợ cháu đọc xong sẽ bắt chuyến xe thứ Hai về thành phố."),
                    N("<i>Wen của bà. Bà biết thế nào cháu cũng đến. Bà xin lỗi vì không đợi được cháu.</i>"),
                    W(PortraitExpression.Sad, "...Cháu mới là người phải xin lỗi. Hè nào cháu cũng hứa sẽ về."),
                    S(Bong, "Nhưng cậu đến rồi mà."),
                    S(PostmanName, "Trong túi bác còn đúng một lá, không đề tên ai. Cháu cầm lấy. Biết đâu cháu tìm ra người nhận."),
                    N("Bác đưa thư cúi chào rồi quay về phía quảng trường, bước nhanh hơn mọi ngày."),
                }
            },
            new V { Lines = { S(PostmanName, "Bác về phát nốt chỗ thư còn lại đây.") } });

        // ---------- Cu Ti ----------
        D(a, wen, "Kid",
            new V
            {
                Note = "Trao thư của bà: một hạt giống", Req = { CatDone }, Items = { (a.LetterKid, 1) }, Take = { (a.LetterKid, 1) }, Set = { LetterKidGiven },
                Lines =
                {
                    W(PortraitExpression.Happy, "Cu Tí, bà của chị có thư gửi em này."),
                    S(KidName, "Thư ạ? Em chưa có thư bao giờ!"),
                    N("Cu Tí xé phong bì. Một hạt giống nhỏ lăn ra giữa lòng bàn tay."),
                    S(KidName, "Bà viết: \"Cháu trồng giúp bà nhé. Mỗi ngày tưới một lần.\" Em trồng luôn đây!"),
                    N("Cu Tí chạy vào nhà, bê ra một cái chậu đất, đặt dưới cửa sổ rồi vùi hạt xuống thật sâu."),
                }
            },
            new V
            {
                Note = "Tưới cùng nhau: mầm nhú", Req = { PotTried }, Forbid = { PotSprout }, Set = { PotSprout },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Chị tưới thử rồi. Nó vẫn nằm im."),
                    S(KidName, "Em tưới ba lần rồi cũng thế. Hay bà dặn sai hả chị?"),
                    W(PortraitExpression.Neutral, "Hay là... mình tưới cùng nhau một lần xem?"),
                    S(KidName, "Tưới cùng thì khác gì ạ?"),
                    W(PortraitExpression.Happy, "Chị cũng không biết. Thử thôi."),
                    N("Hai người cùng cầm cái gáo dừa, nghiêng nước xuống chậu."),
                    N("Mặt đất trong chậu nứt ra một đường rất nhỏ. Một cái mầm xanh bạc nhú lên, còn đội nguyên vỏ hạt trên đầu."),
                    S(KidName, "Nó lên rồi! Chị ơi nó lên rồi!"),
                    S(Bong, "Nó nghe thấy hai người đấy."),
                }
            },
            new V
            {
                Note = "Hạt không lên", Req = { LetterKidGiven }, Forbid = { PotTried },
                Lines = { S(KidName, "Em tưới ba lần rồi đấy! Sáng, trưa, chiều. Mà nó chẳng nhúc nhích gì cả."), S(KidName, "Chị xem giúp em cái chậu với.") }
            },
            new V { Note = "Mầm đã lên", Req = { PotSprout }, Lines = { S(KidName, "Sáng nào em với chị cũng tưới chung nhé? Em tưới một mình nó lại dỗi cho xem.") } },
            new V
            {
                Note = "Hỏi về bà (một mảnh của câu trả lời)", Req = { CatStart }, Forbid = { AskedKid }, Set = { AskedKid, AskedVillagers },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Cu Tí này, em có biết bà của chị không? Bà ở nhà kính trên đồi ấy."),
                    S(KidName, "Bà kẹo gừng ạ? Biết chứ!"),
                    S(KidName, "Bà hay ngồi ghế đôi ngoài kia với ông cụ. Giờ sáng nào ông cũng ra đấy, đứng một mình thôi, không ngồi."),
                    S(KidName, "Em chào mà ông chẳng nghe thấy."),
                }
            },
            new V { Note = "Mướp đã xuống", Req = { CatDone }, Lines = { S(KidName, "Mướp ăn hết sạch cả đầu cá luôn! Giờ nó cứ lẽo đẽo theo em thôi."), S(KidName, "Bác đưa thư với bà bán bánh cũng ra xem. Lâu lắm rồi mới có nhiều người đứng trước nhà em thế.") } },
            new V { Note = "Đang đi tìm cá", Req = { CatAskedKid }, Lines = { S(KidName, "Mẹ hay nướng cá khô trong lò. Mà nhà em hết cá rồi, lò cũng nguội..."), S(KidName, "Bác đưa thư hay được người ta biếu đồ ăn lắm. Còn lò thì... tiệm bánh lúc nào cũng nóng!") } },
            new V
            {
                Note = "Trèo thang thất bại, hỏi Cu Tí", Req = { CatTriedLadder }, Set = { CatAskedKid },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Chị trèo lên rồi, nhưng Mướp sợ, chạy tuốt ra mép mái."),
                    S(KidName, "Mướp chỉ quen mỗi em với mẹ thôi. Người lạ là nó trốn."),
                    S(KidName, "Hôm nào nó trèo lên mái, mẹ em chỉ cần nướng con cá khô. Ngửi thấy mùi là nó tự tụt xuống ngay."),
                    S(KidName, "Nhưng mẹ đi chợ bên sông rồi, chiều tối mới về..."),
                    W(PortraitExpression.Happy, "Vậy để chị đi kiếm cá nướng."),
                }
            },
            new V { Note = "Thang đã dựng, chưa trèo", Req = { CatLadderPlaced }, Lines = { S(KidName, "Cái thang nhà em đây rồi! Chị trèo lên đi, nhanh lên!") } },
            new V { Note = "Đi tìm thang", Req = { CatStart }, Lines = { S(KidName, "Thang nhà em hôm qua còn dựng ở chái củi mà... Chắc ai mượn rồi."), S(KidName, "Chị hỏi thử mấy nhà quanh quảng trường xem.") } },
            new V
            {
                Note = "Nhờ bắt mèo", Req = { Quest1Start }, Set = { CatStart },
                Lines =
                {
                    S(KidName, "Chị ơi! Con Mướp trèo lên mái rồi không xuống được!"),
                    S(KidName, "Mà cái thang nhà em cũng biến đâu mất rồi!"),
                    W(PortraitExpression.Happy, "Để chị đi tìm thang."),
                }
            },
            new V { Lines = { S(KidName, "Chị là ai thế? Chị ở nhà kính à? Ở đó có ma đấy!") } });

        D(a, wen, "Ladder",
            new V { Note = "Mướp đã xuống", Req = { CatDone }, Lines = { N("Đĩa cá đã sạch trơn. Chỉ còn mấy cái xương nằm ngay ngắn, như Mướp cố ý xếp lại.") } },
            new V
            {
                Note = "Đặt đĩa cá nướng", Req = { CatStart }, Items = { (a.GrilledFish, 1) }, Take = { (a.GrilledFish, 1) }, Set = { CatDone, a.Kid.HelperFlag },
                Lines =
                {
                    N("Elowen đặt đĩa cá nướng xuống chân thang rồi lùi ra mấy bước."),
                    N("Trên mái, cái mũi hồng của Mướp khịt khịt. Nó nhìn xuống, nhìn Elowen, rồi lại nhìn đĩa cá."),
                    N("Rồi nó bước từng bậc thang, chậm rãi như chưa từng có chuyện gì xảy ra, ngồi xuống cạnh đĩa và bắt đầu ăn."),
                    S(KidName, "Mướp! Mướp xuống rồi!"),
                    S(Bong, "Con mèo đâu có sợ độ cao. Nó chỉ chờ ai đó gọi đúng cách thôi."),
                }
            },
            new V { Note = "Trèo lại lần nữa", Req = { CatTriedLadder }, Lines = { N("Trèo lên nữa thì Mướp lại chạy ra mép mái mất. Phải để nó tự xuống.") } },
            new V
            {
                Note = "Trèo lên mái lần đầu (thất bại)", Req = { CatLadderPlaced }, Set = { CatTriedLadder },
                Lines =
                {
                    N("Elowen trèo lên chiếc thang gỗ. Thang kêu cót két ở bậc thứ ba."),
                    W(PortraitExpression.Happy, "Mướp ơi, lại đây nào..."),
                    N("Mướp xù lông, lùi một bước, rồi một bước nữa, tới tận mép mái bên kia. Một viên ngói trượt xuống, vỡ đánh choang."),
                    S(KidName, "Chị ơi đừng! Nó ngã mất!"),
                    N("Elowen vội trèo xuống. Mướp vẫn ngồi trên mép mái, đuôi quất qua quất lại."),
                }
            },
            new V
            {
                Note = "Dựng thang", Req = { CatStart }, Items = { (a.WoodenLadder, 1) }, Take = { (a.WoodenLadder, 1) }, Set = { CatLadderPlaced },
                Lines =
                {
                    N("Elowen dựng cái thang vào mép mái chái củi, lắc thử cho chắc."),
                    S(KidName, "Đúng thang nhà em rồi! Bậc thứ ba kêu cót két đấy, chị cẩn thận."),
                }
            },
            new V { Note = "Chưa có thang", Req = { CatStart }, Lines = { W(PortraitExpression.Neutral, "Mái cao quá, với không tới. Phải có cái thang mới được.") } },
            new V { Lines = { N("Chái củi nhà Cu Tí. Mái lợp đá xanh, cao quá đầu người.") } });

        // Cu Ti's pot with grandmother's seed (shown once he has her letter).
        D(a, wen, "KidPot",
            new V { Note = "Cây đã nở", Req = { PotSprout, EndingContent.TreeRevived }, Lines = { N("Một bông Moonpetal nhỏ nở trong chậu của Cu Tí, sáng dịu như một ngọn đèn ngủ.") } },
            new V { Note = "Mầm đã lên", Req = { PotSprout }, Lines = { N("Cái mầm xanh bạc trong chậu của Cu Tí. Hôm nay nó cao hơn hôm qua một chút.") } },
            new V { Note = "Đã tưới thử", Req = { PotTried }, Lines = { N("Đất còn ướt đẫm. Tưới thêm cũng thế thôi.") } },
            new V
            {
                Note = "Tưới thử một mình", Req = { LetterKidGiven }, Set = { PotTried },
                Lines =
                {
                    N("Một cái chậu đất dưới cửa sổ. Đất nhão ra vì được tưới quá tay."),
                    N("Elowen múc một gáo nước mưa từ cái thùng cạnh chái củi, tưới thật chậm. Rồi chờ."),
                    W(PortraitExpression.Neutral, "Chẳng có gì cả. Giống hệt cái hạt của mình trong nhà kính."),
                }
            },
            new V { Lines = { N("Một cái chậu đất trống.") } });

        // ---------- the gardener and his plot ----------
        D(a, wen, "Gardener",
            new V { Note = "NV3: đã nhận thư mời", Req = { ForestContent.InvitedVillage }, Forbid = { ForestContent.Gathered }, Lines = { S(GardenerName, "Bác đưa thư vừa ghé, đưa tận tay ông một lá thư mời. Rừng Ánh Trăng à... Bà ấy cũng từng dẫn cả làng lên đó."), S(GardenerName, "Ông đi lấy cái cuốc đã.") } },
            new V { Note = "NV3: cần gọi mọi người", Req = { ForestContent.NeedEveryone }, Forbid = { ForestContent.InvitedVillage }, Lines = { S(GardenerName, "Gọi cả thung lũng à? Chân ông không đi hết từng nhà được. Nhưng trong làng có một người, cả đời chỉ làm mỗi việc gõ cửa từng nhà.") } },
            new V
            {
                Note = "Đọc ba mẩu giấy cho ông nghe", Req = { Bag3 }, Forbid = { ReadToGardener }, Items = { (a.LostSeedBag, 3) },
                Set = { ReadToGardener, a.Gardener.HelperFlag }, Take = { (a.LostSeedBag, 3) },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Ông ơi, cháu tìm được ba túi hạt của bà. Trong mỗi túi có một mẩu giấy."),
                    W(PortraitExpression.Neutral, "\"Hạt cúc bạc. Mùa thu năm ấy ông ấy trồng sai luống, cả vườn nở hoa lệch hết một bên. Ông ấy cãi là cố ý.\""),
                    N("Ông làm vườn không nói gì. Nhưng khóe miệng ông khẽ động."),
                    W(PortraitExpression.Neutral, "\"Sáng nào ông ấy cũng ra ghế đôi trước bà, rồi giả vờ là tình cờ.\""),
                    S(GardenerName, "Tình cờ thật mà."),
                    W(PortraitExpression.Shy, "\"Ông ấy bướng lắm. Nhưng ông ấy chưa bao giờ trồng được hoa một mình. Bà cũng vậy.\""),
                    S(GardenerName, "Bướng à... Không phải bướng đâu."),
                    S(GardenerName, "Năm bà ấy ốm, ông trồng cả vườn một mình. Không bông nào sáng. Ông cứ nghĩ là tại tay ông."),
                    N("Hai người ngồi im rất lâu trên bậc thềm. Rồi ông đứng dậy, vào góc nhà, lấy chiếc cuốc cũ treo trên vách xuống."),
                    S(GardenerName, "Thôi được. Ông trồng cùng cháu."),
                }
            },
            new V
            {
                Note = "Đưa bánh tận tay: ông không nhận", Req = { MetGardener }, Forbid = { BreadRefused, BreadPlaced }, Items = { (a.Bread, 1) }, Set = { BreadRefused },
                Lines =
                {
                    W(PortraitExpression.Happy, "Ông ơi, bà bán bánh gửi ông ổ bánh hạt dẻ, còn nóng ạ."),
                    S(GardenerName, "Ông không đói."),
                    N("Ông không nhìn ổ bánh. Nhưng ông cũng không nhìn đi chỗ khác."),
                }
            },
            new V
            {
                Note = "Ổ bánh trên ghế đã có người ăn", Req = { BreadEaten }, Forbid = { BreadThanked }, Set = { BreadThanked },
                Lines =
                {
                    S(GardenerName, "...Sáng nay trên ghế có một ổ bánh hạt dẻ."),
                    S(GardenerName, "Ông không hỏi ai để đấy. Cháu cũng đừng nói."),
                }
            },
            new V { Note = "Sau khi bờ sông nở hoa", Req = { FlagIds.PetalUnity }, Lines = { S(GardenerName, "Tối qua ông đứng ở đây cũng thấy ánh đèn bên sông. Giống hệt ngày xưa."), S(GardenerName, "Bà ấy mà thấy chắc cười mãi không thôi.") } },
            new V
            {
                Note = "Sau khi nhận thư của bà: kể về bờ sông (bắt đầu NV2)", Req = { GardenPlanted, MailDone }, Forbid = { RiverContent.Quest2Start },
                Set = { RiverContent.Quest2Start }, Give = { (a.MoonpetalSeed, 3) },
                Lines =
                {
                    N("Hai người ngồi trên bậc thềm, nhìn ra phía con sông. Lá thư của bà nằm trong túi áo ngực ông, chưa mở."),
                    S(GardenerName, "Ngày xưa, bờ sông là nơi Moonpetal nở đẹp nhất thung lũng. Đêm trăng tròn, cả hai bờ sáng rực như có ai rải sao xuống nước."),
                    W(PortraitExpression.Neutral, "Thế bây giờ thì sao ạ?"),
                    S(GardenerName, "Bây giờ thì... cháu tự xem đi."),
                    S(GardenerName, "Cầm lấy mấy hạt này. Bông hoa đầu tiên rụng hạt sáng nay. Hoa ở đâu cũng cần người gieo cùng."),
                    N("Con đường xuống bờ sông, chỗ tấm biển cuối cánh đồng, giờ đã đi được."),
                }
            },
            new V { Note = "Đường ra sông đã mở", Req = { RiverContent.Quest2Start }, Lines = { S(GardenerName, "Ra bờ sông đi cháu. Đường ở cuối cánh đồng ấy."), S(GardenerName, "Bây giờ thì... cháu tự xem đi.") } },
            new V { Note = "Hoa vừa nở, ngồi với hoa", Req = { GardenPlanted }, Lines = { N("Ông làm vườn ngồi xuống cạnh bông hoa, không rời mắt khỏi nó."), S(GardenerName, "Để ông ngồi với nó một lúc đã.") } },
            new V { Note = "Đã đọc thư, chờ gieo", Req = { ReadToGardener }, Lines = { S(GardenerName, "Hạt giống đâu, cháu? Mình gieo ở luống giữa ấy, chỗ bà ấy với ông chăm mấy chục năm.") } },
            new V { Note = "Đang tìm túi hạt", Req = { WeedsGiven }, Lines = { S(GardenerName, "Bà ấy gửi hạt chỗ người quen, rồi để lại giấy cho người ta lần theo. Cái trò ấy bà ấy chơi cả đời.") } },
            new V { Note = "Đang dọn ba luống", Req = { MetGardener }, Lines = { S(GardenerName, "Ba luống ấy bà ấy tự tay vun. Ông không đụng vào.") } },
            new V
            {
                Note = "Gặp lần đầu bên ghế đôi", Req = { AskedVillagers }, Set = { MetGardener },
                Lines =
                {
                    N("Ông cụ đứng cạnh chiếc ghế đôi, nhìn vào chỗ trống trên ghế."),
                    S(GardenerName, "..."),
                    S(GardenerName, "Cháu có đôi mắt của bà ấy."),
                    W(PortraitExpression.Shy, "Cháu là Elowen. Bà để lại cho cháu một hạt giống. Sổ của bà viết rằng nó cần hai đôi tay."),
                    S(GardenerName, "Ông không trồng gì nữa."),
                    N("Ông quay đi, bước chậm về phía cánh đồng."),
                    W(PortraitExpression.Neutral, "Sáng nào ông cũng ra đây, mà không ngồi xuống..."),
                }
            },
            new V { Lines = { N("Một ông cụ đứng bên chiếc ghế đôi, hai tay chắp sau lưng. Ông không quay lại.") } });

        // Three overgrown beds. Whichever is cleared last also brings the gardener down from his step.
        L[] lead =
        {
            N("Ba luống đã sạch cỏ. Ông cụ bước xuống khỏi bậc thềm, lần đầu tiên, và đứng nhìn rất lâu."),
            S(GardenerName, "Bà ấy còn cái tật gửi hạt giống khắp làng, mỗi người quen một túi. Bảo là để dành cho mùa sau."),
            S(GardenerName, "Tiệm bánh chắc còn giữ. Cháu hỏi thử xem."),
        };
        Bed(a, wen, "Bed0", Bed0, Bed1, Bed2, lead,
            N("Elowen nhổ từng nắm cỏ. Dưới lớp rễ lộ ra một cái xẻng nhỏ, cán gỗ mòn nhẵn, khắc một bông hoa năm cánh."),
            S(GardenerName, "...Cái xẻng ấy bà ấy làm mất ba mùa liền. Lần nào cũng bảo là cho đất mượn."),
            N("Elowen mang cái xẻng lại, đặt lên bậc thềm cạnh ông."));
        Bed(a, wen, "Bed1", Bed1, Bed0, Bed2, lead,
            N("Giữa đám cỏ có một tấm biển gỗ nhỏ, chữ viết tay: <i>CÚC BẠT</i>."),
            S(GardenerName, "Cúc bạc. Bà ấy viết sai, ông bảo sửa, bà ấy bảo hoa có biết đọc đâu."),
            N("Elowen cắm tấm biển xuống cạnh bậc thềm nhà ông."));
        Bed(a, wen, "Bed2", Bed2, Bed0, Bed1, lead,
            N("Vắt trên cọc tre cuối luống là một đôi găng tay vải, vá chằng vá đụp, ngón cái bên phải thủng một lỗ."),
            S(GardenerName, "Đôi ấy ông vá. Bà ấy đeo thêm mười năm, chỉ để trêu tay nghề của ông."),
            N("Elowen phủi đất, đặt đôi găng lên bậc thềm."));

        // The second bag, at the end of the row he planted crooked.
        D(a, wen, "CrookedRow",
            new V
            {
                Note = "Túi hạt thứ hai", Req = { Bag1 }, Forbid = { Bag2 }, Set = { Bag2, "diary:DiaryNote_Bench" }, Give = { (a.LostSeedBag, 1) },
                Lines =
                {
                    N("Một hàng cúc khô chạy xiên qua vườn, cắt ngang mọi luống khác. <i>\"Trồng sai luống\"</i>, bà viết thế."),
                    N("Elowen lần theo hàng cúc đến gốc cuối cùng. Vùi nông dưới đất là một cái hũ sành, trong có một túi giấy."),
                    W(PortraitExpression.Happy, "Lại một mẩu giấy nữa."),
                }
            },
            new V { Note = "Đã lấy túi hạt", Req = { Bag2 }, Lines = { N("Hàng cúc trồng lệch. Ông bảo là cố ý.") } },
            new V { Lines = { N("Một hàng cúc khô chạy xiên, lệch hẳn so với các luống trong vườn.") } });

        D(a, wen, "PlantNotReady", new V
        {
            Lines = { W(PortraitExpression.Neutral, "Mình không thể gieo một mình. Hạt này cần hai đôi tay.") }
        });
        L[] bloom =
        {
            N("Elowen đào hố, ông làm vườn đặt hạt xuống. Hai đôi tay cùng vun đất."),
            N("Lần này, hạt giống không nằm im. Một chồi non xanh bạc vươn lên, lá mở ra, rồi một nụ hoa nở bung dưới ánh hoàng hôn."),
            S(GardenerName, "Bà ấy hay bảo... hoa này không chịu nở cho ai một mình."),
            N("Giữa lòng bông hoa, một cánh hoa trong suốt tách ra và đáp vào lòng bàn tay Elowen, ấm áp như một hơi thở."),
            S(Bong, "Ngày trước, có rất nhiều người hát quanh mẹ."),
        };
        var bloomWithPostman = new V { Note = "Hoa nở, bác đưa thư đang tới", Req = { MailDelivered } };
        bloomWithPostman.Lines.AddRange(bloom);
        bloomWithPostman.Lines.Add(N("Từ phía quảng trường, bác đưa thư đang đi tới, một tay giữ chặt túi áo ngực."));
        var bloomAlone = new V { Note = "Hoa nở" };
        bloomAlone.Lines.AddRange(bloom);
        D(a, wen, "PlantBloom", bloomWithPostman, bloomAlone);
    }

    /// <summary>
    /// One overgrown bed in the gardener's plot. Clearing it turns up something of grandmother's and a
    /// remark from him; the bed cleared last (the other two flags are set) also plays the lead-in to the seed bags.
    /// </summary>
    static void Bed(Assets a, PortraitSet wen, string name, string flag, string other1, string other2, L[] lead, params L[] find)
    {
        var last = new V { Note = "Luống cuối cùng", Req = { MetGardener, other1, other2 }, Forbid = { flag }, Set = { flag, WeedsGiven } };
        last.Lines.AddRange(find);
        last.Lines.AddRange(lead);
        var one = new V { Note = "Dọn luống", Req = { MetGardener }, Forbid = { flag }, Set = { flag } };
        one.Lines.AddRange(find);
        D(a, wen, name, last, one, new V { Lines = { N("Cỏ dại mọc cao ngang gối, che kín cả luống đất.") } });
    }

    // ------------------------------------------------------------------ helpers: specs

    class V
    {
        public string Note = "";
        public List<string> Req = new List<string>();
        public List<string> Forbid = new List<string>();
        public List<(ItemData item, int amount)> Items = new List<(ItemData, int)>();
        public List<string> Set = new List<string>();
        public List<(ItemData item, int amount)> Take = new List<(ItemData, int)>();
        public List<(ItemData item, int amount)> Give = new List<(ItemData, int)>();
        public List<L> Lines = new List<L>();
    }

    class L
    {
        public bool IsWen;
        public string Speaker;
        public PortraitExpression Expression;
        public string Text;
    }

    static L W(PortraitExpression e, string t) => new L { IsWen = true, Expression = e, Text = t };
    static L S(string speaker, string t) => new L { Speaker = speaker, Text = t };
    static L N(string t) => new L { Speaker = "", Text = $"<i>{t}</i>" };

    class StepSpec
    {
        public string Description, Flag;
        public QuestStepKind Kind;
        public ItemData Item;
        public int Amount;

        public StepSpec(string description, QuestStepKind kind, string flag, ItemData item = null, int amount = 1)
        {
            Description = description; Kind = kind; Flag = flag; Item = item; Amount = amount;
        }
    }

    static void D(Assets a, PortraitSet wen, string name, params V[] variants)
    {
        a.Dialogues[name] = GetOrCreate<DialogueData>(DialogueFolder, "Dialogue_" + name, so =>
        {
            SerializedProperty list = so.FindProperty("variants");
            list.arraySize = variants.Length;
            for (int i = 0; i < variants.Length; i++)
            {
                V v = variants[i];
                SerializedProperty p = list.GetArrayElementAtIndex(i);
                p.FindPropertyRelative("note").stringValue = v.Note;
                SetStrings(p.FindPropertyRelative("requiredFlags"), v.Req);
                SetStrings(p.FindPropertyRelative("forbiddenFlags"), v.Forbid);
                SetStrings(p.FindPropertyRelative("flagsToSet"), v.Set);
                SetItems(p.FindPropertyRelative("requiredItems"), v.Items);
                SetItems(p.FindPropertyRelative("itemsToTake"), v.Take);
                SetItems(p.FindPropertyRelative("itemsToGive"), v.Give);
                p.FindPropertyRelative("choices").arraySize = 0; // the valley has no answers to pick yet

                SerializedProperty lines = p.FindPropertyRelative("lines");
                lines.arraySize = v.Lines.Count;
                for (int j = 0; j < v.Lines.Count; j++)
                {
                    L line = v.Lines[j];
                    SerializedProperty e = lines.GetArrayElementAtIndex(j);
                    bool portrait = line.IsWen && wen != null;
                    e.FindPropertyRelative("speaker").objectReferenceValue = portrait ? wen : null;
                    e.FindPropertyRelative("speakerName").stringValue = line.IsWen ? (portrait ? "" : "Elowen") : line.Speaker;
                    e.FindPropertyRelative("expression").enumValueIndex = (int)line.Expression;
                    e.FindPropertyRelative("text").stringValue = line.Text;
                }
            }
        });
    }

    static void SetItems(SerializedProperty list, List<(ItemData item, int amount)> items)
    {
        list.arraySize = items.Count;
        for (int i = 0; i < items.Count; i++)
        {
            SerializedProperty e = list.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("item").objectReferenceValue = items[i].item;
            e.FindPropertyRelative("amount").intValue = items[i].amount;
        }
    }

    static ItemData Item(string asset, string displayName, string description, ItemCategory category)
    {
        var icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{PixelUIImporter.ItemFolder}/{asset}.png");
        return GetOrCreate<ItemData>(ItemFolder, asset, so =>
        {
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("description").stringValue = description;
            so.FindProperty("category").enumValueIndex = (int)category;
            if (icon != null)
                so.FindProperty("icon").objectReferenceValue = icon;
        });
    }

    static NPCData Npc(string asset, string displayName, string area)
    {
        return GetOrCreate<NPCData>(NpcFolder, asset, so =>
        {
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("area").stringValue = area;
        });
    }

    static DiaryPageData Page(string asset, string title, string body, string foundAt)
    {
        return GetOrCreate<DiaryPageData>(DiaryFolder, asset, so =>
        {
            so.FindProperty("title").stringValue = title;
            so.FindProperty("body").stringValue = body;
            so.FindProperty("foundAt").stringValue = foundAt;
        });
    }

    static QuestData Quest(string asset, string id, string title, string summary, string startFlag, params StepSpec[] steps)
    {
        return GetOrCreate<QuestData>(QuestFolder, asset, so =>
        {
            // Quest 1 keeps its old id (asset name) so earlier saves still match.
            if (string.IsNullOrEmpty(so.FindProperty("id").stringValue) && asset != "Quest_01_ForgottenGarden")
                so.FindProperty("id").stringValue = id;
            so.FindProperty("title").stringValue = title;
            so.FindProperty("summary").stringValue = summary;
            so.FindProperty("startFlag").stringValue = startFlag;
            SerializedProperty list = so.FindProperty("steps");
            list.arraySize = steps.Length;
            for (int i = 0; i < steps.Length; i++)
            {
                SerializedProperty e = list.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("description").stringValue = steps[i].Description;
                e.FindPropertyRelative("kind").enumValueIndex = (int)steps[i].Kind;
                e.FindPropertyRelative("completionFlag").stringValue = steps[i].Flag ?? "";
                e.FindPropertyRelative("requiredItem").objectReferenceValue = steps[i].Item;
                e.FindPropertyRelative("requiredAmount").intValue = steps[i].Amount;
            }
        });
    }

    static void SetQuestRewards(QuestData quest, string[] flags, ItemData item, DiaryPageData page)
    {
        var so = new SerializedObject(quest);
        SetStrings(so.FindProperty("rewardFlags"), new List<string>(flags));
        SerializedProperty items = so.FindProperty("rewardItems");
        items.arraySize = 1;
        items.GetArrayElementAtIndex(0).FindPropertyRelative("item").objectReferenceValue = item;
        items.GetArrayElementAtIndex(0).FindPropertyRelative("amount").intValue = 1;
        SerializedProperty pages = so.FindProperty("rewardDiaryPages");
        pages.arraySize = 1;
        pages.GetArrayElementAtIndex(0).objectReferenceValue = page;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(quest);
    }

    static void SetStrings(SerializedProperty list, List<string> values)
    {
        list.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++)
            list.GetArrayElementAtIndex(i).stringValue = values[i];
    }

    static T GetOrCreate<T>(string folder, string assetName, Action<SerializedObject> fill) where T : ScriptableObject
    {
        UIBuildKit.EnsureFolder(folder);
        string path = $"{folder}/{assetName}.asset";
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        var so = new SerializedObject(asset);
        fill(so);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
        return asset;
    }
}
