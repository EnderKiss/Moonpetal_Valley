using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static ValleySceneBuilder;

/// <summary>
/// Forest frame 3: the ruins at the heart of the forest. Four stone murals (notebook pages), the last
/// ancient Moonpetal, the villagers who come up one by one to tend it together, and the Moonlight Tree
/// behind it. After the tree revives the game moves on to the greenhouse.
/// Layout: Tools/ArtScripts/forest_ruins_map.py.
/// </summary>
public class ForestRuinsArea : ForestArea
{
    public override string Id => "Ruins";
    public override int Width => 40;
    public override int Height => 30;
    public override Exit[] Exits => new[]
    {
        new Exit("Glade", Side.Bottom, 20),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, ForestContent.Assets f)
    {
        BuildMurals(frame, f);
        BuildAncientFlower(frame, f);
        BuildTree(frame, f);
    }

    static void BuildMurals(ValleyFrameBuilder.Frame frame, ForestContent.Assets f)
    {
        var flags = new string[4];
        for (int i = 0; i < 4; i++)
        {
            GameObject mural = frame.Level.P($"Mural{i}");
            var pickup = mural.AddComponent<DiaryPagePickup>();
            var so = new SerializedObject(pickup);
            so.FindProperty("page").objectReferenceValue = f.Murals[i];
            so.FindProperty("hideAfterPickup").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            flags[i] = f.Murals[i].UnlockFlag;
        }
        Combine(frame.Logic, ForestContent.MuralsSeen, flags);
    }

