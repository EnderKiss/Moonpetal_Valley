using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The options screen, opened from the title screen or the pause menu: master, effects and
/// ambience volume (0-10) and full screen. Changes apply and are saved right away.
/// Esc / B or "Quay lại" closes it and hands control back to the menu that opened it.
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] OptionStepper masterVolume;
    [SerializeField] OptionStepper sfxVolume;
    [SerializeField] OptionStepper ambienceVolume;
    [SerializeField] OptionStepper fullscreen;
    [SerializeField] Button backButton;

    InputAction cancel;
    Action onClosed;
    int closedFrame = -1;

    public bool IsOpen => root != null && root.activeSelf;

    /// <summary>True on the frame the menu closed, so the opener does not also react to the same Esc press.</summary>
    public bool ClosedThisFrame => closedFrame == Time.frameCount;

    void Awake()
    {
        cancel = new InputAction();
        cancel.AddBinding("<Keyboard>/escape");
        cancel.AddBinding("<Gamepad>/buttonEast");

        masterVolume.ValueChanged += v => GameSettings.SetMasterVolume(v / 10f);
        sfxVolume.ValueChanged += v => GameSettings.SetSfxVolume(v / 10f);
        ambienceVolume.ValueChanged += v => GameSettings.SetAmbienceVolume(v / 10f);
        fullscreen.ValueChanged += v => GameSettings.SetFullscreen(v == 1);
        backButton.onClick.AddListener(Close);

        if (root != null)
            root.SetActive(false);
    }

    void OnEnable() => cancel.Enable();
    void OnDisable() => cancel.Disable();
    void OnDestroy() => cancel.Dispose();

    void Update()
    {
        if (IsOpen && cancel.WasPressedThisFrame())
            Close();
    }

    /// <summary>Shows the options; the callback runs when the player closes them.</summary>
    public void Open(Action closed)
    {
        if (root == null)
            return;

        onClosed = closed;
        masterVolume.SetValueWithoutNotify(Mathf.RoundToInt(GameSettings.MasterVolume * 10f));
        sfxVolume.SetValueWithoutNotify(Mathf.RoundToInt(GameSettings.SfxVolume * 10f));
        ambienceVolume.SetValueWithoutNotify(Mathf.RoundToInt(GameSettings.AmbienceVolume * 10f));
        fullscreen.SetValueWithoutNotify(GameSettings.Fullscreen ? 1 : 0);
        root.SetActive(true);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(masterVolume.gameObject);
        }
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        root.SetActive(false);
        closedFrame = Time.frameCount;
        Action callback = onClosed;
        onClosed = null;
        callback?.Invoke();
    }
}
