using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A full-screen black overlay used to fade between scenes. It survives scene changes and is
/// created automatically the first time something asks for ScreenFader.Instance, so no scene
/// needs to contain it. It also acts as the host for coroutines that must outlive a scene.
/// </summary>
public class ScreenFader : MonoBehaviour
{
    static ScreenFader instance;

    CanvasGroup group;

    public static ScreenFader Instance
    {
        get
        {
            if (instance == null)
                instance = Create();
            return instance;
        }
    }

    // Keeps statics clean when "Enter Play Mode Options" skips domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => instance = null;

    static ScreenFader Create()
    {
        var root = new GameObject("ScreenFader", typeof(Canvas), typeof(CanvasGroup));
        DontDestroyOnLoad(root);

        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        var blackObject = new GameObject("Black", typeof(RectTransform), typeof(Image));
        blackObject.transform.SetParent(root.transform, false);
        var rect = (RectTransform)blackObject.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = blackObject.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = false;

        var fader = root.AddComponent<ScreenFader>();
        fader.group = root.GetComponent<CanvasGroup>();
        fader.group.alpha = 0f;
        fader.group.blocksRaycasts = false;
        fader.group.interactable = false;
        return fader;
    }

    /// <summary>Fades the black overlay to the target alpha (1 = fully black, 0 = clear).</summary>
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float start = group.alpha;
        if (duration <= 0f)
        {
            group.alpha = targetAlpha;
            yield break;
        }

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(start, targetAlpha, elapsed / duration);
            yield return null;
        }

        group.alpha = targetAlpha;
    }
}
