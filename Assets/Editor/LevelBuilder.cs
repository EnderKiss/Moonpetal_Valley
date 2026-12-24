using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Builds a level from a layout file made with the art scripts: tile layers on a Grid (16 px cells),
/// props as sprites (pivot at their feet, drawn front-to-back by height on screen) with small
/// footprint colliders, an invisible wall around the edge, and named markers that the scene
/// builder turns into villagers, pickups, doors and triggers.
/// Layout coordinates are pixels from the map's top-left corner; 32 pixels = 1 unit.
/// </summary>
public static class LevelBuilder
{
    public const float PixelsPerUnit = 32f;
    const float CellSize = 0.5f;

    // ground: optional picture of the whole ground (painted by the art scripts, next to the layout file).
    // When set it is drawn as one sprite under everything and the tile layers only give the colliders.
    // blocks: optional walk-blocking boxes traced from that picture (river, cliff faces), x, y, w, h in pixels.
    [Serializable] class LayoutFile { public string name; public int width, height, tile; public string ground; public int[] blocks; public LayerData[] layers; public PropData[] props; public MarkerData[] markers; }
    [Serializable] class LayerData { public string name; public int order; public string[] tiles; public bool solid; }
    [Serializable] class PropData { public string id, sprite; public int x, y; public float[] col; }
    [Serializable] class MarkerData { public string id; public int x, y, w, h; }

    public class Marker
    {
        public string Id;
        public Vector3 Position;
        public Vector2 Size;
    }

    public class Level
    {
        public readonly Dictionary<string, Marker> Markers = new Dictionary<string, Marker>();
        public readonly Dictionary<string, GameObject> Props = new Dictionary<string, GameObject>();
        public Rect Bounds;
        public Transform Root;

        public Marker M(string id)
        {
            if (!Markers.TryGetValue(id, out Marker marker))
                throw new KeyNotFoundException($"Level marker '{id}' is missing from the layout.");
            return marker;
        }

        public GameObject P(string id)
        {
            if (!Props.TryGetValue(id, out GameObject prop))
                throw new KeyNotFoundException($"Level prop '{id}' is missing from the layout.");
            return prop;
        }
    }

    public static Vector3 World(float pixelX, float pixelY) => new Vector3(pixelX / PixelsPerUnit, -pixelY / PixelsPerUnit, 0f);

    /// <summary>
    /// Builds the level under a new root object. artFolder holds Tiles/ and Props/; layoutFile is
    /// relative to artFolder, or a full "Assets/..." path when the layout lives elsewhere.
    /// A prop picture missing from artFolder is looked up in fallbackArtFolder (if given).
    /// </summary>
    public static Level Build(string artFolder, string layoutFile, string fallbackArtFolder = null)
    {
        string layoutPath = layoutFile.StartsWith("Assets/") ? layoutFile : Path.Combine(artFolder, layoutFile);
        string json = File.ReadAllText(layoutPath);
        var layout = JsonUtility.FromJson<LayoutFile>(json);
        var level = new Level();
        var root = new GameObject(layout.name).transform;
        level.Root = root;

        bool baked = !string.IsNullOrEmpty(layout.ground);
        if (baked)
            BuildBakedGround(layout, Path.GetDirectoryName(layoutPath).Replace('\\', '/') + "/" + layout.ground, root);
        BuildTiles(layout, artFolder + "/Tiles", root, baked);
        BuildBlocks(layout, root);
        BuildProps(layout, artFolder + "/Props", fallbackArtFolder != null && fallbackArtFolder != artFolder ? fallbackArtFolder + "/Props" : null, root, level);

        foreach (MarkerData data in layout.markers)
        {
            var marker = new Marker
            {
                Id = data.id,
                Position = World(data.x, data.y),
                Size = new Vector2(data.w, data.h) / PixelsPerUnit,
            };
            level.Markers[data.id] = marker;
        }

        level.Bounds = new Rect(0f, -layout.height * layout.tile / PixelsPerUnit,
            layout.width * layout.tile / PixelsPerUnit, layout.height * layout.tile / PixelsPerUnit);
        AddEdgeWalls(root, level.Bounds);
        return level;
    }

    /// <summary>The whole ground as one sprite (centre pivot), its top-left corner at the map origin.</summary>
    static void BuildBakedGround(LayoutFile layout, string path, Transform root)
    {
        Sprite sprite = LoadSprite(path);
        if (sprite == null)
        {
            Debug.LogWarning($"[Level] Ground picture missing: {path}");
            return;
        }
        float width = layout.width * layout.tile, height = layout.height * layout.tile;
        GameObject go = SpriteObject("Ground", root, sprite, World(width / 2f, height / 2f), -100);
        go.GetComponent<SpriteRenderer>().spriteSortPoint = SpriteSortPoint.Center;
    }

    /// <summary>Walk-blocking boxes from the layout, merged into one static composite collider.</summary>
    static void BuildBlocks(LayoutFile layout, Transform root)
    {
        if (layout.blocks == null || layout.blocks.Length < 4)
            return;
        var go = new GameObject("Blockers");
        go.transform.SetParent(root, false);
        go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        for (int i = 0; i + 3 < layout.blocks.Length; i += 4)
        {
            float x = layout.blocks[i], y = layout.blocks[i + 1], w = layout.blocks[i + 2], h = layout.blocks[i + 3];
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(w, h) / PixelsPerUnit;
            box.offset = World(x + w / 2f, y + h / 2f);
            box.compositeOperation = Collider2D.CompositeOperation.Merge;
        }
        go.AddComponent<CompositeCollider2D>();
    }

