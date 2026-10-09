using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.FactionTravel;

internal sealed class StoredFactionTravel
{
    [JsonRequired] public int Version { get; set; } = 1;
    [JsonRequired] public string Policy { get; set; } = FactionTravelContract.Policy;
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public List<FactionTravelReceipt> Receipts { get; set; } = [];
}
internal sealed record FactionTravelRequest(string OperationId, string Action, int Generation,
    long ExpectedActorRevision, long ExpectedPlayerRevision, string MovementSession);
internal sealed record FactionTravelReceiptData(uint CharacterId, FactionTravelRequest Request, long UnixMs,
    AdventurePosition BeforePosition, AdventurePosition AfterPosition, int BeforeFightState, int AfterFightState,
    string BeforeProfile, string AfterProfile, string BeforeSemanticSha256, string AfterSemanticSha256,
    long ActorRevision, long PlayerRevision, string JourneyId, string PreviousSha256);
internal sealed record FactionTravelReceipt(FactionTravelReceiptData Data, string Sha256);

// NEW bounded, append-only round-trip journal. Missing on legacy saves means precisely
// the old map100 contract. Original quest, learned skill and growth history is untouched.
internal static class FactionTravelPolicy
{
    internal const int MaximumReceipts = 64;
    internal const int ReturnReserveBytes = 16 * 1024;
    internal static bool IdValid(string? value) => value is { Length: 32 } && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json))).ToLowerInvariant();
    internal static FactionTravelReceipt Receipt(FactionTravelReceiptData data) => new(data, Hash(data));
    internal static FactionTravelReceipt? Last(StoredAdventurePlayer p) => p.FactionTravel?.Receipts.LastOrDefault();
    internal static bool Away(StoredAdventurePlayer p) => Last(p)?.Data.Request.Action == FactionTravelContract.Depart;
    internal static int ReservedRevisions(StoredAdventurePlayer p) => Away(p) ? 1 : 0;
    internal static long ReserveBytes(OnlineState s) => checked((long)s.AdventurePlayers.Values.Count(Away) * ReturnReserveBytes);
    internal static AdventureMapDescriptor Descriptor(int map) => map switch
    { 100 => AdventureMapCatalog.Quanzhou, 204 => AdventureMapCatalog.Shaolin, _ => throw new InvalidDataException("travel_map_domain") };
    internal static bool PositionDomain(AdventurePosition p) => p.Map == 100 ? AdventureInitialPolicy.PositionDomain(p) :
        p.Map == 204 && p.XQ16 is >= 0 and <= (long)ushort.MaxValue * AdventurePosition.Scale &&
        p.YQ16 is >= 0 and <= (long)ushort.MaxValue * AdventurePosition.Scale;
    internal static bool CurrentBindingValid(StoredAdventurePlayer p)
    {
        if (p.FactionTravel is null) return p.MovementProfileId == AdventureInitialPolicy.MovementId &&
            p.MovementProfileRevision == AdventureInitialPolicy.MovementRevision && AdventureInitialPolicy.PositionDomain(p.Position);
        int map = Away(p) ? 204 : 100;
        var d = Descriptor(map);
        return p.Position.Map == map && PositionDomain(p.Position) && p.MovementProfileId == d.PolicyId && p.MovementProfileRevision == d.PolicyRevision;
    }
    internal static void Validate(StoredAdventurePlayer p, LearningActor actor)
    {
        var journal = p.FactionTravel;
        if (journal is null) return;
        Require(journal.Version == 1 && journal.Policy == FactionTravelContract.Policy && journal.CharacterId == p.CharacterId &&
            journal.Generation == p.CharacterGeneration && journal.Receipts is { Count: >= 1 and <= MaximumReceipts }, "schema");
        HashSet<string> ids = [];
        string previous = ""; FactionTravelReceiptData? departure = null;
        long playerRevision = 0, actorRevision = 0, time = p.CreatedUtc.ToUnixTimeMilliseconds();
        FactionTravelReceiptData? previousData = null;
        for (int i = 0; i < journal.Receipts.Count; i++)
        {
            var r = journal.Receipts[i]; Require(r?.Data is not null, "receipt_null"); var d = r!.Data; var q = d.Request;
            Require(q is not null && d.CharacterId == p.CharacterId && q.Generation == p.CharacterGeneration &&
                IdValid(q.OperationId) && ids.Add(q.OperationId) && IdValid(q.MovementSession) &&
                q.ExpectedActorRevision > 0 && q.ExpectedActorRevision < long.MaxValue &&
                q.ExpectedPlayerRevision > 0 && q.ExpectedPlayerRevision < AdventureInitialPolicy.MaximumRevision &&
                d.ActorRevision == q.ExpectedActorRevision + 1 && d.PlayerRevision == q.ExpectedPlayerRevision + 1 &&
                d.ActorRevision > actorRevision && d.PlayerRevision > playerRevision && d.ActorRevision <= actor.Revision && d.PlayerRevision <= p.Revision &&
                d.UnixMs >= time && d.UnixMs <= DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() &&
                d.PreviousSha256 == previous && r.Sha256 == Hash(d) && PositionDomain(d.BeforePosition) && PositionDomain(d.AfterPosition), "receipt");
            if(previousData is not null)
            {
                // Position moves always increment BOTH canonical revisions.
                // Other gameplay can increment revisions without moving, so only
                // equality proves that no intervening position write occurred.
                if(q.ExpectedPlayerRevision==previousData.PlayerRevision||q.ExpectedActorRevision==previousData.ActorRevision)
                    Require(d.BeforePosition==previousData.AfterPosition,"adjacent_position_revision");
                if(q.ExpectedActorRevision==previousData.ActorRevision)
                    Require(d.BeforeFightState==previousData.AfterFightState,"adjacent_fight_revision");
            }
            var before = Descriptor(d.BeforePosition.Map); var after = Descriptor(d.AfterPosition.Map);
            Require(d.BeforeProfile == before.PolicyId && d.AfterProfile == after.PolicyId &&
                d.BeforeSemanticSha256 == before.SemanticSha256 && d.AfterSemanticSha256 == after.SemanticSha256 &&
                d.BeforeFightState is 0 or 1 && d.AfterFightState is 0 or 1, "profile");
            if (i % 2 == 0)
            {
                Require(q.Action == FactionTravelContract.Depart && d.JourneyId == q.OperationId && d.BeforePosition.Map == 100 &&
                    d.AfterPosition == ShaolinTravelProfile.Arrival && d.AfterFightState == 1 && i < MaximumReceipts - 1, "departure");
                departure = d;
            }
            else
            {
                Require(q.Action == FactionTravelContract.Return && departure is not null && d.JourneyId == departure.JourneyId &&
                    d.BeforePosition.Map == 204 && d.BeforeFightState == 1 && d.AfterPosition == departure.BeforePosition &&
                    d.AfterFightState == departure.BeforeFightState, "return");
            }
            previous = r.Sha256; previousData = d; playerRevision = d.PlayerRevision; actorRevision = d.ActorRevision; time = d.UnixMs;
        }
        var last = previousData!;
        if(p.Revision==last.PlayerRevision||actor.Revision==last.ActorRevision)
            Require(p.Position==last.AfterPosition,"current_position_revision");
        if(actor.Revision==last.ActorRevision)
            Require(actor.Map==last.AfterPosition.Map&&actor.X==last.AfterPosition.ScriptX&&actor.Y==last.AfterPosition.ScriptY&&
                actor.Travel?.FightState==last.AfterFightState,"current_actor_revision");
        Require(CurrentBindingValid(p) && actor.Travel is not null && (!Away(p) || actor.Travel.FightState == 1), "current_binding");
        Require(p.Revision <= AdventureInitialPolicy.MaximumRevision - ReservedRevisions(p) && actor.Revision <= long.MaxValue - ReservedRevisions(p), "return_revision_reserve");
    }
    // Reciprocal history fence for the existing GS36 prefix replay. Nothing in an
    // old learning capture is rewritten. Every appended trip follows that capture.
    internal static bool RetainsHistory(StoredAdventurePlayer p, StoredAdventurePlayer old, long oldActorRevision, long learnedUnixMs)
    {
        var before = old.FactionTravel?.Receipts; var current = p.FactionTravel?.Receipts;
        if (before is not null && (current is null || current.Count < before.Count ||
            before.Where((r, i) => Hash(r) != Hash(current[i])).Any())) return false;
        if (old.FactionTravel is not null && (p.FactionTravel!.Policy != old.FactionTravel.Policy ||
            p.FactionTravel.Version != old.FactionTravel.Version || p.FactionTravel.CharacterId != old.FactionTravel.CharacterId ||
            p.FactionTravel.Generation != old.FactionTravel.Generation)) return false;
        var appended = (current ?? []).Skip(before?.Count ?? 0).ToArray();
        if (appended.Any(r => r.Data.Request.ExpectedPlayerRevision <= old.Revision ||
            r.Data.Request.ExpectedActorRevision <= oldActorRevision || r.Data.UnixMs < learnedUnixMs)) return false;
        return p.MovementProfileId == old.MovementProfileId && p.MovementProfileRevision == old.MovementProfileRevision ||
            appended.Length > 0 && appended[0].Data.BeforeProfile == old.MovementProfileId && CurrentBindingValid(p);
    }
    private static void Require([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool condition, string suffix) { if (!condition) throw new InvalidDataException("travel_" + suffix); }
}
