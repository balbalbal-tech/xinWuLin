using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.OrdinaryGrowth;

// Receipts are historical operations only. No current EXP/HP/Level/Potential copy.
internal sealed class StoredOrdinaryGrowth
{
    [JsonRequired] public string PolicyId { get; set; } = OrdinaryGrowthPolicy.Id;
    [JsonRequired] public int Version { get; set; } = 1;
    [JsonRequired] public string SourceSha256 { get; set; } = OrdinaryGrowthPolicy.SourceSha256;
    [JsonRequired] public string ModuleSha256 { get; set; } = Jianxia2.BusinessScripts.VerifiedPlayerGrowthEntry.ModuleSha256;
    [JsonRequired] public List<StoredOrdinaryGrowthReceipt> Receipts { get; set; } = [];
}
internal sealed class StoredOrdinaryGrowthReceipt
{
    [JsonRequired] public string RequestId { get; set; } = "";
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public long ExpectedActorRevision { get; set; }
    [JsonRequired] public long ExpectedPlayerRevision { get; set; }
    [JsonRequired] public int TargetLevel { get; set; }
    [JsonRequired] public long Cost { get; set; }
    [JsonRequired] public long PotentialGain { get; set; }
    [JsonRequired] public long AcceptedUnixMs { get; set; }
    [JsonRequired] public StoredOrdinaryGrowthTimer Timer { get; set; } = new();
}
internal sealed class StoredOrdinaryGrowthTimer
{
    [JsonRequired] public string ContextPolicy { get; set; } = OrdinaryGrowthPolicy.TimerContext;
    [JsonRequired] public long Handle { get; set; }
    [JsonRequired] public long DueUnixMs { get; set; }
    [JsonRequired] public bool Completed { get; set; }
    [JsonRequired] public long CompletedUnixMs { get; set; }
    [JsonRequired] public long CompletedActorRevision { get; set; }
    [JsonRequired] public long CompletedPlayerRevision { get; set; }
    // Sole explicit 2499 authority for this no-reading context, not player.Tasks.
    [JsonRequired] public long Task2499 { get; set; }
}
internal sealed record OrdinaryGrowthCaller(uint CharacterId, int Generation, string Account, long OwnerToken);
internal sealed record OrdinaryGrowthResult(bool Accepted, bool Saved, string Code, bool WasReplay = false);

internal static class OrdinaryGrowthPolicy
{
    internal const string Id = "new-ordinary-manual1-12-one-shot1000ms-v1";
    internal const string TimerContext = "new-owned-empty-book11-nil-no-reading-task2499-zero-v1";
    internal const string SourceSha256 = "48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511";
    internal const string ExtendedId = "new-ordinary-manual1-48-one-shot1000ms-v2";
    internal const int LegacyMaximumLevel = 12;
    internal const int MaximumLevel = 48, TimerDelayMs = 1000, TimerReserveBytes = 2048;
    // Cold validation constants are checked against every admitted source row at startup.
    internal static readonly long[] Costs = [0, 0, 10, 20, 40, 80, 140, 245, 429, 643, 965, 1302, 1758, 2373, 3086, 3857, 4725, 5670, 6662, 7661, 8695, 9782, 11005, 12381, 13928, 15669, 17628, 19832, 22311, 25099, 28237, 32049, 36375, 41286, 46860, 53186, 60366, 68515, 77765, 88263, 100178, 117710, 138309, 162513, 190953, 224369, 263634, 309770, 363980];
    internal static long Potential(int target) => target / 10 + 3;
    internal static bool RequestValid(string? id) => id is { Length: >= 1 and <= 64 } &&
        id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.');
}
