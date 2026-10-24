using System.Globalization;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Authenticated server capability metadata, not a client grant command and not an item-use profile.
public sealed record SourceItemGrantCapability(int Genre, int Detail, int Particular, string Name, int Weight,
    int RequiredLevelMetadata, string Authority, string Commit, string SourcePath, long SourceBytes,
    string SourceSha256, string GitBlob, int PhysicalLine, string RowSha256, string SourceIdentity,
    string DefinitionIdentity, string PolicyIdentity, string PolicyId, string Mechanism,
    bool GrantOnly, bool CanEquip, bool CanUse, bool CombatStatsAvailable)
{
    // Source call shape, not inferred native binding/quality/default flags. Legacy definitions are raw11.
    public int SourceArgumentCount {get;init;} = 11;
    public int SourceEquipmentSlot {get;init;} public int EquipmentSlot {get;init;} public string EquipmentMechanism {get;init;}=""; }
public sealed record SourceItemTaskGrantBinding(int TaskId, int ActionSourceId, string TaskDefinitionIdentity,
    string DefinitionIdentity, string RawSourceArguments);
public sealed record SourceItemGrantReceiptView(uint OwnerId, int OwnerGeneration, long Sequence, int TaskId,
    int ActionSourceId, string TaskDefinitionIdentity, string OperationId, string RequestHash,
    long PlayerRevisionBefore, long PlayerRevisionAfter, long AcceptedMs, long InstanceId, int InstanceGeneration,
    int Quantity, int InitialBagCell, string SourceIdentity, string DefinitionIdentity, string CapabilityIdentity,
    string ReceiptIdentity);
// Map existing StarterStoryItemState to this value for validation; its original wire contract need not be replaced.
public sealed record SourceItemGrantBagEntry(long InstanceId, int InstanceGeneration, int Genre, int Detail,
    int Particular, string Name, int Quantity, int BagCell, int EquipmentSlot, int Weight,
    int RequiredLevelMetadata, string SourceCatalogSha256);

