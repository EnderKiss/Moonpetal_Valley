#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Testing aid: F5 saves, F9 loads. Exists only in the editor and development builds,
/// and creates itself, so no scene needs to contain it.
/// </summary>
public class SaveHotkeys : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (FindAnyObjectByType<SaveHotkeys>() != null)
            return;

        var host = new GameObject("SaveHotkeys");
        host.AddComponent<SaveHotkeys>();
        DontDestroyOnLoad(host);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.f5Key.wasPressedThisFrame)
            SaveSystem.Save();

        if (keyboard.f9Key.wasPressedThisFrame && !SaveSystem.Load())
            Debug.Log("[Save] No save to load.");
    }
}
#endif
