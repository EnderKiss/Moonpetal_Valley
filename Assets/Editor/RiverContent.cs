using System.Collections.Generic;
using UnityEditor;
using static ContentKit;

/// <summary>
/// Story content of Quest 2 "Ánh đèn bên dòng sông" (the two river banks): items, villagers,
/// the festival notebook page, the main quest, two side quests and all dialogue.
/// Assets are rewritten on every run (GUIDs stay), so edit the texts here and rebuild.
/// Used by GameContent and the River*Area classes.
/// </summary>
public static class RiverContent
{
    const string DialogueFolder = "Assets/Data/Dialogue/River";
    public const string EastArea = "EastBank";
    public const string WestArea = "WestBank";

    // Story flags of this chapter.
    public const string Quest2Start = "quest2_start";
    public const string Arrived = "river_arrived";
    public const string MetEast = "q2_met_east";
    public const string MetWest = "q2_met_west";
    /// <summary>Both chiefs have been asked about the bridge, in either order (set by a FlagCombiner).</summary>
    public const string MetBoth = "q2_met_both";
    public const string HeardStory = "q2_heard_story";
    public const string BanksHelped = "q2_banks_helped";
    public const string HalfEast = "q2_half_east";
    public const string HalfWest = "q2_half_west";
    public const string HalvesFound = "q2_halves_found";
    public const string ShownEast = "q2_shown_east";
    public const string ShownWest = "q2_shown_west";
    public const string ShownBoth = "q2_shown_both";
    public const string Reconciled = "q2_reconciled";
    public const string WoodSent = "q2_wood_sent";
    public const string RopeSent = "q2_rope_sent";
    public const string RiverPlanted = "planted:river_unity";
    public const string GirlStart = "sq_girl_start", GirlDelivered = "sq_girl_delivered", GirlDone = "sq_girl_done";
    public const string FishStart = "sq_fish_start", FishDelivered = "sq_fish_delivered", FishDone = "sq_fish_done";

    public class Assets
    {
        public ItemData GirlLetter, Kite, BlankLetter, LampHalfEast, LampHalfWest, PetalOfUnity;
        public NPCData EastChief, WestChief, Girl, GrannySen, Fishmonger, Knitter;
        public DiaryPageData FestivalPage;
        public QuestData Quest2, GirlQuest, FishQuest;
        public readonly Dictionary<string, DialogueData> Dialogues = new Dictionary<string, DialogueData>();
        public List<QuestData> AllQuests = new List<QuestData>();
        public List<DiaryPageData> AllPages = new List<DiaryPageData>();
        public string FestivalPageFlag => "diary:DiaryPage_Festival";
    }

