using System;
using UnityEngine.InputSystem;

/// <summary>
/// The "continue" button used by cutscenes and letters: E, Space, Enter, the left mouse button
/// or the gamepad's south button. Create one per screen, Enable it while the screen is in use
/// and Dispose it when the owner is destroyed.
/// </summary>
public sealed class AdvanceInput : IDisposable
{
    readonly InputAction action;

    public AdvanceInput()
    {
        action = new InputAction("Advance", InputActionType.Button);
        action.AddBinding("<Keyboard>/e");
        action.AddBinding("<Keyboard>/space");
        action.AddBinding("<Keyboard>/enter");
        action.AddBinding("<Keyboard>/numpadEnter");
        action.AddBinding("<Mouse>/leftButton");
        action.AddBinding("<Gamepad>/buttonSouth");
    }

    public bool WasPressedThisFrame => action.WasPressedThisFrame();

    public void Enable() => action.Enable();

    public void Disable() => action.Disable();

    public void Dispose() => action.Dispose();
}
