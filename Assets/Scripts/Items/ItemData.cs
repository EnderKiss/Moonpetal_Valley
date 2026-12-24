using UnityEngine;

public enum ItemCategory
{
    Seed,
    Material,
    Petal,
    Key,
    Other
}

/// <summary>
/// Definition of one kind of item (seed bag, Moonpetal petal, wood...). Create assets via
/// Assets > Create > Moonpetal > Item. The asset itself is what the inventory stores.
/// </summary>
[CreateAssetMenu(fileName = "Item", menuName = "Moonpetal/Item")]
public class ItemData : ScriptableObject
{
    [Tooltip("Stable id used in save files. Leave empty to use the asset name. Do not change once the game has saves.")]
    [SerializeField] string id;
    [SerializeField] string displayName;
    [SerializeField, TextArea] string description;
    [SerializeField] Sprite icon;
    [SerializeField] ItemCategory category = ItemCategory.Other;

    public string Id => string.IsNullOrEmpty(id) ? name : id;
    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public string Description => description;
    public Sprite Icon => icon;
    public ItemCategory Category => category;
}
