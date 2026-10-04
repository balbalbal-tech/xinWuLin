using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.Server.GS.Actors;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.Npcs;

public sealed record New_TemplateQueryLimits(int MaximumUniqueValues, int MaximumValueLogicalBytes,
    int FailBeforeValueRequest = 0, int FailBeforeIndexRequest = 0);
public readonly record struct New_TemplateQueryAccounting(int AttemptedValueRequests, int SuccessfulValueRequests,
    int CumulativeValueLogicalBytes, int PeakValueLogicalBytes, int LiveValueLogicalBytes,
    Recovered_IdentityNodeAccounting PrivateNewIndex);
public readonly record struct New_TemplateQueryBuildResult(New_NpcTemplateQueryFragment? Owner, string? NewFailure,
    New_TemplateQueryAccounting AccountingAfterNormalCleanup);
public readonly record struct New_TemplateFragmentImportHistory(int TableRows, int SkippedEmpty, int SkippedOverlong,
    int AcceptedNameRows, int DuplicateKeys, int HeldValues);
public readonly record struct Recovered_TemplateQueryResult(bool FoundInFragment, New_NpcTemplateQueryFragment.Value HeldValue);
public readonly record struct Recovered_KnownTemplateDword(bool Known, uint? Value);

/// <summary>NEW bounded observation payload budget. Each owned twelve-entry
/// array carries 336 value-type payload bytes; CLR headers/alignment are separate.</summary>
public sealed record New_TemplateObservationLimits(int MaximumPayloadBytes, int FailBeforeRequest = 0);
public readonly record struct New_TemplateIntegerObservation(int SourceRow, int SourceColumn,
    int TemplateOffset, int StoreWidth, int SourceCellStatus, int ParsedValue, New_TabIntegerReferenceRoute Route);
public readonly record struct New_TemplateObservationAccounting(int AttemptedRequests, int SuccessfulRequests,
    int CumulativePayloadBytes, int PeakPayloadBytes, int LivePayloadBytes, int NewCompatibilityReads);
public readonly record struct New_TemplateIntegerBuildResult(New_NpcTemplateQueryFragment? Owner, string? NewFailure,
    New_TemplateQueryAccounting StorageAfterNormalCleanup, New_TemplateObservationAccounting ObservationsAfterNormalCleanup);

