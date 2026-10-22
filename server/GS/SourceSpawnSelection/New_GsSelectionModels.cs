namespace Jianxia2.Server.GS.SourceSpawnSelection;

public readonly record struct New_GsSelectionPoint(int X, int Y);
public enum New_GsSelectionMode { Initial, Rebirth }
public enum New_GsSelectionStatus { Complete, UnknownQuery, InvalidInput, NoNameMatch, InvalidRandomResult }
public enum New_GsAnchorBranch { None, FirstEligibleUnreferenced, RandomFallback }
public sealed record New_GsSelectionDiagnostic(string Code, int IniIndex = -1, int DatIndex = -1);

/// <summary>Unknown is not a blocked cell. RawValue is the original query's full signed result.</summary>
public readonly record struct New_GsQueryObservation(int? RawValue, string Evidence)
{
    public static New_GsQueryObservation Known(int value, string evidence) => new(value, evidence);
    public static New_GsQueryObservation Unknown(string evidence) => new(null, evidence);
}

/// <summary>No nav-bool adapter is supplied. Provider must distinguish the two original predicates.
/// InitialAndRay models Q_6da50a. RebirthBase models Q_6da05e, extra=0.
/// Runtime layers, coordinate conversion and their current contents remain external obligations.</summary>
public interface INew_GsSelectionQueries
{
    New_GsQueryObservation InitialAndRay(New_GsSelectionPoint point);
    New_GsQueryObservation RebirthBase(New_GsSelectionPoint point);
}

/// <summary>Algorithm and generator are separate. No default RNG or invented original seed.</summary>
public interface INew_GsSelectionRandom
{
    uint Next(uint exclusiveBound);
}

/// <summary>Only the observed f628c6 recurrence. Caller-supplied seed is a hypothesis unless independently
/// observed; shared-call interleaving and original startup state are NOT reconstructed.</summary>
public sealed class New_GsObservedLcg(uint seed) : INew_GsSelectionRandom
{
    public uint State { get; private set; } = seed;
    public uint Next(uint exclusiveBound)
    {
        if (exclusiveBound == 0) return 0;
        State = unchecked(State * 0xF25u + 0x7385u);
        return State % exclusiveBound;
    }
}

/// <summary>Owns native name bytes including any terminating NUL; byte comparison, not Unicode/culture comparison.</summary>
public sealed class New_GsSelectionIni
{
    private readonly byte[] name;
    internal ReadOnlySpan<byte> NameBytes => name;
    public byte[] CopyNameBytes() => (byte[])name.Clone();
    public int Number { get; }
    public New_GsSelectionIni(ReadOnlySpan<byte> nativeName, int number) { name = nativeName.ToArray(); Number = number; }
}
public sealed class New_GsSelectionDat
{
    private readonly byte[] name;
    internal ReadOnlySpan<byte> NameBytes => name;
    public byte[] CopyNameBytes() => (byte[])name.Clone();
    public short SignedPointCount { get; }
    public IReadOnlyList<New_GsSelectionPoint> Anchors { get; }
    public New_GsSelectionDat(ReadOnlySpan<byte> nativeName, short signedPointCount, IEnumerable<New_GsSelectionPoint> anchors)
    { name = nativeName.ToArray(); SignedPointCount = signedPointCount; Anchors = Array.AsReadOnly(anchors.ToArray()); }
}

public sealed class New_GsSelectionData
{
    public IReadOnlyList<New_GsSelectionIni> Ini { get; }
    public IReadOnlyList<New_GsSelectionDat> Dat { get; }
    public IReadOnlyList<New_GsSelectionDiagnostic> Diagnostics { get; }
    public New_GsSelectionData(IEnumerable<New_GsSelectionIni> ini, IEnumerable<New_GsSelectionDat> dat)
    {
        Ini = Array.AsReadOnly(ini.ToArray()); Dat = Array.AsReadOnly(dat.ToArray());
        var diagnostics = new List<New_GsSelectionDiagnostic>();
        if (Ini.Count != Dat.Count) diagnostics.Add(new("ini_dat_count_mismatch"));
        for (int i = 0; i < Ini.Count; i++)
        {
            int d = FindLastDat(Ini[i].NameBytes, false);
            if (d < 0) diagnostics.Add(new("ini_name_without_dat_match", i));
            else
            {
                if (d != i) diagnostics.Add(new("ini_dat_index_mismatch", i, d));
                if (d >= Ini.Count) diagnostics.Add(new("native_anchor_ini_index_out_of_range", i, d));
                if (Dat.Count(x => NativeNamesEqual(Ini[i].NameBytes, x.NameBytes, false)) > 1)
                    diagnostics.Add(new("duplicate_dat_name_last_match_selected", i, d));
            }
        }
        Diagnostics = diagnostics.AsReadOnly();
    }
    internal int FindLastDat(ReadOnlySpan<byte> name, bool first32)
    {
        int found = -1;
        for (int d = 0; d < Dat.Count; d++) if (NativeNamesEqual(name, Dat[d].NameBytes, first32)) found = d;
        return found;
    }
    internal static bool NativeNamesEqual(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b, bool first32)
    {
        // End of provided storage is an implicit C terminator. Malformed unterminated native storage
        // is not emulated; callers must provide the complete bytes for full strcmp semantics.
        int limit = first32 ? 32 : Math.Max(a.Length, b.Length) + 1;
        for (int n = 0; n < limit; n++)
        {
            byte aa = n < a.Length ? a[n] : (byte)0, bb = n < b.Length ? b[n] : (byte)0;
            if (aa != bb) return false;
            if (aa == 0) return true;
        }
        return true;
    }
}