public static class SourceItemGrantContract
{
    public const string PolicyId = "NEW-source-item-capabilities-v2";
    public const string Mechanism = "NEW-singleton-source-items-v2";
    public const string Producer = "task-finish-source-item-v1";
    public const string NativeArgumentTail = "1,-1,-1,-1,-1,-1,-1";
    public const string PresentationKind = "NEW-text-placeholder-not-source-art";
    public static bool Hash(string? s) => s is { Length: 64 } && Hex(s);
    private static bool Hex(string s) => s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static string Digest(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    private static string N(long n) => n.ToString(CultureInfo.InvariantCulture);
    public static bool IsCapabilityValid(SourceItemGrantCapability? d)
    {
        if (d is null || d.Genre is < 0 or > 1_000_000 || d.Detail is < 0 or > 1_000_000 || d.Particular is < 0 or > 1_000_000 ||
            d.Name is not { Length: >= 1 and <= 128 } || d.Name.Any(char.IsControl) || d.Weight is < 0 or > 1_000_000 ||
            d.RequiredLevelMetadata is < 1 or > 99 || d.Authority != "balbalbal-tech/gs" || d.Commit is not { Length: 40 } || !Hex(d.Commit) ||
            d.SourcePath is not { Length: >= 1 and <= 512 } || d.SourcePath.StartsWith('/') || d.SourcePath.Contains('\\') ||
            d.SourcePath.Any(char.IsControl) || d.SourcePath.Split('/').Any(s => s.Length == 0 || s is "." or "..") ||
            d.SourceBytes is < 1 or > 32 * 1024 * 1024 || !Hash(d.SourceSha256) || d.GitBlob is not { Length: 40 } || !Hex(d.GitBlob) ||
            d.PhysicalLine < 2 || !Hash(d.RowSha256) || !Hash(d.SourceIdentity) || !Hash(d.DefinitionIdentity) || !Hash(d.PolicyIdentity) ||
            d.PolicyId != PolicyId || d.Mechanism != Mechanism ||
            d.SourceArgumentCount is not (4 or 11) || (d.SourceArgumentCount == 4 && !d.GrantOnly) || d.GrantOnly == d.CanEquip || d.CanUse || d.CombatStatsAvailable ||
            (d.CanEquip ? d.Genre!=0 || d.Detail!=0 || d.SourceEquipmentSlot!=2 || d.EquipmentSlot!=2 || d.EquipmentMechanism!=SourceItemLocationContract.Mechanism : d.SourceEquipmentSlot!=0 || d.EquipmentSlot!=0 || d.EquipmentMechanism.Length!=0)) return false;
        string source = Digest($"{d.Authority}\n{d.Commit}\n{d.SourcePath}\n{N(d.SourceBytes)}\n{d.SourceSha256}\n{d.GitBlob}\n{N(d.PhysicalLine)}\n{d.RowSha256}");
        return d.SourceIdentity == source && d.DefinitionIdentity == Digest($"{d.PolicyIdentity}\n{source}\n{CapabilityText(d)}\n1\n{ArgumentTail(d)}\n{N(d.Genre)},{N(d.Detail)},{N(d.Particular)}\n{d.Name}\n{N(d.Weight)}\n{N(d.RequiredLevelMetadata)}");
    }
    private static string ArgumentTail(SourceItemGrantCapability d) => d.SourceArgumentCount == 4 ? "" : NativeArgumentTail;
    public static string CapabilityText(SourceItemGrantCapability d)=>d.CanEquip ? $"grant,bag-view,equip-location\n{d.SourceEquipmentSlot}\n{d.EquipmentSlot}\n{d.EquipmentMechanism}" : "grant,bag-view\n0\n0\n";
    public static bool AreCapabilitiesValid(IReadOnlyList<SourceItemGrantCapability>? definitions, string expectedPolicyIdentity)
    {
        if (!Hash(expectedPolicyIdentity) || definitions is null || definitions.Count > 4096 || definitions.Any(d => !IsCapabilityValid(d) || d.PolicyIdentity != expectedPolicyIdentity)) return false;
        return definitions.Select(d => d.DefinitionIdentity).Distinct(StringComparer.Ordinal).Count() == definitions.Count &&
            definitions.Select(d => (d.Genre, d.Detail, d.Particular)).Distinct().Count() == definitions.Count;
    }
    public static bool IsTaskBindingValid(SourceItemTaskGrantBinding? b, IReadOnlyList<SourceItemGrantCapability> definitions)
    {
        if (definitions is null || definitions.Count > 4096 || definitions.Any(d => !IsCapabilityValid(d)) ||
            definitions.Select(d => d.DefinitionIdentity).Distinct(StringComparer.Ordinal).Count() != definitions.Count ||
            b is null || b.TaskId < 1 || b.ActionSourceId < 1 || !Hash(b.TaskDefinitionIdentity) || !Hash(b.DefinitionIdentity)) return false;
        var d = definitions.SingleOrDefault(d => d.DefinitionIdentity == b.DefinitionIdentity);
        return d is not null && b.RawSourceArguments == $"{N(d.Genre)},{N(d.Detail)},{N(d.Particular)},1" + (d.SourceArgumentCount == 4 ? "" : "," + NativeArgumentTail);
    }
    public static string ReceiptIdentity(SourceItemGrantReceiptView r) => Digest(
        $"{Producer}\n{N(r.OwnerId)}\n{N(r.OwnerGeneration)}\n{N(r.Sequence)}\n{N(r.TaskId)}\n{N(r.ActionSourceId)}\n" +
        $"{r.TaskDefinitionIdentity}\n{r.OperationId}\n{r.RequestHash}\n{N(r.PlayerRevisionAfter)}\n" +
        $"{N(r.AcceptedMs)}\n{N(r.InstanceId)}\n{r.DefinitionIdentity}\n{N(r.InitialBagCell)}");

    // This binds a server-validated receipt to the negotiated task/action capability and actual bag metadata.
    // Hash recomputation is integrity checking, NOT proof of origin. Authentication and server task replay remain required.
    public static bool IsBagStateValid(IReadOnlyList<SourceItemGrantCapability>? definitions,
        IReadOnlyList<SourceItemTaskGrantBinding>? bindings, IReadOnlyList<SourceItemGrantReceiptView>? receipts,
        IReadOnlyList<SourceItemGrantBagEntry>? items, string expectedPolicyIdentity, uint ownerId, int ownerGeneration, long playerRevision)
        =>IsInventoryStateValid(definitions,bindings,receipts,items,[],expectedPolicyIdentity,ownerId,ownerGeneration,playerRevision);
    public static bool IsInventoryStateValid(IReadOnlyList<SourceItemGrantCapability>? definitions,
        IReadOnlyList<SourceItemTaskGrantBinding>? bindings,IReadOnlyList<SourceItemGrantReceiptView>? receipts,
        IReadOnlyList<SourceItemGrantBagEntry>? items,IReadOnlyList<SourceItemLocationReceipt>? locationEvents,
        string expectedPolicyIdentity,uint ownerId,int ownerGeneration,long playerRevision)
    {
        if (!AreCapabilitiesValid(definitions, expectedPolicyIdentity) || bindings is null || receipts is null || items is null ||
            ownerId == 0 || ownerGeneration < 1 || playerRevision < 1 || receipts.Count > 64 || items.Count != receipts.Count ||
            bindings.Count > 4096 || bindings.Any(b => !IsTaskBindingValid(b, definitions!)) ||
            bindings.Select(b => (b.TaskId, b.ActionSourceId)).Distinct().Count() != bindings.Count ||
            receipts.Any(r => r is null) || items.Any(i => i is null) ||
            receipts.Select(r => r.InstanceId).Distinct().Count() != receipts.Count ||
            receipts.Select(r => (r.TaskId, r.ActionSourceId)).Distinct().Count() != receipts.Count ||
            items.Select(i => i.InstanceId).Distinct().Count() != items.Count || items.Where(i=>i.BagCell>=0).Select(i => i.BagCell).Distinct().Count() != items.Count(i=>i.BagCell>=0)) return false;
        if(!SourceItemLocationContract.TryReplay(definitions,receipts,locationEvents,ownerId,ownerGeneration,playerRevision,out var locations))return false;
        long priorRevision = 0, priorTime = 0;
        foreach (var r in receipts.OrderBy(r => r.InstanceId))
        {
            if (r.OwnerId != ownerId || r.OwnerGeneration != ownerGeneration || r.Sequence < 1 || r.TaskId < 1 || r.ActionSourceId < 1 ||
                !Hash(r.TaskDefinitionIdentity) || !Hash(r.OperationId) || !Hash(r.RequestHash) || r.PlayerRevisionBefore < 1 ||
                r.PlayerRevisionBefore == long.MaxValue || r.PlayerRevisionAfter != r.PlayerRevisionBefore + 1 || r.PlayerRevisionAfter > playerRevision ||
                r.PlayerRevisionAfter <= priorRevision || r.AcceptedMs < priorTime || r.InstanceId is < 10 or >= int.MaxValue ||
                r.InstanceGeneration != 1 || r.Quantity != 1 || r.InitialBagCell is < 0 or >= 64 || r.CapabilityIdentity != expectedPolicyIdentity ||
                !Hash(r.ReceiptIdentity) || r.ReceiptIdentity != ReceiptIdentity(r)) return false;
            var d = definitions!.SingleOrDefault(d => d.DefinitionIdentity == r.DefinitionIdentity);
            var b = bindings.SingleOrDefault(b => b.TaskId == r.TaskId && b.ActionSourceId == r.ActionSourceId);
            var i = items.SingleOrDefault(i => i.InstanceId == r.InstanceId);
            if (d is null || b is null || i is null || b.TaskDefinitionIdentity != r.TaskDefinitionIdentity || b.DefinitionIdentity != r.DefinitionIdentity ||
                d.SourceIdentity != r.SourceIdentity || i.InstanceGeneration != r.InstanceGeneration || i.Genre != d.Genre || i.Detail != d.Detail || i.Particular != d.Particular ||
                i.Name != d.Name || i.Weight != d.Weight || i.RequiredLevelMetadata != d.RequiredLevelMetadata || i.Quantity != 1 || (!locations.TryGetValue(r.InstanceId,out var location)||i.BagCell!=location.BagCell||i.EquipmentSlot!=location.EquipmentSlot) || i.SourceCatalogSha256 != d.DefinitionIdentity) return false;
            priorRevision = r.PlayerRevisionAfter; priorTime = r.AcceptedMs;
        }
        return true;
    }
}