/// <summary>NEW owned, immutable key/name/row fragment imported from explicitly
/// confirmed plaintext. Source unique-insert/find/fallback semantics are executable;
/// the rest of 5f6eec, original global startup, and 5ad3f6 are not completed.
/// Private RB indices are NEW managed metadata, never original template nodes.</summary>
public sealed class New_NpcTemplateQueryFragment : IDisposable
{
    public sealed class Value
    {
        private readonly New_NpcTemplateQueryFragment owner;
        private byte?[]? bytes;
        private New_TemplateIntegerObservation[]? integerObservations;
        internal Value(New_NpcTemplateQueryFragment owner, byte?[] owned, uint? key, New_TemplateIntegerObservation[]? observations = null)
        { this.owner = owner; bytes = owned; SourceKey = key; integerObservations = observations; }
        public uint? SourceKey { get; }
        public bool IsZeroFallback => SourceKey is null;
        internal void Release()
        {
            if (integerObservations is not null) { owner.ReleaseObservationPayload(); integerObservations = null; }
            bytes = null;
        }
        /// <summary>Owned copy of this retained value's twelve observations.
        /// Legacy fragments and the specific zero fallback have no getter history.
        /// A caller may edit the copy without changing this held value.</summary>
        public New_TemplateIntegerObservation[] New_CopyInitialIntegerObservations()
        { RequireOwner(owner); return integerObservations is null ? [] : (New_TemplateIntegerObservation[])integerObservations.Clone(); }
        internal void RequireOwner(New_NpcTemplateQueryFragment expected)
        {
            expected.RequireLive();
            if (!ReferenceEquals(expected, owner)) throw new InvalidOperationException("NEW wrong fragment owner");
            if (bytes is null) throw new ObjectDisposedException(nameof(Value));
        }
        public byte? ReadByte(int offset)
        { RequireOwner(owner); if (offset < 0 || offset >= Recovered_TemplatePairCopy.ValueLength) throw new ArgumentOutOfRangeException(nameof(offset)); return bytes![offset]; }
        public Recovered_KnownTemplateDword ReadDword(int offset)
        {
            RequireOwner(owner); if (offset < 0 || offset > Recovered_TemplatePairCopy.ValueLength - 4) throw new ArgumentOutOfRangeException(nameof(offset));
            Span<byte> b = stackalloc byte[4];
            for (int i = 0; i < 4; i++) { if (bytes![offset + i] is not byte n) return new(false, null); b[i] = n; }
            return new(true, BinaryPrimitives.ReadUInt32LittleEndian(b));
        }
        public uint RequireKnownDword(int offset)
        { var result = ReadDword(offset); return result.Known ? result.Value!.Value : throw new NotSupportedException("Template field not recovered in this fragment"); }
        public byte?[] CopySourceObservations() { RequireOwner(owner); return (byte?[])bytes!.Clone(); }
        public byte[] CopyNameBytes()
        {
            RequireOwner(owner); int count = 0;
            while (count < 64 && bytes![4 + count] != 0) count++;
            var result = new byte[count]; for (int i = 0; i < count; i++) result[i] = bytes![4 + i]!.Value;
            return result;
        }
    }
    private readonly Recovered_IdentityRegistry index;
    private readonly Value?[] values;
    private readonly New_TemplateQueryLimits limits;
    private Value? fallback;
    private int count, attempted, successful, cumulative, peak, live;
    private bool disposed;
    private bool firstIntegerField;
    private bool twelveIntegerFields;
    private int observationAttempted, observationSuccessful, observationCumulative, observationPeak, observationLive, compatibilityReads;
    public const int New_ObservationPayloadBytesPerValue = 12 * 7 * 4;
    private static ReadOnlySpan<int> IntegerColumns => [2, 3, 4, 5, 6, 7, 8, 9, 10, 13, 14, 15];
    private static ReadOnlySpan<int> IntegerOffsets => [0x44, 0x4c, 0x4d, 0x48, 0x4e, 0x4f, 0x50, 0x51, 0x54, 0x60, 0x62, 0x64];
    private static ReadOnlySpan<int> IntegerWidths => [1, 1, 1, 4, 1, 1, 1, 1, 4, 2, 2, 2];
    private New_TemplateFragmentImportHistory history;
    private New_NpcTemplateQueryFragment(New_TemplateQueryLimits limits, string sha256, int newMaximumUniqueValues)
    {
        this.limits = limits; SourcePlainBytesSha256 = sha256;
        values = new Value?[limits.MaximumUniqueValues];
        var indexLimits = new Recovered_IdentityNodeLimits(limits.MaximumUniqueValues * 40,
            limits.MaximumUniqueValues * 40, limits.MaximumUniqueValues, limits.FailBeforeIndexRequest);
        index = newMaximumUniqueValues == 8192
            ? Recovered_IdentityRegistry.New_ForTemplateQuery8192(indexLimits)
            : Recovered_IdentityRegistry.Recovered_ConstructAt4d4e8a(indexLimits);
    }
    private void RequireLive() { if (disposed) throw new ObjectDisposedException(nameof(New_NpcTemplateQueryFragment)); }
    public string SourcePlainBytesSha256 { get; }
    public bool OriginalLoaderCompleted => false;
    public bool OriginalGlobalStartupCompleted => false;
    public bool FullTemplateFieldsAvailable => false;
    /// <summary>The first integer store executed. The following address records its
    /// historical boundary, not the endpoint of a larger twelve-field fragment.</summary>
    public bool FirstIntegerFieldAvailable => firstIntegerField;
    public uint? FirstIntegerContinuationAddress => firstIntegerField ? 0x5f7122u : null;
    /// <summary>Knowledge through the twelve local stores only: 89 of the bounded
    /// 364 bytes are known. Later original callees and map insertion remain pending.</summary>
    public bool TwelveIntegerFragmentAvailable => twelveIntegerFields;
    public uint? TwelveIntegerContinuationAddress => twelveIntegerFields ? 0x5f73e0u : null;
    public New_TemplateObservationAccounting New_ReadObservationAccounting() => new(observationAttempted,
        observationSuccessful, observationCumulative, observationPeak, observationLive, compatibilityReads);
    public New_TemplateFragmentImportHistory ImportHistory => history;
    public int Count { get { RequireLive(); return count; } }
    public New_TemplateQueryAccounting ReadAccounting() => new(attempted, successful, cumulative, peak, live, index.ReadAccounting());
    public Value ZeroFallback { get { RequireLive(); return fallback!; } }

