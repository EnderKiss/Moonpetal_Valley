using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// River frame 2: the broken bridge, with the river running through the middle of the frame. Both ends
/// of the bridge are here, so the chiefs can face each other across the gap. The kite is flown from the
/// west end, the festival page lies under the east pillar, and the Moonpetal is planted beside the east
/// end once the bridge is repaired. Until then the gap is a wall.
/// Layout: Tools/ArtScripts/river_bridge_map.py.
/// </summary>
public class RiverBridgeArea : RiverArea
{
    public override string Id => "Bridge";
    public override int Width => 48;
    public override int Height => 26;
    public override Exit[] Exits => new[]
    {
        new Exit("EastBank", Side.Right, 13),
        new Exit("WestBank", Side.Left, 13),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, RiverContent.Assets r)
    {
        Transform logic = frame.Logic;
        BuildBridge(frame);
        Talk(frame, "PillarE", "Xem cây cầu", r.Dialogues["Bridge"]);
        Talk(frame, "PillarW", "Xem cây cầu", r.Dialogues["Bridge"]);

        // The chiefs, Na and granny Sen come to the bridge for the meeting.
        GameObject east = Npc(frame, "EastChief (at the bridge)", "east_chief_bridge", r.Dialogues["EastChief"], NPCActor.Facing.East, "EastChief");
        GameObject west = Npc(frame, "WestChief (at the bridge)", "west_chief_bridge", r.Dialogues["WestChief"], NPCActor.Facing.East, "WestChief");
        GameObject girl = Npc(frame, "Girl (at the bridge)", "girl_bridge", r.Dialogues["Girl"], NPCActor.Facing.East, "Girl");
        GameObject granny = Npc(frame, "GrannySen (at the bridge)", "granny_bridge", r.Dialogues["GrannySen"], NPCActor.Facing.East, "GrannySen");
        FaceWest(east);
        FaceWest(girl);
        frame.Gate("Everyone gathers at the bridge", RiverContent.ShownBoth, new[] { east, west, girl, granny });

        // Na's kite: flown from the west end of the bridge, where the river wind blows straight to the east bank.
        GameObject kiteSpot = LevelBuilder.TriggerAt("KiteSpot", logic, frame.Level.M("granny_bridge"), Vector2.one);
        ValleySceneBuilder.Talk(kiteSpot, "Thả diều", r.Dialogues["KiteSpot"]);
        kiteSpot.SetActive(false);
        frame.Gate("The kite can be flown", new[] { RiverContent.GirlDelivered }, new[] { RiverContent.GirlDone }, new[] { kiteSpot });
        KiteInTheSky(frame);

        // The festival page, tucked under the east pillar, can be found once the chiefs make up.
        GameObject page = LevelBuilder.SpriteObject("Festival page", logic, frame.Art("page"), frame.At("bridge_page"), 0);
        LevelBuilder.AddFootprint(page, 16, 12, 0, 0, true);
        ValleySceneBuilder.Set(page.AddComponent<DiaryPagePickup>(), "page", r.FestivalPage);
        page.SetActive(false);
        frame.Gate("Page under the bridge", new[] { RiverContent.Reconciled }, new[] { r.FestivalPageFlag }, new[] { page });

        BuildPlantingSpot(frame, r);
    }

    static void BuildBridge(ValleyFrameBuilder.Frame frame)
    {
        Transform logic = frame.Logic;
        Vector3 at = frame.At("bridge");
        // Drawn under everything standing on it.
        GameObject broken = LevelBuilder.SpriteObject("Bridge (broken)", logic, frame.Art("bridge_broken"), at, -50);
        GameObject repaired = LevelBuilder.SpriteObject("Bridge (repaired)", logic, frame.Art("bridge_fixed"), at, -50);
        GameObject gap = ValleySceneBuilder.Solid(logic, "BridgeGap", frame.Level.M("bridge_gap"));
        frame.Gate("Bridge repaired", FlagIds.BridgeRepaired, new[] { repaired }, new[] { broken, gap });

        Vector3 lanternAt = frame.At("lantern");
        GameObject unlit = LevelBuilder.SpriteObject("Lantern (unlit)", logic, frame.Art("lantern_unlit"), lanternAt, 0);
        GameObject lit = LevelBuilder.SpriteObject("Lantern (lit)", logic, frame.Art("lantern_lit"), lanternAt, 0);
        ValleySceneBuilder.Glow(lit, new Color(1f, 0.78f, 0.5f), 1.4f, 4f, 0.6f);
        unlit.SetActive(false);
        lit.SetActive(false);
        frame.Gate("Lantern waits on the new bridge", new[] { FlagIds.BridgeRepaired }, new[] { RiverContent.RiverPlanted }, new[] { unlit });
        frame.Gate("Lantern is lit", RiverContent.RiverPlanted, new[] { lit });
    }

