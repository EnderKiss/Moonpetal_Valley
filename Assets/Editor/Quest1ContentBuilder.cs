using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates the data assets for Quest 1 ("Khu vuon bi lang quen") from the story documents:
/// items, the gardener NPC, notebook pages, the quest and the baker's and gardener's dialogues.
/// Existing assets are never overwritten, so it is safe to run again and edit the results freely.
/// All text is a first draft taken from the story; change it in the assets as you like.
/// Menu: Moonpetal > Content > Create Quest 1 Assets
/// </summary>
public static class Quest1ContentBuilder
{
    const string ItemsFolder = "Assets/Data/Items";
    const string NpcsFolder = "Assets/Data/NPCs";
    const string DiaryFolder = "Assets/Data/Diary";
    const string QuestsFolder = "Assets/Data/Quests";
    const string DialogueFolder = "Assets/Data/Dialogue";
    const string WenPortraitsPath = "Assets/Data/Characters/Elowen_Portraits.asset";

    // Story flags used by Quest 1. The planting spot in the garden must use the unique id "garden_hope".
    const string QuestStartFlag = "quest1_start";
    const string AskedVillagersFlag = "q1_asked_villagers";
    const string MetGardenerFlag = "q1_met_gardener";
    const string ReadToGardenerFlag = "q1_read_to_gardener";
    const string GardenPlantedFlag = "planted:garden_hope";
    const string GardenerHelperFlag = "helper:gardener";

    sealed class LineSpec
    {
        public bool IsWen;
        public string SpeakerName;
        public PortraitExpression Expression;
        public string Text;
    }

    sealed class VariantSpec
    {
        public string Note;
        public string[] Required = new string[0];
        public string[] Forbidden = new string[0];
        public string[] SetFlags = new string[0];
        public LineSpec[] Lines;
    }

