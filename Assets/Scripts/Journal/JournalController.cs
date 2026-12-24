using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Opens and closes the journal (J) and fills it. The Quests tab lists active quests on the left
/// page and shows the selected one's story and steps on the right; the Notebook tab lists the
/// grandmother's pages found so far and shows the selected page. W/S choose, Tab or A/D change
/// tab. The player cannot move while the journal is open.
/// </summary>
public class JournalController : MonoBehaviour
{
    enum Tab
    {
        Quests,
        Diary
    }

    const string MutedColor = "#967C68";

    [SerializeField] JournalView view;
    [SerializeField] QuestManager quests;
    [Tooltip("Every notebook page, in reading order. Right-click this component's header > Collect All Diary Pages In Project (alphabetical, so reorder if needed).")]
    [SerializeField] List<DiaryPageData> pages = new List<DiaryPageData>();
    [SerializeField] PlayerController player;
    [SerializeField] PlayerInteractor interactor;

    readonly List<QuestData> activeQuests = new List<QuestData>();
    readonly List<string> entries = new List<string>();

    InputAction toggle;
    InputAction close;
    InputAction switchTab;
    InputAction previousTab;
    InputAction nextTab;
    InputAction up;
    InputAction down;

    Tab tab;
    int questIndex;
    int pageIndex;

    public bool IsOpen => view != null && view.IsOpen;

    void Awake()
    {
        toggle = Action("<Keyboard>/j", "<Gamepad>/buttonNorth");
        close = Action("<Keyboard>/escape", "<Gamepad>/buttonEast");
        switchTab = Action("<Keyboard>/tab", "<Gamepad>/rightShoulder");
        previousTab = Action("<Keyboard>/a", "<Keyboard>/leftArrow", "<Gamepad>/dpad/left");
        nextTab = Action("<Keyboard>/d", "<Keyboard>/rightArrow", "<Gamepad>/dpad/right");
        up = Action("<Keyboard>/w", "<Keyboard>/upArrow", "<Gamepad>/dpad/up");
        down = Action("<Keyboard>/s", "<Keyboard>/downArrow", "<Gamepad>/dpad/down");
    }

    static InputAction Action(params string[] bindings)
    {
        var action = new InputAction();
        foreach (string binding in bindings)
            action.AddBinding(binding);
        return action;
    }

    IEnumerable<InputAction> AllActions()
    {
        yield return toggle;
        yield return close;
        yield return switchTab;
        yield return previousTab;
        yield return nextTab;
        yield return up;
        yield return down;
    }

    void Start()
    {
        if (quests == null)
            quests = FindAnyObjectByType<QuestManager>();
        if (player == null)
            player = FindAnyObjectByType<PlayerController>();
        if (interactor == null)
            interactor = FindAnyObjectByType<PlayerInteractor>();
        if (quests != null)
            quests.Changed += OnQuestsChanged;
    }

    void OnEnable()
    {
        foreach (InputAction action in AllActions())
            action.Enable();
    }

    void OnDisable()
    {
        foreach (InputAction action in AllActions())
            action.Disable();
    }

    void OnDestroy()
    {
        if (quests != null)
            quests.Changed -= OnQuestsChanged;
        ModalMenu.Close(this);
        foreach (InputAction action in AllActions())
            action.Dispose();
    }

    void Update()
    {
        if (view == null)
            return;

        if (!IsOpen)
        {
            if (toggle.WasPressedThisFrame() && CanOpen())
                Open();
            return;
        }

        if (toggle.WasPressedThisFrame() || close.WasPressedThisFrame())
        {
            Close();
            return;
        }

        if (switchTab.WasPressedThisFrame() || previousTab.WasPressedThisFrame() || nextTab.WasPressedThisFrame())
        {
            tab = tab == Tab.Quests ? Tab.Diary : Tab.Quests;
            Refresh();
        }

        if (up.WasPressedThisFrame())
            MoveSelection(-1);
        if (down.WasPressedThisFrame())
            MoveSelection(1);
    }

    static bool CanOpen()
    {
        return !ModalMenu.IsOpen && !ModalMenu.ChangedThisFrame && !SceneLoader.IsLoading &&
               (DialogueRunner.Instance == null || !DialogueRunner.Instance.IsRunning);
    }

    void OnQuestsChanged()
    {
        if (IsOpen)
            Refresh();
    }

    void Open()
    {
        if (!ModalMenu.TryOpen(this))
            return;

        tab = Tab.Quests;
        questIndex = 0;
        pageIndex = 0;
        SetPlayerLocked(true);
        view.Show();
        Refresh();
    }

    void Close()
    {
        view.Hide();
        SetPlayerLocked(false);
        ModalMenu.Close(this);
    }

    void SetPlayerLocked(bool locked)
    {
        if (player != null)
            player.Locked = locked;
        if (interactor != null)
            interactor.Locked = locked;
    }

