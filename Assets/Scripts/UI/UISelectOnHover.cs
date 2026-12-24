using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Mouse over a button highlights it; moving the mouse away removes the highlight, so only the
/// button under the mouse looks selected. When nothing is highlighted (the mouse left a button or
/// clicked empty space), the first arrow / WASD / D-pad press puts the highlight back on the last
/// button the mouse touched, or else on the last one that was selected, so the keyboard and
/// gamepad keep working.
/// </summary>
[RequireComponent(typeof(Selectable))]
public class UISelectOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    static UISelectOnHover lastHovered;
    static UISelectOnHover lastSelected;

    Selectable selectable;

    // Keeps statics clean when "Enter Play Mode Options" skips domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        lastHovered = null;
        lastSelected = null;
    }

    void Awake() => selectable = GetComponent<Selectable>();

    void OnDisable()
    {
        if (lastHovered == this)
            lastHovered = null;
        if (lastSelected == this)
            lastSelected = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanSelect())
            return;

        lastHovered = this;
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            EventSystem.current.SetSelectedGameObject(null);
    }

    // LateUpdate runs after the UI has handled this frame's key press, so the press only
    // brings the highlight back and does not also move it to the next button.
    void LateUpdate()
    {
        if (EventSystem.current == null)
            return;

        GameObject current = EventSystem.current.currentSelectedGameObject;
        if (current == gameObject)
            lastSelected = this;

        UISelectOnHover restore = lastHovered != null ? lastHovered : lastSelected;
        if (restore != this || current != null)
            return;

        if (NavigationPressed() && CanSelect())
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    bool CanSelect() => selectable != null && selectable.IsInteractable() && EventSystem.current != null;

    static bool NavigationPressed()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null &&
            (keyboard.wKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame ||
             keyboard.sKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame ||
             keyboard.upArrowKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame ||
             keyboard.leftArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame))
            return true;

        Gamepad gamepad = Gamepad.current;
        return gamepad != null &&
               (gamepad.dpad.up.wasPressedThisFrame || gamepad.dpad.down.wasPressedThisFrame ||
                gamepad.dpad.left.wasPressedThisFrame || gamepad.dpad.right.wasPressedThisFrame ||
                gamepad.leftStick.up.wasPressedThisFrame || gamepad.leftStick.down.wasPressedThisFrame);
    }
}
