using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Writes a temporary layout for a valley frame so the six frames can be walked before their real
/// art exists: grass, dirt roads from every exit to the middle, a ring of trees, and the exit markers.
/// Uses the dry tiles and trees from Valley/Shared. The real layouts (valley_*_map.py in Tools/ArtScripts) replace these
/// files; the builder only writes one when the file is missing, or when asked from the menu.
/// </summary>
public static class ValleyTempLayout
{
    const int Tile = 16;
    static readonly string[] TreeSprites = { "tree_oak_dry_0", "tree_oak_dry_1", "tree_oak_dry_2", "tree_pine_dry_0", "tree_pine_dry_1" };

    // Same field names as LevelBuilder's layout format.
    [Serializable] class LayoutFile { public string name; public int width, height, tile; public LayerData[] layers; public PropData[] props; public MarkerData[] markers; }
    [Serializable] class LayerData { public string name; public int order; public string[] tiles; public bool solid; }
    [Serializable] class PropData { public string id, sprite; public int x, y; public float[] col; }
    [Serializable] class MarkerData { public string id; public int x, y, w, h; }

    public static void Write(ValleyArea area, string path)
    {
        int w = area.Width, h = area.Height;
        var dirt = new bool[h + 1, w + 1];   // corner grid, as in the art scripts
        int cx = w / 2, cy = h / 2;
        var markers = new List<MarkerData>();

        foreach (ValleyArea.Exit exit in area.Exits)
        {
            (int ex, int ey) = ExitTile(area, exit);
            // A 3-corner-wide road from the exit to the middle: first along the exit's axis, then across.
            if (exit.Side == ValleyArea.Side.Left || exit.Side == ValleyArea.Side.Right)
            {
                Road(dirt, Math.Min(ex, cx), ey - 1, Math.Max(ex, cx), ey + 1);
                Road(dirt, cx - 1, Math.Min(ey, cy), cx + 1, Math.Max(ey, cy));
            }
            else
            {
                Road(dirt, ex - 1, Math.Min(ey, cy), ex + 1, Math.Max(ey, cy));
                Road(dirt, Math.Min(ex, cx), cy - 1, Math.Max(ex, cx), cy + 1);
            }
            AddExitMarkers(markers, area, exit);
        }

        var ground = new string[w * h];
        var path2 = new string[w * h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int hash = Hash(x, y) % 10;
                ground[y * w + x] = $"tile_grass_dry_{new[] { 0, 0, 0, 1, 1, 2, 2, 0, 3, 1 }[hash]}";
                int code = (dirt[y, x] ? 1 : 0) | (dirt[y, x + 1] ? 2 : 0) | (dirt[y + 1, x] ? 4 : 0) | (dirt[y + 1, x + 1] ? 8 : 0);
                path2[y * w + x] = code != 0 ? $"tile_road_dry_{code}" : "";
            }
        }

        var props = new List<PropData>();
        int seed = 17;
        foreach (char ch in area.Id)
            seed = seed * 31 + ch;   // stable across runs, unlike string.GetHashCode
        var random = new System.Random(seed & 0x7fffffff);
        int n = 0;
        void Tree(int px, int py)
        {
            if (NearRoad(dirt, px, py) || NearInsideExit(area, px, py))
                return;
            props.Add(new PropData { id = $"Tree{n++}", sprite = TreeSprites[random.Next(TreeSprites.Length)], x = px, y = py, col = new float[] { 10, 6, 0, 2 } });
        }
        int width = w * Tile, height = h * Tile;
        for (int x = 12; x < width - 8; x += 28)
        {
            Tree(x + random.Next(-5, 6), 30 + random.Next(-3, 4));
            Tree(x + random.Next(-5, 6), height - 4 + random.Next(-3, 1));
        }
        for (int y = 58; y < height - 20; y += 28)
        {
            Tree(10 + random.Next(-3, 4), y + random.Next(-5, 6));
            Tree(width - 10 + random.Next(-3, 4), y + random.Next(-5, 6));
        }

