using System.Collections.Generic;

/// <summary>
/// Creates the story content of every chapter and gathers what all scenes share: the full list of
/// quests (so the journal and quest manager know every quest in every scene) and notebook pages.
/// Scene builders call this once, then use the chapter they need.
/// </summary>
public static class GameContent
{
    public class All
    {
        public ValleyContent.Assets Valley;
        public RiverContent.Assets River;
        public ForestContent.Assets Forest;
        public EndingContent.Assets Ending;
        public readonly List<QuestData> Quests = new List<QuestData>();
        public readonly List<DiaryPageData> Pages = new List<DiaryPageData>();
    }

    public static All Create()
    {
        var all = new All
        {
            Valley = ValleyContent.Create(),
            River = RiverContent.Create(),
            Forest = ForestContent.Create(),
            Ending = EndingContent.Create(),
        };
        all.Quests.AddRange(all.Valley.AllQuests);
        all.Quests.AddRange(all.River.AllQuests);
        all.Quests.AddRange(all.Forest.AllQuests);
        all.Pages.AddRange(all.Valley.AllPages);
        all.Pages.AddRange(all.River.AllPages);
        all.Pages.AddRange(all.Forest.AllPages);
        all.Pages.AddRange(all.Ending.AllPages);
        return all;
    }
}
