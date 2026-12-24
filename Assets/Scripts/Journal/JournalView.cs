using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The journal on screen, drawn as an open notebook: bookmark tabs on top, a list on the left
/// page (quests or found notebook pages) and the selected entry on the right page, with a
/// tick box per quest step. It only displays what it is told to; JournalController decides what.
/// </summary>
public class JournalView : MonoBehaviour
{
    [Serializable]
    public class ListRow
    {
        public GameObject root;
        public GameObject highlight;
        public TMP_Text label;
    }

    [Serializable]
    public class StepRow
    {
        public GameObject root;
        public Image box;
        public TMP_Text label;
    }

    [SerializeField] GameObject root;

    [Header("Tabs")]
    [SerializeField] List<Image> tabImages = new List<Image>();
    [SerializeField] List<TMP_Text> tabLabels = new List<TMP_Text>();
    [SerializeField] Sprite tabActive;
    [SerializeField] Sprite tabInactive;
    [SerializeField] Color tabActiveColor = Color.black;
    [SerializeField] Color tabInactiveColor = Color.gray;
    [Tooltip("The active tab rises by this many pixels.")]
    [SerializeField] float tabRaise = 2f;

    [Header("Left page")]
    [SerializeField] TMP_Text listHeader;
    [SerializeField] List<ListRow> rows = new List<ListRow>();
    [SerializeField] Color rowColor = Color.black;
    [SerializeField] Color rowSelectedColor = Color.black;
    [SerializeField] TMP_Text listFooter;

    [Header("Right page")]
    [SerializeField] TMP_Text detailTitle;
    [SerializeField] TMP_Text detailBody;
    [Tooltip("Body height when the page also shows quest steps; without steps it uses its full height.")]
    [SerializeField] float bodyHeightWithSteps = 44f;
    [SerializeField] List<StepRow> steps = new List<StepRow>();
    [SerializeField] Sprite checkOn;
    [SerializeField] Sprite checkOff;
    [SerializeField] Color stepDoneColor = Color.gray;
    [SerializeField] Color stepTodoColor = Color.black;
    [SerializeField] TMP_Text footerText;

    readonly List<Vector2> tabPositions = new List<Vector2>();
    float bodyFullHeight;

    public bool IsOpen => root != null && root.activeSelf;

    /// <summary>How many entries the left page can list.</summary>
    public int RowCount => rows.Count;

    void Awake()
    {
        foreach (Image tab in tabImages)
            tabPositions.Add(tab != null ? tab.rectTransform.anchoredPosition : Vector2.zero);
        if (detailBody != null)
            bodyFullHeight = detailBody.rectTransform.sizeDelta.y;
        Hide();
    }

    public void Show()
    {
        if (root != null)
            root.SetActive(true);
    }

    public void Hide()
    {
        if (root != null)
            root.SetActive(false);
    }

    public void SetTab(int active)
    {
        for (int i = 0; i < tabImages.Count; i++)
        {
            bool on = i == active;
            if (tabImages[i] != null)
            {
                tabImages[i].sprite = on ? tabActive : tabInactive;
                tabImages[i].rectTransform.anchoredPosition = tabPositions[i] + (on ? new Vector2(0f, tabRaise) : Vector2.zero);
            }
            if (i < tabLabels.Count && tabLabels[i] != null)
                tabLabels[i].color = on ? tabActiveColor : tabInactiveColor;
        }
    }

    /// <summary>Fills the left page. selected = -1 highlights nothing.</summary>
    public void SetList(string header, IReadOnlyList<string> entries, int selected, string footer)
    {
        listHeader.text = header;
        for (int i = 0; i < rows.Count; i++)
        {
            ListRow row = rows[i];
            bool used = entries != null && i < entries.Count;
            row.root.SetActive(used);
            if (!used)
                continue;

            bool on = i == selected;
            row.label.text = entries[i];
            row.label.color = on ? rowSelectedColor : rowColor;
            if (row.highlight != null)
                row.highlight.SetActive(on);
        }
        listFooter.text = footer ?? string.Empty;
    }

    /// <summary>Fills the right page. Steps: text and whether it is done; null or empty hides the tick boxes.</summary>
    public void SetDetail(string title, string body, IReadOnlyList<(string text, bool done)> stepList)
    {
        detailTitle.text = title ?? string.Empty;
        detailBody.text = body ?? string.Empty;

        bool hasSteps = stepList != null && stepList.Count > 0;
        RectTransform bodyRect = detailBody.rectTransform;
        bodyRect.sizeDelta = new Vector2(bodyRect.sizeDelta.x, hasSteps ? bodyHeightWithSteps : bodyFullHeight);

        for (int i = 0; i < steps.Count; i++)
        {
            StepRow row = steps[i];
            bool used = hasSteps && i < stepList.Count;
            row.root.SetActive(used);
            if (!used)
                continue;

            row.label.text = stepList[i].text;
            row.label.color = stepList[i].done ? stepDoneColor : stepTodoColor;
            row.box.sprite = stepList[i].done ? checkOn : checkOff;
        }
    }

    public void SetFooter(string footer) => footerText.text = footer ?? string.Empty;
}
