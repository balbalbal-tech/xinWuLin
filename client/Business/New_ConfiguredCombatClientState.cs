using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public sealed record NewConfiguredCombatClientContext(string Mode, long ConnectionGeneration, uint MapId, long MapEpoch);
public sealed record NewConfiguredCombatSource(uint EntityId, uint SpawnId, uint MapId, uint PrototypeId, string Role, string SourceTable,
    string BinarySpawnRowSha256, string CanonicalDecodedSpawnSha256, double X, double Y, double Z, bool Respawn);
public sealed class NewConfiguredCombatClientRegistry
{
    public IReadOnlyDictionary<uint, NewConfiguredCombatSource> Rows { get; }
    private NewConfiguredCombatClientRegistry(NewConfiguredCombatSource[] rows) => Rows = new ReadOnlyDictionary<uint, NewConfiguredCombatSource>(rows.ToDictionary(r => r.EntityId));
    public static NewConfiguredCombatClientRegistry Load(string path)
    {
        if (!Path.IsPathFullyQualified(path)) throw new InvalidDataException("combat_registry_absolute");
        using var file = File.OpenRead(path);
        if (file.Length is < 1 or > 256 * 1024) throw new InvalidDataException("combat_registry_budget");
        var bytes = new byte[(int)file.Length]; file.ReadExactly(bytes);
        if (file.ReadByte() != -1)throw new InvalidDataException("combat_registry_changed");
        bytes=NewConfiguredJsonInput.Snapshot(bytes);
        using var doc = JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});
        NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(doc.RootElement);
        // The protocol constant is a historical mode ID; actual entity rows are
        // compared to the authoritative server roster by RequireRoster below.
        if (doc.RootElement.GetProperty("version").GetInt32() != 1 || doc.RootElement.GetProperty("policyId").GetString() != "NEW-world-map1-monster1087-fixed-combat-v1")
            throw new InvalidDataException("combat_registry_policy");
        var rows = JsonSerializer.Deserialize<NewConfiguredCombatSource[]>(doc.RootElement.GetProperty("monsters").GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? throw new InvalidDataException("combat_registry_rows");
        if (rows.Length != NewConfiguredCombatProtocol.TargetCount || rows.Any(r => r is null || r.MapId != 1 || r.PrototypeId != 1087 || r.Role != "Monster" || r.SourceTable != "creature_spawn" || r.EntityId != 100_000_000UL + r.SpawnId || !double.IsFinite(r.X) || !double.IsFinite(r.Y) || !double.IsFinite(r.Z)) || rows.Select(r => r.EntityId).Distinct().Count() != rows.Length)
            throw new InvalidDataException("combat_registry_identity");
        return new(rows);
    }
    public void RequireRoster(IEnumerable<NewConfiguredEntityState> roster)
    {
        var all = roster.ToDictionary(x => x.Entity.EntityId);
        foreach (var (id, source) in Rows)
        {
            if (!all.TryGetValue(id, out var state)) throw new InvalidDataException("combat_source_absent_from_roster");
            var row = state.Entity;
            if (row.SourceId != source.SpawnId || row.ClientMapId != source.MapId || row.PrototypeId != source.PrototypeId || !row.IsMonster || row.SourceTable != source.SourceTable || row.SourceRecordSha256 != source.BinarySpawnRowSha256 || row.X != source.X || row.Y != source.Y || row.Z != source.Z)
                throw new InvalidDataException("combat_source_roster_mismatch");
        }
    }
}

