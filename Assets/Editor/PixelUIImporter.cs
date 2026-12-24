using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Pixel-art import settings for the shared UI kit, the menu art, the story pictures and the item icons:
/// point filtering, no compression, 1 pixel per unit (matches the 320x180 UI canvases),
/// full-rect meshes so frames can tile, and the 9-slice borders listed below.
/// </summary>
public class PixelUIImporter : AssetPostprocessor
{
    public const string CommonFolder = "Assets/Art/UI/Common";
    public const string MenuFolder = "Assets/Art/UI/Menu";
    public const string ItemFolder = "Assets/Art/Items";
    public const string StoryFolder = "Assets/Art/UI/Story";

    static readonly string[] Folders = { CommonFolder, MenuFolder, ItemFolder, StoryFolder };

    // 9-slice borders per file name, in Unity's order: left, bottom, right, top.
    static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
    {
        { "ui_panel_9slice", new Vector4(10f, 10f, 10f, 10f) },
        { "ui_button_normal", new Vector4(5f, 5f, 5f, 5f) },
        { "ui_button_selected", new Vector4(5f, 5f, 5f, 5f) },
        { "ui_button_pressed", new Vector4(5f, 5f, 5f, 5f) },
        { "ui_button_disabled", new Vector4(5f, 5f, 5f, 5f) },
        { "ui_key_9slice", new Vector4(3f, 4f, 3f, 3f) },
        { "ui_slot", new Vector4(4f, 4f, 4f, 4f) },
        { "ui_card_9slice", new Vector4(4f, 4f, 4f, 4f) },
        { "ui_tag_9slice", new Vector4(4f, 4f, 4f, 4f) },
        { "ui_ribbon_9slice", new Vector4(10f, 4f, 10f, 4f) },
        { "ui_book_9slice", new Vector4(6f, 6f, 6f, 6f) },
    };

    public override uint GetVersion() => 2;

    void OnPreprocessTexture()
    {
        if (!assetPath.EndsWith(".png") || !IsInFolders(assetPath))
            return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 1;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);

        // Border order is left, bottom, right, top.
        string fileName = Path.GetFileNameWithoutExtension(assetPath);
        if (Borders.TryGetValue(fileName, out Vector4 border))
            importer.spriteBorder = border;
    }

    static bool IsInFolders(string path)
    {
        foreach (string folder in Folders)
        {
            if (path.StartsWith(folder + "/"))
                return true;
        }
        return false;
    }
}