    public static Assets Create()
    {
        var a = new Assets();
        PortraitSet wen = LoadWen();

        a.GirlLetter = Item("GirlLetter", "Thư của bé Na", "Lá thư bé Na viết cho bà ngoại bên bờ Tây, dán một hình trái tim bằng giấy đỏ.", ItemCategory.Other);
        a.Kite = Item("Kite", "Con diều cũ", "Con diều giấy của mẹ bé Na hồi nhỏ. Bà Sen buộc một sợi len đỏ vào đuôi diều, để cháu nhìn là biết của bà.", ItemCategory.Other);
        a.BlankLetter = Item("BlankLetter", "Lá thư không đề tên", "Lá thư cuối cùng trong túi bác đưa thư. Nét chữ của bà, nhưng ngoài phong bì để trống.", ItemCategory.Key);
        a.LampHalfEast = Item("LampHalfEast", "Nửa chiếc đèn (bờ Đông)", "Nửa khung đèn lồng bằng gỗ, cong vênh vì bão, được bọc cẩn thận trong tấm vải dầu.", ItemCategory.Key);
        a.LampHalfWest = Item("LampHalfWest", "Nửa chiếc đèn (bờ Tây)", "Nửa chiếc đèn lồng phủ bụi, giấy dán rách gần hết. Những nút dây ở mép khung buộc theo một kiểu rất riêng.", ItemCategory.Key);
        a.PetalOfUnity = Item("PetalOfUnity", "Cánh Hoa Gắn Kết", "Một cánh hoa màu hổ phách, ấm như ánh đèn lồng giữa đêm.", ItemCategory.Petal);

        a.EastChief = Npc("EastChief", "Bác Tùng (trưởng bờ Đông)", EastArea);
        a.WestChief = Npc("WestChief", "Ông Khải (trưởng bờ Tây)", WestArea);
        a.Girl = Npc("Girl", "Bé Na", EastArea);
        a.GrannySen = Npc("GrannySen", "Bà Sen", WestArea);
        a.Fishmonger = Npc("Fishmonger", "Bác Lộc bán cá", WestArea);
        a.Knitter = Npc("Knitter", "Cụ Nhàn", WestArea);

        a.FestivalPage = Page("DiaryPage_Festival", "Lễ Trao Hạt",
            "Mỗi mùa xuân, hạt ươm trong nhà kính được chia cho mọi người: người trong làng, người hai bờ sông, người sống gần rừng. Ai cũng gieo một ít, ở đâu cũng được.\nLễ năm nào cũng làm trên cây cầu, chỗ hai bờ gặp nhau. Đèn của hai cậu nhóc ấy năm nào cũng đẹp nhất.",
            "Gói trong giấy dầu, nhét trong khe đá dưới trụ cầu");
        a.AllPages.Add(a.FestivalPage);

        // Journal lines are clues, not directions (see Docs/Thiet-ke-nhiem-vu.md).
        a.Quest2 = Quest("Quest_02_RiverLantern", "q2", "Ánh đèn bên dòng sông",
            "Ông làm vườn kể ngày xưa bờ sông là nơi Moonpetal nở đẹp nhất thung lũng. Vì sao giờ không còn nữa?",
            Quest2Start,
            new StepSpec("Một cây cầu gãy, hai bờ không nhìn nhau. Hỏi xem vì sao không ai sửa nó.", QuestStepKind.Talk, MetBoth),
            new StepSpec("Lá thư không đề tên của bà vẫn nằm trong túi. Người già nhất bên sông chắc nhận ra nét chữ.", QuestStepKind.Talk, HeardStory),
            new StepSpec("Không bắt hai ông làm lành được. Nhưng quanh họ có người đang khổ vì cây cầu: một cô bé bờ Đông, một bác bán cá bờ Tây.", QuestStepKind.Other, BanksHelped),
            new StepSpec("Hai ông từng làm chung một chiếc đèn lồng, và trận bão làm nó vỡ đôi. Mỗi nửa giờ ở đâu?", QuestStepKind.Collect, HalvesFound),
            new StepSpec("Không ai vứt nửa của mình đi. Cho mỗi ông thấy nửa mà người kia vẫn giữ.", QuestStepKind.Other, ShownBoth),
            new StepSpec("Hai ông đã ra hai đầu cầu gãy.", QuestStepKind.Talk, Reconciled),
            new StepSpec("Bông bảo dưới chân cầu có thứ gì đó đang chờ.", QuestStepKind.ReadDiary, "diary:DiaryPage_Festival"),
            new StepSpec("Lễ Trao Hạt làm trên chính cây cầu này. Bờ Đông có gỗ, bờ Tây có đinh và dây.", QuestStepKind.Other, FlagIds.BridgeRepaired),
            new StepSpec("Gieo hạt bên cầu cùng người hai bờ.", QuestStepKind.Plant, RiverPlanted));
        SetQuestRewards(a.Quest2, new[] { FlagIds.PetalUnity, FlagIds.KnowsFestival }, a.PetalOfUnity, null);

        // The letter never comes back as a letter: the granny cannot read, and her answer crosses the river on a kite.
        a.GirlQuest = Quest("Quest_Side_GirlLetter", "sq_girl", "Con diều qua sông",
            "Bé Na ở bờ Đông ngày nào cũng ra bờ sông vẫy tay sang bên kia, nơi bà ngoại bé sống.",
            GirlStart,
            new StepSpec("Mang thư của bé Na sang cho bà Sen ở bờ Tây.", QuestStepKind.Talk, GirlDelivered),
            new StepSpec("Bà Sen đưa một con diều thay cho thư trả lời. Gió sông thổi từ đầu cầu gãy bờ Tây sang bờ Đông.", QuestStepKind.Other, GirlDone));
        // The crate takes two people, one from each bank: the first time the banks touch hands since the bridge fell.
        a.FishQuest = Quest("Quest_Side_Fish", "sq_fish", "Thùng cá hai người khiêng",
            "Từ khi cầu sập, bác Lộc bán cá ở bờ Tây không mang cá sang chợ bờ Đông được nữa.",
            FishStart,
            new StepSpec("Thùng cá phải hai người khiêng, mà bác Lộc chỉ lội được nửa sông. Tìm một người bờ Đông chịu ra đỡ đầu kia.", QuestStepKind.Talk, FishDelivered),
            new StepSpec("Ra khúc sông cạn phía nam.", QuestStepKind.Explore, FishDone));
        a.AllQuests.AddRange(new[] { a.Quest2, a.GirlQuest, a.FishQuest });

        CreateDialogues(a, wen);
        AssetDatabase.SaveAssets();
        return a;
    }

    static void D(Assets a, PortraitSet wen, string name, params V[] variants) =>
        a.Dialogues[name] = Dialogue(DialogueFolder, name, wen, variants);

