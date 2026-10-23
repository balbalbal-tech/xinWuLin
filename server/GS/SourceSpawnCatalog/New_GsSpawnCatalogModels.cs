using Jianxia2.Server.GS.Files;

namespace Jianxia2.Server.GS.SourceSpawnCatalog;

/// <summary>NEW bounded catalog validation, not a native GS runtime exception.</summary>
public sealed class New_GsCatalogException(string code) : FormatException(code);

public sealed record New_GsCatalogDiagnostic(string Code, string Subject);
/// <summary>RevisionLabel and Origin.SourceId are caller claims. ContentSha256 is computed from consumed bytes.</summary>
public sealed record New_GsCatalogSource(string VirtualPath, string ContentSha256, int ByteCount, Recovered_FileOrigin Origin);
public sealed record New_GsSourcePoint(int Index, int FileOffset, int X, int Y);
public sealed record New_GsSourceRect(int Left, int Top, int Right, int Bottom);

public sealed class New_GsTemplateRow
{
    public int PhysicalLine { get; }
    public string RawRowSha256 { get; }
    public IReadOnlyList<string> Cells { get; }
    public string TemplateKey => Cells[0];
    public uint NativeLookupHash { get; }
    public int? SourceHp => Number(4);
    public int? SourceRespawnFrames => Number(9);
    public int? SourceInitialLevel => Number(39);
    private int? Number(int column) => int.TryParse(Cells[column], System.Globalization.NumberStyles.Integer,
        System.Globalization.CultureInfo.InvariantCulture, out int value) ? value : null;
    internal New_GsTemplateRow(int line, string rowSha, string[] cells, uint hash)
    { PhysicalLine = line; RawRowSha256 = rowSha; Cells = Array.AsReadOnly(cells); NativeLookupHash = hash; }
}

public enum New_GsTemplateResolution { Unique, Unknown, AmbiguousHash, NameReplacementUnknown }
public sealed class New_GsTemplateReference
{
    public string RawKey { get; }
    public uint RawKeyHash { get; }
    public New_GsTemplateResolution Resolution { get; }
    public IReadOnlyList<New_GsTemplateRow> Candidates { get; }
    public New_GsTemplateRow? UniqueRow => Resolution == New_GsTemplateResolution.Unique ? Candidates[0] : null;
    internal New_GsTemplateReference(string key, uint hash, New_GsTemplateResolution resolution, New_GsTemplateRow[] candidates)
    { RawKey = key; RawKeyHash = hash; Resolution = resolution; Candidates = Array.AsReadOnly(candidates); }
}

public sealed class New_GsDynamicRecord
{
    public int Index { get; }
    public int FileOffset { get; }
    public string RecordSha256 { get; }
    public string DisplayName { get; }
    public New_GsTemplateReference Template { get; }
    public byte Raw64 { get; }
    public byte Raw65 { get; }
    public ushort Raw66 { get; }
    public string Script { get; }
    public string ScriptRawHex { get; }
    public int ScriptByteCount => ScriptRawHex.Length / 2;
    public string ScriptKnowledge => Script.Length == 0 ? "NOT_REFERENCED" : "UNKNOWN";
    public IReadOnlyList<New_GsSourcePoint> CandidateAnchors { get; }
    internal New_GsDynamicRecord(int index, int offset, string sha, string display, New_GsTemplateReference template,
        byte raw64, byte raw65, ushort raw66, string script, string scriptHex, New_GsSourcePoint[] points)
    { Index = index; FileOffset = offset; RecordSha256 = sha; DisplayName = display; Template = template;
      Raw64 = raw64; Raw65 = raw65; Raw66 = raw66; Script = script; ScriptRawHex = scriptHex; CandidateAnchors = Array.AsReadOnly(points); }
}

public sealed class New_GsSpawnSort
{
    public int IniIndex { get; }
    public int IniNameLine { get; }
    public string Name { get; }
    public int LevelOperand1 { get; }
    public int LevelOperand2 { get; }
    public int InitialCreationAttempts { get; }
    public IReadOnlyList<int> MatchingDatIndices { get; }
    /// <summary>Native strcmp loop keeps last hit. Null when no hit or name remapping is unresolved.</summary>
    public int? NativeJoinedDatIndex { get; }
    /// <summary>Initial anchor helper reads INI[DAT index].Number, not necessarily this sort's Number.</summary>
    public int? NativeAnchorNumberOperand { get; }
    internal New_GsSpawnSort(int index, int nameLine, string name, int level1, int level2, int number,
        int[] matches, int? joined, int? anchorOperand)
    { IniIndex = index; IniNameLine = nameLine; Name = name; LevelOperand1 = level1; LevelOperand2 = level2;
      InitialCreationAttempts = number; MatchingDatIndices = Array.AsReadOnly(matches); NativeJoinedDatIndex = joined;
      NativeAnchorNumberOperand = anchorOperand; }
}