    void MoveSelection(int delta)
    {
        if (tab == Tab.Quests)
        {
            CollectQuests(out _);
            if (activeQuests.Count > 0)
                questIndex = Mathf.Clamp(questIndex + delta, 0, activeQuests.Count - 1);
        }
        else
        {
            int count = UnlockedPages().Count;
            if (count > 0)
                pageIndex = Mathf.Clamp(pageIndex + delta, 0, count - 1);
        }
        Refresh();
    }

    void Refresh()
    {
        view.SetTab((int)tab);
        if (tab == Tab.Quests)
            ShowQuests();
        else
            ShowDiary();
    }

    void ShowQuests()
    {
        CollectQuests(out List<string> completed);

        entries.Clear();
        int shown = Mathf.Min(activeQuests.Count, view.RowCount);
        for (int i = 0; i < shown; i++)
            entries.Add(activeQuests[i].Title);

        string footer = completed.Count > 0 ? $"<b>Đã xong</b>\n{string.Join("\n", completed)}" : string.Empty;

        if (activeQuests.Count == 0)
        {
            view.SetList("Đang làm", entries, -1, footer);
            view.SetDetail("Chưa có nhiệm vụ", "Hãy trò chuyện với mọi người trong thung lũng.", null);
            view.SetFooter("Tab: sổ của bà   J: đóng");
            return;
        }

        questIndex = Mathf.Clamp(questIndex, 0, shown - 1);
        view.SetList("Đang làm", entries, questIndex, footer);

        QuestData quest = activeQuests[questIndex];
        int current = quests.CurrentStep(quest);
        var stepList = new List<(string, bool)>();

        // Finished steps and the current one only; later steps stay hidden on purpose.
        for (int i = 0; i <= current && i < quest.Steps.Count; i++)
        {
            QuestData.Step step = quest.Steps[i];
            stepList.Add((step.Description + (i < current ? string.Empty : Progress(step)), i < current));
        }

        view.SetDetail(quest.Title, quest.Summary, stepList);
        view.SetFooter("W/S: chọn   Tab: sổ của bà   J: đóng");
    }

    void ShowDiary()
    {
        List<DiaryPageData> unlocked = UnlockedPages();
        entries.Clear();
        int shown = Mathf.Min(unlocked.Count, view.RowCount);
        for (int i = 0; i < shown; i++)
            entries.Add(unlocked[i].Title);

        string footer = unlocked.Count > 0 ? $"Đã tìm thấy {unlocked.Count}/{Mathf.Max(unlocked.Count, pages.Count)} trang" : string.Empty;

        if (unlocked.Count == 0)
        {
            view.SetList("Các trang đã tìm thấy", entries, -1, footer);
            view.SetDetail("Sổ của bà", "Cuốn sổ còn trống. Những trang bị xé mất đang nằm đâu đó trong thung lũng.", null);
            view.SetFooter("Tab: nhiệm vụ   J: đóng");
            return;
        }

        pageIndex = Mathf.Clamp(pageIndex, 0, shown - 1);
        view.SetList("Các trang đã tìm thấy", entries, pageIndex, footer);

        DiaryPageData page = unlocked[pageIndex];
        var body = new StringBuilder(page.Body);
        if (!string.IsNullOrEmpty(page.FoundAt))
            body.Append($"\n<color={MutedColor}><i>{page.FoundAt}</i></color>");

        view.SetDetail(page.Title, body.ToString(), null);
        view.SetFooter("W/S: chọn   Tab: nhiệm vụ   J: đóng");
    }

    void CollectQuests(out List<string> completed)
    {
        activeQuests.Clear();
        completed = new List<string>();
        if (quests == null)
            return;

        foreach (QuestData quest in quests.Quests)
        {
            if (quest == null)
                continue;

            QuestState state = quests.GetState(quest);
            if (state == QuestState.Active)
                activeQuests.Add(quest);
            else if (state == QuestState.Completed)
                completed.Add(quest.Title);
        }
    }

    static string Progress(QuestData.Step step)
    {
        if (step.RequiredItem == null)
            return string.Empty;

        int have = Mathf.Min(GameSession.Current.Inventory.Count(step.RequiredItem), step.RequiredAmount);
        return $" ({have}/{step.RequiredAmount})";
    }

    List<DiaryPageData> UnlockedPages()
    {
        var unlocked = new List<DiaryPageData>();
        StoryFlags flags = GameSession.Current.Flags;
        foreach (DiaryPageData page in pages)
        {
            if (page != null && page.IsUnlocked(flags))
                unlocked.Add(page);
        }
        return unlocked;
    }

#if UNITY_EDITOR
    [ContextMenu("Collect All Diary Pages In Project")]
    void CollectPages()
    {
        UnityEditor.Undo.RecordObject(this, "Collect diary pages");
        pages.Clear();
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:DiaryPageData"))
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            pages.Add(UnityEditor.AssetDatabase.LoadAssetAtPath<DiaryPageData>(path));
        }
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
