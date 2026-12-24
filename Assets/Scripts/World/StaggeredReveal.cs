using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows a list of objects one after another, each fading in, when a story flag gets set
/// (e.g. the villagers arriving one by one at the forest's edge). If the flag was already set
/// when the scene loads, everything is simply shown at once.
/// </summary>
public class StaggeredReveal : MonoBehaviour
{
    [SerializeField] string triggerFlag;
    [SerializeField] List<GameObject> targets = new List<GameObject>();
    [SerializeField, Min(0f)] float firstDelay = 0.6f;
    [SerializeField, Min(0.05f)] float interval = 0.9f;
    [SerializeField, Min(0.01f)] float fadeSeconds = 0.5f;

    StoryFlags flags;
    bool revealed;

    void OnEnable()
    {
        flags = GameSession.Current.Flags;
        flags.Changed += OnFlagChanged;
        revealed = flags.Has(triggerFlag);
        foreach (GameObject target in targets)
        {
            if (target != null)
                target.SetActive(revealed);
        }
    }

    void OnDisable()
    {
        if (flags != null)
            flags.Changed -= OnFlagChanged;
        flags = null;
    }

    void OnFlagChanged(string id, bool value)
    {
        if (revealed || id != triggerFlag || !value)
            return;
        revealed = true;
        StartCoroutine(Reveal());
    }

    IEnumerator Reveal()
    {
        yield return new WaitForSeconds(firstDelay);
        foreach (GameObject target in targets)
        {
            if (target == null)
                continue;
            target.SetActive(true);
            StartCoroutine(Fade(target));
            yield return new WaitForSeconds(interval);
        }
    }

    IEnumerator Fade(GameObject target)
    {
        SpriteRenderer[] renderers = target.GetComponentsInChildren<SpriteRenderer>();
        for (float t = 0f; t < fadeSeconds; t += Time.deltaTime)
        {
            SetAlpha(renderers, t / fadeSeconds);
            yield return null;
        }
        SetAlpha(renderers, 1f);
    }

    static void SetAlpha(SpriteRenderer[] renderers, float alpha)
    {
        foreach (SpriteRenderer r in renderers)
        {
            Color c = r.color;
            c.a = alpha;
            r.color = c;
        }
    }
}
