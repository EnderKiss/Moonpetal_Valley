using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds Elowen's animation clips and 8-direction Animator Controller from the
/// sliced sprite sheets, then hooks them up to the Player in the open scene.
/// Menu: Moonpetal > Elowen > Build Animations And Apply To Player
/// </summary>
public static class ElowenAnimationBuilder
{
    const string ArtFolder = ElowenSpriteImporter.ArtFolder;
    const string AnimFolder = ArtFolder + "/Animations";
    const string IdleSheet = ArtFolder + "/Elowen_Idle.png";
    const string WalkSheet = ArtFolder + "/Elowen_Walk.png";
    const string ControllerPath = AnimFolder + "/Elowen.controller";

    public const string MoveXParam = "MoveX";
    public const string MoveYParam = "MoveY";
    public const string SpeedParam = "Speed";
    const float MoveThreshold = 0.01f;

    // Facing vectors matching ElowenSpriteImporter.Directions (S, SE, E, NE, N, NW, W, SW).
    static readonly Vector2[] DirectionVectors =
    {
        new Vector2(0f, -1f),
        new Vector2(0.7071f, -0.7071f),
        new Vector2(1f, 0f),
        new Vector2(0.7071f, 0.7071f),
        new Vector2(0f, 1f),
        new Vector2(-0.7071f, 0.7071f),
        new Vector2(-1f, 0f),
        new Vector2(-0.7071f, -0.7071f),
    };

    // Walk: 4 frames at 8 fps.
    static readonly int[] WalkFrames = { 0, 1, 2, 3 };
    static readonly float[] WalkTimes = { 0f, 0.125f, 0.25f, 0.375f };
    const float WalkLength = 0.5f;

    // Idle: slow breathing (frame 0 up, frame 2 down) with a short blink (frame 3).
    static readonly int[] IdleFrames = { 0, 2, 0, 2, 0, 3, 2 };
    static readonly float[] IdleTimes = { 0f, 0.5f, 1.0f, 1.5f, 2.0f, 2.5f, 2.65f };
    const float IdleLength = 3.0f;

    [MenuItem("Moonpetal/Elowen/Build Animations And Apply To Player")]
    static void BuildAndApply()
    {
        var controller = BuildAnimations();
        if (controller != null)
            ApplyToPlayer(controller);
    }

