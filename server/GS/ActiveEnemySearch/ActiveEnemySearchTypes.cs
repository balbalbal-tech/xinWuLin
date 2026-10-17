namespace Jianxia2.Server.GS.ActiveEnemySearch;

/// <summary>NEW pure-input representation. Known values are observations, not live
/// owner capabilities. Default means unknown; unknown is never coerced to zero.</summary>
public readonly record struct SearchObserved<T>
{
    public bool IsKnown { get; }
    public T Value { get; }
    private SearchObserved(T value) { Value = value; IsKnown = true; }
    public static SearchObserved<T> Of(T value) => new(value);
}

public readonly record struct SearchPoint(int X, int Y);

/// <summary>One original list-node pool lookup and the scalar/helper observations
/// that may subsequently be read. Helper results are not recomputed by this module.</summary>
public sealed record SearchCandidate
{
    public SearchObserved<bool> PoolPointerIsNull { get; init; }
    public SearchObserved<uint> Uid08 { get; init; }
    public SearchObserved<int> Index0C { get; init; }
    public SearchObserved<int> Relation4C8DC8 { get; init; }
    public SearchObserved<int> Relation4C8F0A { get; init; }
    public SearchObserved<uint> Flags1448 { get; init; }
    public SearchObserved<bool> AiPointerFA0IsNull { get; init; }
    public SearchObserved<int> AiVirtual20AtZero { get; init; }
    public SearchObserved<int> Action140 { get; init; }
    public SearchObserved<int> AttributeC2 { get; init; }
    public SearchObserved<SearchPoint> Coordinates5FFC8A { get; init; }
}

/// <summary>A supplied full original-order list. Completeness/order are input facts,
/// not authenticated here. No Host player enumeration is implemented or admitted.</summary>
public sealed record SearchRegionObservation(
    SearchObserved<int> RegionIndex,
    SearchObserved<bool> CompleteOriginalOrder,
    IReadOnlyList<SearchCandidate>? Candidates);

public sealed record Table5SearchObservations(
    SearchObserved<short> TableAi,
    SearchObserved<int> Kind15C,
    SearchObserved<int> VisionF10,
    SearchObserved<int> CurrentRegion7C,
    SearchObserved<SearchPoint> Coordinates5FFC8A,
    SearchRegionObservation CurrentRegion,
    IReadOnlyList<SearchRegionObservation> EightNeighborsInNativeOrder);

public enum SearchDisposition { Selected, NoEnemy, Unsupported }
public sealed record SearchResult(SearchDisposition Disposition, uint BoundaryPc,
    int ReturnedIndex, int? ManhattanDistance, SearchCandidate? SelectedCandidate, string Detail);

public readonly record struct StrategyMember(int ObjectOffset, ulong EncodedToken, uint VirtualEntry, long ThisAdjustment = 0);
public sealed record StrategyDescription(short TableAi, int RegistryId, uint TemplateBranchPc,
    uint ConstructorPc, ulong VtableVa, IReadOnlyList<StrategyMember> Members);
public sealed record StrategyResolution(StrategyDescription? Strategy, uint BoundaryPc, string Detail);

public sealed record AcquisitionPostfilterObservations(
    SearchObserved<bool> ResolvedTargetIsNull,
    SearchObserved<int> Distance4CA0A4,
    SearchObserved<int> VisionF10,
    SearchObserved<uint> SourceFlags138,
    SearchObserved<short> SourceD6,
    SearchObserved<int> TargetAttributeC0,
    SearchObserved<short> TargetD6);
public enum PostfilterDisposition { EligibleForSourceWrites, Rejected, Unsupported }
public sealed record PostfilterResult(PostfilterDisposition Disposition, uint BoundaryPc, string Detail);
public sealed record UnsupportedLiveResult(uint BoundaryPc, string Detail);