/// <summary>Display/intent boundary only. No predicted HP, damage, death, cooldown or quest credit.</summary>
public sealed class NewConfiguredCombatClientState
{
    private NewConfiguredCombatClientContext? context;
    private NewConfiguredCombatClientRegistry? registry;
    private Dictionary<uint,(long Generation,bool Alive)> initialRoster=new();
    private NewConfiguredCombatAttack? pendingAttack;
    private List<NewConfiguredCombatHealthRow>? partial;
    private string instance = "", pendingInstance = "", pendingHash = "", publishedHash = "";
    private long sequence, pendingRevision, awaitedRevision = -1;
    private int nextPage;
    public IReadOnlyDictionary<uint, NewConfiguredCombatHealthRow> Published { get; private set; } = new ReadOnlyDictionary<uint, NewConfiguredCombatHealthRow>(new Dictionary<uint, NewConfiguredCombatHealthRow>());
    public long PublishedRevision { get; private set; } = -1;
    public bool HealthPending => partial is not null;
    public bool WaitingForHealth => context is not null && (Published.Count == 0 || HealthPending || awaitedRevision >= 0);
    public bool AttackPending => pendingAttack is not null || awaitedRevision >= 0;
    public bool Ready => context is not null && Published.Count == NewConfiguredCombatProtocol.TargetCount && !HealthPending && !AttackPending;
    public string InstanceId => instance;
    public void Bind(NewConfiguredCombatClientContext value, NewConfiguredCombatClientRegistry source, IEnumerable<NewConfiguredEntityState> completeRoster)
    {
        Reset();
        if (!ValidContext(value)) throw new InvalidDataException("combat_client_scope");
        var roster=completeRoster.ToArray();source.RequireRoster(roster); initialRoster=roster.Where(r=>source.Rows.ContainsKey(r.Entity.EntityId)).ToDictionary(r=>r.Entity.EntityId,r=>((long)r.Generation,r.Alive));registry = source; context = value;
    }
    public bool RequireContext(NewConfiguredCombatClientContext? current)
    { if (context is not null && context == current) return true; Reset(); return false; }
    public void Reset()
    {
        initialRoster.Clear();context = null; registry = null; pendingAttack = null; partial = null; instance = pendingInstance = pendingHash = publishedHash = "";
        pendingRevision = 0; awaitedRevision = -1; nextPage = 0; PublishedRevision = -1;
        Published = new ReadOnlyDictionary<uint, NewConfiguredCombatHealthRow>(new Dictionary<uint, NewConfiguredCombatHealthRow>());
        // Preserve request sequence across reconnect; the transport owner additionally fences connection generation.
    }
    public NewConfiguredCombatAttack? TryAttack(uint entity, long currentWorldRevision, NewConfiguredCombatClientContext current, bool uiAllowsWorldInput)
    {
        if (!RequireContext(current) || !uiAllowsWorldInput || !Ready || currentWorldRevision < 1 || !Published.TryGetValue(entity, out var target) || target.Hp <= 0) return null;
        pendingAttack = new(NewConfiguredCombatProtocol.Version, checked(++sequence), current.MapEpoch, currentWorldRevision, entity, target.Generation, target.TargetRevision);
        return pendingAttack;
    }
    public bool AcceptResult(NewConfiguredCombatResult value, NewConfiguredCombatClientContext current)
    {
        if (!RequireContext(current) || pendingAttack is null || value.RequestSequence != pendingAttack.RequestSequence) return false;
        try
        {
            if (value.Version != 1 || value.MapEpoch != current.MapEpoch || value.WorldRevision < 1 || value.Code is not { Length: > 0 and <= 128 } || value.Code.Any(char.IsControl) || value.CombatRevision < 0 || !Hex(value.CombatCheckpoint, 64)) throw new InvalidDataException("combat_result_scope");
            if (value.Code == "CommitOutcomeUnknown") throw new InvalidDataException("combat_commit_unknown_do_not_retry");
            if (value.Code == "Committed")
            {
                if (value.WorldRevision != pendingAttack.WorldRevision || value.CombatRevision <= PublishedRevision) throw new InvalidDataException("combat_result_commit_revision");
                awaitedRevision = value.CombatRevision;
            }
            else if (!value.Code.StartsWith("Rejected:", StringComparison.Ordinal)) throw new InvalidDataException("combat_result_code");
            pendingAttack = null; return true;
        }
        catch { Reset(); throw; }
    }
    public bool AcceptHealth(NewConfiguredCombatHealthPage p, NewConfiguredCombatClientContext current)
    {
        if (!RequireContext(current)) throw new InvalidDataException("combat_health_retired_context");
        try
        {
            if (p.Version != 1 || p.MapEpoch != current.MapEpoch || p.RegistrySha256 != NewConfiguredCombatProtocol.RegistrySha256 || !Hex(p.CombatInstanceId, 32) || instance.Length != 0 && p.CombatInstanceId != instance || !Hex(p.SnapshotSha256, 64) || p.CombatRevision < 0 || p.CombatRevision < PublishedRevision || p.Pages != 7 || p.Page is < 0 or >= 7 || p.Rows is null || p.Rows.Length != (p.Page == 6 ? 18 : 32) || p.Rows.Any(r => !ValidRow(r) || !registry!.Rows.ContainsKey(r.EntityId))) throw new InvalidDataException("combat_health_shape_scope");
            if (partial is null)
            {
                if (p.Page != 0) throw new InvalidDataException("combat_health_page_zero_required");
                partial = new(210); pendingInstance = p.CombatInstanceId; pendingHash = p.SnapshotSha256; pendingRevision = p.CombatRevision; nextPage = 0;
            }
            if (p.Page != nextPage || p.CombatInstanceId != pendingInstance || p.SnapshotSha256 != pendingHash || p.CombatRevision != pendingRevision) throw new InvalidDataException("combat_health_page_correlation");
            foreach (var row in p.Rows)
            {
                if (partial.Count > 0 && row.EntityId <= partial[^1].EntityId) throw new InvalidDataException("combat_health_order_duplicate");
                partial.Add(row);
            }
            nextPage++;
            if (nextPage != 7) return false;
            var rows = partial.ToArray();
            if (rows.Length != 210 || Hash(rows) != pendingHash || pendingRevision == PublishedRevision && pendingHash != publishedHash || awaitedRevision >= 0 && pendingRevision != awaitedRevision) throw new InvalidDataException("combat_health_complete_hash_revision");
            if(PublishedRevision<0&&rows.Any(r=>!initialRoster.TryGetValue(r.EntityId,out var expected)||r.Generation!=expected.Generation||(r.Hp>0)!=expected.Alive))throw new InvalidDataException("combat_initial_roster_life_mismatch");
            foreach (var row in rows)
                if (Published.TryGetValue(row.EntityId, out var prior) && (row.Generation < prior.Generation || row.TargetRevision < prior.TargetRevision || row.Generation > prior.Generation && row.TargetRevision <= prior.TargetRevision || row.Generation == prior.Generation && (row.Hp > prior.Hp || row.TargetRevision == prior.TargetRevision && row != prior)))
                    throw new InvalidDataException("combat_health_life_rollback_or_equivocation");
            Published = new ReadOnlyDictionary<uint, NewConfiguredCombatHealthRow>(rows.ToDictionary(r => r.EntityId));
            PublishedRevision = pendingRevision; instance = pendingInstance; publishedHash = pendingHash; partial = null; nextPage = 0; awaitedRevision = -1;
            return true;
        }
        catch { Reset(); throw; }
    }
    public static string Hash(NewConfiguredCombatHealthRow[] rows) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(rows))).ToLowerInvariant();
    private static bool ValidContext(NewConfiguredCombatClientContext c) => c is not null && c.Mode == NewConfiguredCombatProtocol.Mode && c.ConnectionGeneration > 0 && c.MapId == 1 && c.MapEpoch > 0;
    private static bool Hex(string? value, int size) => value is not null && value.Length == size && value.All(char.IsAsciiHexDigit);
    private static bool ValidRow(NewConfiguredCombatHealthRow? r) => r is not null && r.EntityId > 0 && r.Generation is > 0 and <= int.MaxValue && r.LifeId == r.Generation && r.TargetRevision > 0 && r.Hp is >= 0 and <= 100 && r.MaxHp == 100;
}