/// <summary>Private replay counters, not an online population. Single-threaded; callbacks must not re-enter.
/// Unknown observations after selection do not roll counters back. Discard this replay state before rerunning.</summary>
public sealed class New_GsSelectionState
{
    public New_GsSelectionData Data { get; }
    private readonly int[][] references;
    public New_GsSelectionState(New_GsSelectionData data, IReadOnlyList<int[]>? initialReferences = null)
    {
        Data = data;
        if (initialReferences is not null && initialReferences.Count != data.Dat.Count) throw new ArgumentException("reference_sort_count");
        references = new int[data.Dat.Count][];
        for (int d = 0; d < references.Length; d++)
        {
            references[d] = initialReferences is null ? new int[data.Dat[d].Anchors.Count] : (int[])initialReferences[d].Clone();
            if (references[d].Length != data.Dat[d].Anchors.Count) throw new ArgumentException("reference_anchor_count");
        }
    }
    public int ReferenceAt(int datIndex, int anchorIndex) => references[datIndex][anchorIndex];
    public int[][] CopyReferences() => references.Select(row => (int[])row.Clone()).ToArray();
    internal int Increment(int d, int j) => references[d][j] = unchecked(references[d][j] + 1);
    internal int DecrementClamp(int d, int j)
    {
        int next = unchecked(references[d][j] - 1);
        return references[d][j] = next < 0 ? 0 : next;
    }
}

public sealed record New_GsSelectionReceipt(
    New_GsSelectionStatus Status, string Detail, New_GsSelectionMode Mode, int DatIndex,
    int AnchorIndex = -1, New_GsAnchorBranch Branch = New_GsAnchorBranch.None,
    New_GsSelectionPoint? BasePoint = null, New_GsSelectionPoint? FinalPoint = null,
    int? Direction = null, int LastPassedStep = 0, int RayQueries = 0, int BaseQueries = 0,
    int? ReferenceBefore = null, int? ReferenceAfter = null, New_GsQueryObservation? StoppingQuery = null);

public enum New_GsAllocationObservation { Unknown, Failed, Succeeded }
public enum New_GsCreatorReturnObservation { Unknown, Null, NonNull }
public enum New_GsRegionMembershipObservation { Unknown, NotJoined, Joined }
public enum New_GsVisibilityObservation { Unknown, NotPublished, Published }
/// <summary>Four independent observations. No implication from allocation/nonnull to membership/visibility.</summary>
public sealed record New_GsCreationReceipt(New_GsAllocationObservation Allocation,
    New_GsCreatorReturnObservation CreatorReturn, New_GsRegionMembershipObservation RegionMembership,
    New_GsVisibilityObservation Visibility, string Evidence)
{
    public static New_GsCreationReceipt Unknown { get; } = new(New_GsAllocationObservation.Unknown,
        New_GsCreatorReturnObservation.Unknown, New_GsRegionMembershipObservation.Unknown, New_GsVisibilityObservation.Unknown, "NOT_OBSERVED");
}
public sealed record New_GsInitialAttempt(int IniIndex, int AttemptIndex, int OuterNumber,
    int AnchorNumberOperand, New_GsSelectionReceipt Selection);
public sealed record New_GsInitialAttemptReceipt(New_GsInitialAttempt Attempt, New_GsCreationReceipt Creation);
public sealed record New_GsInitialReplayReceipt(bool Completed, IReadOnlyList<New_GsInitialAttemptReceipt> Attempts,
    New_GsSelectionReceipt? UnresolvedSelection, IReadOnlyList<New_GsSelectionDiagnostic> Diagnostics);
public sealed record New_GsReleaseReceipt(bool Released, bool InvalidInput, string Detail, int DatIndex = -1,
    int AnchorIndex = -1, int? ReferenceBefore = null, int? ReferenceAfter = null);
public sealed record New_GsRebirthSelectionReceipt(bool Completed, New_GsReleaseReceipt Release,
    New_GsSelectionReceipt? Selection, int ResultAnchorIndex, New_GsSelectionPoint ResultSavedPoint);
