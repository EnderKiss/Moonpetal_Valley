using UnityEngine;

/// <summary>
/// Loops a few sprites on a SpriteRenderer (rain on a window, a flickering candle...).
/// For small looping decorations that do not need an Animator.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] Sprite[] frames;
    [SerializeField, Min(0.1f)] float framesPerSecond = 6f;

    SpriteRenderer spriteRenderer;
    float elapsed;
    int current = -1;

    void Awake() => spriteRenderer = GetComponent<SpriteRenderer>();

    void Update()
    {
        if (frames == null || frames.Length == 0)
            return;

        elapsed += Time.deltaTime;
        int index = Mathf.FloorToInt(elapsed * framesPerSecond) % frames.Length;
        if (index == current)
            return;

        current = index;
        spriteRenderer.sprite = frames[index];
    }
}
