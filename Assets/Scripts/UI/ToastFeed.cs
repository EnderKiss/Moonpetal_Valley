using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Short notices in the top-right corner: items received, quests started or finished,
/// notebook pages found and manual saves. It listens to the game systems by itself.
/// </summary>
public class ToastFeed : MonoBehaviour
{
    [SerializeField] ToastItem template;
    [SerializeField] RectTransform container;
    [SerializeField] QuestManager quests;
    [Tooltip("Every notebook page, so a found page can be shown by its title. Filled by the Game UI builder.")]
    [SerializeField] List<DiaryPageData> pages = new List<DiaryPageData>();
    [SerializeField, Min(0.5f)] float holdSeconds = 2.6f;
    [SerializeField, Min(1)] int maxVisible = 3;

    readonly Dictionary<ItemData, int> knownCounts = new Dictionary<ItemData, int>();
    readonly List<ToastItem> visible = new List<ToastItem>();
    GameSession session;
    CanvasGroup containerGroup;

    void Awake()
    {
        if (template != null)
            template.gameObject.SetActive(false);

        if (container != null)
        {
            containerGroup = container.GetComponent<CanvasGroup>();
            if (containerGroup == null)
                containerGroup = container.gameObject.AddComponent<CanvasGroup>();
            containerGroup.blocksRaycasts = false;
        }
    }

    // The bag and the journal fill the screen, so notices wait out of sight while they are open.
    void LateUpdate()
    {
        if (containerGroup == null)
            return;

        bool covered = ModalMenu.IsOpen && !(ModalMenu.Current is PauseMenu);
        containerGroup.alpha = covered ? 0f : 1f;
    }

    void OnEnable()
    {
        session = GameSession.Current;

        knownCounts.Clear();
        foreach (KeyValuePair<ItemData, int> pair in session.Inventory.Items)
            knownCounts[pair.Key] = pair.Value;

        session.Inventory.Changed += OnItemChanged;
        session.Flags.Changed += OnFlagChanged;
        SaveSystem.Saved += OnSaved;
    }

    void OnDisable()
    {
        if (session != null)
        {
            session.Inventory.Changed -= OnItemChanged;
            session.Flags.Changed -= OnFlagChanged;
            session = null;
        }

        SaveSystem.Saved -= OnSaved;
    }

    void Start()
    {
        if (quests == null)
            quests = FindAnyObjectByType<QuestManager>();
        if (quests == null)
            return;

        quests.QuestStarted += OnQuestStarted;
        quests.StepCompleted += OnStepCompleted;
        quests.QuestCompleted += OnQuestCompleted;
    }

    void OnDestroy()
    {
        if (quests == null)
            return;

        quests.QuestStarted -= OnQuestStarted;
        quests.StepCompleted -= OnStepCompleted;
        quests.QuestCompleted -= OnQuestCompleted;
    }

    /// <summary>Shows a notice. Other scripts can call this too.</summary>
    public void Show(string text, Sprite icon = null)
    {
        if (template == null || container == null || string.IsNullOrEmpty(text))
            return;

        ToastItem toast = Instantiate(template, container);
        toast.gameObject.SetActive(true);
        toast.Finished += OnToastFinished;
        visible.Add(toast);
        toast.Play(text, icon, holdSeconds);

        while (visible.Count > maxVisible)
            visible[0].Dismiss();
    }

    void OnToastFinished(ToastItem toast) => visible.Remove(toast);

    void OnItemChanged(ItemData item, int count)
    {
        knownCounts.TryGetValue(item, out int before);
        knownCounts[item] = count;

        int gained = count - before;
        if (gained > 0)
            Show($"+{gained} {item.DisplayName}", item.Icon);
    }

    void OnFlagChanged(string id, bool value)
    {
        if (!value)
            return;

        foreach (DiaryPageData page in pages)
        {
            if (page != null && page.UnlockFlag == id)
            {
                Show($"Tìm thấy trang sổ: {page.Title}");
                return;
            }
        }
    }

    void OnQuestStarted(QuestData quest) => Show($"Nhiệm vụ mới: {quest.Title}");

    void OnStepCompleted(QuestData quest, int step)
    {
        if (step >= 0 && step < quest.Steps.Count)
            Show($"Đã xong: {quest.Steps[step].Description}");
    }

    void OnQuestCompleted(QuestData quest) => Show($"Hoàn thành: {quest.Title}");

    void OnSaved(int slot, bool autosave)
    {
        if (!autosave)
            Show("Đã lưu game");
    }
}
