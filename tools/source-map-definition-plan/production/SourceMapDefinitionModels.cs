using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("SourceMapDefinitions.Tests")]
namespace Jianxia2.SourceMapDefinitions;

public sealed class SourceMapDefinitionException(string code) : FormatException(code);
public enum SourceMapInputKind { OriginalGsBytes, DerivedOfflineCatalog }
public enum SourceMapFileObservation { LocatedByPinnedDerivedCatalog, NotLocatedByPinnedDerivedCatalog }
public enum SourceMapDynamicRequirement { Unknown, NotRequiredByDeclaredZeroSorts, RequiredByPositiveSorts }
public enum SourceMapKnowledge { Unknown }

/// <summary>Caller bytes are not authority. Compile snapshots, bounds and structurally cross-checks all four inputs.</summary>
public sealed class SourceMapDefinitionInputs(ReadOnlyMemory<byte> mapList, ReadOnlyMemory<byte> serverConfig,
    ReadOnlyMemory<byte> worldSet, ReadOnlyMemory<byte> effectiveCatalog)
{
    public ReadOnlyMemory<byte> MapList { get; } = mapList;
    public ReadOnlyMemory<byte> ServerConfig { get; } = serverConfig;
    public ReadOnlyMemory<byte> WorldSet { get; } = worldSet;
    public ReadOnlyMemory<byte> EffectiveCatalog { get; } = effectiveCatalog;
}
public sealed class SourceMapInputWitness
{
    public string LogicalName { get; }
    public SourceMapInputKind Kind { get; }
    public int ByteCount { get; }
    public string Sha256 { get; }
    public string? OriginalGitBlob { get; }
    internal SourceMapInputWitness(string name, SourceMapInputKind kind, int count, string sha, string? blob)
    { LogicalName = name; Kind = kind; ByteCount = count; Sha256 = sha; OriginalGitBlob = blob; }
}
/// <summary>A location/hash declared by the derived catalog is not an original payload read by this plan.</summary>
public sealed class SourceMapFileBinding
{
    public string Role { get; }
    public string ExpectedVirtualPath { get; }
    public SourceMapFileObservation Observation { get; }
    public string? ObservedOriginalPath { get; }
    public string? ObservedOrigin { get; }
    public string? ObservedSha256 { get; }
    public string? ObservedGitBlob { get; }
    public int? ObservedByteCount { get; }
    public bool OriginalPayloadVerifiedByThisCompile => false;
    internal SourceMapFileBinding(string role, string path, SourceMapFileObservation observation,
        string? originalPath, string? origin, string? sha, string? blob, int? bytes)
    {
        Role = role; ExpectedVirtualPath = path; Observation = observation; ObservedOriginalPath = originalPath;
        ObservedOrigin = origin; ObservedSha256 = sha; ObservedGitBlob = blob; ObservedByteCount = bytes;
    }
}
public sealed class SourceMapWorldsetSelection
{
    public int ServerCount { get; }
    public int ServerIndex { get; }
    public string WorldsetPath => "maps/worldset_1.ini";
    public bool AssignmentPresent { get; }
    public int? SourceLine { get; }
    public string? RawLine { get; }
    public string? RawValue { get; }
    public string? TrimmedValue { get; }
    public int? DecimalPrefixValue { get; }
    public bool SelectedCandidate { get; }
    public string Reason { get; }
    public bool LiveMapLoaded => false;
    internal SourceMapWorldsetSelection(int count, int index, SourceMapDefinitionCompiler.IniValue? value)
    {
        ServerCount = count; ServerIndex = index; AssignmentPresent = value is not null;
        SourceLine = value?.Line; RawLine = value?.RawLine; RawValue = value?.RawValue; TrimmedValue = value?.Value;
        DecimalPrefixValue = value is null ? null : SourceMapDefinitionCompiler.DecimalPrefix(value.Value.Value);
        SelectedCandidate = DecimalPrefixValue == index;
        Reason = value is null ? "not-declared-in-this-worldset" : DecimalPrefixValue is null
            ? "no-validated-decimal-prefix" : SelectedCandidate ? "selected-candidate-not-live-map" : "assigned-elsewhere";
    }
}
public sealed class SourceMapRegionRect
{
    public int Left { get; }
    public int Top { get; }
    public int Right { get; }
    public int Bottom { get; }
    public int CandidatePathCount { get; }
    internal SourceMapRegionRect(int left, int top, int right, int bottom)
    {
        if (left < 0 || top < 0 || right < left || bottom < top) throw new SourceMapDefinitionException("region_rect_bounds");
        Left = left; Top = top; Right = right; Bottom = bottom;
        long count = checked(((long)right - left + 1) * ((long)bottom - top + 1));
        if (count > 1000000) throw new SourceMapDefinitionException("region_rect_budget");
        CandidatePathCount = (int)count;
    }
}
/// <summary>Directory candidates and map-weighted observations, never a complete per-region byte inventory.</summary>
public sealed class SourceMapFixedRegionBinding
{
    public string DirectoryVirtualPath { get; }
    public string PathRule => "{directory}\\v_{regionY:D3}\\{regionX:D3}_Region_S.dat";
    public SourceMapRegionRect? Rect { get; }
    public int? RectSourceLine { get; }
    public int? CatalogExpectedPaths { get; }
    public int CatalogPresentPaths { get; }
    public int CatalogMissingPaths { get; }
    public int CatalogUnresolvedObservations { get; }
    public int CatalogDecodedFixedRecordLowerBound { get; }
    public SourceMapKnowledge IndividualRegionBytePins => SourceMapKnowledge.Unknown;
    public SourceMapKnowledge FullEffectiveCoverageVerified => SourceMapKnowledge.Unknown;
    internal SourceMapFixedRegionBinding(string root, SourceMapRegionRect? rect, int? line, int? expected,
        int present, int missing, int unresolved, int fixedRecords)
    {
        DirectoryVirtualPath = root; Rect = rect; RectSourceLine = line; CatalogExpectedPaths = expected;
        CatalogPresentPaths = present; CatalogMissingPaths = missing; CatalogUnresolvedObservations = unresolved;
        CatalogDecodedFixedRecordLowerBound = fixedRecords;
    }
    public IEnumerable<string> EnumerateCandidatePaths()
    {
        if (Rect is null) yield break;
        for (int y = Rect.Top; y <= Rect.Bottom; y++)
            for (int x = Rect.Left; x <= Rect.Right; x++)
                yield return DirectoryVirtualPath + "\\v_" + y.ToString("D3", CultureInfo.InvariantCulture)
                    + "\\" + x.ToString("D3", CultureInfo.InvariantCulture) + "_Region_S.dat";
    }
}
public sealed class SourceMapDefinition
{
    public int SourceGsMapId { get; }
    public string SourceRevisionSha1 => SourceMapDefinitionCompiler.SourceRevisionSha1;
    public string SourceStem { get; }
    public string SourceStemIdentitySha256 { get; }
    public int MapListSourceLine { get; }
    public string MapListRawLine { get; }
    public SourceMapWorldsetSelection WorldsetSelection { get; }
    public SourceMapFileBinding Wor { get; }
    public SourceMapFileBinding Ini { get; }
    public SourceMapFileBinding DynamicDat { get; }
    public int? DeclaredNpcSorts { get; }
    public SourceMapDynamicRequirement DynamicRequirement { get; }
    public int CatalogDecodedDynamicSorts { get; }
    public int CatalogDynamicCandidateAnchors { get; }
    public SourceMapFixedRegionBinding FixedRegions { get; }
    public IReadOnlyList<string> CatalogDiagnostics { get; }
    public string IdentitySha256 { get; }
    public int? MobileMapId => null;
    public int? ClientResourceMapId => null;
    public SourceMapKnowledge ClientResources => SourceMapKnowledge.Unknown;
    public SourceMapKnowledge CoordinateProjection => SourceMapKnowledge.Unknown;
    public SourceMapKnowledge RuntimeReadiness => SourceMapKnowledge.Unknown;
    public bool RuntimeActivation => false;
    public bool OriginalRegionPayloadsParsedByThisCompile => false;
    internal SourceMapDefinition(int id, string stem, int sourceLine, string rawLine, SourceMapWorldsetSelection selection,
        SourceMapFileBinding wor, SourceMapFileBinding ini, SourceMapFileBinding dat, int? sorts, int dynamicSorts,
        int anchors, SourceMapFixedRegionBinding fixedRegions, IEnumerable<string> diagnostics, string catalogSha)
    {
        SourceGsMapId = id; SourceStem = stem; MapListSourceLine = sourceLine; MapListRawLine = rawLine;
        SourceStemIdentitySha256 = SourceMapDefinitionCompiler.Digest("source-stem-identity-v1", SourceRevisionSha1, stem);
        WorldsetSelection = selection; Wor = wor; Ini = ini; DynamicDat = dat; DeclaredNpcSorts = sorts;
        DynamicRequirement = sorts is null ? SourceMapDynamicRequirement.Unknown : sorts == 0
            ? SourceMapDynamicRequirement.NotRequiredByDeclaredZeroSorts : SourceMapDynamicRequirement.RequiredByPositiveSorts;
        CatalogDecodedDynamicSorts = dynamicSorts; CatalogDynamicCandidateAnchors = anchors; FixedRegions = fixedRegions;
        CatalogDiagnostics = Array.AsReadOnly(diagnostics.ToArray());
        IdentitySha256 = SourceMapDefinitionCompiler.Digest("source-map-definition-v1", SourceRevisionSha1, catalogSha,
            id.ToString(CultureInfo.InvariantCulture), stem, sourceLine.ToString(CultureInfo.InvariantCulture),
            selection.RawLine ?? "", selection.SelectedCandidate ? "selected" : "not-selected");
    }
}
public sealed class SourceMapStemGroup
{
    public string SourceStem { get; }
    public string IdentitySha256 { get; }
    public IReadOnlyList<int> SourceGsMapIds { get; }
    internal SourceMapStemGroup(string stem, string identity, IEnumerable<int> ids)
    { SourceStem = stem; IdentitySha256 = identity; SourceGsMapIds = Array.AsReadOnly(ids.Order().ToArray()); }
}
public sealed class SourceMapDefinitionPlan
{
    public string ContractVersion => "source-map-definition-catalog-plan-v1";
    public string SourceRevisionSha1 => SourceMapDefinitionCompiler.SourceRevisionSha1;
    public string IdentitySha256 { get; }
    public IReadOnlyList<SourceMapDefinition> Maps { get; }
    public IReadOnlyList<SourceMapStemGroup> StemGroups { get; }
    public IReadOnlyList<SourceMapInputWitness> InputWitnesses { get; }
    public string IdentityPolicy {get;}
    public int ServerSelectedCandidateCount { get; }
    public bool RuntimeActivation => false;
    public SourceMapKnowledge AllOriginalRegionsParsed => SourceMapKnowledge.Unknown;
    private readonly ReadOnlyDictionary<int, SourceMapDefinition> byId;
    public SourceMapDefinition? Find(int sourceGsMapId) => byId.GetValueOrDefault(sourceGsMapId);
    internal SourceMapDefinitionPlan(IEnumerable<SourceMapDefinition> maps,IEnumerable<SourceMapInputWitness> witnesses)
        :this(maps,witnesses,null) { }
    internal SourceMapDefinitionPlan(IEnumerable<SourceMapDefinition> maps, IEnumerable<SourceMapInputWitness> witnesses,
        IEnumerable<string>? historicalIdentityWitnesses)
    {
        var ordered = maps.OrderBy(m => m.SourceGsMapId).ToArray();
        Maps = Array.AsReadOnly(ordered); byId = new(ordered.ToDictionary(m => m.SourceGsMapId));
        InputWitnesses = Array.AsReadOnly(witnesses.ToArray());
        var identityWitnesses=historicalIdentityWitnesses?.ToArray();
        IdentityPolicy=identityWitnesses is null?"observed-input-bytes-v1":"known-published-model-compatibility-v1";
        StemGroups = Array.AsReadOnly(ordered.GroupBy(m => m.SourceStem, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new SourceMapStemGroup(g.Key, g.First().SourceStemIdentitySha256, g.Select(m => m.SourceGsMapId))).ToArray());
        ServerSelectedCandidateCount = ordered.Count(m => m.WorldsetSelection.SelectedCandidate);
        IdentitySha256 = SourceMapDefinitionCompiler.Digest(new[] { ContractVersion, SourceRevisionSha1 }
            .Concat(identityWitnesses??InputWitnesses.Select(w => w.Sha256)).Concat(ordered.Select(m => m.IdentitySha256)).ToArray());
    }
}
