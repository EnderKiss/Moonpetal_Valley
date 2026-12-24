using System.Collections.Generic;
using UnityEditor;
using static ContentKit;

/// <summary>
/// Story content of Quest 3 "Bí mật của khu rừng ánh trăng": the stone murals (notebook pages),
/// the quest, the last ancient Moonpetal, the villagers' lines when they come up to the forest,
/// and the Moonlight Tree. Assets are rewritten on every run (GUIDs stay).
/// Used by GameContent and the Forest*Area classes.
/// </summary>
public static class ForestContent
{
    const string DialogueFolder = "Assets/Data/Dialogue/Forest";

    // Story flags of this chapter.
    public const string Quest3Start = "quest3_start";
    public const string Entered = "q3_entered";
    public const string BoulderCleared = "q3_boulder";
    public const string Moonlight = "q3_moonlight";
    public const string MuralsSeen = "q3_murals";
    public const string NeedEveryone = "q3_need_everyone";
    public const string InvitedVillage = "q3_invited_village";
    public const string InvitedRiver = "q3_invited_river";
    public const string EveryoneComing = "q3_everyone_coming";
    public const string Gathered = "q3_gathered";
    public const string ForestPlanted = "planted:forest_kindness";

    /// <summary>Villagers who come up to the forest (sheet names = NPC data asset names).</summary>
    public static readonly string[] Visitors = { "Gardener", "Baker", "Postman", "Kid", "EastChief", "WestChief", "Girl", "GrannySen", "Fishmonger", "Knitter" };

    public class Assets
    {
        public ItemData PetalOfKindness;
        public DiaryPageData[] Murals = new DiaryPageData[4];
        public QuestData Quest3;
        public readonly Dictionary<string, DialogueData> Dialogues = new Dictionary<string, DialogueData>();
        public List<QuestData> AllQuests = new List<QuestData>();
        public List<DiaryPageData> AllPages = new List<DiaryPageData>();
    }

    public static Assets Create()
    {
        var a = new Assets();
        PortraitSet wen = LoadWen();

        a.PetalOfKindness = Item("PetalOfKindness", "Cánh Hoa Sẻ Chia", "Một cánh hoa xanh ngọc, mát như sương sớm, mà cầm lâu lại thấy ấm.", ItemCategory.Petal);

        a.Murals[0] = Page("DiaryMural_0", "Tranh đá I: Những người gieo hạt",
            "Những hình người nhỏ đứng thành vòng tròn quanh một mầm cây non. Mỗi người cầm một nắm hạt.\nKhông ai đứng một mình.", "Tranh khắc trên phiến đá trong tàn tích");
        a.Murals[1] = Page("DiaryMural_1", "Tranh đá II: Cây Ánh Trăng",
            "Mầm cây lớn dần thành một cái cây khổng lồ, tán lá sáng như trăng. Dưới gốc, hoa Moonpetal nở kín mặt đất.\nHoa nuôi cây. Cây giữ cho thung lũng sống.", "Tranh khắc trên phiến đá trong tàn tích");
        a.Murals[2] = Page("DiaryMural_2", "Tranh đá III: Vòng tay quanh cây",
            "Đêm trăng tròn, người cả thung lũng nắm tay nhau quanh gốc cây.\nHoa chỉ nở khi có nhiều người cùng chăm. Hoa không nở cho ai một mình.", "Tranh khắc trên phiến đá trong tàn tích");
        a.Murals[3] = Page("DiaryMural_3", "Tranh đá IV: Người lạ",
            "Một người lạ đi một mình vào thung lũng, trong tay cầm một nắm hạt sáng.\nPhía trước người ấy, những ngôi nhà còn tối đèn.", "Phiến đá cuối cùng, gần gốc cây");
        a.AllPages.AddRange(a.Murals);

        a.Quest3 = Quest("Quest_03_MoonlitForest", "q3", "Bí mật của khu rừng ánh trăng",
            "Bông yếu dần và cứ nhìn mãi về khu rừng phía bắc. Ở đó có gì?",
            Quest3Start,
            new StepSpec("Bông cứ nhìn về khu rừng phía bắc. Sau nhà bác Tùng bờ Đông có một lối mòn.", QuestStepKind.Explore, Entered),
            new StepSpec("Một tảng đá chặn ngang khe núi.", QuestStepKind.Other, BoulderCleared),
            new StepSpec("Màn sương sợ ánh trăng. Quanh vũng trăng có mấy chiếc gương đá xoay được.", QuestStepKind.Other, Moonlight),
            new StepSpec("Trong tàn tích có bốn phiến đá khắc hình.", QuestStepKind.ReadDiary, MuralsSeen),
            new StepSpec("Dưới gốc cây lớn còn một bông Moonpetal.", QuestStepKind.Talk, NeedEveryone),
            new StepSpec("Bông hoa cổ cần người của cả thung lũng. Ai là người gõ được cửa từng nhà, cả làng lẫn hai bờ sông?", QuestStepKind.Talk, InvitedVillage),
            new StepSpec("Thư mời đang được đưa đi. Quay lại bên bông hoa cổ.", QuestStepKind.Explore, Gathered),
            new StepSpec("Cùng mọi người chăm bông hoa cổ.", QuestStepKind.Plant, ForestPlanted));
        SetQuestRewards(a.Quest3, new[] { FlagIds.PetalKindness, FlagIds.KnowsRule }, a.PetalOfKindness, null);
        a.AllQuests.Add(a.Quest3);

        CreateDialogues(a, wen);
        AssetDatabase.SaveAssets();
        return a;
    }