    /// <summary>Imports only the source row/name fragment and source unique-key
    /// insertion rule. No caller initialized flag, candidate-list input, mutable
    /// value factory, or whole-loader completion token is accepted. The table
    /// provenance is retained as exact raw bytes SHA-256, without code-page conversion.</summary>
    public static New_TemplateQueryBuildResult New_ImportNameRowFragment(byte[] confirmedPlainTable,
        Recovered_TableInputForm inputForm, New_TemplateQueryLimits limits)
        => ImportNameRowFragment(confirmedPlainTable, inputForm, limits, 4096);
    /// <summary>NEW explicit capacity-only adaptation for complete GS loose-table
    /// queries. All field knowledge, import/source boundaries and default API remain unchanged.</summary>
    public static New_TemplateQueryBuildResult New_ImportNameRowFragment8192(byte[] confirmedPlainTable,
        Recovered_TableInputForm inputForm, New_TemplateQueryLimits limits)
        => ImportNameRowFragment(confirmedPlainTable, inputForm, limits, 8192);
    /// <summary>NEW controlled import through the first integer store at 5f711c.
    /// Continuation 5f7122 and original later map insertion remain pending.
    /// Every eligible duplicate row also reads column 2 before first-value selection.</summary>
    public static New_TemplateQueryBuildResult New_ImportFirstIntegerFragment8192(byte[] confirmedPlainTable,
        Recovered_TableInputForm inputForm, New_TemplateQueryLimits limits)
        => ImportNameRowFragment(confirmedPlainTable, inputForm, limits, 8192, true);
    private static New_TemplateQueryBuildResult ImportNameRowFragment(byte[] confirmedPlainTable,
        Recovered_TableInputForm inputForm, New_TemplateQueryLimits limits, int newMaximumUniqueValues, bool firstInteger = false)
    {
        ArgumentNullException.ThrowIfNull(confirmedPlainTable); ArgumentNullException.ThrowIfNull(limits);
        if (limits.MaximumUniqueValues < 0 || limits.MaximumUniqueValues > newMaximumUniqueValues
            || limits.MaximumValueLogicalBytes < 0 || limits.MaximumValueLogicalBytes > (newMaximumUniqueValues + 1) * Recovered_TemplatePairCopy.ValueLength
            || limits.FailBeforeValueRequest < 0 || limits.FailBeforeValueRequest > limits.MaximumUniqueValues + 1
            || limits.FailBeforeIndexRequest < 0 || limits.FailBeforeIndexRequest > limits.MaximumUniqueValues)
            throw new ArgumentOutOfRangeException(nameof(limits));
        // Validate/copy raw input and create all outer metadata before publication.
        if (confirmedPlainTable.Length > 8 * 1024 * 1024) throw new ArgumentException("NEW input-size bound");
        var ownedInput = (byte[])confirmedPlainTable.Clone();
        var table = new KTabFile(ownedInput, inputForm);
        if (table.Recovered_RowCount > 100000) throw new ArgumentException("NEW row bound");
        string sha = Convert.ToHexString(SHA256.HashData(ownedInput)).ToLowerInvariant();
        var owner = new New_NpcTemplateQueryFragment(limits, sha, newMaximumUniqueValues);
        owner.firstIntegerField = firstInteger;
        bool published = false;
        try
        {
            string? failure = owner.AllowValueRequest();
            if (failure is not null) return owner.Fail(failure);
            // Source 5f6f4f is the specific 0x16c-byte fallback memset fragment.
            var zero = new byte?[Recovered_TemplatePairCopy.ValueLength]; Array.Fill<byte?>(zero, 0);
            owner.fallback = new(owner, zero, null); owner.CommitValueRequest();
            int empty = 0, longNames = 0, accepted = 0, duplicates = 0;
            Span<byte> sourceRow = stackalloc byte[4];
            for (int row = 2; row <= table.Recovered_RowCount; row++)
            {
                byte[] name = table.Recovered_GetString(row, 1, capacity: 128).Recovered_CopyBytes();
                if (name.Length == 0) { empty++; continue; }
                if (name.Length > 63) { longNames++; continue; }
                accepted++; uint key = Recovered_NpcDefinitions.TemplateNameHash(name);
                byte sourceFirstField = 0;
                if (firstInteger)
                {
                    try
                    {
                        // Source ignores status, then copies AL from the integer
                        // output temporary. Truncation is low-byte, never clamping.
                        sourceFirstField = unchecked((byte)table.Recovered_GetInteger(row, 2, 0).Value);
                    }
                    catch (Recovered_TabIntegerDomainException error)
                    {
                        return owner.Fail($"NEW first integer row {row} column 2: {error.NewReason}; source cell status {error.SourceCellStatus}");
                    }
                }
                if (owner.FindExact(key) is not null) { duplicates++; continue; }
                if (owner.count == limits.MaximumUniqueValues) return owner.Fail("NEW unique-value bound");
                failure = owner.AllowValueRequest(); if (failure is not null) return owner.Fail(failure);
                var fragment = new byte?[Recovered_TemplatePairCopy.ValueLength];
                BinaryPrimitives.WriteInt32LittleEndian(sourceRow, row);
                for (int i = 0; i < 4; i++) fragment[i] = sourceRow[i];
                // strncpy(name,64) and explicit +0x43 terminator; the remaining
                // numeric fields are intentionally not transplanted from temp zeroes.
                for (int i = 0; i < 64; i++) fragment[4 + i] = i < name.Length ? name[i] : (byte)0;
                if (firstInteger) fragment[0x44] = sourceFirstField;
                var pair = Recovered_TemplatePairCopy.Recovered_CopyAt5fe23c(key, fragment).Recovered_CopyAt5fe2e4();
                var value = new Value(owner, pair.CopyValueObservations(), key); owner.CommitValueRequest();
                var inserted = owner.index.Recovered_GetOrInsertAt4d4c58(key);
                if (inserted.Entry is null) { value.Release(); owner.live -= Recovered_TemplatePairCopy.ValueLength; return owner.Fail(inserted.NewFailure!); }
                // Private ordinal metadata only. All value/copy allocations precede
                // index publication. No required allocations follow this commit.
                owner.index.Recovered_StoreMappedValueAt4caaf3(inserted.Entry, owner.count);
                owner.values[owner.count++] = value;
            }
            owner.history = new(table.Recovered_RowCount, empty, longNames, accepted, duplicates, owner.count);
            published = true; return new(owner, null, default);
        }
        finally { if (!published && !owner.disposed) owner.Dispose(); }
    }
    /// <summary>NEW explicit managed twelve-integer fragment. This selects the
    /// separately named digits-equals-tail reference conversion, recording its route
    /// per retained field. It stops before column 16 / parser 4b3a3a. No full loader,
    /// original map insertion, native atoi equivalence or HP overflow policy is claimed.</summary>
    public static New_TemplateIntegerBuildResult New_ImportTwelveIntegerFragmentWithAsciiEqualsTail8192(
        byte[] confirmedPlainTable, Recovered_TableInputForm inputForm, New_TemplateQueryLimits limits,
        New_TemplateObservationLimits observationLimits)
    {
        ArgumentNullException.ThrowIfNull(confirmedPlainTable); ArgumentNullException.ThrowIfNull(limits);
        ArgumentNullException.ThrowIfNull(observationLimits);
        if (limits.MaximumUniqueValues < 0 || limits.MaximumUniqueValues > 8192
            || limits.MaximumValueLogicalBytes < 0 || limits.MaximumValueLogicalBytes > 8193 * Recovered_TemplatePairCopy.ValueLength
            || limits.FailBeforeValueRequest < 0 || limits.FailBeforeValueRequest > limits.MaximumUniqueValues + 1
            || limits.FailBeforeIndexRequest < 0 || limits.FailBeforeIndexRequest > limits.MaximumUniqueValues
            || observationLimits.MaximumPayloadBytes < 0 || observationLimits.MaximumPayloadBytes > 8192 * New_ObservationPayloadBytesPerValue
            || observationLimits.FailBeforeRequest < 0 || observationLimits.FailBeforeRequest > limits.MaximumUniqueValues)
            throw new ArgumentOutOfRangeException(nameof(limits));
        if (confirmedPlainTable.Length > 8 * 1024 * 1024) throw new ArgumentException("NEW input-size bound");
        var ownedInput = (byte[])confirmedPlainTable.Clone();
        var table = new KTabFile(ownedInput, inputForm);
        if (table.Recovered_RowCount > 100000) throw new ArgumentException("NEW row bound");
        string sha = Convert.ToHexString(SHA256.HashData(ownedInput)).ToLowerInvariant();
        var owner = new New_NpcTemplateQueryFragment(limits, sha, 8192);
        owner.firstIntegerField = owner.twelveIntegerFields = true;
        bool published = false;
        try
        {
            string? failure = owner.AllowValueRequest(); if (failure is not null) return owner.FailInteger(failure);
            var zero = new byte?[Recovered_TemplatePairCopy.ValueLength]; Array.Fill<byte?>(zero, 0);
            owner.fallback = new(owner, zero, null); owner.CommitValueRequest();
            int empty = 0, longNames = 0, accepted = 0, duplicates = 0;
            Span<byte> sourceRow = stackalloc byte[4];
            Span<New_TemplateIntegerObservation> parsed = stackalloc New_TemplateIntegerObservation[12];
            for (int row = 2; row <= table.Recovered_RowCount; row++)
            {
                byte[] name = table.Recovered_GetString(row, 1, capacity: 128).Recovered_CopyBytes();
                if (name.Length == 0) { empty++; continue; }
                if (name.Length > 63) { longNames++; continue; }
                accepted++; uint key = Recovered_NpcDefinitions.TemplateNameHash(name);
                // All twelve reads occur even on duplicate keys, before first-value
                // selection. The bounded stack holds only this row, never a growing log.
                for (int i = 0; i < 12; i++)
                {
                    try
                    {
                        var read = table.New_GetIntegerWithAsciiEqualsTail(row, IntegerColumns[i], 0);
                        if (read.Route == New_TabIntegerReferenceRoute.NewAsciiDigitEqualsTail) owner.compatibilityReads++;
                        parsed[i] = new(row, IntegerColumns[i], IntegerOffsets[i], IntegerWidths[i], read.CellStatus, read.Value, read.Route);
                    }
                    catch (Recovered_TabIntegerDomainException error)
                    { return owner.FailInteger($"NEW twelve integers row {row} column {IntegerColumns[i]}: {error.NewReason}; source cell status {error.SourceCellStatus}"); }
                }
                if (owner.FindExact(key) is not null) { duplicates++; continue; }
                if (owner.count == limits.MaximumUniqueValues) return owner.FailInteger("NEW unique-value bound");
                failure = owner.AllowValueRequest(); if (failure is not null) return owner.FailInteger(failure);
                failure = owner.AllowObservationRequest(observationLimits); if (failure is not null) return owner.FailInteger(failure);
                var fragment = new byte?[Recovered_TemplatePairCopy.ValueLength];
                BinaryPrimitives.WriteInt32LittleEndian(sourceRow, row);
                for (int i = 0; i < 4; i++) fragment[i] = sourceRow[i];
                for (int i = 0; i < 64; i++) fragment[4 + i] = i < name.Length ? name[i] : (byte)0;
                foreach (var read in parsed)
                    for (int n = 0; n < read.StoreWidth; n++)
                        fragment[read.TemplateOffset + n] = unchecked((byte)((uint)read.ParsedValue >> (8 * n)));
                var pair = Recovered_TemplatePairCopy.Recovered_CopyAt5fe23c(key, fragment).Recovered_CopyAt5fe2e4();
                // Necessary array and Value metadata allocations precede publication.
                // Failure before these local objects are held leaves managed GC-owned
                // temporaries only; no native allocator/unwind equivalence is claimed.
                var value = new Value(owner, pair.CopyValueObservations(), key, parsed.ToArray());
                owner.CommitValueRequest(); owner.CommitObservationRequest();
                Recovered_RegistryResult inserted;
                try { inserted = owner.index.Recovered_GetOrInsertAt4d4c58(key); }
                catch
                {
                    // This value is not yet in owner.values; drop its owned storage
                    // before outer cleanup, then propagate the actual exception.
                    value.Release(); owner.live -= Recovered_TemplatePairCopy.ValueLength;
                    throw;
                }
                if (inserted.Entry is null)
                {
                    value.Release(); owner.live -= Recovered_TemplatePairCopy.ValueLength;
                    return owner.FailInteger(inserted.NewFailure!);
                }
                owner.index.Recovered_StoreMappedValueAt4caaf3(inserted.Entry, owner.count);
                owner.values[owner.count++] = value;
            }
            owner.history = new(table.Recovered_RowCount, empty, longNames, accepted, duplicates, owner.count);
            published = true; return new(owner, null, default, default);
        }
        finally { if (!published && !owner.disposed) owner.Dispose(); }
    }
    private string? AllowObservationRequest(New_TemplateObservationLimits limits)
    {
        observationAttempted++;
        if (observationAttempted == limits.FailBeforeRequest) return "NEW deterministic observation request failure";
        if (observationLive > limits.MaximumPayloadBytes - New_ObservationPayloadBytesPerValue) return "NEW observation payload-byte bound";
        return null;
    }
    private void CommitObservationRequest()
    {
        observationSuccessful++; observationLive += New_ObservationPayloadBytesPerValue;
        observationCumulative += New_ObservationPayloadBytesPerValue; observationPeak = Math.Max(observationPeak, observationLive);
    }
    private void ReleaseObservationPayload() { observationLive -= New_ObservationPayloadBytesPerValue; }
    private New_TemplateIntegerBuildResult FailInteger(string why)
    { Dispose(); return new(null, why, ReadAccounting(), New_ReadObservationAccounting()); }
    private string? AllowValueRequest()
    {
        attempted++;
        if (attempted == limits.FailBeforeValueRequest) return "NEW deterministic value request failure";
        if (live > limits.MaximumValueLogicalBytes - Recovered_TemplatePairCopy.ValueLength) return "NEW value logical-byte bound";
        return null;
    }
    private void CommitValueRequest() { successful++; live += Recovered_TemplatePairCopy.ValueLength; cumulative += Recovered_TemplatePairCopy.ValueLength; peak = Math.Max(peak, live); }
    private New_TemplateQueryBuildResult Fail(string why) { Dispose(); return new(null, why, ReadAccounting()); }
    private Value? FindExact(uint key)
    {
        if (index.Recovered_LowerBoundAt4d65dc(key) is not Recovered_IdentityRegistry.Entry e || e.CurrentPair.Key != key) return null;
        return values[e.CurrentPair.MappedValue]!;
    }
    /// <summary>5d7a66 existence semantics over this concrete partial container.</summary>
    public bool Recovered_ContainsAt5d7a66(uint key) { RequireLive(); return FindExact(key) is not null; }
    /// <summary>5f816a semantics: held value on hit; same owned fallback on every
    /// miss. FoundInFragment never means original loader/startup completed.</summary>
    public Recovered_TemplateQueryResult Recovered_GetAt5f816a(uint key)
    { RequireLive(); var v = FindExact(key); return new(v is not null, v ?? fallback!); }
    public Recovered_TemplateQueryResult Recovered_GetByNameAt5f8128(ReadOnlySpan<byte> originalNameBytes)
    { RequireLive(); return Recovered_GetAt5f816a(Recovered_NpcDefinitions.TemplateNameHash(originalNameBytes)); }
    public byte?[] New_CopyOwnedValue(Value value) { ArgumentNullException.ThrowIfNull(value); value.RequireOwner(this); return value.CopySourceObservations(); }
    /// <summary>NEW owner cleanup. It is not KNpcTemplate destructor, loader reload,
    /// or native allocator unwind. Repeated disposal/use rejects.</summary>
    public void Dispose()
    {
        RequireLive(); index.Dispose();
        for (int i = count - 1; i >= 0; i--) { values[i]!.Release(); values[i] = null; }
        fallback?.Release(); live = 0; disposed = true;
    }
}
