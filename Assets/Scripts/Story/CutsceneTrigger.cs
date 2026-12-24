using System.Collections;
using UnityEngine;

/// <summary>
/// Put on an object with a Collider2D (a window, a painting, a photo): interacting with it plays a
/// short cutscene, then fades back to the scene. The player cannot move while it plays.
/// An alternate cutscene can replace it once a story flag is set (for example after reading a letter).
/// </summary>
public class CutsceneTrigger : MonoBehaviour, IInteractable
{
    [SerializeField] string prompt = "Xem";
    [SerializeField] CutscenePlayer cutscenePlayer;
    [SerializeField] CutsceneData cutscene;
    [Tooltip("When this story flag is set, the alternate cutscene plays instead. Leave empty to always play the first one.")]
    [SerializeField] string alternateFlag;
    [SerializeField] CutsceneData alternateCutscene;
    [SerializeField, Min(0f)] float fadeInSeconds = 0.6f;

    bool playing;

    public string Prompt => prompt;

    public bool CanInteract => !playing && cutscenePlayer != null && Pick() != null;

    public void Interact(GameObject interactor)
    {
        if (CanInteract)
            StartCoroutine(Run(interactor));
    }

    CutsceneData Pick()
    {
        bool useAlternate = alternateCutscene != null && !string.IsNullOrEmpty(alternateFlag)
                            && GameSession.Current.Flags.Has(alternateFlag);
        return useAlternate ? alternateCutscene : cutscene;
    }

    IEnumerator Run(GameObject interactor)
    {
        playing = true;
        var controller = interactor != null ? interactor.GetComponent<PlayerController>() : null;
        var playerInteractor = interactor != null ? interactor.GetComponent<PlayerInteractor>() : null;
        SetLocked(controller, playerInteractor, true);

        yield return cutscenePlayer.Play(Pick());
        yield return ScreenFader.Instance.FadeTo(0f, fadeInSeconds);

        SetLocked(controller, playerInteractor, false);
        playing = false;
    }

    static void SetLocked(PlayerController controller, PlayerInteractor interactor, bool locked)
    {
        if (controller != null)
            controller.Locked = locked;
        if (interactor != null)
            interactor.Locked = locked;
    }
}
