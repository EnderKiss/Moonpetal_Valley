using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The pause menu (Esc / Start): resume, save, options, back to the main menu, quit.
/// Time stops while it is open. Going back to the main menu or quitting saves first.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] Button resumeButton;
    [SerializeField] Button saveButton;
    [SerializeField] Button settingsButton;
    [Tooltip("The panel with the buttons; hidden while the options screen is open.")]
    [SerializeField] GameObject panel;
    [SerializeField] SettingsMenu settings;
    [SerializeField] Button mainMenuButton;
    [SerializeField] Button quitButton;
    [SerializeField] string mainMenuScene = "MainMenu";
    [SerializeField] PlayerController player;
    [SerializeField] PlayerInteractor interactor;

    InputAction toggle;
    float timeScaleBefore = 1f;

    public bool IsOpen => root != null && root.activeSelf;

    void Awake()
    {
        toggle = new InputAction();
        toggle.AddBinding("<Keyboard>/escape");
        toggle.AddBinding("<Gamepad>/start");

        resumeButton.onClick.AddListener(Close);
        saveButton.onClick.AddListener(OnSave);
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettings);
        mainMenuButton.onClick.AddListener(OnMainMenu);
        quitButton.onClick.AddListener(OnQuit);

        if (root != null)
            root.SetActive(false);
    }

    void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerController>();
        if (interactor == null)
            interactor = FindAnyObjectByType<PlayerInteractor>();

        // Without a main menu scene in Build Settings the button would do nothing.
        mainMenuButton.interactable = Application.CanStreamedLevelBeLoaded(mainMenuScene);
    }

    void OnEnable() => toggle.Enable();
    void OnDisable() => toggle.Disable();

    void OnDestroy()
    {
        if (IsOpen)
            Close();
        toggle.Dispose();
    }

    void Update()
    {
        if (!toggle.WasPressedThisFrame())
            return;

        // Esc inside the options screen only closes the options.
        if (settings != null && (settings.IsOpen || settings.ClosedThisFrame))
            return;

        if (IsOpen)
            Close();
        else if (CanOpen())
            Open();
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

        timeScaleBefore = Time.timeScale;
        Time.timeScale = 0f;
        SetPlayerLocked(true);
        root.SetActive(true);
        Select(resumeButton);
    }

    void Close()
    {
        if (!IsOpen)
            return;

        if (settings != null && settings.IsOpen)
            settings.Close();
        if (panel != null)
            panel.SetActive(true);
        root.SetActive(false);
        Time.timeScale = timeScaleBefore;
        SetPlayerLocked(false);
        ModalMenu.Close(this);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    void SetPlayerLocked(bool locked)
    {
        if (player != null)
            player.Locked = locked;
        if (interactor != null)
            interactor.Locked = locked;
    }

    static void Select(Selectable selectable)
    {
        if (EventSystem.current == null || selectable == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }

    void OnSave() => SaveSystem.Save();

    void OnSettings()
    {
        if (settings == null)
            return;

        if (panel != null)
            panel.SetActive(false);
        settings.Open(() =>
        {
            if (panel != null)
                panel.SetActive(true);
            Select(settingsButton);
        });
    }

    void OnMainMenu()
    {
        Close();
        SaveSystem.Save(autosave: true);
        SceneLoader.Load(mainMenuScene, null, autosave: false);
    }

    void OnQuit()
    {
        SaveSystem.Save(autosave: true);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