    public static AnimatorController BuildAnimations()
    {
        var idleSprites = LoadSprites(IdleSheet);
        var walkSprites = LoadSprites(WalkSheet);
        if (idleSprites == null || walkSprites == null)
            return null;

        EnsureFolder(AnimFolder);

        var idleClips = new AnimationClip[DirectionVectors.Length];
        var walkClips = new AnimationClip[DirectionVectors.Length];
        for (int i = 0; i < DirectionVectors.Length; i++)
        {
            string dir = ElowenSpriteImporter.Directions[i];
            idleClips[i] = CreateClip($"Elowen_Idle_{dir}", idleSprites, "Elowen_Idle", dir,
                IdleFrames, IdleTimes, IdleLength);
            walkClips[i] = CreateClip($"Elowen_Walk_{dir}", walkSprites, "Elowen_Walk", dir,
                WalkFrames, WalkTimes, WalkLength);
            if (idleClips[i] == null || walkClips[i] == null)
                return null;
        }

        var controller = CreateController(idleClips, walkClips);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Elowen] Built 16 clips and {ControllerPath}");
        return controller;
    }

    static Dictionary<string, Sprite> LoadSprites(string sheetPath)
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(sheetPath).OfType<Sprite>().ToList();
        if (sprites.Count == 0)
        {
            // The sheet may have been imported before the importer script compiled.
            AssetDatabase.ImportAsset(sheetPath, ImportAssetOptions.ForceUpdate);
            sprites = AssetDatabase.LoadAllAssetsAtPath(sheetPath).OfType<Sprite>().ToList();
        }

        if (sprites.Count == 0)
        {
            Debug.LogError($"[Elowen] No sprites found in {sheetPath}. Check that the file exists and is sliced.");
            return null;
        }

        return sprites.ToDictionary(s => s.name);
    }

    static AnimationClip CreateClip(string clipName, Dictionary<string, Sprite> sprites, string sheetName,
        string direction, int[] frames, float[] times, float length)
    {
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i < frames.Length; i++)
        {
            string spriteName = $"{sheetName}_{direction}_{frames[i]}";
            if (!sprites.TryGetValue(spriteName, out var sprite))
            {
                Debug.LogError($"[Elowen] Missing sprite {spriteName}");
                return null;
            }
            keys[i] = new ObjectReferenceKeyframe { time = times[i], value = sprite };
        }
        // Closing key so the last frame holds until the loop point.
        keys[frames.Length] = new ObjectReferenceKeyframe { time = length, value = keys[frames.Length - 1].value };

        string path = $"{AnimFolder}/{clipName}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip { name = clipName };
            AssetDatabase.CreateAsset(clip, path);
        }

        clip.frameRate = 60f;
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        EditorUtility.SetDirty(clip);
        return clip;
    }

    static AnimatorController CreateController(AnimationClip[] idleClips, AnimationClip[] walkClips)
    {
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            AssetDatabase.DeleteAsset(ControllerPath);

        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter(new AnimatorControllerParameter
            { name = MoveXParam, type = AnimatorControllerParameterType.Float, defaultFloat = 0f });
        controller.AddParameter(new AnimatorControllerParameter
            { name = MoveYParam, type = AnimatorControllerParameterType.Float, defaultFloat = -1f });
        controller.AddParameter(new AnimatorControllerParameter
            { name = SpeedParam, type = AnimatorControllerParameterType.Float, defaultFloat = 0f });

        var stateMachine = controller.layers[0].stateMachine;

        var idleState = stateMachine.AddState("Idle");
        idleState.motion = CreateDirectionalTree(controller, "Idle", idleClips);

        var walkState = stateMachine.AddState("Walk");
        walkState.motion = CreateDirectionalTree(controller, "Walk", walkClips);

        stateMachine.defaultState = idleState;

        var toWalk = idleState.AddTransition(walkState);
        toWalk.hasExitTime = false;
        toWalk.duration = 0f;
        toWalk.AddCondition(AnimatorConditionMode.Greater, MoveThreshold, SpeedParam);

        var toIdle = walkState.AddTransition(idleState);
        toIdle.hasExitTime = false;
        toIdle.duration = 0f;
        toIdle.AddCondition(AnimatorConditionMode.Less, MoveThreshold, SpeedParam);

        EditorUtility.SetDirty(controller);
        return controller;
    }

    static BlendTree CreateDirectionalTree(AnimatorController controller, string treeName, AnimationClip[] clips)
    {
        var tree = new BlendTree
        {
            name = treeName,
            blendType = BlendTreeType.SimpleDirectional2D,
            blendParameter = MoveXParam,
            blendParameterY = MoveYParam,
            useAutomaticThresholds = false,
            hideFlags = HideFlags.HideInHierarchy
        };
        AssetDatabase.AddObjectToAsset(tree, controller);

        for (int i = 0; i < clips.Length; i++)
            tree.AddChild(clips[i], DirectionVectors[i]);

        return tree;
    }

    static void ApplyToPlayer(AnimatorController controller)
    {
        GameObject player = null;
        if (Selection.activeGameObject != null &&
            Selection.activeGameObject.GetComponent<PlayerController>() != null)
            player = Selection.activeGameObject;
        if (player == null)
        {
            var found = Object.FindAnyObjectByType<PlayerController>();
            if (found != null)
                player = found.gameObject;
        }

        if (player == null)
        {
            Debug.LogWarning("[Elowen] Animations built, but no GameObject with PlayerController was found in the open scene. " +
                             "Run Moonpetal > Setup Top-Down Scene first, then run this menu again.");
            return;
        }

        Undo.RegisterFullObjectHierarchyUndo(player, "Apply Elowen To Player");

        var spriteRenderer = player.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = Undo.AddComponent<SpriteRenderer>(player);
        var idleSprites = LoadSprites(IdleSheet);
        if (idleSprites != null && idleSprites.TryGetValue("Elowen_Idle_S_0", out var firstSprite))
            spriteRenderer.sprite = firstSprite;

        var animator = player.GetComponent<Animator>();
        if (animator == null)
            animator = Undo.AddComponent<Animator>(player);
        animator.runtimeAnimatorController = controller;

        if (player.GetComponent<PlayerAnimator>() == null)
            Undo.AddComponent<PlayerAnimator>(player);

        // Collider around the feet only, so Elowen can walk "behind" objects later.
        var box = player.GetComponent<BoxCollider2D>();
        if (box != null)
        {
            box.size = new Vector2(0.5f, 0.25f);
            box.offset = new Vector2(0f, 0.125f);
        }

        EditorSceneManager.MarkSceneDirty(player.scene);
        Selection.activeGameObject = player;
        Debug.Log($"[Elowen] Applied sprites and animator to '{player.name}'. Save the scene to keep the changes.");
    }

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
            return;
        string parent = System.IO.Path.GetDirectoryName(folder).Replace('\\', '/');
        string name = System.IO.Path.GetFileName(folder);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