    static void CreateDialogues(Assets a, PortraitSet wen)
    {
        const string east = "Bác Tùng", west = "Ông Khải", girl = "Bé Na", granny = "Bà Sen", fish = "Bác Lộc", knit = "Cụ Nhàn", bong = "Bông";
        string page = a.FestivalPageFlag;

        D(a, wen, "Arrival", new V
        {
            Note = "Lần đầu ra bờ sông", Forbid = { Arrived }, Set = { Arrived },
            Lines =
            {
                N("Con đường dẫn xuống một dòng sông rộng, nước đục màu đất. Giữa dòng là cây cầu gỗ gãy đôi, hai đầu cầu chĩa ra như hai bàn tay không với tới nhau."),
                W(PortraitExpression.Sad, "Đây là nơi Moonpetal từng nở đẹp nhất sao..."),
                S(bong, "Bên này có người. Bên kia cũng có người. Nhưng họ không nhìn nhau."),
            }
        });
        D(a, wen, "FordSign", new V { Lines = { N("Khúc sông cạn. Lội qua được khi nước thấp. <i>Đi chậm thôi, đá trơn.</i>") } });
        D(a, wen, "Bridge",
            new V { Note = "Cầu đã sửa", Req = { FlagIds.BridgeRepaired }, Lines = { N("Những tấm ván mới còn thơm mùi nhựa thông, đóng từ hai đầu và gặp nhau ở giữa sông.") } },
            new V { Lines = { N("Cây cầu gãy đôi giữa dòng. Gỗ thì mục, dây thì đứt, nhưng hai trụ đá vẫn vững."), W(PortraitExpression.Neutral, "Không ai sửa nó suốt mấy năm trời...") } });
        D(a, wen, "Woodshed",
            new V
            {
                Note = "Tìm nửa đèn bờ Đông", Req = { BanksHelped }, Forbid = { HalfEast }, Set = { HalfEast }, Give = { (a.LampHalfEast, 1) },
                Lines =
                {
                    N("Elowen giúp bác Tùng xếp lại đống gỗ trong kho. Dưới cùng, sau mấy chồng ván thông, có một vật được bọc cẩn thận trong tấm vải dầu."),
                    N("Nửa chiếc đèn lồng. Khung gỗ cong vênh một bên, giấy dán rách gần hết."),
                    S(east, "...Cái đó à. Cháu cứ cầm đi. Để đấy cũng chẳng để làm gì."),
                    W(PortraitExpression.Neutral, "Bác giữ nó bao nhiêu năm, mà lại bọc kỹ thế này."),
                }
            },
            new V { Lines = { N("Kho gỗ của bờ Đông, chất đầy ván thông còn thơm mùi nhựa. Đủ để dựng lại cả một cây cầu.") } });
        D(a, wen, "WestLantern",
            new V
            {
                Note = "Mượn nửa đèn bờ Tây", Req = { BanksHelped }, Forbid = { HalfWest }, Set = { HalfWest }, Give = { (a.LampHalfWest, 1) },
                Lines =
                {
                    N("Treo dưới mái hiên nhà ông Khải là nửa chiếc đèn lồng phủ đầy bụi. Nó chưa bao giờ bị gỡ xuống."),
                    W(PortraitExpression.Neutral, "Ông Khải ơi, cháu mượn nửa chiếc đèn này một hôm được không ạ?"),
                    S(west, "..."),
                    S(west, "Nhẹ tay thôi. Giấy mục lắm rồi."),
                }
            },
            new V { Note = "Đã mượn", Req = { HalfWest }, Lines = { N("Chiếc móc dưới mái hiên giờ trống trơn.") } },
            new V { Lines = { N("Dưới mái hiên treo nửa chiếc đèn lồng cũ, phủ bụi dày.") } });
        D(a, wen, "Market",
            new V { Note = "Đã có cá", Req = { FishDone }, Lines = { N("Quầy chợ bờ Đông hôm nay có mùi cá tươi. Tấm bảng <i>Cá sông</i> được ai đó lau sạch.") } },
            new V { Note = "Cô Mận đã nhận lời", Req = { FishDelivered }, Lines = { S("Cô Mận", "Tôi xắn quần xong rồi đây. Ra khúc sông cạn thôi cháu.") } },
            new V
            {
                Note = "Nhờ người bờ Đông ra đỡ thùng cá", Req = { FishStart }, Set = { FishDelivered },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Cô ơi, bác Lộc bên bờ Tây có một thùng cá tươi, mà một mình bác ấy chỉ khiêng được nửa sông."),
                    S("Cô Mận", "Thằng Lộc à? Mấy năm rồi tôi chưa thấy mặt nó. Cũng mấy năm rồi quầy này chưa có con cá nào."),
                    N("Cô bán rau nhìn tấm bảng <i>Cá sông</i> đã bạc màu, rồi nhìn xuống đôi dép của mình."),
                    S("Cô Mận", "Nước chỗ cạn tới đâu? Đầu gối à. Được. Bảo nó vác ra đi."),
                }
            },
            new V { Lines = { N("Một quầy chợ gần như trống. Tấm bảng gỗ ghi <i>Cá sông</i> đã bạc màu. Cô bán rau ngồi một mình sau mấy mớ cải.") } });
        // Plays by itself when Elowen reaches the ford once someone from the east bank has agreed.
        D(a, wen, "FordCarry", new V
        {
            Note = "Hai bờ cùng khiêng thùng cá", Req = { FishDelivered }, Forbid = { FishDone }, Set = { FishDone, a.Fishmonger.HelperFlag },
            Lines =
            {
                N("Bác Lộc lội ra từ bờ Tây, vác thùng cá trên vai, nước ngập đến gối. Cô Mận lội ra từ bờ Đông."),
                N("Hai người gặp nhau ở đúng giữa dòng. Cô Mận đỡ lấy một đầu thùng."),
                S("Cô Mận", "Nặng thế này mà anh định vác một mình à."),
                S(fish, "Thì có ai đỡ đâu mà không vác một mình."),
                N("Họ khiêng cái thùng vào bờ Đông, mỗi người một đầu, chẳng ai nói thêm câu nào. Nhưng cũng chẳng ai buông tay trước."),
                S(bong, "Lần đầu tiên hai bờ chạm vào nhau đấy."),
            }
        });
        // The broken west end of the bridge, where the river wind blows straight across.
        D(a, wen, "KiteSpot",
            new V
            {
                Note = "Thả diều sang bờ Đông", Items = { (a.Kite, 1) }, Forbid = { GirlDone }, Set = { GirlDone, a.Girl.HelperFlag }, Take = { (a.Kite, 1) },
                Lines =
                {
                    N("Elowen đứng ở đầu cầu gãy, chờ một cơn gió rồi buông tay. Con diều giấy chao một vòng, rồi vọt lên, kéo sợi len đỏ bay ngang mặt sông."),
                    N("Bên bờ Đông, một cô bé đang vẫy tay bỗng đứng sững lại. Rồi cô bé nhảy cẫng lên, chạy dọc mép nước theo con diều."),
                    S(girl, "BÀ ƠI! CHÁU THẤY RỒI!"),
                    N("Tiếng gọi vọng qua sông. Lần này bên kia có người vẫy lại."),
                }
            },
            new V { Note = "Diều đã bay", Req = { GirlDone }, Lines = { N("Đầu cầu gãy bờ Tây. Bên kia sông, con diều vẫn đậu trên nền trời.") } },
            new V { Lines = { N("Đầu cầu gãy bờ Tây. Gió sông thổi thẳng sang bờ bên kia.") } });
        D(a, wen, "FishCrates", new V { Lines = { N("Mấy thùng cá xếp chồng trước cửa nhà bác Lộc. Có vẻ bán không hết.") } });

