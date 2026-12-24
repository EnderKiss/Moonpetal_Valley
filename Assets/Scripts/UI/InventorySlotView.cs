using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One square in the inventory grid: the item's icon and how many the player has.</summary>
public class InventorySlotView : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text countText;

    public RectTransform Rect => (RectTransform)transform;

    public void Set(ItemData item, int count)
    {
        bool hasIcon = item != null && item.Icon != null;
        icon.sprite = hasIcon ? item.Icon : null;
        icon.enabled = hasIcon;
        countText.text = item != null && count > 1 ? count.ToString() : string.Empty;
    }
}
