using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A tiny puff of pixel dust where a foot lands (used on stairs): a 3x2 pixel cloud that drifts outward,
/// rises a pixel or two and fades out. Puffs are pooled; call <see cref="Puff"/> from anywhere.
/// </summary>
public class StepDust : MonoBehaviour
{
    const float PixelsPerUnit = 32f;
    const float Lifetime = 0.35f;

    static Sprite sprite;
    static readonly Stack<StepDust> Pool = new Stack<StepDust>();

    SpriteRenderer spriteRenderer;
    Vector3 start;
    int side;
    float age;
    Color color;

    /// <summary>Spawns one puff at a world position, drifting left (-1) or right (1).</summary>
    public static void Puff(Vector3 position, int side, Color color, SpriteRenderer sortLike)
    {
        StepDust dust = null;
        while (Pool.Count > 0 && dust == null)
            dust = Pool.Pop();     // a pooled puff may have been destroyed with its scene
        if (dust == null)
        {
            var go = new GameObject("StepDust");
            dust = go.AddComponent<StepDust>();
            dust.spriteRenderer = go.AddComponent<SpriteRenderer>();
            dust.spriteRenderer.sprite = DustSprite();
        }
        if (sortLike != null)
        {
            dust.spriteRenderer.sortingLayerID = sortLike.sortingLayerID;
            dust.spriteRenderer.sortingOrder = sortLike.sortingOrder;
            dust.spriteRenderer.sharedMaterial = sortLike.sharedMaterial;
        }
        dust.start = position;
        dust.side = side;
        dust.color = color;
        dust.age = 0f;
        dust.transform.position = position;
        dust.gameObject.SetActive(true);
    }

    static Sprite DustSprite()
    {
        if (sprite != null)
            return sprite;
        var texture = new Texture2D(3, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        Color a = Color.white, b = new Color(1f, 1f, 1f, 0.55f), clear = new Color(1f, 1f, 1f, 0f);
        texture.SetPixels(new[] { b, a, b, clear, b, clear });   // bottom row, then top row
        texture.Apply();
        sprite = Sprite.Create(texture, new Rect(0, 0, 3, 2), new Vector2(0.5f, 0f), PixelsPerUnit);
        sprite.name = "StepDust";
        return sprite;
    }

    void Update()
    {
        age += Time.deltaTime;
        float t = age / Lifetime;
        if (t >= 1f)
        {
            gameObject.SetActive(false);
            Pool.Push(this);
            return;
        }
        float ease = 1f - (1f - t) * (1f - t);
        Vector3 drift = new Vector3(side * 3f * ease, 2f * ease, 0f) / PixelsPerUnit;
        Vector3 p = start + drift;
        transform.position = new Vector3(Mathf.Round(p.x * PixelsPerUnit) / PixelsPerUnit,
                                         Mathf.Round(p.y * PixelsPerUnit) / PixelsPerUnit, p.z);
        Color c = color;
        c.a *= 1f - t;
        spriteRenderer.color = c;
    }
}
