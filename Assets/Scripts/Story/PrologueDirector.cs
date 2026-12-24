using System.Collections;
using UnityEngine;

/// <summary>
/// Runs the prologue in Wen's city apartment:
/// opening pictures (rainy city) -> Wen wakes up -> a rustle at the door: a letter slides in under it ->
/// she picks up the letter ->
/// reads grandma's letter and gets the brass key -> packs her backpack -> closing pictures
/// (the last bus to the hills) -> the valley scene loads.
/// The envelope and the backpack call PickUpLetter / PackBackpack through their Interactable events.
/// Continuing a save made after the letter was read skips straight to packing.
/// </summary>
public class PrologueDirector : MonoBehaviour
{
    [Header("Scene objects")]
    [SerializeField] PlayerController player;
    [SerializeField] PlayerInteractor interactor;
    [SerializeField] CutscenePlayer cutscenes;
    [SerializeField] LetterView letterView;
    [SerializeField] Interactable envelope;
    [SerializeField] Interactable backpack;

    [Header("Content")]
    [SerializeField] CutsceneData openingCutscene;
    [SerializeField] CutsceneData closingCutscene;
    [SerializeField] LetterData grandmaLetter;
    [SerializeField] ItemData brassKey;
    [SerializeField] DialogueData wakeUpDialogue;
    [Tooltip("Played right after the letter slides in under the door.")]
    [SerializeField] DialogueData mailArrivedDialogue;
    [SerializeField] DialogueData letterFoundDialogue;
    [SerializeField] DialogueData afterLetterDialogue;
    [SerializeField] DialogueData packingDialogue;

    [Header("Sounds")]
    [SerializeField] AudioSource soundSource;
    [SerializeField] SoundCue packSound;
    [Tooltip("The room's rain; it fades out while the closing pictures play.")]
    [SerializeField] AmbientLoop roomAmbience;

    [Header("Next scene")]
    [Tooltip("Scene loaded after the closing pictures. It must be in Build Settings.")]
    [SerializeField] string nextScene = "SampleScene";
    [Tooltip("SpawnPoint id in the next scene; empty keeps the scene's own start position.")]
    [SerializeField] string nextSpawnId;

    bool busy;

    void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerController>();
        if (interactor == null)
            interactor = FindAnyObjectByType<PlayerInteractor>();

        StoryFlags flags = GameSession.Current.Flags;
        bool letterRead = flags.Has(FlagIds.PrologueLetterRead);

        if (envelope != null)
        {
            envelope.gameObject.SetActive(!letterRead);
            // The letter is not there yet when Wen wakes up; it arrives after the opening.
            MailDelivery mail = envelope.GetComponent<MailDelivery>();
            if (!letterRead && mail != null)
                mail.Hide();
        }
        if (backpack != null)
            backpack.SetCanInteract(letterRead);

        if (!letterRead)
        {
            // Cover the room before the first frame is drawn.
            cutscenes.ShowFirstPicture(openingCutscene);
            StartCoroutine(Opening());
        }
    }

    /// <summary>Called by the envelope's Interactable.</summary>
    public void PickUpLetter()
    {
        if (!busy)
            StartCoroutine(ReadLetter());
    }

    /// <summary>Called by the backpack's Interactable.</summary>
    public void PackBackpack()
    {
        if (!busy)
            StartCoroutine(Departure());
    }

    IEnumerator Opening()
    {
        busy = true;
        SetLocked(true);

        yield return cutscenes.Play(openingCutscene);
        yield return ScreenFader.Instance.FadeTo(0f, 0.8f);
        yield return Talk(wakeUpDialogue);
        SetLocked(true);

        MailDelivery mail = envelope != null ? envelope.GetComponent<MailDelivery>() : null;
        if (mail != null)
            yield return mail.Deliver();
        yield return Talk(mailArrivedDialogue);

        SetLocked(false);
        busy = false;
    }

    IEnumerator ReadLetter()
    {
        busy = true;
        envelope.SetCanInteract(false);
        SetLocked(true);

        yield return Talk(letterFoundDialogue);
        SetLocked(true);
        envelope.gameObject.SetActive(false);

        yield return letterView.Read(grandmaLetter);

        GameSession session = GameSession.Current;
        if (brassKey != null && !session.Inventory.Has(brassKey))
            session.Inventory.Add(brassKey);
        session.Flags.Set(FlagIds.PrologueLetterRead);

        yield return Talk(afterLetterDialogue);

        backpack.SetCanInteract(true);
        SetLocked(false);
        busy = false;
    }

    IEnumerator Departure()
    {
        busy = true;
        backpack.SetCanInteract(false);
        SetLocked(true);

        if (packSound != null)
            packSound.Play(soundSource);
        yield return Talk(packingDialogue);
        SetLocked(true);
        if (roomAmbience != null)
            roomAmbience.FadeTo(0f, 1.5f);
        GameSession.Current.Flags.Set(FlagIds.PrologueDone);

        yield return cutscenes.Play(closingCutscene);

        // The screen is black now; the loader keeps it black while the valley loads.
        SceneLoader.Load(nextScene, string.IsNullOrEmpty(nextSpawnId) ? null : nextSpawnId, autosave: true);
    }

    static IEnumerator Talk(DialogueData dialogue)
    {
        DialogueRunner runner = DialogueRunner.Instance;
        if (runner == null || dialogue == null || !runner.Begin(dialogue))
            yield break;

        while (runner.IsRunning)
            yield return null;
    }

    void SetLocked(bool locked)
    {
        if (player != null)
            player.Locked = locked;
        if (interactor != null)
            interactor.Locked = locked;
    }
}
