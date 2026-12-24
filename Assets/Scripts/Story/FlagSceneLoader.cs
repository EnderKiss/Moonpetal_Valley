using UnityEngine;

/// <summary>
/// Moves to another scene once a story flag is set and no dialogue is playing
/// (e.g. after the Moonlight Tree revives, on to the festival next spring).
/// It only fires once: it sets its own "done" flag before loading.
/// </summary>
public class FlagSceneLoader : MonoBehaviour
{
    [SerializeField] string triggerFlag;
    [Tooltip("Set right before loading, so this only happens once.")]
    [SerializeField] string doneFlag;
    [SerializeField] string targetScene;
    [SerializeField] string targetSpawnId;
    [Tooltip("Seconds to wait after the dialogue ends before the fade starts.")]
    [SerializeField, Min(0f)] float delay = 1.5f;
    [SerializeField, Min(0.05f)] float fadeOutSeconds = 2f;

    float readySince = -1f;

    void Update()
    {
        StoryFlags flags = GameSession.Current.Flags;
        bool dialogue = DialogueRunner.Instance != null && DialogueRunner.Instance.IsRunning;
        if (!flags.Has(triggerFlag) || flags.Has(doneFlag) || dialogue || SceneLoader.IsLoading)
        {
            readySince = -1f;
            return;
        }

        if (readySince < 0f)
            readySince = Time.time;
        if (Time.time - readySince < delay)
            return;

        flags.Set(doneFlag);
        SceneLoader.Load(targetScene, targetSpawnId, true, fadeOutSeconds, 1f);
    }
}
