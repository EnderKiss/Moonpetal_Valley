using TMPro;
using UnityEngine;

/// <summary>
/// The small "[E] Talk" label that floats above whatever the player can interact with.
/// It follows the target on screen and hides during dialogue and menus.
/// </summary>
public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] RectTransform root;
    [SerializeField] TMP_Text labelText;
    [SerializeField] PlayerInteractor interactor;
    [Tooltip("Gap in screen pixels (reference 320x180) between the top of the target and the label.")]
    [SerializeField] float gap = 4f;

    RectTransform canvasRect;
    Camera worldCamera;
    IInteractable current;
    Transform target;
    Collider2D targetCollider;
    string shownPrompt;

    void Awake()
    {
        if (root != null)
            root.gameObject.SetActive(false);
    }

    void Start()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
            canvasRect = (RectTransform)canvas.transform;

        if (interactor == null)
            interactor = FindAnyObjectByType<PlayerInteractor>();
        if (interactor != null)
            interactor.CurrentChanged += OnCurrentChanged;
    }

    void OnDestroy()
    {
        if (interactor != null)
            interactor.CurrentChanged -= OnCurrentChanged;
    }

    void OnCurrentChanged(IInteractable value)
    {
        current = value;
        var component = value as Component;
        target = component != null ? component.transform : null;
        targetCollider = component != null ? component.GetComponentInChildren<Collider2D>() : null;
        shownPrompt = null;
    }

    void LateUpdate()
    {
        if (root == null)
            return;

        bool busy = ModalMenu.IsOpen || SceneLoader.IsLoading ||
                    (DialogueRunner.Instance != null && DialogueRunner.Instance.IsRunning);
        bool visible = current != null && target != null && !busy;
        if (root.gameObject.activeSelf != visible)
            root.gameObject.SetActive(visible);
        if (!visible)
            return;

        string prompt = current.Prompt;
        if (prompt != shownPrompt)
        {
            shownPrompt = prompt;
            labelText.text = prompt;
        }

        Place();
    }

    void Place()
    {
        if (worldCamera == null)
            worldCamera = Camera.main;
        if (worldCamera == null || canvasRect == null)
            return;

        Vector3 world = targetCollider != null
            ? new Vector3(targetCollider.bounds.center.x, targetCollider.bounds.max.y, 0f)
            : target.position;

        Vector2 screen = worldCamera.WorldToScreenPoint(world);
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out Vector2 local))
            return;

        // Keep the label on screen and on whole pixels so the pixel art stays crisp.
        Vector2 half = canvasRect.rect.size * 0.5f;
        Vector2 size = root.rect.size;
        local.y += gap;
        local.x = Mathf.Clamp(local.x, -half.x + size.x * 0.5f + 2f, half.x - size.x * 0.5f - 2f);
        local.y = Mathf.Clamp(local.y, -half.y + 2f, half.y - size.y - 2f);
        root.anchoredPosition = new Vector2(Mathf.Round(local.x), Mathf.Round(local.y));
    }
}