        // ---------- the meeting at the broken bridge (both chiefs share it) ----------
        V Meeting() => new V
        {
            Note = "Gặp nhau ở hai đầu cầu gãy", Req = { ShownBoth }, Forbid = { Reconciled }, Set = { Reconciled }, Take = { (a.BlankLetter, 1) },
            Lines =
            {
                N("Hai người đứng ở hai đầu cầu gãy. Dòng sông chảy giữa họ, không rộng lắm, nhưng đủ để phải nói to mới nghe thấy nhau."),
                N("Cả hai im lặng rất lâu. Người dân hai bờ tụ lại phía sau, nín thở chờ đợi."),
                N("Rồi cả hai cùng lúc gọi to qua dòng sông:"),
                S($"{east} và {west}", "Tôi xin lỗi!"),
                N("Họ sững lại, nhìn nhau, rồi bật cười. Tiếng cười vang qua mặt nước, lúc đầu ngượng ngùng, rồi càng lúc càng to."),
                N("Bé Na nhảy cẫng lên vỗ tay. Bà Sen ở bờ bên kia lau nước mắt."),
                N("Elowen giơ lá thư không đề tên lên. Giờ thì mở được rồi. Cô đọc thật to qua mặt nước:"),
                N("<i>Hai cậu nhóc của tôi. Tôi không biết đề tên đứa nào trước, nên không đề. Đèn năm nay nhớ làm cho to.</i>"),
                S(west, "...Bà ấy vẫn gọi mình là nhóc."),
                S(east, "Lão gầy kia! Cái trụ cầu bên này còn tốt chán. Dọn dẹp chân cầu trước đã!"),
                S(bong, "Dưới chân cầu... có gì đó đang chờ."),
            }
        };