public sealed class New_GsFixedNpc
{
    public int Index { get; }
    public int FileOffset { get; }
    public string RecordSha256 { get; }
    public New_GsTemplateReference Template { get; }
    public string DisplayName { get; }
    public int X { get; }
    public int Y { get; }
    public ushort Raw72 { get; }
    public ushort Raw74 { get; }
    public ushort Raw76 { get; }
    public string Script { get; }
    public string ScriptRawHex { get; }
    public int ScriptByteCount => ScriptRawHex.Length / 2;
    public string ScriptKnowledge => Script.Length == 0 ? "NOT_REFERENCED" : "UNKNOWN";
    internal New_GsFixedNpc(int index, int offset, string sha, New_GsTemplateReference template, string display,
        int x, int y, ushort raw72, ushort raw74, ushort raw76, string script, string scriptHex)
    { Index = index; FileOffset = offset; RecordSha256 = sha; Template = template; DisplayName = display;
      X = x; Y = y; Raw72 = raw72; Raw74 = raw74; Raw76 = raw76; Script = script; ScriptRawHex = scriptHex; }
}

public sealed class New_GsRegionCatalog
{
    public int X { get; }
    public int Y { get; }
    public string VirtualPath { get; }
    public New_GsCatalogSource? Source { get; }
    /// <summary>Absence in supplied source, not proof that the map is unloadable.</summary>
    public bool Missing => Source is null;
    public IReadOnlyList<uint> DirectoryWords { get; }
    public IReadOnlyList<uint> NpcHeaderWords { get; }
    public IReadOnlyList<New_GsFixedNpc> FixedNpcs { get; }
    internal New_GsRegionCatalog(int x, int y, string path, New_GsCatalogSource? source, uint[] directory,
        uint[] header, New_GsFixedNpc[] npcs)
    { X = x; Y = y; VirtualPath = path; Source = source; DirectoryWords = Array.AsReadOnly(directory);
      NpcHeaderWords = Array.AsReadOnly(header); FixedNpcs = Array.AsReadOnly(npcs); }
}

/// <summary>Immutable source catalog only. It has no spawn/apply/schedule operation.</summary>
public sealed class New_GsSpawnCatalog
{
    public string RevisionLabel { get; }
    public int MapId { get; }
    public string MapStem { get; }
    public int MapListLine { get; }
    public New_GsSourceRect RegionRect { get; }
    public bool Readable => true;
    public bool Activatable => false;
    /// <summary>Non-null only when an explicit reader compatibility rule actually changed missing-field handling.</summary>
    public string? ReadCompatibilityProfile { get; }
    public IReadOnlyList<string> ActivationBlockers { get; } = Array.AsReadOnly(new[] {
        "map_bridge_and_coordinate_projection_not_bound", "template_runtime_contract_not_bound",
        "display_resource_mapping_not_bound", "population_capacity_not_bound", "native_anchor_and_respawn_scheduler_not_bound",
        "script_behavior_unknown", "read_only_catalog_has_no_activation_entry_point" });
    public IReadOnlyList<New_GsCatalogSource> Sources { get; }
    public IReadOnlyList<string> TemplateHeaders { get; }
    public IReadOnlyList<New_GsTemplateRow> TemplateRows { get; }
    public IReadOnlyList<uint> DatHeaderWords { get; }
    public IReadOnlyList<New_GsSpawnSort> Sorts { get; }
    public IReadOnlyList<New_GsDynamicRecord> DynamicRecords { get; }
    public IReadOnlyList<New_GsRegionCatalog> Regions { get; }
    public IReadOnlyList<New_GsCatalogDiagnostic> Diagnostics { get; }
    internal New_GsSpawnCatalog(string revision, int map, string stem, int line, New_GsSourceRect rect,
        New_GsCatalogSource[] sources, string[] headers, New_GsTemplateRow[] templates, uint[] datHeader,
        New_GsSpawnSort[] sorts, New_GsDynamicRecord[] dynamicRecords, New_GsRegionCatalog[] regions,
        New_GsCatalogDiagnostic[] diagnostics,string? readCompatibilityProfile=null)
    { ReadCompatibilityProfile=readCompatibilityProfile; RevisionLabel = revision; MapId = map; MapStem = stem; MapListLine = line; RegionRect = rect;
      Sources = Array.AsReadOnly(sources); TemplateHeaders = Array.AsReadOnly(headers); TemplateRows = Array.AsReadOnly(templates);
      DatHeaderWords = Array.AsReadOnly(datHeader); Sorts = Array.AsReadOnly(sorts); DynamicRecords = Array.AsReadOnly(dynamicRecords);
      Regions = Array.AsReadOnly(regions); Diagnostics = Array.AsReadOnly(diagnostics); }
}
