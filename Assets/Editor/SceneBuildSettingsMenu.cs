using System.Collections.Generic;
using UnityEditor;
using UnityEngine.SceneManagement;

/// <summary>
/// Scenes must be in Build Settings before SceneLoader can load them.
/// Menu: Moonpetal > Scenes > Add Open Scenes To Build Settings / Add All Scenes From Assets/Scenes
/// </summary>
public static class SceneBuildSettingsMenu
{
    [MenuItem("Moonpetal/Scenes/Add Open Scenes To Build Settings")]
    static void AddOpenScenes()
    {
        var paths = new List<string>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            string path = SceneManager.GetSceneAt(i).path;
            if (!string.IsNullOrEmpty(path))
                paths.Add(path);
        }
        Add(paths);
    }

    [MenuItem("Moonpetal/Scenes/Add All Scenes From Assets\\Scenes")]
    static void AddAllScenes()
    {
        var paths = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }))
            paths.Add(AssetDatabase.GUIDToAssetPath(guid));
        Add(paths);
    }

    static void Add(List<string> paths)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int added = 0;

        foreach (string path in paths)
        {
            if (scenes.Exists(scene => scene.path == path))
                continue;

            scenes.Add(new EditorBuildSettingsScene(path, true));
            added++;
        }

        EditorBuildSettings.scenes = scenes.ToArray();
        UnityEngine.Debug.Log($"[Scenes] Added {added} scene(s) to Build Settings ({scenes.Count} total).");
    }
}