        D(a, wen, "EastChief",
            new V { Note = "NV3: thư mời đã tới", Req = { ForestContent.InvitedRiver }, Forbid = { ForestContent.Gathered }, Lines = { S(east, "Bác đưa thư vừa qua cầu, đưa tận tay ta một lá thư mời. Lên rừng à? Được! Lão bên kia cũng phải đi!") } },
            new V { Note = "Sau lễ thả đèn", Req = { RiverPlanted }, Lines = { S(east, "Năm sau, hai lão già này lại làm đèn. Đèn to hơn nữa!") } },
            new V { Note = "Cầu xong, chờ gieo hạt", Req = { FlagIds.BridgeRepaired }, Lines = { S(east, "Cầu xong rồi! Hạt giống của cháu đâu? Gieo ngay bên đầu cầu ấy, người hai bờ đang chờ.") } },
            new V
            {
                Note = "Gửi gỗ sửa cầu", Req = { page }, Forbid = { WoodSent }, Set = { WoodSent, a.EastChief.HelperFlag },
                Lines =
                {
                    W(PortraitExpression.Happy, "Bác ơi, bà cháu viết rằng Lễ Trao Hạt năm nào cũng làm trên cây cầu này."),
                    S(east, "Thì phải có cầu đã chứ! Gỗ bên này, ta gửi sang hết. Bảo lão ấy chuẩn bị đinh với dây."),
                }
            },
            new V { Note = "Đã gửi gỗ", Req = { WoodSent }, Lines = { S(east, "Gỗ sang rồi. Bên kia đóng từ đầu bên ấy, bên này đóng từ đầu bên này. Gặp nhau ở giữa.") } },
            Meeting(),
            new V { Note = "Đã làm lành, tìm trang sổ", Req = { Reconciled }, Lines = { S(east, "Chân cầu bên này lắm đá lắm. Cháu xem dưới trụ cầu ấy.") } },
            new V
            {
                Note = "Cho xem nửa đèn bờ Tây", Items = { (a.LampHalfWest, 1) }, Forbid = { ShownEast }, Set = { ShownEast }, Take = { (a.LampHalfWest, 1) },
                Lines =
                {
                    N("Elowen đặt nửa chiếc đèn của bờ Tây lên bàn trước mặt bác Tùng."),
                    N("Ông nhìn nó rất lâu. Ngón tay to bè lướt qua những nút dây buộc ở mép khung, những nút thắt mà chỉ người bạn cũ của ông mới buộc theo kiểu ấy."),
                    S(east, "Ông ấy... vẫn giữ à?"),
                },
                Choices =
                {
                    new Ch
                    {
                        Label = "Ông ấy treo nó dưới mái hiên.",
                        Lines =
                        {
                            S(east, "Dưới mái hiên... Chỗ ấy ngày xưa hai đứa ta ngồi vót nan đấy."),
                            N("Ông đặt nửa chiếc đèn xuống, nhẹ như đặt một quả trứng."),
                        }
                    },
                    new Ch
                    {
                        Label = "Bụi phủ dày, nhưng không ai gỡ xuống.",
                        Lines =
                        {
                            S(east, "...Lão ấy lười lau thôi."),
                            N("Nhưng ông lấy vạt áo lau lớp bụi đi, từng nan một."),
                        }
                    },
                    new Ch
                    {
                        Label = "Bác tự sang mà hỏi ông ấy.",
                        Lines =
                        {
                            S(east, "Con bé này..."),
                            N("Ông bật cười. Từ lúc tới bờ sông, đây là lần đầu Elowen thấy ông cười."),
                        }
                    },
                }
            },
            new V { Note = "Đã xem nửa đèn", Req = { ShownEast }, Lines = { S(east, "Nửa của ta, cháu mang sang cho lão xem đi. Đừng nói là ta bảo.") } },
            new V
            {
                Note = "Nhờ xếp kho (sau khi hai bờ được giúp)", Req = { BanksHelped }, Forbid = { HalfEast },
                Lines =
                {
                    S(east, "Con bé Na hôm qua kéo áo ta, hỏi bao giờ có cầu để sang thăm bà..."),
                    S(east, "Ta không biết trả lời thế nào. Thôi, cháu giúp ta xếp lại đống gỗ trong kho đi, cho đầu óc nó thoáng."),
                }
            },
            new V { Note = "Đã gặp", Req = { MetEast }, Lines = { S(east, "Gỗ thì có. Đinh với dây thì bên kia giữ hết. Bên kia phải mở lời trước.") } },
            new V
            {
                Note = "Gặp lần đầu", Req = { Quest2Start }, Set = { MetEast },
                Lines =
                {
                    S(east, "Cháu là cháu bà ở nhà kính à? Ta là Tùng, trưởng bờ Đông."),
                    W(PortraitExpression.Neutral, "Bác ơi, sao cây cầu gãy mà không ai sửa ạ? Kho gỗ của bác đầy thế kia mà."),
                    S(east, "Gỗ thì có."),
                    N("Ông khoanh tay trước ngực."),
                    S(east, "Nhưng đinh với dây thừng thì bên kia giữ hết. Bên kia phải mở lời trước."),
                    S(bong, "Bên kia... là bên nào?"),
                    N("Bờ bên kia chỉ sang được bằng khúc sông cạn ở tận phía nam."),
                }
            },
            new V { Lines = { S(east, "Chào cháu.") } });

