using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Saves what the main camera sees (world only, no screen-space UI) as a PNG in the project's
/// Screenshots folder (next to Assets, not imported). Works in Edit and Play mode.
/// Menu: Moonpetal > Tools > Capture Main Camera
/// In Play mode, Moonpetal > Tools > Capture Game View saves the whole game screen including the UI
/// (Screenshots/game_view.png).
/// </summary>
public static class CameraCaptureMenu
{
    const int Width = 1280;
    const int Height = 720;

    [MenuItem("Moonpetal/Tools/Capture Main Camera")]
    static void Capture()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[Capture] No camera tagged MainCamera in the open scene.");
            return;
        }

        var target = new RenderTexture(Width, Height, 24);
        RenderTexture previousTarget = cam.targetTexture;
        RenderTexture previousActive = RenderTexture.active;

        cam.targetTexture = target;
        cam.Render();
        RenderTexture.active = target;

        var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
        image.Apply();

        cam.targetTexture = previousTarget;
        RenderTexture.active = previousActive;
        Object.DestroyImmediate(target);

        string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Screenshots");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "main_camera.png");
        File.WriteAllBytes(path, image.EncodeToPNG());
        Object.DestroyImmediate(image);

        Debug.Log($"[Capture] Saved {path}");
    }

    [MenuItem("Moonpetal/Tools/Capture Game View (Play Mode)")]
    static void CaptureGameView()
    {
        string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Screenshots");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "game_view.png");
        ScreenCapture.CaptureScreenshot(path);
        Debug.Log($"[Capture] Game view will be saved to {path} at the end of the frame.");
    }

    [MenuItem("Moonpetal/Tools/Capture Game View (Play Mode)", true)]
    static bool CanCaptureGameView() => Application.isPlaying;
}
