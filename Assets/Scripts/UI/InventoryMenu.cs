using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The bag (I key): a grid of everything the player carries, with the selected item's name,
/// kind and description beside it. The player cannot move while it is open.
/// </summary>
public class InventoryMenu : MonoBehaviour
{
    const int Columns = 6;

    [SerializeField] GameObject root;
    [SerializeField] List<InventorySlotView> slots = new List<InventorySlotView>();
    [SerializeField] RectTransform cursor;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text categoryText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text emptyText;
    [Tooltip("Large picture of the selected item in the details card.")]
    [SerializeField] Image detailIcon;
    [Tooltip("Parts of the details card that only make sense with an item selected (icon well, category tag).")]
    [SerializeField] GameObject detailGroup;
    [SerializeField] TMP_Text capacityText;
    [SerializeField] PlayerController player;
    [SerializeField] PlayerInteractor interactor;

    readonly List<KeyValuePair<ItemData, int>> items = new List<KeyValuePair<ItemData, int>>();

    InputAction toggle;
    InputAction close;
    InputAction left;
    InputAction right;
    InputAction up;
    InputAction down;
    Inventory watched;
    int selected;

    public bool IsOpen => root != null && root.activeSelf;

    void Awake()
    {
        toggle = Action("<Keyboard>/i", "<Gamepad>/buttonWest");
        close = Action("<Keyboard>/escape", "<Gamepad>/buttonEast");
        left = Action("<Keyboard>/a", "<Keyboard>/leftArrow", "<Gamepad>/dpad/left");
        right = Action("<Keyboard>/d", "<Keyboard>/rightArrow", "<Gamepad>/dpad/right");
        up = Action("<Keyboard>/w", "<Keyboard>/upArrow", "<Gamepad>/dpad/up");
        down = Action("<Keyboard>/s", "<Keyboard>/downArrow", "<Gamepad>/dpad/down");

        if (root != null)
            root.SetActive(false);
    }

    static InputAction Action(params string[] bindings)
    {
        var action = new InputAction();
        foreach (string binding in bindings)
            action.AddBinding(binding);
        return action;
    }

    void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerController>();
        if (interactor == null)
            interactor = FindAnyObjectByType<PlayerInteractor>();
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
        if (IsOpen)
        {
            StopWatching();
            SetPlayerLocked(false);
            ModalMenu.Close(this);
        }

        foreach (InputAction action in AllActions())
            action.Dispose();
    }

    IEnumerable<InputAction> AllActions()
    {
        yield return toggle;
        yield return close;
        yield return left;
        yield return right;
        yield return up;
        yield return down;
    }

    void Update()
    {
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

        if (left.WasPressedThisFrame())
            MoveSelection(-1);
        if (right.WasPressedThisFrame())
            MoveSelection(1);
        if (up.WasPressedThisFrame())
            MoveSelection(-Columns);
        if (down.WasPressedThisFrame())
            MoveSelection(Columns);
    }

    static bool CanOpen()
    {
        return !ModalMenu.IsOpen && !ModalMenu.ChangedThisFrame && !SceneLoader.IsLoading &&
               (DialogueRunner.Instance == null || !DialogueRunner.Instance.IsRunning);
    }

    void Open()
    {
        if (root == null || !ModalMenu.TryOpen(this))
            return;

        selected = 0;
        SetPlayerLocked(true);
        root.SetActive(true);
        watched = GameSession.Current.Inventory;
        watched.Changed += OnInventoryChanged;
        Refresh();
    }

    void Close()
    {
        StopWatching();
        root.SetActive(false);
        SetPlayerLocked(false);
        ModalMenu.Close(this);
    }

    void StopWatching()
    {
        if (watched != null)
            watched.Changed -= OnInventoryChanged;
        watched = null;
    }

    void SetPlayerLocked(bool locked)
    {
        if (player != null)
            player.Locked = locked;
        if (interactor != null)
            interactor.Locked = locked;
    }

    void OnInventoryChanged(ItemData item, int count) => Refresh();

    void MoveSelection(int delta)
    {
        int target = selected + delta;
        bool sameRow = Mathf.Abs(delta) != 1 || target / Columns == selected / Columns;
        if (target < 0 || target >= slots.Count || !sameRow)
            return;

        selected = target;
        Refresh();
    }

    void Refresh()
    {
        items.Clear();
        foreach (KeyValuePair<ItemData, int> pair in GameSession.Current.Inventory.Items)
        {
            if (pair.Key != null && pair.Value > 0)
                items.Add(pair);
        }

        items.Sort((a, b) =>
        {
            int byCategory = a.Key.Category.CompareTo(b.Key.Category);
            return byCategory != 0 ? byCategory : string.CompareOrdinal(a.Key.DisplayName, b.Key.DisplayName);
        });

        for (int i = 0; i < slots.Count; i++)
        {
            if (i < items.Count)
                slots[i].Set(items[i].Key, items[i].Value);
            else
                slots[i].Set(null, 0);
        }

        selected = Mathf.Clamp(selected, 0, Mathf.Max(0, slots.Count - 1));
        if (cursor != null && slots.Count > 0)
            cursor.anchoredPosition = slots[selected].Rect.anchoredPosition + new Vector2(-2f, 2f);

        if (emptyText != null)
            emptyText.gameObject.SetActive(items.Count == 0);
        if (capacityText != null)
            capacityText.text = $"Đang mang {items.Count} món";

        if (selected < items.Count)
        {
            ItemData item = items[selected].Key;
            int count = items[selected].Value;
            nameText.text = count > 1 ? $"{item.DisplayName} ×{count}" : item.DisplayName;
            categoryText.text = CategoryLabel(item.Category);
            descriptionText.text = item.Description;
            ShowDetail(item.Icon);
        }
        else
        {
            nameText.text = string.Empty;
            categoryText.text = string.Empty;
            descriptionText.text = string.Empty;
            ShowDetail(null);
        }
    }

    void ShowDetail(Sprite icon)
    {
        bool hasItem = icon != null || !string.IsNullOrEmpty(nameText.text);
        if (detailGroup != null)
            detailGroup.SetActive(hasItem);
        if (detailIcon != null)
        {
            detailIcon.sprite = icon;
            detailIcon.enabled = icon != null;
        }
    }

    static string CategoryLabel(ItemCategory category)
    {
        switch (category)
        {
            case ItemCategory.Seed: return "Hạt giống";
            case ItemCategory.Material: return "Vật liệu";
            case ItemCategory.Petal: return "Cánh hoa";
            case ItemCategory.Key: return "Vật phẩm quan trọng";
            default: return "Đồ vật";
        }
    }
}
