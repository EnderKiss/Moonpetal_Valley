using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// A patch of earth where a Moonpetal can be planted. The flower only blooms when enough
/// villagers are helping (the world's rule: Moonpetals bloom where people care for them together).
/// When the player interacts: not ready -> nothing is used up and a hint can be shown;
/// ready -> the seed is used, the spot is marked planted (flag "planted:{uniqueId}"),
/// rewards are given and the bloomed visual appears.
/// </summary>
public class PlantingSpot : MonoBehaviour, IInteractable
{
    [Serializable]
    public class HelperRequirement
    {
        [Tooltip("Area the helpers must come from (NPC Data > Area). Leave empty to count helpers from anywhere.")]
        [SerializeField] string area;
        [SerializeField, Min(1)] int minimum = 1;

        public string Area => area;
        public int Minimum => minimum;
    }

    [Tooltip("Unique id for this spot in the whole game. The spot stays planted after saving and reloading.")]
    [SerializeField] string uniqueId;

    [Header("Seed")]
    [Tooltip("Item needed to plant. Leave empty if no seed is needed.")]
    [SerializeField] ItemData seedItem;
    [SerializeField, Min(1)] int seedAmount = 1;
    [SerializeField] bool consumeSeed = true;

    [Header("Helpers")]
    [Tooltip("Villagers who can help at this spot.")]
    [SerializeField] List<NPCData> possibleHelpers = new List<NPCData>();
    [Tooltip("What the helpers must look like, e.g. one from EastBank and one from WestBank. Empty means no helpers needed.")]
    [SerializeField] List<HelperRequirement> requirements = new List<HelperRequirement>();

    [Header("Result")]
    [Tooltip("Optional story flag set when the flower blooms.")]
    [SerializeField] string flagOnBloom;
    [SerializeField] ItemData rewardItem;
    [SerializeField, Min(1)] int rewardAmount = 1;
    [Tooltip("Shown when the player is not ready (no seed or not enough helpers).")]
    [SerializeField] DialogueData notReadyDialogue;
    [Tooltip("Shown right after the flower blooms.")]
    [SerializeField] DialogueData bloomDialogue;
    [SerializeField] GameObject emptyVisual;
    [SerializeField] GameObject bloomedVisual;
    [SerializeField] UnityEvent onBloom;

    public string PlantedFlag => $"planted:{uniqueId}";
    public string Prompt => "Trồng hoa";
    public bool CanInteract => !string.IsNullOrEmpty(uniqueId) && !IsPlanted;

    public bool IsPlanted => GameSession.Current.Flags.Has(PlantedFlag);

    void Start() => ApplyVisuals();

    public void Interact(GameObject interactor)
    {
        if (!CanInteract)
            return;

        GameSession session = GameSession.Current;
        if (!HasSeed(session) || !HasEnoughHelpers(session.Flags))
        {
            Say(notReadyDialogue, "[Planting] Not ready: missing seed or not enough helpers.");
            return;
        }

        if (seedItem != null && consumeSeed)
            session.Inventory.Remove(seedItem, seedAmount);

        session.Flags.Set(PlantedFlag);
        session.Flags.Set(flagOnBloom);
        if (rewardItem != null)
            session.Inventory.Add(rewardItem, rewardAmount);

        ApplyVisuals();
        onBloom?.Invoke();
        Debug.Log($"[Planting] '{uniqueId}' bloomed.");
        Say(bloomDialogue, null);
    }

    bool HasSeed(GameSession session) => seedItem == null || session.Inventory.Has(seedItem, seedAmount);

    bool HasEnoughHelpers(StoryFlags flags)
    {
        foreach (HelperRequirement requirement in requirements)
        {
            int count = 0;
            foreach (NPCData npc in possibleHelpers)
            {
                if (npc == null || !npc.IsHelper(flags))
                    continue;
                if (string.IsNullOrEmpty(requirement.Area) || npc.Area == requirement.Area)
                    count++;
            }

            if (count < requirement.Minimum)
                return false;
        }

        return true;
    }

    void ApplyVisuals()
    {
        bool planted = IsPlanted;
        if (emptyVisual != null)
            emptyVisual.SetActive(!planted);
        if (bloomedVisual != null)
            bloomedVisual.SetActive(planted);
    }

    static void Say(DialogueData dialogue, string fallbackLog)
    {
        if (dialogue != null && DialogueRunner.Instance != null)
            DialogueRunner.Instance.Begin(dialogue);
        else if (!string.IsNullOrEmpty(fallbackLog))
            Debug.Log(fallbackLog);
    }
}