        D(a, wen, "WestChief",
            new V { Note = "NV3: thư mời đã tới", Req = { ForestContent.InvitedRiver }, Forbid = { ForestContent.Gathered }, Lines = { S(west, "Thư mời lên rừng. Lâu lắm rồi mới có người đưa thư qua cây cầu này. ...Ừ, ta đi.") } },
            new V { Note = "Sau lễ thả đèn", Req = { RiverPlanted }, Lines = { S(west, "Lão ấy buộc khung vẫn vụng như ngày xưa. Năm sau ta phải làm lại cho tử tế.") } },
            new V { Note = "Cầu xong, chờ gieo hạt", Req = { FlagIds.BridgeRepaired }, Lines = { S(west, "Gieo hạt đi cháu. Gieo ngay chỗ hai bờ gặp nhau.") } },
            new V
            {
                Note = "Gửi đinh và dây", Req = { page }, Forbid = { RopeSent }, Set = { RopeSent, a.WestChief.HelperFlag },
                Lines =
                {
                    W(PortraitExpression.Happy, "Ông ơi, bà cháu viết rằng lễ hội năm nào cũng làm trên cây cầu này."),
                    S(west, "...Ừ. Đinh với dây, mang sang bên ấy hết đi. Cả cuộn dây bện mới nhất nữa."),
                }
            },
            new V { Note = "Đã gửi dây", Req = { RopeSent }, Lines = { S(west, "Dây sang rồi. Lão ấy mà đóng lệch thì đừng trách ta.") } },
            Meeting(),
            new V { Note = "Đã làm lành", Req = { Reconciled }, Lines = { S(west, "Đứng đây mới thấy... dòng sông không rộng như ta tưởng.") } },
            new V
            {
                Note = "Cho xem nửa đèn bờ Đông", Items = { (a.LampHalfEast, 1) }, Forbid = { ShownWest }, Set = { ShownWest }, Take = { (a.LampHalfEast, 1) },
                Lines =
                {
                    N("Elowen đặt nửa chiếc đèn của bờ Đông trước mặt ông Khải. Tấm vải dầu bọc nó vẫn còn mới."),
                    N("Ông không nói gì. Nhưng Elowen nhìn thấy đúng câu hỏi ấy hiện lên trong mắt ông."),
                    S(west, "Lão ấy... bọc kỹ thế này cơ à."),
                },
                Choices =
                {
                    new Ch
                    {
                        Label = "Bác ấy cất ở chỗ khô nhất trong kho gỗ.",
                        Lines =
                        {
                            S(west, "Chỗ khô nhất. Lão ấy quý gỗ hơn quý người cơ mà."),
                            N("Ông gật đầu rất khẽ, như gật với một ai đó không có mặt ở đây."),
                        }
                    },
                    new Ch
                    {
                        Label = "Vải dầu còn mới. Chắc năm nào cũng thay.",
                        Lines =
                        {
                            S(west, "...Năm nào cũng thay à."),
                            N("Ông quay mặt đi, nhìn ra phía sông."),
                        }
                    },
                    new Ch
                    {
                        Label = "Ông tự sang mà hỏi bác ấy.",
                        Lines =
                        {
                            S(west, "Hừ. Trẻ con bây giờ..."),
                            N("Nhưng khoé miệng ông giật giật, như đang cố không cười."),
                        }
                    },
                }
            },
            new V { Note = "Đã xem nửa đèn", Req = { ShownWest }, Lines = { S(west, "Cháu cứ để nửa ấy lại đây. Ta... muốn ngồi nhìn nó một lúc.") } },
            new V
            {
                Note = "Sau khi hai bờ được giúp", Req = { BanksHelped }, Forbid = { HalfWest },
                Lines =
                {
                    S(west, "Thằng Lộc chiều qua đứng trước cửa nhà ta, nói thẳng là cả xóm đang khổ vì một cây cầu chẳng ai chịu sửa."),
                    S(west, "Nó nói đúng. Nhưng..."),
                    N("Ông ngước nhìn nửa chiếc đèn treo dưới mái hiên, rồi im lặng."),
                }
            },
            new V { Note = "Đã gặp", Req = { MetWest }, Lines = { S(west, "Đinh với dây thì có. Gỗ thì bên kia giữ. Bên kia phải mở lời trước.") } },
            new V
            {
                Note = "Gặp lần đầu", Req = { Quest2Start }, Set = { MetWest },
                Lines =
                {
                    S(west, "Cháu là cháu bà ở nhà kính à? Ta là Khải, trưởng bờ Tây."),
                    W(PortraitExpression.Neutral, "Ông ơi, bên bờ Đông có cả một kho gỗ. Bên này có đinh với dây. Sao hai bên không cùng sửa cầu ạ?"),
                    S(west, "Đinh với dây thì có. Gỗ thì bên kia giữ."),
                    S(west, "Bên kia phải mở lời trước."),
                    W(PortraitExpression.Sad, "(Họ không thiếu gỗ, cũng không thiếu đinh. Họ chỉ thiếu một người chịu mở lời.)"),
                }
            },
            new V { Lines = { S(west, "...") } });

