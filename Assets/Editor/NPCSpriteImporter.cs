using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

/// <summary>
/// Import settings for villager sheets in Assets/Art/Characters/NPC: 32x32 cells, 32 pixels per unit
/// (same as Elowen), point filtering, bottom-centre pivot. Rows from the top are South, North and
/// East; two idle frames per row. Sprites are named Name_S_0, Name_S_1, Name_N_0 ... Name_E_1.
/// </summary>
public class NPCSpriteImporter : AssetPostprocessor
{
    public const string Folder = "Assets/Art/Characters/NPC";
    const int Cell = 32;
    static readonly string[] Rows = { "S", "N", "E" };

    public override uint GetVersion() => 1;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Folder + "/") || !assetPath.EndsWith(".png"))
            return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = Cell;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        if (provider.GetSpriteRects().Length == Rows.Length * 2)
            return;

        string baseName = Path.GetFileNameWithoutExtension(assetPath);
        int height = Cell * Rows.Length;
        var rects = new List<SpriteRect>();
        for (int row = 0; row < Rows.Length; row++)
        {
            for (int column = 0; column < 2; column++)
            {
                rects.Add(new SpriteRect
                {
                    name = $"{baseName}_{Rows[row]}_{column}",
                    spriteID = GUID.Generate(),
                    rect = new Rect(column * Cell, height - (row + 1) * Cell, Cell, Cell),
                    alignment = SpriteAlignment.BottomCenter,
                    pivot = new Vector2(0.5f, 0f),
                });
            }
        }
        provider.SetSpriteRects(rects.ToArray());

        var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (names != null)
        {
            var pairs = new List<SpriteNameFileIdPair>();
            foreach (SpriteRect rect in rects)
                pairs.Add(new SpriteNameFileIdPair(rect.name, rect.spriteID));
            names.SetNameFileIdPairs(pairs);
        }
        provider.Apply();
    }
}
