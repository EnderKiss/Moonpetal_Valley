using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static ValleySceneBuilder;

/// <summary>
/// Forest frame 2: the moonlit glade. Moonlight falls into a pool; three stone mirrors must be turned
/// so the beam runs from the pool to the moonstone. Then the mist that fills the cleft in the northern
/// ledge (the way to the ruins) clears.
/// Layout: Tools/ArtScripts/forest_glade_map.py.
/// </summary>
public class ForestGladeArea : ForestArea
{
    const string BeamMaterialPath = "Assets/Art/Materials/MoonBeam.mat";

    public override string Id => "Glade";
    public override int Width => 40;
    public override int Height => 28;
    public override Exit[] Exits => new[]
    {
        new Exit("Entrance", Side.Bottom, 20),
        new Exit("Ruins", Side.Top, 20),
    };

    protected override void Build(ValleyFrameBuilder.Frame frame, ForestContent.Assets f)
    {
        Transform logic = frame.Logic;
        LevelBuilder.Level level = frame.Level;
        SoundSetup.Cues sounds = SoundSetup.LoadOrCreate();

        // Moonlight falling through the canopy.
        GameObject pool = LevelBuilder.SpriteObject("Moon pool", logic, frame.Art("moon_pool"), frame.At("moon_pool"), -40);
        LevelBuilder.AddFootprint(pool, 36, 18, 0, 2, true);
        Talk(pool, "Nhìn vệt trăng", f.Dialogues["MoonPool"]);
        Glow(pool, new Color(0.75f, 0.8f, 1f), 0.9f, 2.4f, 0.35f);

        var sprites = new Sprite[4];
        string[] dirs = { "N", "E", "S", "W" };
        for (int i = 0; i < 4; i++)
            sprites[i] = frame.Art($"mirror_{dirs[i]}");

        // Each mirror must face the next one: pool -> east -> north -> west -> moonstone.
        MoonMirror.Direction[] start = { MoonMirror.Direction.North, MoonMirror.Direction.West, MoonMirror.Direction.South };
        MoonMirror.Direction[] correct = { MoonMirror.Direction.East, MoonMirror.Direction.North, MoonMirror.Direction.West };
        var mirrors = new List<MoonMirror>();
        for (int i = 0; i < 3; i++)
        {
            GameObject go = LevelBuilder.SpriteObject($"Mirror {i}", logic, sprites[(int)start[i]], frame.At($"mirror_{i}"), 0);
            LevelBuilder.AddFootprint(go, 14, 8, 0, 0, false);
            AudioSource source = SoundSetup.EnsureSource(go);
            var mirror = go.AddComponent<MoonMirror>();
            var so = new SerializedObject(mirror);
            SetList(so.FindProperty("sprites"), sprites);
            so.FindProperty("facing").enumValueIndex = (int)start[i];
            so.FindProperty("correct").enumValueIndex = (int)correct[i];
            so.FindProperty("spriteRenderer").objectReferenceValue = go.GetComponent<SpriteRenderer>();
            so.FindProperty("turnSound").objectReferenceValue = sounds.Interact;
            so.FindProperty("soundSource").objectReferenceValue = source;
            so.ApplyModifiedPropertiesWithoutUndo();
            mirrors.Add(mirror);
        }

        Vector3 stoneAt = frame.At("moonstone");
        GameObject stone = LevelBuilder.SpriteObject("Moonstone", logic, frame.Art("moonstone"), stoneAt, 0);
        LevelBuilder.AddFootprint(stone, 14, 8, 0, 0, false);
        Talk(stone, "Xem viên đá", f.Dialogues["Moonstone"]);
        GameObject stoneLit = LevelBuilder.SpriteObject("Moonstone (lit)", stone.transform, frame.Art("moonstone_lit"), stoneAt, 1);
        Gate(logic, "Moonstone lights up", new[] { ForestContent.Moonlight }, null, new[] { stoneLit }, null);
        Light2D stoneLight = Glow(stone, new Color(0.8f, 0.75f, 1f), 1.3f, 3f, 0.5f);

        var beamGo = new GameObject("Moon beam", typeof(LineRenderer));
        beamGo.transform.SetParent(logic, false);
        var line = beamGo.GetComponent<LineRenderer>();
        line.sharedMaterial = BeamMaterial();
        line.widthMultiplier = 0.07f;
        line.startColor = new Color(0.85f, 0.88f, 1f, 0.85f);
        line.endColor = new Color(0.8f, 0.75f, 1f, 0.6f);
        line.numCapVertices = 2;
        line.sortingOrder = 30;
        line.useWorldSpace = true;
        var sourcePoint = new GameObject("Beam source").transform;
        sourcePoint.SetParent(beamGo.transform, false);
        sourcePoint.position = frame.At("moon_pool") + new Vector3(0f, 0.2f, 0f);

        var beam = beamGo.AddComponent<MoonBeam>();
        var bso = new SerializedObject(beam);
        bso.FindProperty("source").objectReferenceValue = sourcePoint;
        SetList(bso.FindProperty("mirrors"), mirrors);
        bso.FindProperty("target").objectReferenceValue = stone.transform;
        bso.FindProperty("targetLight").objectReferenceValue = stoneLight;
        bso.FindProperty("solvedFlag").stringValue = ForestContent.Moonlight;
        bso.ApplyModifiedPropertiesWithoutUndo();

        // The mist sealing the way to the ruins.
        LevelBuilder.Marker mistMarker = level.M("mist");
        GameObject mist = LevelBuilder.SpriteObject("Mist", logic, frame.Art("mist_wall"), mistMarker.Position + new Vector3(0f, -mistMarker.Size.y / 2f, 0f), 5);
        GameObject mistBlock = Solid(logic, "Mist (blocks the way)", mistMarker);
        Talk(mistBlock, "Xem màn sương", f.Dialogues["Mist"]);
        Gate(logic, "Mist clears in the moonlight", null, new[] { ForestContent.Moonlight }, new[] { mist, mistBlock }, null);
    }

    static Material BeamMaterial()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(BeamMaterialPath);
        if (material != null)
            return material;
        UIBuildKit.EnsureFolder("Assets/Art/Materials");
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, BeamMaterialPath);
        return material;
    }
}