        D(a, wen, "Knitter",
            new V { Note = "Sau khi làm lành", Req = { Reconciled }, Lines = { S(knit, "Hai thằng bé ấy cười to quá, già ngồi đây cũng nghe thấy."), S(knit, "Ngày xưa cũng vậy đấy, cháu ạ. Lễ Trao Hạt năm nào chúng nó cũng cười to nhất.") } },
            new V { Note = "Đã kể chuyện", Req = { HeardStory }, Lines = { S(knit, "Muốn họ làm lành thì đừng nói với họ. Hãy giúp những người quanh họ. Còn hai nửa cái đèn ấy, già đoán chưa đứa nào nỡ vứt đâu.") } },
            new V
            {
                Note = "Nhận ra nét chữ trên lá thư không tên, kể chuyện cũ", Req = { MetBoth }, Set = { HeardStory },
                Lines =
                {
                    W(PortraitExpression.Neutral, "Cụ ơi, cụ có biết lá thư này bà cháu viết cho ai không ạ? Ngoài phong bì để trống."),
                    N("Cụ Nhàn đặt que đan xuống, cầm lá thư đưa ra chỗ sáng."),
                    S(knit, "Chữ bà cháu. Để trống là vì bà ấy không biết đề tên đứa nào trước. Đề đứa này trước thì đứa kia dỗi."),
                    S(knit, "Hai ông trưởng bờ đấy. Bạn từ thuở nhỏ. Trước Lễ Trao Hạt cả tháng, hai đứa lại ngồi trên cầu làm một chiếc đèn lồng thật lớn. Đứa bờ Đông lo khung gỗ, đứa bờ Tây lo dây buộc."),
                    S(knit, "Năm bà cháu đổ bệnh, lễ bị hoãn. Cùng năm đó bão quật sập cầu, đèn vỡ làm đôi. Sáng hôm sau hai đứa đứng hai đầu cầu cãi nhau xem ai phải sửa, mỗi đứa buột một câu nặng lời."),
                    S(knit, "Cả hai đều hối hận. Nhưng càng để lâu, câu xin lỗi càng khó nói."),
                    S(knit, "Lá này cháu cứ giữ. Bao giờ hai đứa chịu đứng nhìn nhau thì hẵng mở."),
                    W(PortraitExpression.Neutral, "Cháu không bắt họ làm lành được... nhưng quanh họ có những người đang khổ vì cây cầu."),
                }
            },
            new V { Lines = { S(knit, "Lâu lắm rồi mới có người lạ ghé hiên nhà già."), S(knit, "Chuyện cây cầu thì cháu hỏi hai ông trưởng bờ trước đã, mỗi bờ một ông.") } });

        D(a, wen, "Girl",
            new V { Note = "Sau lễ thả đèn", Req = { RiverPlanted }, Lines = { S(girl, "Mai em sang nhà bà ngủ! Đi bằng cầu luôn!") } },
            new V { Note = "Đã thấy con diều", Req = { GirlDone }, Lines = { S(girl, "Con diều của mẹ em đấy! Bà buộc cả sợi len đỏ vào đuôi. Em đi hỏi bác Tùng xem bao giờ có cầu đây!") } },
            new V { Note = "Thư đã tới tay bà", Req = { GirlDelivered }, Lines = { S(girl, "Bà nhận thư của em rồi hả chị? Bà có nói gì không?"), W(PortraitExpression.Happy, "Bà có lời nhắn cho em. Em cứ nhìn lên trời nhé.") } },
            new V { Note = "Đang mang thư", Req = { GirlStart }, Lines = { S(girl, "Bà em ở nhà mái xanh bên kia sông ấy. Chị đi lối khúc sông cạn nhé!") } },
            new V
            {
                Note = "Nhờ mang thư", Req = { Quest2Start }, Set = { GirlStart }, Give = { (a.GirlLetter, 1) },
                Lines =
                {
                    N("Một cô bé đứng ở mép nước, vẫy tay thật mạnh về phía bờ bên kia."),
                    S(girl, "Bà ngoại em ở bên kia. Từ khi cầu sập, em với bà chỉ nhìn nhau qua sông thôi."),
                    S(girl, "Chị ơi, chị mang thư sang cho bà giúp em được không? Em viết xong từ lâu rồi!"),
                    W(PortraitExpression.Happy, "Được chứ. Đưa đây chị."),
                }
            },
            new V { Lines = { S(girl, "Chị là ai thế?") } });

