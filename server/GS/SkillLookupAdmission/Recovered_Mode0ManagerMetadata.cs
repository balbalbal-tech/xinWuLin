using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.SkillLookupAdmission;

public readonly record struct Mode0ManagerMetadataRow(int PhysicalRow, int AcceptedIndex, int SkillId,
    int StoredTypeAt24, int MaxLevelAt2C, int MaxExpandAt30, int MaxLevelCellStatus, int MaxExpandCellStatus);

/// <summary>Read-only managed snapshot of the proven ID/index and level metadata
/// loader slice. Not a live manager, original map implementation or skill cache.</summary>
public sealed class Recovered_Mode0ManagerMetadata
{
    private readonly Dictionary<int, Mode0ManagerMetadataRow> latest;
    public int TableRows { get; }
    public IReadOnlyList<Mode0ManagerMetadataRow> AcceptedRows { get; }
    public int DistinctIds => latest.Count;
    public bool GrantsRuntimeAuthority => false;

    private Recovered_Mode0ManagerMetadata(KTabFile table)
    {
        TableRows = table.Recovered_RowCount;
        latest = new();
        var rows = new List<Mode0ManagerMetadataRow>();
        int idColumn = table.Recovered_FindColumn("ID"u8);
        int typeColumn = table.Recovered_FindColumn("Type"u8);
        int maxColumn = table.Recovered_FindColumn("MaxLevel"u8);
        int expandColumn = table.Recovered_FindColumn("MaxExpandLevel"u8);
        // 6bef53/6bfb50 traverse physical rows including the last; index zero is
        // not assigned. Filtering does not create a hole in accepted indices.
        for (int physical = 2; physical <= TableRows; physical++)
        {
            int id = table.Recovered_GetInteger(physical, idColumn, -1).Value;
            int type = table.Recovered_GetInteger(physical, typeColumn, -2).Value % 100;
            // 6bf01f..6bf04a: signed ID and normalized type gates.
            if (id <= 0 || id > 65535 || type < -1 || type > 50) continue;
            var maximum = table.Recovered_GetInteger(physical, maxColumn, 20);
            var expansion = table.Recovered_GetInteger(physical, expandColumn, maximum.Value);
            var row = new Mode0ManagerMetadataRow(physical, checked(rows.Count + 1), id,
                type == -1 ? 0 : type, maximum.Value, expansion.Value, maximum.Status, expansion.Status);
            rows.Add(row);
            // 6bfa16 map operator[] / 6bfa28 assignment: later accepted duplicate
            // replaces ID mapping; both accepted records still exist in order.
            latest[id] = row;
        }
        AcceptedRows = Array.AsReadOnly(rows.ToArray());
    }

    public static Recovered_Mode0ManagerMetadata Read(byte[] bytes, Recovered_TableInputForm inputForm)
        => new(new KTabFile(bytes, inputForm));

    public bool TryResolve(int skillId, out Mode0ManagerMetadataRow row)
        => latest.TryGetValue(skillId, out row);

    /// <summary>Conditional use of this unchanged snapshot, never a live owner
    /// observation. Explicit entry observation defaults to absent. No cache is touched.</summary>
    public Mode0SkillLookupDecision EvaluateUnchangedSnapshot(int skillId, int requestedLevel,
        bool mode0EntryObserved = false)
    {
        if (!mode0EntryObserved) return Recovered_Mode0SkillLookupAdmission.Evaluate(default);
        bool found = latest.TryGetValue(skillId, out var row);
        return Recovered_Mode0SkillLookupAdmission.Evaluate(new(true,
            found ? row.AcceptedIndex : -1, requestedLevel, found ? row.MaxExpandAt30 : null));
    }
}