        var layout = new LayoutFile
        {
            name = area.SceneName,
            width = w,
            height = h,
            tile = Tile,
            layers = new[]
            {
                new LayerData { name = "Ground", order = -100, tiles = ground },
                new LayerData { name = "Path", order = -99, tiles = path2 },
            },
            props = props.ToArray(),
            markers = markers.ToArray(),
        };
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, JsonUtility.ToJson(layout));
    }

    /// <summary>The road corner where an exit meets the map.</summary>
    static (int, int) ExitTile(ValleyArea area, ValleyArea.Exit exit)
    {
        switch (exit.Side)
        {
            case ValleyArea.Side.Top: return (exit.At, 0);
            case ValleyArea.Side.Bottom: return (exit.At, area.Height);
            case ValleyArea.Side.Left: return (0, exit.At);
            case ValleyArea.Side.Right: return (area.Width, exit.At);
            default: return (exit.At, exit.AtY);
        }
    }

    static void AddExitMarkers(List<MarkerData> markers, ValleyArea area, ValleyArea.Exit exit)
    {
        int width = area.Width * Tile, height = area.Height * Tile;
        int a = exit.At * Tile;
        const int Band = 16, Wide = 48, Inward = 56;
        MarkerData trigger, spawn;
        switch (exit.Side)
        {
            case ValleyArea.Side.Top:
                trigger = new MarkerData { x = a, y = Band / 2, w = Wide, h = Band };
                spawn = new MarkerData { x = a, y = Inward };
                break;
            case ValleyArea.Side.Bottom:
                trigger = new MarkerData { x = a, y = height - Band / 2, w = Wide, h = Band };
                spawn = new MarkerData { x = a, y = height - Inward };
                break;
            case ValleyArea.Side.Left:
                trigger = new MarkerData { x = Band / 2, y = a, w = Band, h = Wide };
                spawn = new MarkerData { x = Inward, y = a };
                break;
            case ValleyArea.Side.Right:
                trigger = new MarkerData { x = width - Band / 2, y = a, w = Band, h = Wide };
                spawn = new MarkerData { x = width - Inward, y = a };
                break;
            default:
                int b = exit.AtY * Tile;
                trigger = new MarkerData { x = a, y = b, w = 24, h = 12 };
                spawn = new MarkerData { x = a, y = b + 28 };
                break;
        }
        trigger.id = "exit_" + exit.Target;
        spawn.id = "from_" + exit.Target;
        markers.Add(trigger);
        markers.Add(spawn);
    }

    static void Road(bool[,] dirt, int x0, int y0, int x1, int y1)
    {
        for (int y = Math.Max(0, y0); y <= Math.Min(dirt.GetLength(0) - 1, y1); y++)
            for (int x = Math.Max(0, x0); x <= Math.Min(dirt.GetLength(1) - 1, x1); x++)
                dirt[y, x] = true;
    }

    static bool NearRoad(bool[,] dirt, int px, int py)
    {
        int tx = px / Tile, ty = py / Tile;
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
            {
                int y = Mathf.Clamp(ty + dy, 0, dirt.GetLength(0) - 1);
                int x = Mathf.Clamp(tx + dx, 0, dirt.GetLength(1) - 1);
                if (dirt[y, x])
                    return true;
            }
        return false;
    }

    /// <summary>Keeps the space for a building above an inside door clear.</summary>
    static bool NearInsideExit(ValleyArea area, int px, int py)
    {
        foreach (ValleyArea.Exit exit in area.Exits)
        {
            if (exit.Side != ValleyArea.Side.Inside)
                continue;
            int dx = px - exit.At * Tile, dy = exit.AtY * Tile - py;
            if (Math.Abs(dx) < 96 && dy > -24 && dy < 160)
                return true;
        }
        return false;
    }

    static int Hash(int x, int y)
    {
        unchecked
        {
            int h = x * 73856093 ^ y * 19349663;
            h ^= h >> 13;
            h *= 0x5bd1e995;
            return (h ^ (h >> 15)) & 0x7fffffff;
        }
    }
}
