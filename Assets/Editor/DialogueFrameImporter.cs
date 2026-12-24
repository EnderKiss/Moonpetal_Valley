using UnityEditor;
using UnityEngine;

/// <summary>
/// Pixel-art import settings for the dialogue box sprites in ArtFolder: point filtering,
/// no compression, 1 pixel per unit (matches the dialogue canvas), full-rect meshes so the
/// frame can tile, and a 14 px 9-slice border on the frame sprite.
/// </summary>
public class DialogueFrameImporter : AssetPostprocessor
{
    public const string ArtFolder = "Assets/Art/UI/Dialogue";

    const string FrameFileName = "dialog_frame_9slice.png";
    const float FrameBorder = 14f;

    public override uint GetVersion() => 2;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ArtFolder + "/") || !assetPath.EndsWith(".png"))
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
        if (assetPath.EndsWith("/" + FrameFileName))
            importer.spriteBorder = new Vector4(FrameBorder, FrameBorder, FrameBorder, FrameBorder);
    }
}
