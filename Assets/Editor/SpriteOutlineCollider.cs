using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gives a PolygonCollider2D the exact pixel outline of its sprite: every pixel whose alpha is at
/// least the threshold is solid, everything else is empty. Edges follow pixel borders, so the hitbox
/// matches the picture pixel for pixel (soft shadows with low alpha are left out).
/// Menu: Moonpetal > Tools > Fit Colliders To Sprites (on the selected objects)
/// </summary>
public static class SpriteOutlineCollider
{
    public const byte DefaultAlphaThreshold = 128;

    [MenuItem("Moonpetal/Tools/Fit Colliders To Sprites")]
    static void FitSelected()
    {
        int fitted = 0;
        foreach (GameObject go in Selection.gameObjects)
        {
            var renderer = go.GetComponent<SpriteRenderer>();
            if (renderer == null || renderer.sprite == null)
                continue;

            var collider = go.GetComponent<PolygonCollider2D>();
            if (collider == null)
                collider = Undo.AddComponent<PolygonCollider2D>(go);
            else
                Undo.RecordObject(collider, "Fit Collider To Sprite");

            if (Fit(collider, renderer.sprite))
                fitted++;
        }

        Debug.Log($"[Colliders] Fitted {fitted} collider(s) to their sprite outline.");
    }

    [MenuItem("Moonpetal/Tools/Fit Colliders To Sprites", true)]
    static bool CanFitSelected() => Selection.gameObjects.Length > 0;

    /// <summary>Replaces the collider's paths with the sprite's pixel outline. Returns false if the PNG could not be read.</summary>
    public static bool Fit(PolygonCollider2D collider, Sprite sprite, byte alphaThreshold = DefaultAlphaThreshold)
    {
        bool[,] solid = ReadMask(sprite, alphaThreshold, out int width, out int height);
        if (solid == null)
            return false;

        List<List<Vector2Int>> loops = TraceOutlines(solid, width, height);
        float ppu = sprite.pixelsPerUnit;
        Vector2 pivot = sprite.pivot; // pixels from the sprite rect's bottom-left

        collider.pathCount = loops.Count;
        for (int i = 0; i < loops.Count; i++)
        {
            var points = new Vector2[loops[i].Count];
            for (int j = 0; j < points.Length; j++)
                points[j] = ((Vector2)loops[i][j] - pivot) / ppu;
            collider.SetPath(i, points);
        }

        EditorUtility.SetDirty(collider);
        return true;
    }

    // Reads the sprite's pixels straight from its PNG (the texture does not need Read/Write enabled).
    // Index [x, y] with y = 0 at the bottom, like sprite.pivot.
    static bool[,] ReadMask(Sprite sprite, byte alphaThreshold, out int width, out int height)
    {
        width = height = 0;
        string path = AssetDatabase.GetAssetPath(sprite.texture);
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            Debug.LogWarning($"[Colliders] Cannot read the image of sprite '{sprite.name}'.");
            return null;
        }

        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!texture.LoadImage(File.ReadAllBytes(path)))
        {
            Object.DestroyImmediate(texture);
            return null;
        }

        Rect rect = sprite.rect;
        width = Mathf.RoundToInt(rect.width);
        height = Mathf.RoundToInt(rect.height);
        Color32[] pixels = texture.GetPixels32();
        int textureWidth = texture.width;

        var solid = new bool[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = (Mathf.RoundToInt(rect.y) + y) * textureWidth + Mathf.RoundToInt(rect.x) + x;
                solid[x, y] = pixels[index].a >= alphaThreshold;
            }
        }

        Object.DestroyImmediate(texture);
        return solid;
    }

    // Walks the borders between solid and empty pixels. Each solid pixel contributes the sides that
    // face an empty pixel, directed so the solid area is on the left (counter-clockwise outlines,
    // clockwise holes). The sides are then chained into closed loops and straight runs are merged.
    static List<List<Vector2Int>> TraceOutlines(bool[,] solid, int width, int height)
    {
        bool Solid(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && solid[x, y];

        var edges = new Dictionary<Vector2Int, List<Vector2Int>>();
        void AddEdge(Vector2Int from, Vector2Int to)
        {
            if (!edges.TryGetValue(from, out List<Vector2Int> list))
                edges[from] = list = new List<Vector2Int>(1);
            list.Add(to);
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (!solid[x, y])
                    continue;
                if (!Solid(x, y - 1)) AddEdge(new Vector2Int(x, y), new Vector2Int(x + 1, y));
                if (!Solid(x + 1, y)) AddEdge(new Vector2Int(x + 1, y), new Vector2Int(x + 1, y + 1));
                if (!Solid(x, y + 1)) AddEdge(new Vector2Int(x + 1, y + 1), new Vector2Int(x, y + 1));
                if (!Solid(x - 1, y)) AddEdge(new Vector2Int(x, y + 1), new Vector2Int(x, y));
            }
        }

        var loops = new List<List<Vector2Int>>();
        while (edges.Count > 0)
        {
            Vector2Int start = default;
            foreach (Vector2Int key in edges.Keys) { start = key; break; }

            var loop = new List<Vector2Int>();
            Vector2Int current = start;
            Vector2Int previousDirection = Vector2Int.zero;
            while (edges.TryGetValue(current, out List<Vector2Int> outgoing))
            {
                // Where two pixels touch only at a corner, two sides leave the same point:
                // prefer turning left so each loop hugs its own pixels.
                int pick = 0;
                if (outgoing.Count > 1 && previousDirection != Vector2Int.zero)
                {
                    var left = new Vector2Int(-previousDirection.y, previousDirection.x);
                    for (int i = 0; i < outgoing.Count; i++)
                    {
                        if (outgoing[i] - current == left)
                        {
                            pick = i;
                            break;
                        }
                    }
                }

                Vector2Int next = outgoing[pick];
                outgoing.RemoveAt(pick);
                if (outgoing.Count == 0)
                    edges.Remove(current);

                loop.Add(current);
                previousDirection = next - current;
                current = next;
                if (current == start)
                    break;
            }

            List<Vector2Int> simplified = RemoveStraightPoints(loop);
            if (simplified.Count >= 3)
                loops.Add(simplified);
        }

        return loops;
    }

    static List<Vector2Int> RemoveStraightPoints(List<Vector2Int> loop)
    {
        var result = new List<Vector2Int>(loop.Count);
        int count = loop.Count;
        for (int i = 0; i < count; i++)
        {
            Vector2Int previous = loop[(i - 1 + count) % count];
            Vector2Int point = loop[i];
            Vector2Int next = loop[(i + 1) % count];
            Vector2Int a = point - previous;
            Vector2Int b = next - point;
            if (a.x * b.y - a.y * b.x != 0)
                result.Add(point);
        }
        return result;
    }
}
