using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Creates (once) the TextMeshPro font assets for the dialogue box from the Be Vietnam Pro font files
/// and fills them with every Vietnamese character, so no glyph is missing on the first line.
/// The assets are dynamic: any character not added up front is still rendered at runtime.
/// Menu: Moonpetal > Dialogue > Create Dialogue Font Assets
/// </summary>
public static class DialogueFontAssets
{
    public const string FontFolder = "Assets/Art/Fonts/BeVietnamPro";
    public const string BodyFontFile = FontFolder + "/BeVietnamPro-Medium.ttf";
    public const string NameFontFile = FontFolder + "/BeVietnamPro-Bold.ttf";

    const string CharsetFile = "Assets/Art/Fonts/vietnamese_charset.txt";
    const int SamplingPointSize = 48;
    const int AtlasPadding = 5;
    const int AtlasSize = 1024;

    /// <summary>Font asset for the dialogue text, or null if the font file is missing.</summary>
    public static TMP_FontAsset Body => GetOrCreate(BodyFontFile);

    /// <summary>Font asset for the speaker name, or null if the font file is missing.</summary>
    public static TMP_FontAsset Name => GetOrCreate(NameFontFile);

    [MenuItem("Moonpetal/Dialogue/Create Dialogue Font Assets")]
    static void CreateFromMenu()
    {
        TMP_FontAsset body = Body;
        TMP_FontAsset name = Name;
        if (body != null && name != null)
        {
            EditorGUIUtility.PingObject(body);
            Debug.Log($"[Dialogue] Font assets ready in {FontFolder}.");
        }
    }

    static TMP_FontAsset GetOrCreate(string fontPath)
    {
        string assetPath = Path.ChangeExtension(fontPath, null) + " SDF.asset";
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (existing != null)
            return existing;

        var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null)
        {
            Debug.LogError($"[Dialogue] Font file not found: {fontPath}");
            return null;
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            font, SamplingPointSize, AtlasPadding, GlyphRenderMode.SDFAA,
            AtlasSize, AtlasSize, AtlasPopulationMode.Dynamic);
        if (fontAsset == null)
        {
            Debug.LogError($"[Dialogue] Could not create a font asset from {fontPath}");
            return null;
        }

        fontAsset.name = Path.GetFileNameWithoutExtension(assetPath);
        AssetDatabase.CreateAsset(fontAsset, assetPath);

        fontAsset.material.name = fontAsset.name + " Material";
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);

        var charset = AssetDatabase.LoadAssetAtPath<TextAsset>(CharsetFile);
        if (charset != null && !fontAsset.TryAddCharacters(charset.text, out string missing))
            Debug.LogWarning($"[Dialogue] {fontAsset.name} is missing these characters: {missing}");

        // Save every atlas page into the asset (adding characters can create a second page).
        for (int i = 0; i < fontAsset.atlasTextures.Length; i++)
        {
            Texture2D atlas = fontAsset.atlasTextures[i];
            if (atlas == null || AssetDatabase.Contains(atlas))
                continue;

            atlas.name = $"{fontAsset.name} Atlas {i}";
            AssetDatabase.AddObjectToAsset(atlas, fontAsset);
        }

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(assetPath);
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
    }
}
