using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Shows which menu entry is selected: turns on a marker (the moonpetal cursor or a highlight bar),
/// recolours the label and can nudge it to the right. Disabled entries get a faded label.
/// Works with any Selectable (buttons, option steppers).
/// </summary>
[RequireComponent(typeof(Selectable))]
public class SelectionMarker : MonoBehaviour
{
    [SerializeField] GameObject marker;
    [SerializeField] TMP_Text label;
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color selectedColor = Color.white;
    [SerializeField] Color disabledColor = Color.gray;
    [Tooltip("Pixels the label moves right while selected.")]
    [SerializeField] float selectedOffset;

    Selectable selectable;
    Vector2 labelPosition;
    int state = -1;

    void Awake()
    {
        selectable = GetComponent<Selectable>();
        if (label != null)
            labelPosition = label.rectTransform.anchoredPosition;
    }

    void OnDisable() => state = -1;

    void LateUpdate()
    {
        bool interactable = selectable.IsInteractable();
        bool selected = interactable && EventSystem.current != null &&
                        EventSystem.current.currentSelectedGameObject == gameObject;
        int newState = !interactable ? 2 : selected ? 1 : 0;
        if (newState == state)
            return;

        state = newState;
        if (marker != null)
            marker.SetActive(selected);
        if (label != null)
        {
            label.color = newState == 2 ? disabledColor : selected ? selectedColor : normalColor;
            label.rectTransform.anchoredPosition = labelPosition + (selected ? new Vector2(selectedOffset, 0f) : Vector2.zero);
        }
    }
}
