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
public sealed record OrdinaryCraftingOffer(OrdinaryCraftingRecipe Recipe, bool CanStart, string Code);
public sealed record OrdinaryCraftingPending(string CraftRequestId, long StartedUnixMs, long DueUnixMs, [property: JsonRequired] int RecipeId = 1);
public sealed record OrdinaryCraftingReceipt(string CraftRequestId, string Status, string Code, long ItemInstanceId, [property: JsonRequired] int RecipeId = 1);
public sealed record OrdinaryCraftingState(uint CharacterId, int Generation, long ActorRevision, long PlayerRevision,
    bool Adopted, string PolicyId, int PolicyVersion, int Stamina, int MaximumStamina, int ReservedStamina,
    int AvailableStamina, bool CanStart, string Code, OrdinaryCraftingRecipe Recipe,
    OrdinaryCraftingPending? Pending, OrdinaryCraftingReceipt? LastReceipt, IReadOnlyList<OrdinaryCraftingOffer>? Offers = null)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryRestState? Rest {get;init;}
    // Read-only saved inventory observation, not a reservation or crafting permission.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? BagFreeCells {get;init;}
}
public sealed record OrdinaryCraftingReply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public OrdinaryCraftingState? State { get; init; }
}

// NEW finite two-recipe contract for new saves. No migration, healing or stacking.
public static class OrdinaryCraftingDefinitions
{
    public const string Policy = "new-known-ordinary-recipe1-2-stamina100-3000ms-singleton-v2";
    public const int Version = 2;
    public static bool KnownId(int id) => id is 1 or 2;
    public static OrdinaryCraftingRecipe Recipe(int id) => id switch
    {
        1 => new(1,"窝头",1,"家传技艺",1,1,2,0,3000,54,"unknown",1,1,1,0,999),
        2 => new(2,"绷带",1,"家传技艺",1,1,10,0,3000,54,"unknown",1,0,1,0,999),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };
    public static bool Known(OrdinaryCraftingRecipe? recipe) => recipe is not null && KnownId(recipe.Id) && recipe == Recipe(recipe.Id);
    public static OrdinaryCraftingState? Select(OrdinaryCraftingState? state, int recipeId)
    {
        var offer = state?.Offers?.SingleOrDefault(x => x.Recipe.Id == recipeId);
        return offer is null ? null : state! with { Recipe = offer.Recipe, CanStart = offer.CanStart, Code = offer.Code };
    }
    public static bool KnownPolicy(OrdinaryCraftingState s)=>
        s.PolicyId==Policy&&s.PolicyVersion==Version&&s.Rest is null ||
        s.PolicyId==OrdinaryRestDefinitions.Policy&&s.PolicyVersion==OrdinaryRestDefinitions.PolicyVersion&&
        s.MaximumStamina==OrdinaryRestDefinitions.MaximumStamina&&OrdinaryRestDefinitions.Known(s.Rest,s.ActorRevision,s.PlayerRevision)&&
        (s.Rest!.Pending is null||s.Adopted&&s.Pending is null)&&
        (!s.Rest.CanStart||s.Adopted&&s.Pending is null&&s.Stamina<OrdinaryRestDefinitions.MaximumStamina);
    public static bool KnownOffers(OrdinaryCraftingState s) => s.Offers is { Count: 2 } &&
        s.Offers[0] is { } first && s.Offers[1] is { } second && first.Recipe == Recipe(1) && second.Recipe == Recipe(2) &&
        s.Offers.All(o => o.Code is { Length: <= 256 } && (!o.CanStart || o.Code.Length == 0 && s.Pending is null && s.Rest?.Pending is null && s.AvailableStamina >= o.Recipe.StaminaCost));
}