    static void D(Assets a, PortraitSet wen, string name, params V[] variants) =>
        a.Dialogues[name] = Dialogue(DialogueFolder, name, wen, variants);

    static void CreateDialogues(Assets a, PortraitSet wen)
    {
        const string bong = "Bông";

        D(a, wen, "Arrival", new V
        {
            Note = "Lần đầu vào rừng", Forbid = { Entered }, Set = { Entered },
            Lines =
            {
                N("Lối mòn dẫn vào một khu rừng già. Tán lá khép kín trên đầu, chỉ vài vệt trăng lọt xuống như những sợi chỉ bạc."),
                N("Ánh sáng của Bông nhạt hẳn đi. Nó bay sát vào vai Elowen."),
                S(bong, "Mẹ... ở gần đây. Mẹ mệt lắm."),
                W(PortraitExpression.Neutral, "Mình đi chậm thôi. Có mình ở đây rồi."),
            }
        });
        D(a, wen, "ForestSign", new V { Lines = { N("Rừng Ánh Trăng. Nét chữ khắc gần như đã bị rêu che kín.") } });
        D(a, wen, "MoonPool",
            new V { Note = "Đã dẫn ánh trăng", Req = { Moonlight }, Lines = { N("Vệt trăng vẫn rơi xuống đây, rồi chạy theo những chiếc gương về phía tàn tích.") } },
            new V { Lines = { N("Một vũng ánh trăng lọt qua khe tán lá. Gần đó có mấy chiếc gương đá tròn đứng trên bệ."), S(bong, "Ánh sáng muốn đi đâu đó... nhưng không tìm được đường.") } });
        D(a, wen, "Moonstone",
            new V { Note = "Đã sáng", Req = { Moonlight }, Lines = { N("Viên đá sáng lên dịu dàng. Màn sương phía bắc đã tan.") } },
            new V { Lines = { N("Một viên đá hình thoi lạnh ngắt, như đang chờ thứ ánh sáng nào đó chạm vào.") } });
        D(a, wen, "Mist", new V
        {
            Lines =
            {
                N("Một màn sương dày đặc, lẫn trong đó là những dây gai đen. Bước vào thì lạnh buốt."),
                S(bong, "Sương sợ ánh trăng. Ngày xưa mẹ bảo thế."),
            }
        });
        D(a, wen, "AncientFlower",
            new V { Note = "Mọi người đang đến", Req = { EveryoneComing }, Forbid = { Gathered }, Lines = { S(bong, "Mọi người đến rồi. Mình nghe thấy tiếng bước chân.") } },
            new V { Note = "Mọi người đã đến", Req = { Gathered }, Lines = { S(bong, "Mọi người đều ở đây rồi. Mình cùng chăm hoa nhé.") } },
            new V { Note = "Cần gọi mọi người", Req = { NeedEveryone }, Lines = { W(PortraitExpression.Neutral, "Phải gọi cả thung lũng. Mình không gõ hết cửa từng nhà được, nhưng có một người làm việc đó cả đời.") } },
            new V
            {
                Note = "Đến bên bông hoa cổ", Req = { MuralsSeen }, Set = { NeedEveryone },
                Lines =
                {
                    W(PortraitExpression.Surprised, "Hoa nuôi Cây Ánh Trăng... và hoa chỉ nở khi nhiều người cùng chăm."),
                    W(PortraitExpression.Neutral, "Lễ Trao Hạt không chỉ là một lễ hội. Nó giữ cho cả thung lũng này sống. Còn người lạ trên bức tranh cuối... là ai nhỉ?"),
                    N("Dưới gốc Cây Ánh Trăng là một bông Moonpetal to gần bằng Elowen. Cánh hoa đã ngả màu rơm, cúi rạp xuống đất."),
                    N("Đây là bông Moonpetal cổ nhất thung lũng. Và có lẽ là bông cuối cùng."),
                    W(PortraitExpression.Sad, "Mình có thể tưới nước, vun đất... nhưng mình biết nó sẽ không nở cho một người."),
                    S(bong, "Nó cần nhiều người lắm. Nhiều hơn bất cứ lần nào."),
                    W(PortraitExpression.Happy, "Vậy thì mình đi gọi. Tất cả những ai mình từng gặp."),
                }
            },
            new V { Lines = { N("Một bông Moonpetal khổng lồ, gần như đã tàn. Quanh đây còn mấy phiến đá có khắc hình.") } });
        D(a, wen, "Gathering", new V
        {
            Note = "Mọi người kéo lên rừng", Req = { EveryoneComing }, Forbid = { Gathered }, Set = { Gathered },
            Lines =
            {
                N("Có tiếng bước chân ở bìa rừng. Rồi thêm một tiếng nữa, rồi nhiều tiếng nữa."),
                N("Từng người một bước ra từ lối mòn. Không ai đi tay không: mỗi người mang theo đúng thứ của mình."),
                S(bong, "Elowen... nhìn kìa."),
            }
        });

        // What each villager says once they have come up to the forest.
        // Each of them brings the thing their own story was about (the picture stands next to them, ForestRuinsArea).
        Visitor(a, wen, "Gardener", "Ông làm vườn", "Cái cuốc này treo trên vách suốt từ ngày bà ấy mất. Hôm nay nó lại có việc.",
            "Năm nay nhà kính có hai người ươm hạt. Đúng như ngày xưa.");
        Visitor(a, wen, "Baker", "Bà bán bánh", "Bà mang theo ổ bánh thứ hai. Hôm nay nó là của tất cả mọi người.",
            "Bà nướng bánh từ tối qua! Lễ Trao Hạt mà thiếu bánh mì hạt dẻ thì còn ra gì.");
        Visitor(a, wen, "Postman", "Bác đưa thư", "Thư mời bác đưa tận tay từng nhà, không sót nhà nào. Túi thư của bác hôm nay rỗng không. Lần đầu tiên đấy.",
            "Năm nay bác đưa thư mời dự lễ cho cả thung lũng. Lâu lắm mới vui thế này.");
        Visitor(a, wen, "Kid", "Cu Tí", "Em bế cả Mướp lên! Mướp bảo rừng này không có ma đâu chị ạ.",
            "Em xin ba hạt! Một cho em, một cho Mướp, một cho bé Na!");
        Visitor(a, wen, "EastChief", "Bác Tùng", "Lão gầy đi chậm quá, ta phải kéo lên đấy. Đèn thì ta xách.",
            "Đèn năm nay to gấp đôi. Tối nay thả trên cầu, cháu nhớ ra xem.");
        Visitor(a, wen, "WestChief", "Ông Khải", "Lão béo kéo ta lên dốc như kéo bao gạo. Cái đèn là ta buộc lại khung đấy.",
            "Lần này ta buộc khung, lão ấy dán giấy. Đổi việc cho vui.");
        Visitor(a, wen, "Girl", "Bé Na", "Em mang con diều của mẹ! Em đi cùng bà ngoại, bằng cầu luôn!",
            "Em gieo hạt ngay giữa cầu, để bên nào cũng có hoa!");
        Visitor(a, wen, "GrannySen", "Bà Sen", "Con bé dạy bà đọc được ba chữ rồi. Chữ đầu tiên là tên nó.",
            "Bà cháu ngày trước đứng đúng chỗ cháu đang đứng đấy, cười suốt cả buổi.");
        Visitor(a, wen, "Fishmonger", "Bác Lộc", "Bác với cô Mận khiêng chung một thùng nước sông lên tưới. Nước giờ trong lắm rồi.",
            "Cá về đầy sông rồi cháu ạ. Mai bác nướng cá mời cả nhà kính!");
        Visitor(a, wen, "Knitter", "Cụ Nhàn", "Lần cuối già lên đây là hồi còn con gái, cùng bà cháu đấy.",
            "Già đan cho cháu cái khăn. Màu tím, giống màu hoa.");

        D(a, wen, "PlantNotReady", new V { Lines = { S(bong, "Chưa đủ... Chưa đủ người.") } });
        D(a, wen, "PlantBloom", new V
        {
            Lines =
            {
                N("Không ai bảo ai. Ông làm vườn vun đất, bà bán bánh nhổ cỏ, hai ông trưởng bờ khiêng nước, bé Na và Cu Tí rắc hạt quanh gốc."),
                N("Elowen quỳ xuống, đặt tay lên thân bông hoa cổ. Một bàn tay khác đặt lên tay cô, rồi thêm một bàn tay nữa, rồi rất nhiều bàn tay."),
                N("Bông hoa cổ ngẩng lên. Từng cánh hoa sáng dần, rồi bung nở, ánh sáng lan ra theo lối mòn, xuống tận bìa rừng."),
                N("Một cánh hoa xanh ngọc rơi vào lòng bàn tay Elowen. Cánh Hoa Sẻ Chia."),
                S(bong, "Mình nhớ ra rồi."),
                S(bong, "Mình là hạt giống cuối cùng của Cây Ánh Trăng. Bà đã giữ mình trong nhà kính, chờ một ngày có người đến."),
                S(bong, "Ba cánh hoa... đặt chúng vào gốc mẹ đi, Elowen."),
            }
        });

        D(a, wen, "MoonTree",
            new V
            {
                Note = "Đặt ba cánh hoa (kết thúc)", Req = { ForestPlanted },
                Items = { (AssetDatabase.LoadAssetAtPath<ItemData>(ItemFolder + "/PetalOfHope.asset"), 1), (AssetDatabase.LoadAssetAtPath<ItemData>(ItemFolder + "/PetalOfUnity.asset"), 1), (a.PetalOfKindness, 1) },
                Take = { (AssetDatabase.LoadAssetAtPath<ItemData>(ItemFolder + "/PetalOfHope.asset"), 1), (AssetDatabase.LoadAssetAtPath<ItemData>(ItemFolder + "/PetalOfUnity.asset"), 1), (a.PetalOfKindness, 1) },
                Set = { EndingContent.TreeRevived },
                Lines =
                {
                    N("Elowen đặt ba cánh hoa vào gốc cây: Hy Vọng, Gắn Kết, Sẻ Chia."),
                    N("Một nhịp tim. Rồi một nhịp nữa. Ánh sáng chảy từ rễ lên thân, từ thân lên cành, rồi bừng nở thành một tán lá sáng như trăng rằm."),
                    N("Ánh sáng lan khắp thung lũng. Hoa Moonpetal đồng loạt nở dọc đường làng, dọc hai bờ sông, kín cả lối mòn trong rừng. Dòng sông trong trở lại."),
                    N("Trên những cành cao nhất, cây kết một chùm hạt giống mới, sáng lấp lánh."),
                    S(bong, "Mẹ tỉnh rồi."),
                    S(bong, "Mình phải về với mẹ. Nhưng mình sẽ ở đây, trong từng bông hoa, mỗi mùa xuân."),
                    W(PortraitExpression.Sad, "Bông..."),
                    S(bong, "Cảm ơn cậu. Vì đã không trồng hoa một mình."),
                    N("Đốm sáng nhỏ bay lên, chậm rãi như bông bồ công anh, rồi tan vào tán lá."),
                }
            },
            new V { Note = "Trước khi hoa cổ nở", Req = { MuralsSeen }, Lines = { N("Cây Ánh Trăng. Thân cây xám bạc, cành khô trơ trụi, nhưng sâu bên trong hình như vẫn còn hơi ấm.") } },
            new V { Lines = { N("Một cái cây khổng lồ đã chết khô. Rễ cây to như những bức tường.") } });
    }

    /// <summary>One villager's lines: in the forest, and at the first Seed Festival in the greenhouse.</summary>
    static void Visitor(Assets a, PortraitSet wen, string id, string speaker, string forestLine, string festivalLine) =>
        D(a, wen, "Visit_" + id,
            new V { Note = "Lễ Trao Hạt ở nhà kính", Req = { EndingContent.TreeRevived }, Lines = { S(speaker, festivalLine) } },
            new V { Lines = { S(speaker, forestLine) } });
}
