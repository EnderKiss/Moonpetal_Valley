using UnityEngine;

/// <summary>
/// A villager. Besides a name and portraits, it tells the game which area the villager belongs to
/// and whether they are "helping" yet: a villager becomes a helper when the helper flag is set
/// (usually by the last line of one of their dialogues or by a quest reward).
/// Create via Assets > Create > Moonpetal > NPC.
/// </summary>
[CreateAssetMenu(fileName = "NPC", menuName = "Moonpetal/NPC")]
public class NPCData : ScriptableObject
{
    [Tooltip("Stable id used in save files. Leave empty to use the asset name. Do not change once the game has saves.")]
    [SerializeField] string id;
    [SerializeField] string displayName;
    [SerializeField] PortraitSet portraits;
    [Tooltip("Area the villager belongs to, e.g. 'EastBank' or 'WestBank'. Planting spots can ask for helpers from specific areas.")]
    [SerializeField] string area;

    public string Id => string.IsNullOrEmpty(id) ? name : id;
    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public PortraitSet Portraits => portraits;
    public string Area => area;

    /// <summary>The story flag that is set once this villager is willing to help.</summary>
    public string HelperFlag => $"helper:{Id}";

    public bool IsHelper(StoryFlags flags) => flags.Has(HelperFlag);

    public void SetHelper(StoryFlags flags) => flags.Set(HelperFlag);
}
