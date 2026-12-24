using UnityEditor;
using UnityEngine;

/// <summary>
/// Pixel-art import settings for world art under Assets/Art/Environment (tiles, props, decorations):
/// 32 pixels per unit (same as Elowen's sprites, so one tile = one unit), point filtering,
/// no compression and no mipmaps. Each PNG is one sprite with its pivot in the center, except the
/// level props (Valley/Shared/Props, Greenhouse/Props...) which pivot at the bottom centre, where they touch
/// the ground, so the camera can draw them in front of or behind the player by their feet.
/// </summary>
public class EnvironmentArtImporter : AssetPostprocessor
{
    public const string Folder = "Assets/Art/Environment";
    public const float PixelsPerUnit = 32f;

    public override uint GetVersion() => 3;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Folder + "/") || !assetPath.EndsWith(".png"))
            return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        // Full-rect meshes keep tiles edge to edge without hairline gaps.
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        if (assetPath.Contains("/Props/"))
        {
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spritePivot = new Vector2(0.5f, 0f);
        }
        importer.SetTextureSettings(settings);
    }
}
