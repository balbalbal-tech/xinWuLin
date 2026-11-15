using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
namespace Jianxia2.BusinessHost.OrdinaryProgression;

// An additive compatibility domain. Creation and growth v1 identities remain
// unchanged. This is NOT quest completion evidence or a native GS save signature.
internal sealed class StoredOrdinaryProgression
{
    [JsonRequired] public int Version { get; set; } = OrdinaryProgressionPolicy.Version;
    [JsonRequired] public string PolicyId { get; set; } = OrdinaryProgressionPolicy.Id;
    [JsonRequired] public string SourceSha256 { get; set; } = OrdinaryProgressionPolicy.SourceSha256;
    [JsonRequired] public string CreationSha256 { get; set; } = "";
    [JsonRequired] public string RequestId { get; set; } = "";
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public long ExpectedActorRevision { get; set; }
    [JsonRequired] public long ExpectedPlayerRevision { get; set; }
    [JsonRequired] public long AcceptedUnixMs { get; set; }
    [JsonRequired] public int FromSect { get; set; }
    [JsonRequired] public int FromRoute { get; set; }
    [JsonRequired] public int ToSect { get; set; } = 1;
    [JsonRequired] public int ToRoute { get; set; }
    [JsonRequired] public int HistoricalReceiptCount { get; set; }
    [JsonRequired] public string HistoricalReceiptsSha256 { get; set; } = "";
    [JsonRequired] public long EarnedPotentialAtAdoption { get; set; }
    // This domain explicitly admits no allocations. A future allocator/reset
    // needs its own actual spend/refund ledger, never fabricated base stats.
    [JsonRequired] public long AllocatedPotential { get; set; }
}
internal sealed record OrdinaryProgressionRequest(string RequestId, int Generation, long ExpectedActorRevision, long ExpectedPlayerRevision);
internal sealed record OrdinaryProgressionResult(bool Accepted, bool Saved, string Code, bool WasReplay = false);
internal static class OrdinaryProgressionPolicy
{
    internal const int Version = 2;
    internal const int Quest283Version = 3;
    internal const string Quest283Id = "new-ordinary-quest283-actual-history-shaolin-v3";
    internal const string Id = "new-ordinary-growth-compatibility-shaolin-profile-v2";
    // Original gtask_prize.txt identity; prize783 is SetPlayerFaction(1).
    internal const string SourceSha256 = "2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f";
    internal static string HistoryDigest(IEnumerable<StoredOrdinaryGrowthReceipt> receipts) =>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(receipts.ToArray(), BusinessStore.Json));
    internal static bool GrowthProfileValid(StoredAdventurePlayer player) =>
        player.Route == 0 && player.MaxHp == AdventureInitialPolicy.InitialHp && (player.CombatResources is null || OrdinaryCombat.OrdinaryCombatTrainingPolicy.IsResourceShapeValid(player.CombatResources)) &&
        (player.OrdinaryProgression is null ? player.Sect == 0 : player.Sect == 1);
    internal static void Validate(OnlineState state)
    {
        foreach (var (id, p) in state.AdventurePlayers)
        {
            if (p.OrdinaryProgression is not { } m) continue;
            var a = state.Gameplay.Actors[id]; var growth = p.OrdinaryGrowth;
            bool quest283 = m.Version == Quest283Version && m.PolicyId == Quest283Id && p.Quest283?.Completion is not null;
            var receipts = growth?.Receipts ?? [];
            int minimum = quest283 ? 0 : 9;
            if ((!quest283 && (m.Version != Version || m.PolicyId != Id)) || m.SourceSha256 != SourceSha256 ||
                !AdventureInitialPolicy.ProfileValid(p) || p.Gender != "male" || m.CreationSha256 != p.PolicySha256 ||
                m.Generation != p.CharacterGeneration || m.Generation != a.Generation || !OrdinaryGrowthPolicy.RequestValid(m.RequestId) ||
                m.FromSect != 0 || m.FromRoute != 0 || m.ToSect != 1 || m.ToRoute != 0 || !GrowthProfileValid(p) ||
                state.CombatSkills.ContainsKey(id) || (state.ActiveSkills.ContainsKey(id)&&!ActiveSkills.ActiveSkillService.IsOrdinaryOwner(state,id)) ||
                receipts.Count < minimum || receipts.Count > OrdinaryGrowthPolicy.MaximumLevel - 1 || m.HistoricalReceiptCount < minimum || m.HistoricalReceiptCount > 11 ||
                (receipts.Count == 0 && (growth is not null || a.Level != 1 || a.Potential != 0)) ||
                m.HistoricalReceiptCount > receipts.Count || receipts.Any(r => r is null || r.Timer is null) ||
                m.ExpectedActorRevision < 1 || m.ExpectedActorRevision >= a.Revision ||
                m.ExpectedPlayerRevision < 1 || m.ExpectedPlayerRevision >= p.Revision ||
                m.AcceptedUnixMs < p.CreatedUtc.ToUnixTimeMilliseconds() || m.AcceptedUnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() ||
                m.AllocatedPotential != 0 || m.EarnedPotentialAtAdoption != receipts.Take(m.HistoricalReceiptCount).Sum(r => r.PotentialGain) ||
                a.Potential != receipts.Sum(r => r.PotentialGain) ||
                m.HistoricalReceiptsSha256 != HistoryDigest(receipts.Take(m.HistoricalReceiptCount)))
                throw new InvalidDataException("ordinary_progression_schema");
            foreach (var r in receipts.Take(m.HistoricalReceiptCount))
                if (!r.Timer.Completed || r.Timer.CompletedActorRevision > m.ExpectedActorRevision ||
                    r.Timer.CompletedPlayerRevision > m.ExpectedPlayerRevision || r.Timer.CompletedUnixMs > m.AcceptedUnixMs)
                    throw new InvalidDataException("ordinary_progression_history_fence");
            foreach (var r in receipts.Skip(m.HistoricalReceiptCount))
                if (r.ExpectedActorRevision <= m.ExpectedActorRevision || r.ExpectedPlayerRevision <= m.ExpectedPlayerRevision || r.AcceptedUnixMs < m.AcceptedUnixMs)
                    throw new InvalidDataException("ordinary_progression_future_growth_fence");
        }
    }
}
