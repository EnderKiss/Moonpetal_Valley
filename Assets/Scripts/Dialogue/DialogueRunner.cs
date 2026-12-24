using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Plays a DialogueData: picks the variant for the current story flags, types the text out,
/// advances on the interact/confirm button, locks the player while talking and sets the
/// variant's flags at the end. If the variant ends with answers, the player picks one
/// (up/down, then confirm) and that answer's lines play before the dialogue ends.
/// One runner lives in each scene that has dialogue.
/// </summary>
public class DialogueRunner : MonoBehaviour
{
    [SerializeField] DialogueView view;
    [SerializeField] PlayerController player;
    [SerializeField] PlayerInteractor interactor;
    [SerializeField, Min(1f)] float charactersPerSecond = 40f;

    InputAction advance;
    InputAction choiceUp;
    InputAction choiceDown;
    DialogueData.Variant active;
    IReadOnlyList<DialogueData.Line> lines;
    DialogueData.Choice picked;
    readonly List<string> choiceLabels = new List<string>();
    bool choosing;
    int choiceIndex;
    int lineIndex;
    int characterCount;
    float revealed;
    bool revealing;
    int startedFrame;

    public static DialogueRunner Instance { get; private set; }

    public bool IsRunning => active != null;

    /// <summary>Raised after a dialogue ends and the player is unlocked.</summary>
    public event Action Finished;

    void Awake()
    {
        Instance = this;

        advance = new InputAction();
        advance.AddBinding("<Keyboard>/e");
        advance.AddBinding("<Keyboard>/space");
        advance.AddBinding("<Keyboard>/enter");
        advance.AddBinding("<Gamepad>/buttonSouth");

        choiceUp = new InputAction();
        choiceUp.AddBinding("<Keyboard>/w");
        choiceUp.AddBinding("<Keyboard>/upArrow");
        choiceUp.AddBinding("<Gamepad>/dpad/up");
        choiceUp.AddBinding("<Gamepad>/leftStick/up");

        choiceDown = new InputAction();
        choiceDown.AddBinding("<Keyboard>/s");
        choiceDown.AddBinding("<Keyboard>/downArrow");
        choiceDown.AddBinding("<Gamepad>/dpad/down");
        choiceDown.AddBinding("<Gamepad>/leftStick/down");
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
        advance.Enable();
        choiceUp.Enable();
        choiceDown.Enable();
    }

    void OnDisable()
    {
        advance.Disable();
        choiceUp.Disable();
        choiceDown.Disable();
    }

    void OnDestroy()
    {
        advance.Dispose();
        choiceUp.Dispose();
        choiceDown.Dispose();
        if (Instance == this)
            Instance = null;
    }

    /// <summary>Starts a dialogue. Returns false if one is already running or nothing matches.</summary>
    public bool Begin(DialogueData data)
    {
        if (IsRunning || data == null || view == null)
            return false;

        DialogueData.Variant variant = data.Select(GameSession.Current.Flags);
        if (variant == null || variant.Lines.Count == 0)
        {
            Debug.LogWarning($"[Dialogue] No variant of '{data.name}' matches the current flags.");
            return false;
        }

        active = variant;
        lines = variant.Lines;
        picked = null;
        choosing = false;
        lineIndex = 0;
        startedFrame = Time.frameCount;

        SetPlayerLocked(true);
        view.Show();
        ShowLine();
        return true;
    }

    // LateUpdate so the press that started the dialogue (handled in PlayerInteractor.Update)
    // and the press that ends it are never consumed twice.
    void LateUpdate()
    {
        if (active == null)
            return;

        if (choosing)
        {
            UpdateChoice();
            return;
        }

        if (revealing)
        {
            revealed += charactersPerSecond * Time.unscaledDeltaTime;
            int visible = Mathf.Min(Mathf.FloorToInt(revealed), characterCount);
            view.SetVisibleCharacters(visible);

            if (visible >= characterCount)
                FinishRevealing();
        }

        if (Time.frameCount != startedFrame && advance.WasPressedThisFrame())
            Advance();
    }

    void Advance()
    {
        if (revealing)
        {
            view.SetVisibleCharacters(characterCount);
            FinishRevealing();
            return;
        }

        lineIndex++;
        if (lineIndex < lines.Count)
            ShowLine();
        else if (picked == null && active.Choices.Count > 0)
            BeginChoice();
        else
            Finish();
    }

    void BeginChoice()
    {
        choosing = true;
        choiceIndex = 0;
        choiceLabels.Clear();
        foreach (DialogueData.Choice choice in active.Choices)
            choiceLabels.Add(choice.Label);
        view.SetContinueVisible(false);
        ShowChoices();
    }

    void UpdateChoice()
    {
        int count = active.Choices.Count;
        if (choiceUp.WasPressedThisFrame())
        {
            choiceIndex = (choiceIndex + count - 1) % count;
            ShowChoices();
        }
        else if (choiceDown.WasPressedThisFrame())
        {
            choiceIndex = (choiceIndex + 1) % count;
            ShowChoices();
        }
        else if (advance.WasPressedThisFrame())
        {
            choosing = false;
            picked = active.Choices[choiceIndex];
            lines = picked.Lines;
            lineIndex = 0;
            if (lines.Count > 0)
                ShowLine();
            else
                Finish();
        }
    }

    void ShowChoices()
    {
        PortraitSet chooser = active.Chooser;
        string chooserName = chooser != null ? chooser.DisplayName : string.Empty;
        Sprite portrait = chooser != null ? chooser.Get(PortraitExpression.Neutral) : null;
        view.SetChoices(chooserName, portrait, choiceLabels, choiceIndex);
    }

    void ShowLine()
    {
        DialogueData.Line line = lines[lineIndex];

        string speakerName = line.Speaker != null ? line.Speaker.DisplayName : line.SpeakerName;
        Sprite portrait = line.Speaker != null ? line.Speaker.Get(line.Expression) : null;

        characterCount = view.SetLine(speakerName, portrait, line.Text);
        revealed = 0f;
        view.SetVisibleCharacters(0);
        view.SetContinueVisible(false);

        revealing = characterCount > 0;
        if (!revealing)
            view.SetContinueVisible(true);
    }

    void FinishRevealing()
    {
        revealing = false;
        view.SetContinueVisible(true);
    }

    void Finish()
    {
        DialogueData.Variant finished = active;
        DialogueData.Choice answer = picked;
        active = null;
        lines = null;
        picked = null;
        choosing = false;
        revealing = false;

        view.Hide();
        SetPlayerLocked(false);

        GameSession session = GameSession.Current;
        foreach (DialogueData.ItemAmount take in finished.ItemsToTake)
        {
            if (take.Item != null)
                session.Inventory.Remove(take.Item, Mathf.Min(take.Amount, session.Inventory.Count(take.Item)));
        }
        foreach (DialogueData.ItemAmount give in finished.ItemsToGive)
        {
            if (give.Item != null)
                session.Inventory.Add(give.Item, give.Amount);
        }
        foreach (string flag in finished.FlagsToSet)
            session.Flags.Set(flag);
        if (answer != null)
        {
            foreach (string flag in answer.FlagsToSet)
                session.Flags.Set(flag);
        }

        Finished?.Invoke();
    }

    void SetPlayerLocked(bool locked)
    {
        if (player != null)
            player.Locked = locked;
        if (interactor != null)
            interactor.Locked = locked;
    }
}
