using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The title screen: start a new game, continue from the save file, options, or quit.
/// "Continue" is greyed out when there is no save yet.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button newGameButton;
    [SerializeField] Button continueButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Button quitButton;
    [SerializeField] SettingsMenu settings;
    [Tooltip("Title and menu entries; hidden while the options screen is open.")]
    [SerializeField] GameObject menuGroup;
    [Tooltip("Scene where a new game begins. It must be in Build Settings.")]
    [SerializeField] string firstScene = "SampleScene";

    void Awake()
    {
        newGameButton.onClick.AddListener(NewGame);
        continueButton.onClick.AddListener(Continue);
        quitButton.onClick.AddListener(Quit);
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
    }

    void Start()
    {
        // The pause menu stops time; make sure it runs again on the title screen.
        Time.timeScale = 1f;

        continueButton.interactable = SaveSystem.HasSave();
        Select(continueButton.interactable ? continueButton : newGameButton);
    }

    void NewGame()
    {
        if (SceneLoader.IsLoading)
            return;

        // Forget anything left over from a game played earlier in this session.
        GameSession session = GameSession.Current;
        session.Flags.Load(null);
        session.Inventory.Load(null);
        session.NextSpawnId = null;
        session.PendingPlayerPosition = null;

        SceneLoader.Load(firstScene, null, autosave: false);
    }

    void Continue()
    {
        if (SceneLoader.IsLoading)
            return;

        if (!SaveSystem.Load())
            continueButton.interactable = false;
    }

    void OpenSettings()
    {
        if (settings == null)
            return;

        if (menuGroup != null)
            menuGroup.SetActive(false);
        settings.Open(() =>
        {
            if (menuGroup != null)
                menuGroup.SetActive(true);
            Select(settingsButton);
        });
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    static void Select(Selectable selectable)
    {
        if (EventSystem.current == null || selectable == null)
            return;

        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}
