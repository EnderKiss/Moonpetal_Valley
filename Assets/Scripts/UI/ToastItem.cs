using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One notice in the toast feed: fades in, stays a moment, fades out and removes itself.
/// Uses unscaled time so it keeps working while the game is paused.
/// </summary>
public class ToastItem : MonoBehaviour
{
    const float FadeInSeconds = 0.15f;
    const float FadeOutSeconds = 0.4f;

    [SerializeField] CanvasGroup group;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text label;
    [Tooltip("Shown when a notice has no icon of its own (quests, saving).")]
    [SerializeField] Sprite fallbackIcon;

    bool finished;

    /// <summary>Raised once, just before the toast removes itself.</summary>
    public event Action<ToastItem> Finished;

    public void Play(string text, Sprite sprite, float holdSeconds)
    {
        label.text = text;
        icon.sprite = sprite != null ? sprite : fallbackIcon;
        icon.gameObject.SetActive(icon.sprite != null);
        StartCoroutine(Run(holdSeconds));
    }

    /// <summary>Removes the toast right away (used when too many are on screen).</summary>
    public void Dismiss()
    {
        StopAllCoroutines();
        Finish();
    }

    IEnumerator Run(float holdSeconds)
    {
        yield return Fade(0f, 1f, FadeInSeconds);

        for (float t = 0f; t < holdSeconds; t += Time.unscaledDeltaTime)
            yield return null;

        yield return Fade(1f, 0f, FadeOutSeconds);
        Finish();
    }

    IEnumerator Fade(float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }

        group.alpha = to;
    }

    void Finish()
    {
        if (finished)
            return;

        finished = true;
        Finished?.Invoke(this);
        Destroy(gameObject);
    }
}