    [MenuItem("Moonpetal/Content/Create Quest 1 Assets")]
    static void Create()
    {
        // Items
        ItemData weed = GetOrCreate<ItemData>(ItemsFolder, "Weed", so =>
        {
            SetString(so, "displayName", "Cỏ dại");
            SetString(so, "description", "Cỏ dại nhổ từ khu vườn bỏ hoang.");
            SetEnum(so, "category", (int)ItemCategory.Material);
        });
        ItemData lostSeedBag = GetOrCreate<ItemData>(ItemsFolder, "LostSeedBag", so =>
        {
            SetString(so, "displayName", "Túi hạt giống thất lạc");
            SetString(so, "description", "Một túi hạt bà giấu quanh làng, kèm một mẩu giấy viết tay.");
            SetEnum(so, "category", (int)ItemCategory.Seed);
        });
        ItemData petalOfHope = GetOrCreate<ItemData>(ItemsFolder, "PetalOfHope", so =>
        {
            SetString(so, "displayName", "Cánh Hoa Hy Vọng");
            SetString(so, "description", "Một cánh hoa trong suốt như pha lê, ấm áp như một hơi thở.");
            SetEnum(so, "category", (int)ItemCategory.Petal);
        });

        // NPC
        GetOrCreate<NPCData>(NpcsFolder, "Gardener", so =>
        {
            SetString(so, "displayName", "Ông làm vườn");
            SetString(so, "area", "Garden");
        });

        // Notebook pages
        GetOrCreate<DiaryPageData>(DiaryFolder, "DiaryNote_SilverDaisy", so =>
        {
            SetString(so, "title", "Hạt cúc bạc");
            SetString(so, "body", "Hạt cúc bạc. Mùa thu năm ấy ông ấy trồng sai luống, cả vườn nở hoa lệch hết một bên. Ông ấy cãi là cố ý. Bà cười suốt cả tuần.");
            SetString(so, "foundAt", "Túi hạt giấu sau tấm biển đầu làng");
        });
        GetOrCreate<DiaryPageData>(DiaryFolder, "DiaryNote_RainyDay", so =>
        {
            SetString(so, "title", "Ngày mưa");
            SetString(so, "body", "Ngày mưa ấy hai bà ông trú dưới mái nhà kính, chia nhau một ổ bánh mì hạt dẻ. Ông ấy kể cho bà nghe giấc mơ được nhìn thấy cả thung lũng nở hoa cùng một lúc.");
            SetString(so, "foundAt", "Túi hạt dưới gầm cầu thang nhà bác đưa thư");
        });
        GetOrCreate<DiaryPageData>(DiaryFolder, "DiaryNote_Stubborn", so =>
        {
            SetString(so, "title", "Ông ấy bướng lắm");
            SetString(so, "body", "Nếu một ngày bà không còn ở đây, ông ấy sẽ không trồng nữa đâu. Ông ấy bướng lắm. Nhưng nếu có ai đó chịu ngồi xuống cạnh ông ấy, ông ấy sẽ lại cầm cuốc thôi. Ông ấy chưa bao giờ trồng được hoa một mình. Bà cũng vậy.");
            SetString(so, "foundAt", "Túi hạt trong kho bột của tiệm bánh");
        });
        DiaryPageData keeperPage = GetOrCreate<DiaryPageData>(DiaryFolder, "DiaryPage_Keeper", so =>
        {
            SetString(so, "title", "Người Giữ Vườn của Moonpetal Valley");
            SetString(so, "body", "Mùa xuân nhớ ươm hạt trong nhà kính. Nhớ báo mọi người trong làng đến nhận hạt. Vườn nào cũng cần ít nhất hai đôi tay.");
            SetString(so, "foundAt", "Trang sổ bị xé, cất cùng túi hạt thứ ba");
        });

        // Quest (steps in this order; the dialogues below refer to step flags by index)
        QuestData quest = GetOrCreate<QuestData>(QuestsFolder, "Quest_01_ForgottenGarden", so =>
        {
            SetString(so, "title", "Khu vườn bị lãng quên");
            SetString(so, "summary", "Hạt giống phát sáng cần hai đôi tay. Ông làm vườn là người bà từng chăm vườn cùng cả đời, nhưng ông không muốn trồng nữa.");
            SetString(so, "startFlag", QuestStartFlag);

            SerializedProperty steps = so.FindProperty("steps");
            steps.arraySize = 6;
            SetStep(steps, 0, "Hỏi dân làng về bà", QuestStepKind.Talk, AskedVillagersFlag, null, 1);
            SetStep(steps, 1, "Gặp ông làm vườn ở cuối đường", QuestStepKind.Talk, MetGardenerFlag, null, 1);
            SetStep(steps, 2, "Nhổ cỏ dại trong khu vườn của ông", QuestStepKind.Other, null, weed, 5);
            SetStep(steps, 3, "Tìm ba túi hạt giống bà giấu quanh làng", QuestStepKind.Collect, null, lostSeedBag, 3);
            SetStep(steps, 4, "Đọc những mẩu giấy của bà cho ông nghe", QuestStepKind.ReadDiary, ReadToGardenerFlag, null, 1);
            SetStep(steps, 5, "Gieo hạt giống cùng ông", QuestStepKind.Plant, GardenPlantedFlag, null, 1);

            SetStrings(so.FindProperty("rewardFlags"), FlagIds.PetalHope, FlagIds.KnowsKeeperRole);

            SerializedProperty rewardItems = so.FindProperty("rewardItems");
            rewardItems.arraySize = 1;
            SerializedProperty reward = rewardItems.GetArrayElementAtIndex(0);
            reward.FindPropertyRelative("item").objectReferenceValue = petalOfHope;
            reward.FindPropertyRelative("amount").intValue = 1;

            SerializedProperty pages = so.FindProperty("rewardDiaryPages");
            pages.arraySize = 1;
            pages.GetArrayElementAtIndex(0).objectReferenceValue = keeperPage;
        });

        // Dialogues. The first variant whose conditions match plays, so specific ones come first.
        var wen = AssetDatabase.LoadAssetAtPath<PortraitSet>(WenPortraitsPath);

        GetOrCreate<DialogueData>(DialogueFolder, "Dialogue_Baker", so => FillDialogue(so, wen,
            new VariantSpec
            {
                Note = "Sau khi đã hỏi",
                Required = new[] { QuestStartFlag },
                Lines = new[]
                {
                    Npc("Bà bán bánh", "Cháu cứ hỏi ông làm vườn ở cuối đường nhé. Hai người họ chăm vườn với nhau cả đời.")
                }
            },
            new VariantSpec
            {
                Note = "Lần đầu hỏi về bà (bắt đầu nhiệm vụ 1)",
                SetFlags = new[] { QuestStartFlag, AskedVillagersFlag },
                Lines = new[]
                {
                    Npc("Bà bán bánh", "Bà của cháu à? Bà ấy hay sang đây mua bánh mì hạt dẻ. Lúc nào cũng mua hai ổ."),
                    Npc("Bà bán bánh", "Muốn biết về bà thì cháu hỏi ông làm vườn ở cuối đường ấy. Hai người họ chăm vườn với nhau cả đời.")
                }
            }));

        GetOrCreate<DialogueData>(DialogueFolder, "Dialogue_Gardener", so => FillDialogue(so, wen,
            new VariantSpec
            {
                Note = "Sau khi đã gieo hạt",
                Required = new[] { GardenPlantedFlag },
                Lines = new[]
                {
                    Npc("Ông làm vườn", "Bà ấy hay bảo, hoa này không chịu nở cho ai một mình.")
                }
            },
            new VariantSpec
            {
                Note = "Đã tìm đủ ba túi hạt: đọc mẩu giấy cho ông nghe",
                Required = new[] { quest.StepFlag(3) },
                Forbidden = new[] { ReadToGardenerFlag },
                SetFlags = new[] { ReadToGardenerFlag, GardenerHelperFlag },
                Lines = new[]
                {
                    Wen(PortraitExpression.Neutral, "Ông ơi, cháu tìm được ba túi hạt giống rồi. Bà để lại cả những mẩu giấy này."),
                    Wen(PortraitExpression.Neutral, "\"Hạt cúc bạc. Mùa thu năm ấy ông ấy trồng sai luống, cả vườn nở hoa lệch hết một bên. Ông ấy cãi là cố ý. Bà cười suốt cả tuần.\""),
                    Npc("Ông làm vườn", "Bà ấy còn nhớ cả chuyện đó à."),
                    Wen(PortraitExpression.Shy, "\"Nếu một ngày bà không còn ở đây, ông ấy sẽ không trồng nữa đâu. Ông ấy bướng lắm. Nhưng nếu có ai đó chịu ngồi xuống cạnh ông ấy, ông ấy sẽ lại cầm cuốc thôi.\""),
                    Npc("Ông làm vườn", "Bướng lắm cơ đấy... Thôi được. Ông trồng cùng cháu.")
                }
            },
            new VariantSpec
            {
                Note = "Đã dọn vườn xong, chưa đủ túi hạt",
                Required = new[] { quest.StepFlag(2) },
                Forbidden = new[] { quest.StepFlag(3) },
                Lines = new[]
                {
                    Npc("Ông làm vườn", "Luống này ngày xưa trồng hoa cúc bạc. Bà ấy bảo hoa cúc bạc nở vào tháng Mười thì cả mùa đông sẽ ấm."),
                    Npc("Ông làm vườn", "Bà ấy hay giấu hạt giống khắp làng. Cháu thử đi tìm xem.")
                }
            },
            new VariantSpec
            {
                Note = "Đang dọn vườn",
                Required = new[] { MetGardenerFlag },
                Forbidden = new[] { quest.StepFlag(2) },
                Lines = new[]
                {
                    Npc("Ông làm vườn", "Cột đó phải chôn sâu hơn. Đất chỗ này mềm.")
                }
            },
            new VariantSpec
            {
                Note = "Gặp lần đầu, sau khi đã hỏi dân làng",
                Required = new[] { QuestStartFlag },
                Forbidden = new[] { MetGardenerFlag },
                SetFlags = new[] { MetGardenerFlag },
                Lines = new[]
                {
                    Npc("Ông làm vườn", "Cháu có đôi mắt của bà ấy."),
                    Wen(PortraitExpression.Shy, "Hạt giống này cần hai đôi tay ạ. Ông giúp cháu được không?"),
                    Npc("Ông làm vườn", "Ông không trồng gì nữa.")
                }
            },
            new VariantSpec
            {
                Note = "Mặc định (chưa bắt đầu nhiệm vụ)",
                Lines = new[]
                {
                    Npc("Ông làm vườn", "Ông không trồng gì nữa.")
                }
            }));

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = quest;
        EditorGUIUtility.PingObject(quest);
        Debug.Log("[Content] Quest 1 assets are ready. Next: put the QuestManager's quest list and the JournalController's page list up to date (right-click each component header > Collect...).");
    }

