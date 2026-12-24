using UnityEngine;

/// <summary>
/// Moves the dialogue "continue" arrow down and back up by whole pixels, so it stays crisp.
/// Uses unscaled time so it keeps moving if the game is paused during dialogue.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class ContinueIndicatorBob : MonoBehaviour
{
    [SerializeField] float offsetPixels = 1f;
    [SerializeField, Min(0.05f)] float interval = 0.4f;

    RectTransform rectTransform;
    Vector2 basePosition;
    float timer;
    bool lowered;

    void Awake()
    {
        rectTransform = (RectTransform)transform;
        basePosition = rectTransform.anchoredPosition;
    }

    void OnEnable()
    {
        timer = 0f;
        lowered = false;
        if (rectTransform != null)
            rectTransform.anchoredPosition = basePosition;
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer < interval)
            return;

        timer -= interval;
        lowered = !lowered;
        rectTransform.anchoredPosition = lowered
            ? basePosition + Vector2.down * offsetPixels
            : basePosition;
    }
}