    static void BuildTiles(LayoutFile layout, string tileFolder, Transform root, bool baked)
    {
        var grid = new GameObject("Grid", typeof(Grid));
        grid.transform.SetParent(root, false);
        grid.GetComponent<Grid>().cellSize = new Vector3(CellSize, CellSize, 0f);

        var tileCache = new Dictionary<string, Tile>();
        foreach (LayerData data in layout.layers)
        {
            // With a baked ground picture the layers that only draw are left out; solid ones stay as hidden colliders.
            if (baked && !data.solid)
                continue;
            var go = new GameObject(data.name, typeof(Tilemap), typeof(TilemapRenderer));
            go.transform.SetParent(grid.transform, false);
            var tilemap = go.GetComponent<Tilemap>();
            var tileRenderer = go.GetComponent<TilemapRenderer>();
            tileRenderer.sortingOrder = data.order;
            tileRenderer.enabled = !baked;

            for (int i = 0; i < data.tiles.Length; i++)
            {
                string name = data.tiles[i];
                if (string.IsNullOrEmpty(name))
                    continue;

                if (!tileCache.TryGetValue(name, out Tile tile))
                {
                    tile = GetOrCreateTile(tileFolder, name, data.solid);
                    tileCache[name] = tile;
                }
                if (tile == null)
                    continue;

                int x = i % layout.width;
                int y = i / layout.width;
                tilemap.SetTile(new Vector3Int(x, -y - 1, 0), tile);
            }

            if (data.solid)
            {
                var collider = go.AddComponent<TilemapCollider2D>();
                collider.compositeOperation = Collider2D.CompositeOperation.Merge;
                go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
                go.AddComponent<CompositeCollider2D>();
            }
        }
    }

    static Tile GetOrCreateTile(string folder, string name, bool solid)
    {
        string assetPath = $"{folder}/{name}.asset";
        Sprite sprite = LoadSprite($"{folder}/{name}.png");
        if (sprite == null)
        {
            Debug.LogWarning($"[Level] Tile picture missing: {folder}/{name}.png");
            return null;
        }

        var tile = AssetDatabase.LoadAssetAtPath<Tile>(assetPath);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, assetPath);
        }
        tile.sprite = sprite;
        tile.colliderType = solid ? Tile.ColliderType.Grid : Tile.ColliderType.None;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    static void BuildProps(LayoutFile layout, string propFolder, string fallbackFolder, Transform root, Level level)
    {
        var parent = new GameObject("Props").transform;
        parent.SetParent(root, false);
        var cache = new Dictionary<string, Sprite>();

        foreach (PropData data in layout.props)
        {
            if (!cache.TryGetValue(data.sprite, out Sprite sprite))
            {
                sprite = LoadSprite($"{propFolder}/{data.sprite}.png");
                if (sprite == null && fallbackFolder != null)
                    sprite = LoadSprite($"{fallbackFolder}/{data.sprite}.png");
                cache[data.sprite] = sprite;
                if (sprite == null)
                    Debug.LogWarning($"[Level] Prop picture missing: {propFolder}/{data.sprite}.png");
            }

            GameObject go = SpriteObject(data.id, parent, sprite, World(data.x, data.y), 0);
            // Four numbers per box (w, h, offset x, offset y); a prop such as a gate can have several.
            for (int i = 0; data.col != null && i + 3 < data.col.Length; i += 4)
                AddFootprint(go, data.col[i], data.col[i + 1], data.col[i + 2], data.col[i + 3], false);
            level.Props[data.id] = go;
        }
    }

    /// <summary>A sprite at a position; props sort by their feet (sorting order 0 on the default layer).</summary>
    public static GameObject SpriteObject(string name, Transform parent, Sprite sprite, Vector3 position, int order)
    {
        var go = new GameObject(name, typeof(SpriteRenderer));
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        var renderer = go.GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        // Sort by the feet (the pivot), not the middle of the picture, so tall things overlap correctly.
        renderer.spriteSortPoint = SpriteSortPoint.Pivot;
        return go;
    }

    /// <summary>A box at the feet of a prop: width and height in pixels, offset from the pivot (pixels, y up).</summary>
    public static BoxCollider2D AddFootprint(GameObject go, float width, float height, float offsetX, float offsetY, bool trigger)
    {
        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(width, height) / PixelsPerUnit;
        box.offset = new Vector2(offsetX, offsetY + height / 2f) / PixelsPerUnit;
        box.isTrigger = trigger;
        return box;
    }

    /// <summary>A trigger box centred on a marker (or with the given size in units).</summary>
    public static GameObject TriggerAt(string name, Transform parent, Marker marker, Vector2 fallbackSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = marker.Position;
        var box = go.AddComponent<BoxCollider2D>();
        box.size = marker.Size.sqrMagnitude > 0f ? marker.Size : fallbackSize;
        box.isTrigger = true;
        return go;
    }

    static void AddEdgeWalls(Transform root, Rect bounds)
    {
        var go = new GameObject("EdgeWalls");
        go.transform.SetParent(root, false);
        var edge = go.AddComponent<EdgeCollider2D>();
        edge.points = new[]
        {
            new Vector2(bounds.xMin, bounds.yMin), new Vector2(bounds.xMin, bounds.yMax),
            new Vector2(bounds.xMax, bounds.yMax), new Vector2(bounds.xMax, bounds.yMin),
            new Vector2(bounds.xMin, bounds.yMin),
        };
    }

    public static Sprite LoadSprite(string path)
    {
        if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets)))
            return null;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    /// <summary>Loads the sliced sprites of a sheet by name (e.g. Baker_S_0).</summary>
    public static Dictionary<string, Sprite> LoadSheet(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var sprites = new Dictionary<string, Sprite>();
        foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite)
                sprites[sprite.name] = sprite;
        }
        return sprites;
    }
}
