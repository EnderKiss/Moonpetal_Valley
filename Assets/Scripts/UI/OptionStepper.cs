using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// A settings row whose value goes up and down with left / right (A / D, D-pad), or round by
/// clicking or pressing Enter. Shows the value as a row of pips (volume) or as a word (On / Off).
/// Up and down still move between rows like any menu entry.
/// </summary>
public class OptionStepper : Selectable, ISubmitHandler, IPointerClickHandler
{
    [SerializeField] int minValue;
    [SerializeField] int maxValue = 10;
    [SerializeField] int value = 10;
    [Tooltip("One image per step above the minimum; filled up to the current value.")]
    [SerializeField] List<Image> pips = new List<Image>();
    [SerializeField] Sprite pipOn;
    [SerializeField] Sprite pipOff;
    [Tooltip("Optional words for each value, starting at the minimum (for example Tắt, Bật).")]
    [SerializeField] TMP_Text valueText;
    [SerializeField] string[] valueLabels;

    public event Action<int> ValueChanged;

    public int Value => value;

    /// <summary>Sets the value without raising ValueChanged (used when the menu opens).</summary>
    public void SetValueWithoutNotify(int newValue)
    {
        value = Mathf.Clamp(newValue, minValue, maxValue);
        Show();
    }

    public override void OnMove(AxisEventData eventData)
    {
        if (eventData.moveDir == MoveDirection.Left)
            Step(-1, false);
        else if (eventData.moveDir == MoveDirection.Right)
            Step(1, false);
        else
            base.OnMove(eventData);
    }

    public void OnSubmit(BaseEventData eventData) => Step(1, true);

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        // Words (On / Off) go round; a volume bar goes down on its left half and up on its right half.
        if (valueLabels != null && valueLabels.Length > 0)
        {
            Step(1, true);
            return;
        }

        var rect = (RectTransform)transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local);
        Step(local.x < rect.rect.center.x ? -1 : 1, false);
    }

    void Step(int delta, bool wrap)
    {
        if (!IsInteractable())
            return;

        int next = value + delta;
        if (wrap)
        {
            if (next > maxValue) next = minValue;
            if (next < minValue) next = maxValue;
        }
        next = Mathf.Clamp(next, minValue, maxValue);
        if (next == value)
            return;

        value = next;
        Show();
        ValueChanged?.Invoke(value);
    }

    protected override void Start()
    {
        base.Start();
        Show();
    }

    void Show()
    {
        for (int i = 0; i < pips.Count; i++)
        {
            if (pips[i] != null)
                pips[i].sprite = minValue + i < value ? pipOn : pipOff;
        }

        if (valueText != null && valueLabels != null && valueLabels.Length > 0)
        {
            int index = Mathf.Clamp(value - minValue, 0, valueLabels.Length - 1);
            valueText.text = valueLabels[index];
        }
    }
}
