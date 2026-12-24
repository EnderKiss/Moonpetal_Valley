using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Frame 4: the abandoned terraced fields with the gardener's plot and the road to the river.
/// Quest 1 is mostly here: the gardener on his step, the three overgrown beds with grandmother's things
/// under the weeds, the row of daisies he planted crooked (the second seed bag), the planting spot
/// (garden_hope), and the postman bringing the last letter once the flower has bloomed.
/// </summary>
public class ValleyFieldsArea : ValleyArea
{
    public override string Id => "Fields";
    public override int Width => 48;
    public override int Height => 30;
    public override Exit[] Exits => new[]
    {
        new Exit("Square", Side.Left, 15),
        new Exit("OvergrownLane", Side.Right, 15),
        new Exit("River", Side.Bottom, 30),
    };

    public override void Populate(ValleyFrameBuilder.Frame frame)
    {
        // The road to the river opens when Quest 2 starts.
        frame.Door("River", RiverArea.EntryScene, "from_Fields", "Ra bờ sông", false);
        frame.LockUntil("River", RiverContent.Quest2Start);
        frame.Talk("RiverSign", "Đọc biển", "RiverSign");

        // The gardener stands by the bench in the Square until Elowen has met him (ValleySquareArea), then he is
        // home on his step, and in the garden once she has read him grandmother's notes.
        GameObject gardenerStep = frame.Npc("Gardener", "npc_gardener_step", "Gardener", NPCActor.Facing.South);
        frame.Gate("Gardener is home", new[] { ValleyContent.MetGardener }, new[] { ValleyContent.ReadToGardener }, new[] { gardenerStep });
        GameObject gardenerGarden = frame.Npc("Gardener (in the garden)", "npc_gardener_garden", "Gardener", NPCActor.Facing.East, "Gardener");
        frame.Gate("Gardener works in the garden", ValleyContent.ReadToGardener, new[] { gardenerGarden });

        // The postman comes out with the gardener's letter after the flower has bloomed, and leaves once it is handed over.
        GameObject postman = frame.NpcAt("Postman (with the last letter)", frame.At("npc_gardener_garden") + ValleyFrameBuilder.Px(28f, 4f),
            "PostmanFields", NPCActor.Facing.West, "Postman");
        frame.Gate("Postman brings the last letter", new[] { ValleyContent.GardenPlanted, ValleyContent.MailDelivered },
            new[] { ValleyContent.MailDone }, new[] { postman });

        BuildBeds(frame);

        // The row of daisies planted on a slant, where grandmother buried her second seed bag.
        frame.TalkSpot("Crooked row", frame.At("weed_1") + ValleyFrameBuilder.Px(-10f, 14f), 52f, 12f, "Xem hàng cúc", "CrookedRow", "crooked_row");

        BuildPlantingSpot(frame);
    }

    /// <summary>
    /// Three beds under knee-high weeds. Clearing one (the Bed0..2 dialogues) removes the weeds and puts what was
    /// found under them on the path by the gardener's porch.
    /// </summary>
    static void BuildBeds(ValleyFrameBuilder.Frame frame)
    {
        (string marker, string flag, string keepsake, float porchX)[] beds =
        {
            ("weed_0", ValleyContent.Bed0, "keepsake_trowel", 24f),
            ("weed_2", ValleyContent.Bed1, "keepsake_sign", 38f),
            ("weed_3", ValleyContent.Bed2, "keepsake_gloves", 52f),
        };
        Vector3 step = frame.At("npc_gardener_step");
        for (int i = 0; i < beds.Length; i++)
        {
            GameObject weeds = frame.TalkSpot($"Overgrown bed {i}", frame.At(beds[i].marker) + ValleyFrameBuilder.Px(0f, 6f), 40f, 10f,
                "Xem luống cỏ", $"Bed{i}", $"overgrown_bed_{i}");
            frame.Gate($"Bed {i} is still overgrown", null, new[] { beds[i].flag }, new[] { weeds });
            GameObject keepsake = frame.Thing($"Keepsake {i}", beds[i].keepsake, step + ValleyFrameBuilder.Px(beds[i].porchX, -10f));
            frame.Gate($"Keepsake {i} by the porch", beds[i].flag, new[] { keepsake });
        }
    }

    /// <summary>The planting spot in the middle of the gardener's plot.</summary>
    static void BuildPlantingSpot(ValleyFrameBuilder.Frame frame)
    {
        ValleyContent.Assets c = frame.Valley;
        Vector3 position = frame.At("planting_spot");
        var spot = new GameObject("PlantingSpot (garden_hope)");
        spot.transform.SetParent(frame.Logic, false);
        spot.transform.position = position;
        LevelBuilder.AddFootprint(spot, 28, 18, 0, 0, true);

        GameObject empty = LevelBuilder.SpriteObject("Soil", spot.transform, frame.Item("soil_patch"), position + new Vector3(0f, -0.1f, 0f), -50);
        GameObject bloom = LevelBuilder.SpriteObject("Moonpetal", spot.transform, frame.Item("moonpetal_big"), position, 0);
        var light = new GameObject("Glow", typeof(Light2D));
        light.transform.SetParent(bloom.transform, false);
        light.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        var glow = light.GetComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(0.78f, 0.7f, 1f);
        glow.intensity = 1.2f;
        glow.pointLightOuterRadius = 2.2f;
        glow.pointLightInnerRadius = 0.2f;

        var planting = spot.AddComponent<PlantingSpot>();
        var so = new SerializedObject(planting);
        so.FindProperty("uniqueId").stringValue = "garden_hope";
        so.FindProperty("seedItem").objectReferenceValue = c.GlowSeed;
        so.FindProperty("seedAmount").intValue = 1;
        so.FindProperty("consumeSeed").boolValue = true;
        SerializedProperty helpers = so.FindProperty("possibleHelpers");
        helpers.arraySize = 1;
        helpers.GetArrayElementAtIndex(0).objectReferenceValue = c.Gardener;
        SerializedProperty requirements = so.FindProperty("requirements");
        requirements.arraySize = 1;
        requirements.GetArrayElementAtIndex(0).FindPropertyRelative("area").stringValue = "Garden";
        requirements.GetArrayElementAtIndex(0).FindPropertyRelative("minimum").intValue = 1;
        so.FindProperty("notReadyDialogue").objectReferenceValue = c.Dialogues["PlantNotReady"];
        so.FindProperty("bloomDialogue").objectReferenceValue = c.Dialogues["PlantBloom"];
        so.FindProperty("emptyVisual").objectReferenceValue = empty;
        so.FindProperty("bloomedVisual").objectReferenceValue = bloom;
        so.ApplyModifiedPropertiesWithoutUndo();
        bloom.SetActive(false);
    }
}