    static void BuildPlantingSpot(ValleyFrameBuilder.Frame frame, RiverContent.Assets r)
    {
        Transform logic = frame.Logic;
        Vector3 position = frame.At("river_unity");
        var spot = new GameObject("PlantingSpot (river_unity)");
        spot.transform.SetParent(logic, false);
        spot.transform.position = position;
        LevelBuilder.AddFootprint(spot, 28, 18, 0, 0, true);

        GameObject empty = LevelBuilder.SpriteObject("Soil", spot.transform, frame.Art("soil_patch"), position + new Vector3(0f, -0.1f, 0f), -50);
        GameObject bloom = LevelBuilder.SpriteObject("Moonpetal", spot.transform, frame.Art("moonpetal_big"), position, 0);
        ValleySceneBuilder.Glow(bloom, new Color(0.78f, 0.7f, 1f), 1.2f, 2.2f, 0.5f);

        var planting = spot.AddComponent<PlantingSpot>();
        var so = new SerializedObject(planting);
        so.FindProperty("uniqueId").stringValue = "river_unity";
        so.FindProperty("seedItem").objectReferenceValue = frame.Valley.MoonpetalSeed;
        so.FindProperty("seedAmount").intValue = 1;
        so.FindProperty("consumeSeed").boolValue = true;
        ValleySceneBuilder.SetList(so.FindProperty("possibleHelpers"), new[] { r.Girl, r.EastChief, r.Fishmonger, r.GrannySen, r.WestChief });
        SerializedProperty requirements = so.FindProperty("requirements");
        requirements.arraySize = 2;
        requirements.GetArrayElementAtIndex(0).FindPropertyRelative("area").stringValue = RiverContent.EastArea;
        requirements.GetArrayElementAtIndex(0).FindPropertyRelative("minimum").intValue = 1;
        requirements.GetArrayElementAtIndex(1).FindPropertyRelative("area").stringValue = RiverContent.WestArea;
        requirements.GetArrayElementAtIndex(1).FindPropertyRelative("minimum").intValue = 1;
        so.FindProperty("notReadyDialogue").objectReferenceValue = r.Dialogues["PlantNotReady"];
        so.FindProperty("bloomDialogue").objectReferenceValue = r.Dialogues["PlantBloom"];
        so.FindProperty("emptyVisual").objectReferenceValue = empty;
        so.FindProperty("bloomedVisual").objectReferenceValue = bloom;
        so.ApplyModifiedPropertiesWithoutUndo();
        bloom.SetActive(false);

        // Only open for planting once the bridge stands again.
        spot.SetActive(false);
        frame.Gate("Planting by the new bridge", FlagIds.BridgeRepaired, new[] { spot });

        // Flowers along both banks once it blooms.
        var flowers = new List<GameObject>();
        for (int i = 0; frame.Level.Markers.ContainsKey($"flower_{i}"); i++)
        {
            GameObject flower = LevelBuilder.SpriteObject($"Bank flower {i}", logic, frame.Art("moonpetal"), frame.At($"flower_{i}"), 0);
            ValleySceneBuilder.Glow(flower, new Color(0.78f, 0.7f, 1f), 0.6f, 1.2f, 0.3f);
            flower.SetActive(false);
            flowers.Add(flower);
        }
        frame.Gate("Flowers along the river", RiverContent.RiverPlanted, flowers.ToArray());
    }
}
