using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW bounded crafting protocol, not original GS packet IDs. Completion is server-owned.
public static class OrdinaryCraftingOp
{
    public const ushort StateRequest = 2410, Start = 2411, Cancel = 2412, Reply = 2413, Changed = 2414;
}
public record OrdinaryCraftingCommand : Versioned
{
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public long ExpectedActorRevision { get; init; }
    [JsonRequired] public long ExpectedPlayerRevision { get; init; }
}
public sealed record OrdinaryCraftingStartRequest : OrdinaryCraftingCommand
{
    [JsonRequired] public int RecipeId { get; init; }
}
public sealed record OrdinaryCraftingCancelRequest : OrdinaryCraftingCommand
{
    [JsonRequired] public string CraftRequestId { get; init; } = "";
}
public sealed record OrdinaryCraftingRecipe(int Id, string Name, int FamilyId, string FamilyName,
    int RequiredLevel, int KnownLevel, int StaminaCost, int ExperienceGain, int DurationMs,
    int SourceMakeTime, string SourceMakeTimeUnit, int OutputGenre, int OutputDetail, int OutputParticular,
    int OutputWeight, int OutputMaximumStack);
public sealed record OrdinaryCraftingPending(string CraftRequestId, long StartedUnixMs, long DueUnixMs);
public sealed record OrdinaryCraftingReceipt(string CraftRequestId, string Status, string Code, long ItemInstanceId);
public sealed record OrdinaryCraftingState(uint CharacterId, int Generation, long ActorRevision, long PlayerRevision,
    bool Adopted, string PolicyId, int PolicyVersion, int Stamina, int MaximumStamina, int ReservedStamina,
    int AvailableStamina, bool CanStart, string Code, OrdinaryCraftingRecipe Recipe,
    OrdinaryCraftingPending? Pending, OrdinaryCraftingReceipt? LastReceipt);
public sealed record OrdinaryCraftingReply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public OrdinaryCraftingState? State { get; init; }
}
