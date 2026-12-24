using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows a LetterData on a sheet of paper in the middle of the screen until the player presses
/// the continue button. Other scripts start it with Read(letter) and wait for it to finish.
/// </summary>
public class LetterView : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text greetingText;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] TMP_Text signatureText;
    [SerializeField] Image attachmentImage;
    [SerializeField] TMP_Text attachmentText;
    [SerializeField] GameObject closeHint;
    [Tooltip("The letter stays open at least this long, so a quick double press cannot skip it.")]
    [SerializeField, Min(0f)] float minimumSeconds = 0.8f;
    [SerializeField, Min(0f)] float fadeSeconds = 0.3f;

    [Header("Sounds")]
    [SerializeField] AudioSource soundSource;
    [SerializeField] SoundCue openSound;
    [SerializeField] SoundCue closeSound;

    AdvanceInput advance;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        advance = new AdvanceInput();
        if (root != null)
            root.SetActive(false);
    }

    // Null-safe: a script reload during Play mode re-enables components without running Awake.
    void OnEnable()
    {
        advance ??= new AdvanceInput();
        advance.Enable();
    }

    void OnDisable()
    {
        advance?.Disable();
        ModalMenu.Close(this);
    }

    void OnDestroy() => advance?.Dispose();

    public IEnumerator Read(LetterData letter)
    {
        if (letter == null || root == null || IsOpen)
            yield break;

        IsOpen = true;
        ModalMenu.TryOpen(this);
        Fill(letter);

        closeHint.SetActive(false);
        group.alpha = 0f;
        root.SetActive(true);
        if (openSound != null)
            openSound.Play(soundSource);
        yield return Fade(1f);

        for (float t = 0f; t < minimumSeconds; t += Time.unscaledDeltaTime)
            yield return null;

        closeHint.SetActive(true);
        while (!advance.WasPressedThisFrame)
            yield return null;

        if (closeSound != null)
            closeSound.Play(soundSource);
        yield return Fade(0f);
        root.SetActive(false);
        ModalMenu.Close(this);
        IsOpen = false;
    }

    void Fill(LetterData letter)
    {
        greetingText.text = letter.Greeting;
        bodyText.text = letter.Body;
        signatureText.text = letter.Signature;

        bool hasAttachment = letter.Attachment != null;
        attachmentImage.sprite = letter.Attachment;
        attachmentImage.gameObject.SetActive(hasAttachment);
        attachmentText.text = letter.AttachmentNote;
        attachmentText.gameObject.SetActive(hasAttachment && !string.IsNullOrEmpty(letter.AttachmentNote));
    }

    IEnumerator Fade(float target)
    {
        float start = group.alpha;
        for (float t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(start, target, t / fadeSeconds);
            yield return null;
        }
        group.alpha = target;
    }
}