        D(a, wen, "GrannySen",
            new V { Note = "Sau lễ thả đèn", Req = { RiverPlanted }, Lines = { S(granny, "Mai con bé sang. Bà phải nấu nồi chè thật to.") } },
            new V
            {
                Note = "Nhận thư của bé Na: bà không biết chữ", Items = { (a.GirlLetter, 1) }, Forbid = { GirlDelivered },
                Set = { GirlDelivered, a.GrannySen.HelperFlag }, Take = { (a.GirlLetter, 1) }, Give = { (a.Kite, 1) },
                Lines =
                {
                    W(PortraitExpression.Happy, "Bà ơi, bé Na gửi thư cho bà ạ."),
                    N("Bà Sen cầm lá thư, xoay ngang, rồi xoay dọc. Bà nhìn rất lâu vào hình trái tim giấy đỏ."),
                    S(granny, "Cháu... đọc giúp bà được không. Bà không biết chữ. Mấy năm nay con bé gửi lá nào bà cũng cất, mà chưa đọc được lá nào."),
                    N("Elowen đọc thật chậm. Đến câu hỏi bà có thấy cháu vẫy tay không thì bà Sen bật cười, rồi lau mắt."),
                    S(granny, "Thấy chứ. Ngày nào bà cũng thấy."),
                    S(granny, "Bà không viết trả lời được. Nhưng mẹ nó hồi bé có con diều này. Bà buộc sợi len đỏ vào đuôi, con bé nhìn là biết của bà."),
                    S(granny, "Gió sông thổi từ đầu cầu gãy bên này sang bên ấy. Cháu thả giúp bà nhé."),
                }
            },
            new V { Note = "Đã đưa con diều", Req = { GirlDelivered }, Forbid = { GirlDone }, Lines = { S(granny, "Ra đầu cầu gãy mà thả, cháu ạ. Chỗ ấy gió sang thẳng bờ bên kia.") } },
            new V { Note = "Diều đã bay", Req = { GirlDone }, Lines = { S(granny, "Con bé nhảy cẫng lên kia kìa. Mắt bà kém mà vẫn thấy.") } },
            new V { Lines = { S(granny, "Bà ngồi đây nhìn sang bên kia sông. Cháu gái bà ở bên ấy.") } });

        D(a, wen, "Fishmonger",
            new V { Note = "Sau lễ thả đèn", Req = { RiverPlanted }, Lines = { S(fish, "Mai bác gánh cá qua cầu! Không phải lội nữa rồi!") } },
            new V { Note = "Đã giúp", Req = { FishDone }, Lines = { S(fish, "Cô Mận gửi sang một rổ rau đấy. Mấy năm rồi bác mới lại được ăn rau bờ Đông."), S(fish, "Bác phải đi gặp ông Khải. Cả xóm đang khổ vì cái cầu chẳng ai chịu sửa!") } },
            new V { Note = "Đã có người bờ Đông nhận lời", Req = { FishDelivered }, Lines = { S(fish, "Cô Mận chịu ra đỡ à? Thế thì bác vác thùng ra khúc sông cạn ngay đây!") } },
            new V { Note = "Đang tìm người khiêng", Req = { FishStart }, Lines = { S(fish, "Phải là người bờ Đông cơ, cháu ạ. Quầy chợ bên ấy ngày xưa đông lắm.") } },
            new V
            {
                Note = "Nhờ tìm người khiêng cá", Req = { Quest2Start }, Set = { FishStart },
                Lines =
                {
                    S(fish, "Khổ lắm cháu ơi! Từ khi cầu sập, cá bên này không mang sang chợ bờ Đông được nữa."),
                    W(PortraitExpression.Happy, "Để cháu mang giúp bác một thùng."),
                    N("Elowen thử nhấc. Cái thùng không nhúc nhích."),
                    S(fish, "Thùng ấy phải hai người khiêng. Bác đỡ được một đầu, nhưng cái chân này chỉ lội nổi nửa sông."),
                    S(fish, "Giá mà có ai bờ Đông chịu lội ra đỡ đầu kia... Mà mấy năm rồi, bên ấy có ai thèm nhìn sang đây đâu."),
                }
            },
            new V { Lines = { S(fish, "Cá đây, cá đây! ...Mà bán cho ai bây giờ.") } });

        D(a, wen, "PlantNotReady", new V
        {
            Lines = { W(PortraitExpression.Neutral, "Hoa bên sông cần người của cả hai bờ cùng gieo. Và mình cần một hạt Moonpetal.") }
        });
        D(a, wen, "PlantBloom", new V
        {
            Set = { ForestContent.Quest3Start },
            Lines =
            {
                N("Hai ông trưởng bờ ghép hai nửa chiếc đèn cũ lại với nhau. Khung gỗ cong vênh khớp vào nhau như chưa từng rời ra."),
                N("Đèn được thắp lên ở giữa cầu. Người hai bờ đứng chung, mỗi người gieo một nhúm hạt dọc bờ sông."),
                N("Dưới ánh đèn, những bông Moonpetal nở dọc hai bờ, ánh sáng phản chiếu xuống mặt nước như có ai rải sao xuống sông."),
                S(east, "Lão gầy! Năm sau làm đèn to hơn nhé!"),
                S(west, "Lão béo buộc khung cho thẳng vào đã!"),
                N("Một cánh hoa màu hổ phách tách ra từ bông hoa bên cầu và đáp vào tay Elowen, ấm như ánh đèn lồng."),
                S(bong, "Mỗi mùa xuân... mẹ được tặng rất nhiều hoa con."),
                N("Nói rồi Bông im lặng, nhìn rất lâu về phía khu rừng tối sẫm ở phía bắc thung lũng."),
            }
        });
    }
}
