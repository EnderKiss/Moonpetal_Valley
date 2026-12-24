using UnityEditor;
using UnityEngine;
using static ValleySceneBuilder;

/// <summary>
/// Forest frame 1: the path up from the river bank. A rock ledge crosses the frame; its only cleft is
/// plugged by a boulder that Elowen pushes through (PushableBlock). North leads to the moonlit glade.
/// Layout: Tools/ArtScripts/forest_entrance_map.py.
/// </summary>
public class ForestEntranceArea : ForestArea
{
    public override string Id => "Entrance";
    public override int Width => 40;
    public override int Height => 24;
    public override Exit[] Exits => new[]
    {
        new Exit("River", Side.Bottom, 20),
        new Exit("Glade", Side.Top, 20),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, ForestContent.Assets f)
    {
        frame.Door("River", RiverArea.EntryScene, "from_Forest", "Về bờ sông", false);

        GameObject arrival = LevelBuilder.TriggerAt("ArrivalZone", frame.Logic, frame.Level.M("arrival_zone"), Vector2.one);
        Set(arrival.AddComponent<AutoDialogueZone>(), "dialogue", f.Dialogues["Arrival"]);
        Talk(frame.Level.P("ForestSign"), "Đọc biển", f.Dialogues["ForestSign"]);

        BuildBoulder(frame);
    }

    static void BuildBoulder(ValleyFrameBuilder.Frame frame)
    {
        SoundSetup.Cues sounds = SoundSetup.LoadOrCreate();
        Vector3 at = frame.At("boulder");
        GameObject boulder = LevelBuilder.SpriteObject("Boulder", frame.Logic, frame.Art("boulder"), at, 0);
        LevelBuilder.AddFootprint(boulder, 14, 12, 0, 0, false);
        AudioSource source = SoundSetup.EnsureSource(boulder);
        var block = boulder.AddComponent<PushableBlock>();
        var so = new SerializedObject(block);
        so.FindProperty("clearedFlag").stringValue = ForestContent.BoulderCleared;
        // The cleft and its mouth: three steps straight up from where the boulder starts.
        so.FindProperty("blockZone").rectValue = new Rect(at.x - 0.25f, at.y - 0.1f, 0.5f, 1.35f);
        so.FindProperty("clearedPosition").vector2Value = frame.At("boulder_cleared");
        so.FindProperty("pushSound").objectReferenceValue = sounds.Interact;
        so.FindProperty("soundSource").objectReferenceValue = source;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
