using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

/// <summary>
/// Automatically configures and slices Elowen's sprite sheets.
/// Every PNG inside ArtFolder is imported as a pixel-art sprite sheet with
/// 32x32 cells, bottom-center pivot and one row per facing direction.
/// </summary>
public class ElowenSpriteImporter : AssetPostprocessor
{
    public const string ArtFolder = "Assets/Art/Characters/Elowen";
    public const int CellSize = 32;

    // Row order in the sheet, top to bottom.
    public static readonly string[] Directions = { "S", "SE", "E", "NE", "N", "NW", "W", "SW" };

    public override uint GetVersion() => 1;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ArtFolder + "/") || !assetPath.EndsWith(".png"))
            return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = CellSize;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;

        SliceIfNeeded(importer);
    }

    void SliceIfNeeded(TextureImporter importer)
    {
        if (!TryGetTextureSize(importer, out int width, out int height))
        {
            Debug.LogWarning($"[ElowenSpriteImporter] Could not read size of {assetPath}");
            return;
        }

        int columns = width / CellSize;
        int rows = height / CellSize;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();

        // Keep existing slices (and their sprite IDs) so animation clips stay linked.
        if (provider.GetSpriteRects().Length == columns * rows)
            return;

        string baseName = Path.GetFileNameWithoutExtension(assetPath);
        var rects = new List<SpriteRect>();
        for (int row = 0; row < rows; row++)
        {
            string direction = row < Directions.Length ? Directions[row] : "Row" + row;
            for (int col = 0; col < columns; col++)
            {
                rects.Add(new SpriteRect
                {
                    name = $"{baseName}_{direction}_{col}",
                    spriteID = GUID.Generate(),
                    rect = new Rect(col * CellSize, height - (row + 1) * CellSize, CellSize, CellSize),
                    alignment = SpriteAlignment.BottomCenter,
                    pivot = new Vector2(0.5f, 0f)
                });
            }
        }

        provider.SetSpriteRects(rects.ToArray());

        var nameFileIdProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (nameFileIdProvider != null)
        {
            var pairs = new List<SpriteNameFileIdPair>();
            foreach (var rect in rects)
                pairs.Add(new SpriteNameFileIdPair(rect.name, rect.spriteID));
            nameFileIdProvider.SetNameFileIdPairs(pairs);
        }

        provider.Apply();
    }

    bool TryGetTextureSize(TextureImporter importer, out int width, out int height)
    {
        importer.GetSourceTextureWidthAndHeight(out width, out height);
        if (width > 0 && height > 0)
            return true;
        return TryReadPngSize(assetPath, out width, out height);
    }

    // Fallback: read width/height from the PNG IHDR chunk.
    static bool TryReadPngSize(string path, out int width, out int height)
    {
        width = height = 0;
        try
        {
            using var stream = File.OpenRead(path);
            var header = new byte[24];
            if (stream.Read(header, 0, 24) < 24)
                return false;
            width = (header[16] << 24) | (header[17] << 16) | (header[18] << 8) | header[19];
            height = (header[20] << 24) | (header[21] << 16) | (header[22] << 8) | header[23];
            return width > 0 && height > 0;
        }
        catch (IOException)
        {
            return false;
        }
    }
}
