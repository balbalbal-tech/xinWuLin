using System.Security.Cryptography;
namespace Jianxia2.Shared;

// NEW opt-in world-array cache protocol; not the original Unity or native GS wire.
// Hashes are content references, never ownership credentials or command receipts.
public sealed record CombatTestWorldSyncRequest
{
    public int Version { get; init; } = 1;
    public string KnownCombatEpoch { get; init; } = "";
    public string InventoryHash { get; init; } = "";
    public string MonsterHash { get; init; } = "";
}
public sealed record CombatTestWorldSyncDomain
{
    public string Mode { get; init; } = "snapshot";
    public string Hash { get; init; } = "";
    public int Count { get; init; }
}
public sealed record CombatTestWorldSyncReply
{
    public int Version { get; init; } = 1;
    public CombatTestWorldSyncDomain Inventory { get; init; } = new();
    public CombatTestWorldSyncDomain Monsters { get; init; } = new();
}
public static class CombatTestWorldSyncCodec
{
    public const int Version = 1, MaximumMetadataBytes = 512, MaximumPayloadBytes = 65531;
    public static bool IsHash(string? value) => Hex(value,64);
    private static bool Hex(string? value,int length) => value is not null && value.Length == length &&
        value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static bool ValidRequest(CombatTestWorldSyncRequest? q) => q is not null && q.Version == Version &&
        (q.KnownCombatEpoch == "" || Hex(q.KnownCombatEpoch,32)) &&
        (q.InventoryHash == "" || IsHash(q.InventoryHash)) && (q.MonsterHash == "" || IsHash(q.MonsterHash));
    public static bool ValidMetadata(CombatTestWorldSyncReply? r) => r is not null && r.Version == Version &&
        Domain(r.Inventory,69) && Domain(r.Monsters,CombatTestDeployment.DenseCount) &&
        WireJson.Encode(r).Length <= MaximumMetadataBytes;
    private static bool Domain(CombatTestWorldSyncDomain? d,int maximum) => d is not null &&
        d.Mode is "snapshot" or "unchanged" && IsHash(d.Hash) && d.Count >= 0 && d.Count <= maximum;
    private static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(WireJson.Encode(value))).ToLowerInvariant();
    public static string InventoryHash(CombatTestState state) => Hash(new {
        state.ItemCatalogSha256, state.InventoryFreeCells, state.InventoryWeight,
        state.InventoryMaximumWeight, state.EquippedWeaponType,
        Items = state.Items.OrderBy(i => i.InstanceId).ToArray()
    });
    public static string MonsterHash(CombatTestState state) => Hash(new {
        state.Map,
        Combat = state.Combat is not {} c ? null : new {
            c.PolicyId, c.Epoch, c.RulesSha256, c.SourceCatalogSha256, c.DeploymentId,
            c.GsMap, c.ClientMap, Monsters = c.Monsters.OrderBy(m => m.EntityId).ToArray()
        }
    });
    public static CombatTestWorldSyncReply Snapshot(CombatTestState state) => new() {
        Inventory = new() { Hash = InventoryHash(state), Count = state.Items.Count },
        Monsters = new() { Hash = MonsterHash(state), Count = state.Combat?.Monsters.Count ?? 0 }
    };
}
