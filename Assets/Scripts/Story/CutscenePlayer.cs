using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a CutsceneData full screen: shows each picture, types its caption and waits for the
/// continue button. Pictures fade in and out through the ScreenFader. While it plays, the screen
/// belongs to the cutscene (no pause, bag or journal). The scene's director decides when to play.
/// </summary>
public class CutscenePlayer : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] Image picture;
    [Tooltip("Image on top of the picture that plays a page's overlay animation.")]
    [SerializeField] Image overlay;
    [SerializeField] CanvasGroup captionGroup;
    [SerializeField] TMP_Text captionText;
    [SerializeField] GameObject continueMarker;
    [SerializeField, Min(1f)] float charactersPerSecond = 30f;
    [SerializeField, Min(0f)] float pictureFadeSeconds = 0.8f;
    [SerializeField, Min(0f)] float captionFadeSeconds = 0.25f;
    [Tooltip("Plays the pages' looping background sounds.")]
    [SerializeField] AudioSource ambienceSource;
    [SerializeField, Min(0.01f)] float ambienceFadeSeconds = 0.8f;

    AdvanceInput advance;
    System.Collections.Generic.IReadOnlyList<Sprite> overlayFrames;
    float overlayFramesPerSecond;
    float overlayTime;
    float ambienceTarget;

    public bool IsPlaying { get; private set; }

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

    // Unscaled time, so the animation also runs while the game is paused.
    void Update()
    {
        UpdateAmbience();

        if (overlay == null || overlayFrames == null || overlayFrames.Count == 0)
            return;

        overlayTime += Time.unscaledDeltaTime;
        int index = Mathf.FloorToInt(overlayTime * overlayFramesPerSecond) % overlayFrames.Count;
        overlay.sprite = overlayFrames[index];
    }

    /// <summary>
    /// Covers the screen with the cutscene's first picture straight away, without captions.
    /// Call it in Start when a scene opens on a cutscene, so the level never flashes on screen first.
    /// </summary>
    public void ShowFirstPicture(CutsceneData data)
    {
        if (data == null || root == null)
            return;

        CutsceneData.Page first = data.FirstPictured;
        picture.sprite = first != null ? first.Image : null;
        picture.enabled = picture.sprite != null;
        SetOverlay(first);
        SetAmbience(first);
        SetCaptionVisible(false);
        root.SetActive(true);
    }

    /// <summary>Plays every page. Ends with the screen faded to black and the cutscene hidden.</summary>
    public IEnumerator Play(CutsceneData data)
    {
        if (data == null || data.Pages.Count == 0 || root == null)
            yield break;

        IsPlaying = true;
        ModalMenu.TryOpen(this);
        ScreenFader fader = ScreenFader.Instance;

        if (!root.activeSelf)
        {
            yield return fader.FadeTo(1f, pictureFadeSeconds);
            ShowFirstPicture(data);
        }

        // A scene change may still be fading in; let it finish before taking over the fader.
        while (SceneLoader.IsLoading)
            yield return null;

        Sprite shown = picture.sprite;
        yield return fader.FadeTo(0f, pictureFadeSeconds);

        foreach (CutsceneData.Page page in data.Pages)
        {
            if (page.Image != null && page.Image != shown)
            {
                yield return FadeCaption(0f);
                yield return fader.FadeTo(1f, pictureFadeSeconds);
                picture.sprite = page.Image;
                picture.enabled = true;
                SetOverlay(page);
                SetAmbience(page);
                shown = page.Image;
                yield return fader.FadeTo(0f, pictureFadeSeconds);
            }

            yield return ShowCaption(page.Caption);
        }

        yield return FadeCaption(0f);
        ambienceTarget = 0f; // the sound fades out together with the picture
        yield return fader.FadeTo(1f, pictureFadeSeconds);

        root.SetActive(false);
        SetOverlay(null);
        ModalMenu.Close(this);
        IsPlaying = false;
    }

    IEnumerator ShowCaption(string caption)
    {
        if (string.IsNullOrEmpty(caption))
            yield break;

        if (captionGroup.alpha > 0f)
            yield return FadeCaption(0f);

        continueMarker.SetActive(false);
        captionText.text = caption;
        captionText.maxVisibleCharacters = 0;
        captionText.ForceMeshUpdate();
        int total = captionText.textInfo.characterCount;

        yield return FadeCaption(1f);

        float revealed = 0f;
        while (revealed < total)
        {
            yield return null;
            if (advance.WasPressedThisFrame)
                break;

            revealed += charactersPerSecond * Time.unscaledDeltaTime;
            captionText.maxVisibleCharacters = Mathf.FloorToInt(revealed);
        }

        captionText.maxVisibleCharacters = total;
        continueMarker.SetActive(true);

        // Wait one frame so the press that finished the typing does not also skip the caption.
        yield return null;
        while (!advance.WasPressedThisFrame)
            yield return null;

        continueMarker.SetActive(false);
    }

    IEnumerator FadeCaption(float target)
    {
        float start = captionGroup.alpha;
        for (float t = 0f; t < captionFadeSeconds; t += Time.unscaledDeltaTime)
        {
            captionGroup.alpha = Mathf.Lerp(start, target, t / captionFadeSeconds);
            yield return null;
        }
        captionGroup.alpha = target;
    }

    void SetOverlay(CutsceneData.Page page)
    {
        overlayFrames = page != null ? page.OverlayFrames : null;
        overlayFramesPerSecond = page != null ? page.OverlayFramesPerSecond : 0f;
        overlayTime = 0f;

        if (overlay == null)
            return;

        bool hasFrames = overlayFrames != null && overlayFrames.Count > 0;
        overlay.enabled = hasFrames;
        overlay.sprite = hasFrames ? overlayFrames[0] : null;
    }

    // A new picture starts its own sound from silence; the same clip simply carries on.
    void SetAmbience(CutsceneData.Page page)
    {
        if (ambienceSource == null)
            return;

        AudioClip clip = page != null ? page.Ambience : null;
        ambienceTarget = clip != null ? page.AmbienceVolume : 0f;
        if (clip == null || ambienceSource.clip == clip && ambienceSource.isPlaying)
            return;

        ambienceSource.clip = clip;
        ambienceSource.loop = true;
        ambienceSource.volume = 0f;
        ambienceSource.Play();
    }

    void UpdateAmbience()
    {
        if (ambienceSource == null || !ambienceSource.isPlaying)
            return;

        float step = Time.unscaledDeltaTime / ambienceFadeSeconds;
        ambienceSource.volume = Mathf.MoveTowards(ambienceSource.volume, ambienceTarget * GameSettings.AmbienceVolume, step);
        if (ambienceTarget <= 0f && ambienceSource.volume <= 0f)
            ambienceSource.Stop();
    }

    void SetCaptionVisible(bool visible)
    {
        captionGroup.alpha = visible ? 1f : 0f;
        continueMarker.SetActive(false);
        if (!visible)
            captionText.text = string.Empty;
    }
}
