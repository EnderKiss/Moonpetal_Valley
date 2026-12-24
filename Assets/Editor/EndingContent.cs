using System.Collections.Generic;
using UnityEditor;
using static ContentKit;

/// <summary>
/// Story content of the ending: the first Seed Festival in the greenhouse the next spring and
/// grandmother's last notebook page under the seed box. The Moonlight Tree scene itself lives in
/// ForestContent ("MoonTree"); the greenhouse seed box variant lives in ValleyContent.
/// </summary>
public static class EndingContent
{
    const string DialogueFolder = "Assets/Data/Dialogue/Ending";

    public const string TreeRevived = "tree_revived";
    public const string Spring = "ending_spring";
    public const string GameEnd = "game_end";
    public const string LastPageFlag = "diary:DiaryPage_Last";

    public class Assets
    {
        public DiaryPageData LastPage;
        public readonly Dictionary<string, DialogueData> Dialogues = new Dictionary<string, DialogueData>();
        public List<DiaryPageData> AllPages = new List<DiaryPageData>();
    }

    public static Assets Create()
    {
        var a = new Assets();
        PortraitSet wen = LoadWen();

        a.LastPage = Page("DiaryPage_Last", "Trang cuối",
            "Cháu yêu,\nHơn năm mươi năm trước, bà cũng đến thung lũng này với một chiếc túi và một nắm hạt, giống hệt cháu bây giờ. Người Giữ Vườn trước bà không nói cho bà biết điều gì cả. Ông ấy để bà tự đi gặp từng người.\nBà có thể dặn mọi người: hãy cùng nhau trồng hoa. Nhưng như thế chỉ là một lời dặn. Thung lũng cần người ta thật lòng muốn ở bên nhau, và điều đó không ai ra lệnh được.\nBà không để lại nhà kính để cháu cứu thung lũng một mình. Bà để lại nó để cháu đưa mọi người quay về với nhau.\nHoa không bao giờ nở cho một người.",
            "Dưới chiếc hộp gỗ từng đựng hạt giống");
        a.AllPages.Add(a.LastPage);

        a.Dialogues["Spring"] = Dialogue(DialogueFolder, "Spring", wen, new V
        {
            Note = "Mùa xuân năm sau", Req = { TreeRevived }, Forbid = { Spring }, Set = { Spring },
            Lines =
            {
                N("Mùa xuân năm sau."),
                N("Nhà kính mở cửa từ sáng sớm. Kính đã được lau sáng bóng, những khay hạt ươm xếp kín các kệ, hạt nào cũng phát sáng lấp lánh."),
                N("Lễ Trao Hạt đầu tiên kể từ khi bà mất. Người cả thung lũng kéo đến: người trong làng, người hai bờ sông, ai cũng mang theo một câu chuyện cũ."),
                W(PortraitExpression.Happy, "Bà ơi, nhà kính lại đông người rồi."),
                N("Trên kệ cao nhất, chiếc hộp gỗ nhỏ vẫn nằm đó."),
            }
        });

        AssetDatabase.SaveAssets();
        return a;
    }
}
