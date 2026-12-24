using UnityEditor;
using UnityEngine;

/// <summary>
/// One frame (scene) of the river bank, Quest 2. The river is split into five frames built like the
/// valley's (ValleyFrameBuilder): River_EastBank, River_Bridge, River_Ford, River_WestLane, River_WestBank.
/// Layout: Assets/Art/Environment/River/{Id}/{Id}.json (from Tools/ArtScripts/river_{id}_map.py).
/// Every frame gets the story flags that are made of other flags, so they are set wherever Elowen is.
/// </summary>
public abstract class RiverArea : ValleyArea
{
    /// <summary>The frame Elowen arrives in from the valley's fields and from the forest.</summary>
    public const string EntryScene = "River_EastBank";

    public override string Region => "River";
    public override string ArtFolder => "Assets/Art/Environment/River";

    public sealed override void Populate(ValleyFrameBuilder.Frame frame)
    {
        Transform logic = frame.Logic;
        ValleySceneBuilder.Combine(logic, RiverContent.MetBoth, RiverContent.MetEast, RiverContent.MetWest);
        ValleySceneBuilder.Combine(logic, RiverContent.BanksHelped, RiverContent.GirlDone, RiverContent.FishDone);
        ValleySceneBuilder.Combine(logic, RiverContent.HalvesFound, RiverContent.HalfEast, RiverContent.HalfWest);
        ValleySceneBuilder.Combine(logic, RiverContent.ShownBoth, RiverContent.ShownEast, RiverContent.ShownWest);
        ValleySceneBuilder.Combine(logic, FlagIds.BridgeRepaired, RiverContent.WoodSent, RiverContent.RopeSent);
        Build(frame, frame.Content.River);
    }

    /// <summary>Adds the frame's own content.</summary>
    protected abstract void Build(ValleyFrameBuilder.Frame frame, RiverContent.Assets r);

    /// <summary>A river villager at a layout marker.</summary>
    protected static GameObject Npc(ValleyFrameBuilder.Frame frame, string name, string markerId, DialogueData dialogue, NPCActor.Facing facing, string sheet = null) =>
        ValleySceneBuilder.Npc(frame.Logic, name, frame.At(markerId), dialogue, facing, sheet);

    /// <summary>Makes a layout prop say a river dialogue when the player interacts with it.</summary>
    protected static void Talk(ValleyFrameBuilder.Frame frame, string propId, string prompt, DialogueData dialogue) =>
        ValleySceneBuilder.Talk(frame.Level.P(propId), prompt, dialogue);

    /// <summary>
    /// The villagers who walk to the bridge for the meeting leave their usual places once both chiefs
    /// have seen the other's lantern half (they are built in the Bridge frame).
    /// </summary>
    protected static void LeavesForTheBridge(ValleyFrameBuilder.Frame frame, params GameObject[] atHome) =>
        frame.Gate("Gone to the bridge", new[] { RiverContent.ShownBoth }, null, null, atHome);

    protected static void FaceWest(GameObject npc)
    {
        var so = new SerializedObject(npc.GetComponent<NPCActor>());
        so.FindProperty("defaultFacing").enumValueIndex = (int)NPCActor.Facing.West;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Na's kite hanging in the sky (drawn above everything) once it has been flown across the river.</summary>
    protected static void KiteInTheSky(ValleyFrameBuilder.Frame frame)
    {
        GameObject kite = LevelBuilder.SpriteObject("Kite in the sky", frame.Logic, frame.Art("kite"), frame.At("kite_sky"), 20);
        kite.SetActive(false);
        frame.Gate("The kite flies over the east bank", RiverContent.GirlDone, new[] { kite });
    }
}
