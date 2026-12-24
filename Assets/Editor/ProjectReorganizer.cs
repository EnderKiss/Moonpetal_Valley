using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// One-time tidy-up of the project layout. Moves assets through AssetDatabase so .meta files
/// (and every reference in scenes, prefabs and data) stay intact. Safe to run again: moves that
/// are already done are skipped. Unused folders go to the Recycle Bin, not deleted outright.
/// Menu: Moonpetal > Tools > Reorganize Project
/// </summary>
public static class ProjectReorganizer
{
    static readonly string[] UnusedFolders =
    {
        "Assets/Art/Fonts/Mali",
        "Assets/Welcome",
    };

    static readonly string[] FoldersToRemoveIfEmpty =
    {
        "Assets/Scripts/Data",
        "Assets/Data/Portraits",
    };

    static readonly string[] FoldersToCreate =
    {
        "Assets/Prefabs/UI",
        "Assets/Art/Tiles",
    };

    [MenuItem("Moonpetal/Tools/Reorganize Project")]
    static void Run()
    {
        bool confirmed = EditorUtility.DisplayDialog("Reorganize Project",
            "This will:\n" +
            "• move PlayerController, PlayerAnimator, CameraFollow and PortraitSet into Scripts subfolders\n" +
            "• rename Wen_* portraits to Elowen_* and put them in Art/Portraits/Elowen\n" +
            "• move Wen_Portraits to Data/Characters/Elowen_Portraits\n" +
            "• send the unused Mali font and Welcome folder to the Recycle Bin\n" +
            "• create Prefabs/UI and Art/Tiles\n\n" +
            "Commit to git first. Continue?",
            "Reorganize", "Cancel");
        if (!confirmed)
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        var log = new List<string>();

        foreach ((string from, string to) in BuildMoveList())
            Move(from, to, log);

        foreach (string folder in UnusedFolders)
            Trash(folder, log);

        foreach (string folder in FoldersToRemoveIfEmpty)
            RemoveIfEmpty(folder, log);

        foreach (string folder in FoldersToCreate)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                EnsureFolder(folder);
                log.Add($"created {folder}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[Reorganize] " + (log.Count == 0 ? "Nothing to do." : "\n" + string.Join("\n", log)));
        EditorUtility.DisplayDialog("Reorganize Project",
            log.Count == 0
                ? "Nothing to do: the project already uses the new layout."
                : $"Done: {log.Count} change(s). The Console lists each one.\n\n" +
                  "Next: Moonpetal > Dialogue > Build Dialogue UI In Scene, so the dialogue box becomes a prefab.",
            "OK");
    }

    static List<(string from, string to)> BuildMoveList()
    {
        var moves = new List<(string, string)>
        {
            ("Assets/Scripts/PlayerController.cs", "Assets/Scripts/Player/PlayerController.cs"),
            ("Assets/Scripts/PlayerAnimator.cs", "Assets/Scripts/Player/PlayerAnimator.cs"),
            ("Assets/Scripts/CameraFollow.cs", "Assets/Scripts/Camera/CameraFollow.cs"),
            ("Assets/Scripts/Data/PortraitSet.cs", "Assets/Scripts/Dialogue/PortraitSet.cs"),
            ("Assets/Data/Portraits/Wen_Portraits.asset", "Assets/Data/Characters/Elowen_Portraits.asset"),
        };

        foreach (string expression in Enum.GetNames(typeof(PortraitExpression)))
        {
            moves.Add(($"Assets/Art/Portraits/Wen_{expression}.png",
                       $"Assets/Art/Portraits/Elowen/Elowen_{expression}.png"));
        }

        return moves;
    }

    static void Move(string from, string to, List<string> log)
    {
        if (!Exists(from))
            return; // already moved, or never existed

        if (Exists(to))
        {
            log.Add($"SKIPPED {from}: {to} already exists");
            return;
        }

        EnsureFolder(ParentOf(to));
        string error = AssetDatabase.MoveAsset(from, to);
        log.Add(string.IsNullOrEmpty(error) ? $"moved   {from} -> {to}" : $"FAILED  {from}: {error}");
    }

    static void Trash(string path, List<string> log)
    {
        if (!Exists(path))
            return;

        bool trashed = AssetDatabase.MoveAssetToTrash(path);
        log.Add(trashed ? $"trashed {path}" : $"FAILED  could not move {path} to the Recycle Bin");
    }

    static void RemoveIfEmpty(string folder, List<string> log)
    {
        if (!AssetDatabase.IsValidFolder(folder) || Directory.GetFileSystemEntries(folder).Length > 0)
            return;

        if (AssetDatabase.DeleteAsset(folder))
            log.Add($"removed empty folder {folder}");
    }

    static bool Exists(string path)
    {
        return !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets));
    }

    static string ParentOf(string path) => Path.GetDirectoryName(path).Replace('\\', '/');

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
            return;

        string parent = ParentOf(folder);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
    }
}
