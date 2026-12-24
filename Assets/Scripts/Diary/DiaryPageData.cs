using UnityEngine;

/// <summary>
/// One page of the grandmother's notebook. A page is "found" when its unlock flag is set,
/// so finding pages is saved together with the other story flags.
/// Create via Assets > Create > Moonpetal > Diary Page.
/// </summary>
[CreateAssetMenu(fileName = "DiaryPage", menuName = "Moonpetal/Diary Page")]
public class DiaryPageData : ScriptableObject
{
    [Tooltip("Stable id used in save files. Leave empty to use the asset name. Do not change once the game has saves.")]
    [SerializeField] string id;
    [SerializeField] string title;
    [SerializeField, TextArea(4, 12)] string body;
    [Tooltip("Where the player finds this page, shown under the text (e.g. 'Found under the bridge').")]
    [SerializeField] string foundAt;

    public string Id => string.IsNullOrEmpty(id) ? name : id;
    public string Title => string.IsNullOrEmpty(title) ? name : title;
    public string Body => body;
    public string FoundAt => foundAt;

    /// <summary>The story flag that is set once the page has been found.</summary>
    public string UnlockFlag => $"diary:{Id}";

    public bool IsUnlocked(StoryFlags flags) => flags.Has(UnlockFlag);

    public void Unlock(StoryFlags flags) => flags.Set(UnlockFlag);
}
