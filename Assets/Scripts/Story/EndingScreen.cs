using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// The last screen of the game. Once the "game end" flag is set and the last dialogue has closed,
/// the screen fades to night, shows a few closing lines one after another, then waits for a key
/// (or a while) and returns to the main menu. The game is saved first, so the finished valley
/// can still be visited by continuing.
/// </summary>
public class EndingScreen : MonoBehaviour
{
    [SerializeField] string triggerFlag = "game_end";
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text[] lines;
    [SerializeField] TMP_Text hint;
    [SerializeField] string menuScene = "MainMenu";
    [SerializeField, Min(0.1f)] float fadeSeconds = 2.5f;
    [SerializeField, Min(0.1f)] float lineSeconds = 2.2f;
    [SerializeField, Min(1f)] float autoReturnSeconds = 25f;

    bool started;

    void Awake()
    {
        if (group != null)
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }
        foreach (TMP_Text line in lines)
            line.alpha = 0f;
        if (hint != null)
            hint.alpha = 0f;
    }

    void Update()
    {
        if (started || !GameSession.Current.Flags.Has(triggerFlag))
            return;
        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsRunning)
            return;
        started = true;
        StartCoroutine(Play());
    }

    IEnumerator Play()
    {
        var player = FindAnyObjectByType<PlayerController>();
        if (player != null)
            player.Locked = true;
        SaveSystem.Save(autosave: true);

        group.blocksRaycasts = true;
        for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            group.alpha = t / fadeSeconds;
            yield return null;
        }
        group.alpha = 1f;

        foreach (TMP_Text line in lines)
        {
            yield return Fade(line, 1.2f);
            yield return new WaitForSecondsRealtime(lineSeconds);
        }
        if (hint != null)
            yield return Fade(hint, 0.8f);

        for (float t = 0f; t < autoReturnSeconds; t += Time.unscaledDeltaTime)
        {
            if (AnyKey())
                break;
            yield return null;
        }

        if (player != null)
            player.Locked = false;
        SceneManager.LoadScene(menuScene);
    }

    static IEnumerator Fade(TMP_Text text, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            text.alpha = t / seconds;
            yield return null;
        }
        text.alpha = 1f;
    }

    static bool AnyKey()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            return true;
        if (Gamepad.current != null && (Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.startButton.wasPressedThisFrame))
            return true;
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    }
}