    static LineSpec Npc(string speakerName, string text)
        => new LineSpec { IsWen = false, SpeakerName = speakerName, Expression = PortraitExpression.Neutral, Text = text };

    static LineSpec Wen(PortraitExpression expression, string text)
        => new LineSpec { IsWen = true, SpeakerName = "Elowen", Expression = expression, Text = text };

    static void FillDialogue(SerializedObject so, PortraitSet wen, params VariantSpec[] variants)
    {
        SerializedProperty list = so.FindProperty("variants");
        list.arraySize = variants.Length;

        for (int i = 0; i < variants.Length; i++)
        {
            VariantSpec spec = variants[i];
            SerializedProperty variant = list.GetArrayElementAtIndex(i);
            variant.FindPropertyRelative("note").stringValue = spec.Note;
            SetStrings(variant.FindPropertyRelative("requiredFlags"), spec.Required);
            SetStrings(variant.FindPropertyRelative("forbiddenFlags"), spec.Forbidden);
            SetStrings(variant.FindPropertyRelative("flagsToSet"), spec.SetFlags);

            SerializedProperty lines = variant.FindPropertyRelative("lines");
            lines.arraySize = spec.Lines.Length;
            for (int j = 0; j < spec.Lines.Length; j++)
            {
                LineSpec line = spec.Lines[j];
                SerializedProperty element = lines.GetArrayElementAtIndex(j);
                bool usePortrait = line.IsWen && wen != null;
                element.FindPropertyRelative("speaker").objectReferenceValue = usePortrait ? wen : null;
                element.FindPropertyRelative("speakerName").stringValue = usePortrait ? string.Empty : line.SpeakerName;
                element.FindPropertyRelative("expression").enumValueIndex = (int)line.Expression;
                element.FindPropertyRelative("text").stringValue = line.Text;
            }
        }
    }

