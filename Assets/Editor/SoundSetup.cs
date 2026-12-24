using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates the game's Sound Cue assets from the clips in Assets/Audio and hooks the shared sounds
/// into the prefabs every scene uses: footsteps, item chime and interact pop on the Player,
/// typing blips on the dialogue box. Safe to run again: it only fills in or updates the sounds.
/// Scene builders call it; it can also be run by hand after a prefab was rebuilt.
/// Menu: Moonpetal > Audio > Add Sounds To Player And Dialogue
/// </summary>
public static class SoundSetup
{
    public const string SfxFolder = "Assets/Audio/SFX";
    public const string AmbienceFolder = "Assets/Audio/Ambience";
    public const string CueFolder = "Assets/Data/Audio";
    public const string PlayerPrefabPath = "Assets/Prefabs/Characters/Player.prefab";
    public const string DialoguePrefabPath = "Assets/Prefabs/UI/DialogueCanvas.prefab";

    public class Cues
    {
        public SoundCue Footstep, StairStep, TypingBlip, Interact, PaperOpen, PaperClose, ItemReceived, BagZip;
        public AudioClip RainIndoor, RainCity, NightBus, LetterRustle;
    }

    [MenuItem("Moonpetal/Audio/Add Sounds To Player And Dialogue")]
    static void AddToPrefabs()
    {
        Cues cues = LoadOrCreate();
        bool player = ApplyToPlayerPrefab(PlayerPrefabPath, cues);
        bool dialogue = ApplyToDialoguePrefab(DialoguePrefabPath, cues);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Audio] Player prefab: {(player ? "sounds added" : "not found")}. Dialogue box prefab: {(dialogue ? "sounds added" : "not found")}.");
    }

    /// <summary>Loads the clips and creates or updates the Sound Cue assets.</summary>
    public static Cues LoadOrCreate()
    {
        var cues = new Cues
        {
            Footstep = Cue("Footstep_Wood", 0.35f, 0.9f, 1.1f,
                "footstep_wood_0", "footstep_wood_1", "footstep_wood_2", "footstep_wood_3"),
            StairStep = Cue("Footstep_Stone", 0.4f, 0.92f, 1.08f,
                "footstep_stone_0", "footstep_stone_1", "footstep_stone_2"),
            TypingBlip = Cue("Dialogue_Blip", 0.22f, 0.95f, 1.1f, "dialogue_blip"),
            Interact = Cue("Interact_Pop", 0.35f, 0.95f, 1.05f, "interact_pop"),
            PaperOpen = Cue("Paper_Open", 0.6f, 0.97f, 1.03f, "paper_open"),
            PaperClose = Cue("Paper_Close", 0.5f, 0.97f, 1.03f, "paper_close"),
            ItemReceived = Cue("Item_Received", 0.45f, 1f, 1f, "item_get"),
            BagZip = Cue("Bag_Zip", 0.6f, 0.97f, 1.03f, "bag_zip"),
            RainIndoor = Clip(AmbienceFolder, "rain_indoor_loop"),
            RainCity = Clip(AmbienceFolder, "rain_city_loop"),
            NightBus = Clip(AmbienceFolder, "bus_night_loop"),
            LetterRustle = Clip(SfxFolder, "letter_rustle"),
        };
        AssetDatabase.SaveAssets();
        return cues;
    }

    /// <summary>Adds footsteps (and the stair steps with their StairWalker), the item chime and the interact pop to the player prefab.</summary>
    public static bool ApplyToPlayerPrefab(string prefabPath, Cues cues)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            return false;

        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            AudioSource source = EnsureSource(root);

            var footsteps = Ensure<FootstepSounds>(root);
            Set(footsteps, "footstep", cues.Footstep);
            Set(footsteps, "stairStep", cues.StairStep);
            Ensure<StairWalker>(root);     // steps feel like steps: per-step drop, stone footstep, dust

            var inventory = Ensure<InventorySounds>(root);
            Set(inventory, "itemReceived", cues.ItemReceived);

            var interactor = root.GetComponent<PlayerInteractor>();
            if (interactor != null)
            {
                Set(interactor, "interactSound", cues.Interact);
                Set(interactor, "soundSource", source);
            }

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        return true;
    }

    /// <summary>Adds the typing blip to the dialogue box prefab.</summary>
    public static bool ApplyToDialoguePrefab(string prefabPath, Cues cues)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            return false;

        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var view = root.GetComponentInChildren<DialogueView>(true);
            if (view == null)
                return false;

            AudioSource source = EnsureSource(view.gameObject);
            Set(view, "voiceSource", source);
            Set(view, "typingBlip", cues.TypingBlip);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        return true;
    }

    /// <summary>A 2D AudioSource for one-shot sounds (no play on awake, same volume everywhere).</summary>
    public static AudioSource EnsureSource(GameObject go)
    {
        var source = go.GetComponent<AudioSource>();
        if (source == null)
            source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        return source;
    }

    static T Ensure<T>(GameObject go) where T : Component
    {
        var component = go.GetComponent<T>();
        return component != null ? component : go.AddComponent<T>();
    }

    static void Set(Object target, string property, Object value)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty field = serialized.FindProperty(property);
        if (field == null)
        {
            Debug.LogWarning($"[Audio] {target.GetType().Name} has no field '{property}'.");
            return;
        }
        field.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    static AudioClip Clip(string folder, string name)
    {
        string path = $"{folder}/{name}.wav";
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (clip == null)
            Debug.LogWarning($"[Audio] Sound not found: {path}");
        return clip;
    }

    static SoundCue Cue(string assetName, float volume, float minPitch, float maxPitch, params string[] clipNames)
    {
        UIBuildKit.EnsureFolder(CueFolder);
        string path = $"{CueFolder}/{assetName}.asset";
        var cue = AssetDatabase.LoadAssetAtPath<SoundCue>(path);
        if (cue == null)
        {
            cue = ScriptableObject.CreateInstance<SoundCue>();
            AssetDatabase.CreateAsset(cue, path);
        }

        var serialized = new SerializedObject(cue);
        SerializedProperty clips = serialized.FindProperty("clips");
        clips.arraySize = clipNames.Length;
        for (int i = 0; i < clipNames.Length; i++)
            clips.GetArrayElementAtIndex(i).objectReferenceValue = Clip(SfxFolder, clipNames[i]);
        serialized.FindProperty("volume").floatValue = volume;
        serialized.FindProperty("minPitch").floatValue = minPitch;
        serialized.FindProperty("maxPitch").floatValue = maxPitch;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(cue);
        return cue;
    }
}
