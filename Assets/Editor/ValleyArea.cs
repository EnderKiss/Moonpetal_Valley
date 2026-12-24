/// <summary>
/// One frame (scene) of the valley, or of another region built the same way (the river: RiverArea, the forest: ForestArea). Subclasses say how big the frame is, where its exits are,
/// and add the frame's own content in Populate. ValleyFrameBuilder does everything they share.
/// Layout: Assets/Art/Environment/{Region}/{Id}/{Id}.json (from Tools/ArtScripts/{region}_{id}_map.py).
/// Scene: Assets/Scenes/{Region}_{Id}.unity.
/// </summary>
public abstract class ValleyArea
{
    public enum Side { Top, Bottom, Left, Right, Inside }

    /// <summary>
    /// A way out of the frame. Target is another frame's Id (a walk-in edge, wired by the builder)
    /// or any other name such as "River" or "Greenhouse" (the area wires those itself).
    /// At is the tile along the side; for Inside it is (At, AtY) inside the map.
    /// The layout gets two markers per exit: exit_{Target} (trigger) and from_{Target} (spawn).
    /// With a Prompt the exit is a door the player uses with the interact button (shown with that prompt);
    /// without one it is walked through.
    /// </summary>
    public class Exit
    {
        public string Target;
        public Side Side;
        public int At;
        public int AtY;
        public string Prompt;

        public Exit(string target, Side side, int at, int atY = 0, string prompt = null)
        {
            Target = target;
            Side = side;
            At = at;
            AtY = atY;
            Prompt = prompt;
        }
    }

    public abstract string Id { get; }
    /// <summary>Size in tiles, at most 48 x 30.</summary>
    public abstract int Width { get; }
    public abstract int Height { get; }
    public abstract Exit[] Exits { get; }

    /// <summary>The region the frame belongs to: the prefix of its scene and the folder of its layout.</summary>
    public virtual string Region => "Valley";
    /// <summary>Tiles/ and Props/ of the region. Props missing there are taken from the valley's shared folder.</summary>
    public virtual string ArtFolder => ValleyFrameBuilder.SharedArt;

    /// <summary>
    /// A light that never changes (the forest is always night). Null: the frame follows the story's
    /// time of day (TimeOfDay).
    /// </summary>
    public virtual UnityEngine.Color? FixedLight => null;
    public virtual float FixedLightIntensity => 1f;

    public string SceneName => Region + "_" + Id;
    public string ScenePath => $"Assets/Scenes/{SceneName}.unity";
    public string LayoutFile => $"Assets/Art/Environment/{Region}/{Id}/{Id}.json";

    /// <summary>Adds the frame's own content (locks, signs, story triggers, NPC markers later).</summary>
    public virtual void Populate(ValleyFrameBuilder.Frame frame) { }
}
