using System.Globalization;

namespace Jianxia2.BusinessHost;

public enum SourceMonsterValueState { Empty, Integer, Opaque }
public enum SourceMonsterReferenceState { NotReferenced, UnresolvedSourceReference }

/// <summary>A lexical source value, never an evaluated formula, duration or executable operand.</summary>
public sealed record SourceMonsterFieldConfiguration(string SourceKey, int ColumnIndex, string Header,
    string RawValue, SourceMonsterValueState ValueState, int? IntegerValue)
{
    public bool RuntimeEnabled => false;
}

/// <summary>Exact reference text only: no filesystem resolution, script execution or fallback.</summary>
public sealed record SourceMonsterReferenceConfiguration(string SourceKey, string RawReference,
    string? RawHex, SourceMonsterReferenceState State, string UnsupportedReason)
{
    public bool RuntimeEnabled => false;
}

public sealed record SourceMonsterBehaviorConfiguration(string SourceRevisionSha1, string SourceRowId,
    IReadOnlyList<SourceMonsterFieldConfiguration> Fields,
    SourceMonsterFieldConfiguration RespawnFrames, SourceMonsterFieldConfiguration AiType,
    SourceMonsterFieldConfiguration AiIntervalFrames, SourceMonsterFieldConfiguration DropCount,
    SourceMonsterReferenceConfiguration DropFile, SourceMonsterReferenceConfiguration BossAiSetting,
    SourceMonsterReferenceConfiguration BehaviorTreeScript)
{
    public bool RuntimeEnabled => false;
    public string RespawnUnsupportedReason => "native_respawn_scheduler_not_bound";
    public string BehaviorUnsupportedReason => "native_ai_and_script_execution_not_bound";
    public string DropUnsupportedReason => "native_drop_evaluation_not_bound";
    public SourceMonsterDropCountConfiguration ParsedDropCount => SourceMonsterDropCountReader.ReadField(DropCount);
}

public sealed record SourceMonsterPlacementScriptConfiguration(int SourceGsMapId, string OriginKey, bool IsFixed,
    SourceMonsterConfigurationStatus SourceStatus, SourceMonsterReferenceConfiguration Script)
{
    public bool RuntimeEnabled => false;
}

/// <summary>Read-only projections of a strictly imported bundle. No model binding, spawn, grant or AI.</summary>
public static class SourceMonsterBehaviorReader
{
    public static SourceMonsterBehaviorConfiguration ReadBehavior(this SourceMonsterConfiguration configuration,
        string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var row = configuration.RequireTemplate(sourceRowId);
        // Check the actual headers before attributing any semantic label to a numbered column.
        RequireHeader(9, "重生时间(游戏桢数)");
        RequireHeader(23, "AI类型");
        RequireHeader(24, "AI处理时间间隔(游戏祯数)");
        RequireHeader(37, "掉落物设定文件");
        RequireHeader(38, "掉落物数量");
        RequireHeader(46, "BossAISetting");
        RequireHeader(52, "行为树脚本");
        var fields = row.SourceCells.Select((raw, index) => Field(index, raw)).ToArray();
        return new(configuration.SourceRevisionSha1, row.SourceRowId, Array.AsReadOnly(fields),
            fields[9], fields[23], fields[24], fields[38],
            Reference(fields[37], "drop_file_content_and_evaluator_not_bound"),
            Reference(fields[46], "boss_ai_setting_reference_not_bound"),
            Reference(fields[52], "behavior_tree_script_not_bound"));

        void RequireHeader(int column, string expected)
        {
            if(configuration.TemplateHeaders.Count != 54 || row.SourceCells.Count != 54 ||
                configuration.TemplateHeaders[column] != expected)
                throw new InvalidDataException("source_monster_behavior_header:" + column.ToString(CultureInfo.InvariantCulture));
        }
        SourceMonsterFieldConfiguration Field(int column, string raw)
        {
            bool numeric = int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number);
            return new(configuration.SourceRevisionSha1 + ":" + row.SourceRowId + ":cell:" + column.ToString(CultureInfo.InvariantCulture), column,
                configuration.TemplateHeaders[column], raw,
                raw.Length == 0 ? SourceMonsterValueState.Empty : numeric ? SourceMonsterValueState.Integer : SourceMonsterValueState.Opaque,
                numeric ? number : null);
        }
    }

    public static SourceMonsterPlacementScriptConfiguration ReadPlacementScript(this SourceMonsterConfiguration configuration,
        int sourceGsMapId, string originKey)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var placement = configuration.RequireMap(sourceGsMapId).Placements.SingleOrDefault(p => p.OriginKey == originKey)
            ?? throw new InvalidDataException("source_monster_behavior_unknown_origin");
        // Fixed/dynamic identity is explicit; Unlinked records remain queryable without becoming admitted.
        return new(placement.SourceGsMapId, placement.OriginKey, placement.IsFixed, placement.Status,
            new(configuration.SourceRevisionSha1 + ":" + placement.OriginKey + (placement.IsFixed ? ":fixed:script" : ":dynamic:script"),
            placement.Script, placement.ScriptRawHex,
            placement.Script.Length == 0 ? SourceMonsterReferenceState.NotReferenced : SourceMonsterReferenceState.UnresolvedSourceReference,
            "placement_script_execution_not_bound"));
    }

    private static SourceMonsterReferenceConfiguration Reference(SourceMonsterFieldConfiguration field, string reason) =>
        new(field.SourceKey, field.RawValue, null,
            field.RawValue.Length == 0 ? SourceMonsterReferenceState.NotReferenced : SourceMonsterReferenceState.UnresolvedSourceReference, reason);
}
