/// <summary>
/// Names of the story flags used across the game. Use these constants instead of typing
/// strings by hand so a typo becomes a compile error.
/// </summary>
public static class FlagIds
{
    public const string KnowsKeeperRole = "knows_keeper_role";
    public const string KnowsFestival = "knows_festival";
    public const string KnowsRule = "knows_rule";
    public const string BridgeRepaired = "bridge_repaired";
    public const string PetalHope = "petal_hope";
    public const string PetalUnity = "petal_unity";
    public const string PetalKindness = "petal_kindness";

    // Prologue (Wen's apartment in the city)
    public const string PrologueLetterRead = "prologue_letter_read";
    public const string PrologueDone = "prologue_done";

    /// <summary>Flag that marks a world pickup (identified by its unique id) as already collected.</summary>
    public static string Picked(string uniqueId) => $"picked:{uniqueId}";
}
