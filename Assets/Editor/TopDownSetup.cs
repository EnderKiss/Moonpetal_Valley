using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class TopDownSetup
{
    [MenuItem("Moonpetal/Setup Top-Down Scene")]
    static void Setup()
    {
        var player = new GameObject("Player");
        // built-in placeholder sprite; swap for real art
        player.AddComponent<SpriteRenderer>().sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        player.AddComponent<BoxCollider2D>();
        var body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 0;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        player.AddComponent<PlayerController>();
        Undo.RegisterCreatedObjectUndo(player, "Setup Top-Down Scene");

        var cam = Camera.main;
        if (cam != null) Undo.AddComponent<CameraFollow>(cam.gameObject).target = player.transform;

        var grid = new GameObject("Grid", typeof(Grid));
        var ground = new GameObject("Ground", typeof(Tilemap), typeof(TilemapRenderer));
        ground.transform.SetParent(grid.transform);
        Undo.RegisterCreatedObjectUndo(grid, "Setup Top-Down Scene");

        Selection.activeGameObject = player;
    }
}
