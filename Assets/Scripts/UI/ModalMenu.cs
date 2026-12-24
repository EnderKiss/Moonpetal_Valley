using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Keeps track of which full-screen menu (journal, inventory, pause) is open, so only one can be
/// open at a time, and so the key press that closes one menu does not open another in the same frame
/// (Esc closes the journal and also opens the pause menu, for example).
/// </summary>
public static class ModalMenu
{
    static int lastChangeFrame = -1;

    /// <summary>The menu that is open right now, or null.</summary>
    public static object Current { get; private set; }

    public static bool IsOpen => Current != null;

    /// <summary>True if a menu opened or closed during this frame.</summary>
    public static bool ChangedThisFrame => Time.frameCount == lastChangeFrame;

    /// <summary>Claims the screen for a menu. Returns false if another menu has it or one just changed.</summary>
    public static bool TryOpen(object owner)
    {
        if (owner == null || ChangedThisFrame || (Current != null && Current != owner))
            return false;

        Current = owner;
        lastChangeFrame = Time.frameCount;
        return true;
    }

    /// <summary>Releases the screen. Does nothing if another menu owns it.</summary>
    public static void Close(object owner)
    {
        if (owner == null || Current != owner)
            return;

        Current = null;
        lastChangeFrame = Time.frameCount;
    }

    // Keeps statics clean when "Enter Play Mode Options" skips domain reload,
    // and frees the screen when a scene change destroys the menu that had it.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Current = null;
        lastChangeFrame = -1;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single)
            Current = null;
    }
}
