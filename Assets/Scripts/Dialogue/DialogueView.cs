using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The dialogue box on screen: name, portrait, text and a "continue" marker.
/// It only displays what it is told to; DialogueRunner decides what and when.
/// While the text types out, a soft blip plays every few letters (the speaker's "voice").
/// </summary>
public class DialogueView : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] TMP_Text nameText;
    [Tooltip("Optional plate (ribbon) behind the name. It hides with the name and moves left with it when there is no portrait.")]
    [SerializeField] RectTransform namePlate;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] Image portraitImage;
    [SerializeField] GameObject continueIndicator;
    [Tooltip("Left edge of the name and text when the speaker has no portrait.")]
    [SerializeField] float textLeftWithoutPortrait = 22f;
    [Tooltip("Colour of the answer the cursor is on.")]
    [SerializeField] Color choiceHighlight = new Color(0.72f, 0.33f, 0.16f);

    [Header("Typing sound")]
    [SerializeField] AudioSource voiceSource;
    [SerializeField] SoundCue typingBlip;
    [Tooltip("A blip plays once every this many letters.")]
    [SerializeField, Min(1)] int lettersPerBlip = 3;

    RectTransform nameRect;
    RectTransform bodyRect;
    Vector2 namePosition;
    Vector2 nameSize;
    Vector2 bodyPosition;
    Vector2 bodySize;
    Vector2 platePosition;
    int shownCharacters;
    int lettersSinceBlip;

    void Awake()
    {
        nameRect = nameText.rectTransform;
        bodyRect = bodyText.rectTransform;
        namePosition = nameRect.anchoredPosition;
        nameSize = nameRect.sizeDelta;
        bodyPosition = bodyRect.anchoredPosition;
        bodySize = bodyRect.sizeDelta;
        if (namePlate != null)
            platePosition = namePlate.anchoredPosition;
        Hide();
    }

    public void Show()
    {
        if (root != null)
            root.SetActive(true);
    }

    public void Hide()
    {
        if (root != null)
            root.SetActive(false);
    }

    /// <summary>Sets the name, portrait and text. Returns how many characters the text has (tags not counted).</summary>
    public int SetLine(string speakerName, Sprite portrait, string text)
    {
        nameText.text = speakerName ?? string.Empty;
        bool hasName = !string.IsNullOrEmpty(speakerName);
        nameText.gameObject.SetActive(hasName);
        if (namePlate != null)
            namePlate.gameObject.SetActive(hasName);

        portraitImage.sprite = portrait;
        portraitImage.enabled = portrait != null;
        UseFullWidth(portrait == null);

        bodyText.maxVisibleCharacters = int.MaxValue;
        bodyText.text = text ?? string.Empty;
        bodyText.ForceMeshUpdate();
        shownCharacters = 0;
        lettersSinceBlip = lettersPerBlip; // the first letter of a line always blips
        return bodyText.textInfo.characterCount;
    }

    // Without a portrait the text moves left into the empty space and gets wider.
    void UseFullWidth(bool fullWidth)
    {
        if (namePlate != null)
        {
            // The name sits inside the plate, so only the plate moves.
            float plateShift = fullWidth ? Mathf.Max(0f, platePosition.x - textLeftWithoutPortrait) : 0f;
            namePlate.anchoredPosition = platePosition - new Vector2(plateShift, 0f);
        }
        else
        {
            float nameShift = fullWidth ? Mathf.Max(0f, namePosition.x - textLeftWithoutPortrait) : 0f;
            nameRect.anchoredPosition = namePosition - new Vector2(nameShift, 0f);
            nameRect.sizeDelta = nameSize + new Vector2(nameShift, 0f);
        }

        float shift = fullWidth ? Mathf.Max(0f, bodyPosition.x - textLeftWithoutPortrait) : 0f;
        bodyRect.anchoredPosition = bodyPosition - new Vector2(shift, 0f);
        bodyRect.sizeDelta = bodySize + new Vector2(shift, 0f);
    }

    public void SetVisibleCharacters(int count)
    {
        bodyText.maxVisibleCharacters = count;

        // Typing one or two letters per frame blips; showing the whole line at once (skip) stays quiet.
        int added = count - shownCharacters;
        if (added > 0 && added <= 3)
        {
            for (int i = shownCharacters; i < count; i++)
            {
                if (!IsLetter(i))
                    continue;
                lettersSinceBlip++;
                if (lettersSinceBlip >= lettersPerBlip)
                {
                    lettersSinceBlip = 0;
                    if (typingBlip != null)
                        typingBlip.Play(voiceSource);
                }
            }
        }
        shownCharacters = Mathf.Max(shownCharacters, count);
    }

    bool IsLetter(int index)
    {
        TMP_TextInfo info = bodyText.textInfo;
        return index >= 0 && index < info.characterCount && char.IsLetterOrDigit(info.characterInfo[index].character);
    }

    /// <summary>
    /// Shows the answers the player can pick, one per line, all at once (no typing). The selected one
    /// has a marker and the highlight colour; the others keep an invisible marker so they stay aligned.
    /// </summary>
    public void SetChoices(string chooserName, Sprite portrait, IReadOnlyList<string> labels, int selected)
    {
        var text = new StringBuilder();
        string highlight = ColorUtility.ToHtmlStringRGB(choiceHighlight);
        for (int i = 0; i < labels.Count; i++)
        {
            if (i > 0)
                text.Append('\n');
            if (i == selected)
                text.Append("<color=#").Append(highlight).Append(">> ").Append(labels[i]).Append("</color>");
            else
                text.Append("<color=#00000000>> </color>").Append(labels[i]);
        }

        SetLine(chooserName, portrait, text.ToString());
        shownCharacters = int.MaxValue; // nothing left to type, so no blips
    }

    public void SetContinueVisible(bool visible) => continueIndicator.SetActive(visible);
}
