using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Changes scene with a fade, places the player at a spawn point and autosaves on arrival.
/// Scenes must be listed in Build Settings (menu Moonpetal > Scenes).
/// </summary>
public static class SceneLoader
{
    public static bool IsLoading { get; private set; }

    // Keeps statics clean when "Enter Play Mode Options" skips domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => IsLoading = false;

    /// <param name="sceneName">Scene to load.</param>
    /// <param name="spawnId">Id of the SpawnPoint to place the player at; null keeps the scene's own start.</param>
    /// <param name="autosave">Save the game once the new scene is ready.</param>
    public static void Load(string sceneName, string spawnId, bool autosave = true,
        float fadeOutSeconds = 0.35f, float fadeInSeconds = 0.35f)
    {
        if (IsLoading)
            return;

        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("[Scene] No scene name given.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[Scene] '{sceneName}' is not in Build Settings. Use the menu Moonpetal > Scenes > Add Open Scenes To Build Settings.");
            return;
        }

        ScreenFader.Instance.StartCoroutine(Routine(sceneName, spawnId, autosave, fadeOutSeconds, fadeInSeconds));
    }

    static IEnumerator Routine(string sceneName, string spawnId, bool autosave, float fadeOut, float fadeIn)
    {
        IsLoading = true;

        var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        if (player != null)
            player.Locked = true;

        GameSession.Current.NextSpawnId = spawnId;

        yield return ScreenFader.Instance.FadeTo(1f, fadeOut);

        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
        while (!load.isDone)
            yield return null;

        // Let the new scene run its first frame (SpawnPlacement already moved the player).
        yield return null;
        yield return null;

        if (autosave)
            SaveSystem.Save(autosave: true);

        yield return ScreenFader.Instance.FadeTo(0f, fadeIn);
        IsLoading = false;
    }
}