    static void BuildAncientFlower(ValleyFrameBuilder.Frame frame, ForestContent.Assets f)
    {
        Transform logic = frame.Logic;
        GameContent.All content = frame.Content;
        Vector3 at = frame.At("ancient_flower");

        // Before everyone has come: the wilted flower you can only look at.
        GameObject wilted = LevelBuilder.SpriteObject("Ancient flower (wilted)", logic, frame.Art("ancient_flower"), at, 0);
        LevelBuilder.AddFootprint(wilted, 30, 12, 0, 0, false);
        Talk(wilted, "Xem bông hoa cổ", f.Dialogues["AncientFlower"]);

        // Once everyone is here: the planting spot (tending the flower together).
        var spot = new GameObject("PlantingSpot (forest_kindness)");
        spot.transform.SetParent(logic, false);
        spot.transform.position = at;
        LevelBuilder.AddFootprint(spot, 36, 20, 0, 0, true);
        LevelBuilder.AddFootprint(spot, 30, 12, 0, 0, false);
        GameObject empty = LevelBuilder.SpriteObject("Wilted", spot.transform, frame.Art("ancient_flower"), at, 0);
        GameObject bloom = LevelBuilder.SpriteObject("Bloomed", spot.transform, frame.Art("ancient_flower_bloom"), at, 0);
        Glow(bloom, PetalGlow, 0.9f, 3f, 0.9f);

        var helpers = new List<NPCData>
        {
            content.Valley.Gardener, content.Valley.Baker, content.Valley.Postman, content.Valley.Kid,
            content.River.EastChief, content.River.WestChief, content.River.Girl, content.River.GrannySen, content.River.Fishmonger,
        };
        var planting = spot.AddComponent<PlantingSpot>();
        var so = new SerializedObject(planting);
        so.FindProperty("uniqueId").stringValue = "forest_kindness";
        so.FindProperty("seedItem").objectReferenceValue = null;
        SetList(so.FindProperty("possibleHelpers"), helpers);
        SerializedProperty requirements = so.FindProperty("requirements");
        requirements.arraySize = 1;
        requirements.GetArrayElementAtIndex(0).FindPropertyRelative("area").stringValue = "";
        requirements.GetArrayElementAtIndex(0).FindPropertyRelative("minimum").intValue = helpers.Count;
        so.FindProperty("notReadyDialogue").objectReferenceValue = f.Dialogues["PlantNotReady"];
        so.FindProperty("bloomDialogue").objectReferenceValue = f.Dialogues["PlantBloom"];
        so.FindProperty("emptyVisual").objectReferenceValue = empty;
        so.FindProperty("bloomedVisual").objectReferenceValue = bloom;
        so.ApplyModifiedPropertiesWithoutUndo();
        bloom.SetActive(false);
        spot.SetActive(false);
        Gate(logic, "Everyone is here to tend the flower", new[] { ForestContent.Gathered }, null, new[] { spot }, new[] { wilted });

        // The villagers coming up one by one.
        GameObject gather = LevelBuilder.TriggerAt("GatherZone", logic, frame.Level.M("gather_zone"), Vector2.one);
        Set(gather.AddComponent<AutoDialogueZone>(), "dialogue", f.Dialogues["Gathering"]);
        var visitors = new List<GameObject>();
        foreach (string id in ForestContent.Visitors)
        {
            GameObject npc = Npc(logic, $"{id} (in the forest)", frame.At($"helper_{id}"), f.Dialogues[$"Visit_{id}"], NPCActor.Facing.North, id);
            visitors.Add(npc);
            Carry(frame, npc, id);
        }
        var reveal = new GameObject("Villagers arrive one by one").AddComponent<StaggeredReveal>();
        reveal.transform.SetParent(logic, false);
        var rso = new SerializedObject(reveal);
        rso.FindProperty("triggerFlag").stringValue = ForestContent.Gathered;
        SetList(rso.FindProperty("targets"), visitors);
        rso.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>
    /// What a villager brings up to the forest: the thing their own story was about, standing beside them
    /// (a child, so it arrives with them). Cu Tí's pot only comes if its seed ever sprouted.
    /// </summary>
    static void Carry(ValleyFrameBuilder.Frame frame, GameObject npc, string id)
    {
        string name = null;
        switch (id)
        {
            case "Gardener": name = "carry_hoe"; break;
            case "Baker": name = "carry_bread"; break;
            case "Kid": name = "cat"; break;
            case "EastChief": name = "carry_lantern"; break;
            case "Girl": name = "carry_kite"; break;
            case "Fishmonger": name = "carry_bucket"; break;
        }
        Sprite sprite = name != null ? frame.Shared(name) : null;
        if (sprite == null)
            return;
        LevelBuilder.SpriteObject($"{id} brings {name}", npc.transform, sprite, npc.transform.position + new Vector3(0.45f, 0.02f, 0f), 0);

        // Cu Ti also carries his pot, if the seed ever sprouted.
        if (id == "Kid")
        {
            GameObject pot = LevelBuilder.SpriteObject("Kid brings his pot", npc.transform, frame.Shared("pot_sprout_2"), npc.transform.position + new Vector3(-0.45f, 0.02f, 0f), 0);
            Gate(frame.Logic, "Cu Ti brings his pot", new[] { ValleyContent.PotSprout }, null, new[] { pot }, null);
        }
    }

    static void BuildTree(ValleyFrameBuilder.Frame frame, ForestContent.Assets f)
    {
        Transform logic = frame.Logic;
        Vector3 at = frame.At("moon_tree");
        GameObject dead = LevelBuilder.SpriteObject("Moonlight Tree (asleep)", logic, frame.Art("moon_tree_dead"), at, 0);
        LevelBuilder.AddFootprint(dead, 56, 14, 0, 0, false);
        GameObject alive = LevelBuilder.SpriteObject("Moonlight Tree (awake)", logic, frame.Art("moon_tree_alive"), at, 0);
        LevelBuilder.AddFootprint(alive, 56, 14, 0, 0, false);
        Glow(alive, new Color(0.8f, 0.75f, 1f), 1.8f, 7f, 2.6f);
        Gate(logic, "The tree wakes", new[] { EndingContent.TreeRevived }, null, new[] { alive }, new[] { dead });

        GameObject roots = LevelBuilder.TriggerAt("Tree roots", logic, frame.Level.M("tree_roots"), Vector2.one);
        Talk(roots, "Chạm vào gốc cây", f.Dialogues["MoonTree"]);

        // On to next spring once the last words are said.
        var loader = new GameObject("Next spring").AddComponent<FlagSceneLoader>();
        loader.transform.SetParent(logic, false);
        var so = new SerializedObject(loader);
        so.FindProperty("triggerFlag").stringValue = EndingContent.TreeRevived;
        so.FindProperty("doneFlag").stringValue = "ending_to_greenhouse";
        so.FindProperty("targetScene").stringValue = "Greenhouse";
        so.FindProperty("targetSpawnId").stringValue = "door";
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