    static void SetStep(SerializedProperty steps, int index, string description, QuestStepKind kind,
        string completionFlag, ItemData requiredItem, int requiredAmount)
    {
        SerializedProperty step = steps.GetArrayElementAtIndex(index);
        step.FindPropertyRelative("description").stringValue = description;
        step.FindPropertyRelative("kind").enumValueIndex = (int)kind;
        step.FindPropertyRelative("completionFlag").stringValue = completionFlag ?? string.Empty;
        step.FindPropertyRelative("requiredItem").objectReferenceValue = requiredItem;
        step.FindPropertyRelative("requiredAmount").intValue = requiredAmount;
    }

    static T GetOrCreate<T>(string folder, string assetName, Action<SerializedObject> fill) where T : ScriptableObject
    {
        EnsureFolder(folder);
        string path = $"{folder}/{assetName}.asset";

        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null)
        {
            Debug.Log($"[Content] Kept existing {path}");
            return existing;
        }

        var asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);

        var serialized = new SerializedObject(asset);
        fill(serialized);
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);

        Debug.Log($"[Content] Created {path}");
        return asset;
    }

    static void SetString(SerializedObject so, string field, string value)
        => so.FindProperty(field).stringValue = value;

    static void SetEnum(SerializedObject so, string field, int index)
        => so.FindProperty(field).enumValueIndex = index;

    static void SetStrings(SerializedProperty list, params string[] values)
    {
        list.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            list.GetArrayElementAtIndex(i).stringValue = values[i];
    }

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
            return;

        int slash = folder.LastIndexOf('/');
        string parent = folder.Substring(0, slash);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder.Substring(slash + 1));
    }
}
