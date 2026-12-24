using UnityEditor;
using UnityEngine;

/// <summary>
/// Applies dialogue-portrait import settings to every PNG inside PortraitFolder:
/// single sprite, smooth (bilinear) filtering, no mipmaps, bottom-center pivot.
/// </summary>
public class PortraitImporter : AssetPostprocessor
{
    public const string PortraitFolder = "Assets/Art/Portraits";

    public override uint GetVersion() => 1;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(PortraitFolder + "/") || !assetPath.EndsWith(".png"))
            return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.filterMode = FilterMode.Bilinear;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.maxTextureSize = 1024;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
    }
}
