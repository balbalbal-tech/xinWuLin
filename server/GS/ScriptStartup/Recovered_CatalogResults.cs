using Recovered.GS.Configuration;
using Recovered.GS.ConfigurationSelector;

namespace Recovered.GS.ScriptStartup;

public enum Recovered_CatalogStatus
{
    ParsedPlain, EmptyTable, NotSupplied, KnownOpenFailure, UnsupportedUnknownInput, UnsupportedSelector
}

/// <summary>NEW inspection row. Disabled Script/FuncName are previews; the original row branch skips their getters.</summary>
public sealed class Recovered_ScriptInitRow
{
    private readonly byte[] _script, _function;
    public int Row { get; }
    public int EnableStatus { get; }
    public int Enable { get; }
    public int ScriptStatus { get; }
    public int FunctionStatus { get; }
    /// <summary>Original nonzero gate only, including missing/empty names; not registry/load/execution success.</summary>
    public bool IsCallCandidate => Enable != 0;
    internal Recovered_ScriptInitRow(int row, int enableStatus, int enable,
        Recovered_ByteResult script, Recovered_ByteResult function)
    {
        Row = row; EnableStatus = enableStatus; Enable = enable;
        ScriptStatus = script.Status; FunctionStatus = function.Status;
        _script = script.Recovered_CopyBytes(); _function = function.Recovered_CopyBytes();
    }
    public byte[] Recovered_CopyScriptBytes() => (byte[])_script.Clone();
    public byte[] Recovered_CopyFunctionBytes() => (byte[])_function.Clone();
}

public sealed class Recovered_ManifestRow
{
    private readonly byte[] _name;
    public int Row { get; }
    public int CellStatus { get; }
    /// <summary>Byte prefix match only; not an actual original GS registration or source-open observation.</summary>
    public bool IsRegistrationCandidate { get; }
    internal Recovered_ManifestRow(int row, Recovered_ByteResult value, bool match)
    { Row = row; CellStatus = value.Status; _name = value.Recovered_CopyBytes(); IsRegistrationCandidate = match; }
    public byte[] Recovered_CopyNameBytes() => (byte[])_name.Clone();
}

/// <summary>NEW immutable result. Selector/source evidence is retained even when parsing is unsupported.</summary>
public sealed class Recovered_CatalogResult<T> where T : class
{
    private readonly T[] _rows;
    private readonly string[] _selectorSources;
    public Recovered_CatalogStatus Status { get; }
    public string Profile { get; }
    public string? SourceSha256 { get; }
    public string? CalculatedGitBlobSha1 { get; }
    public int SourceByteCount { get; }
    public Recovered_LoadDecision? SelectorDecision { get; }
    public Recovered_SelectorState SelectorStateAfter { get; }
    public int SourceRowCount { get; }
    public int SourceColumnCount { get; }
    public int CandidateCount { get; }
    public int RowCount => _rows.Length;
    internal Recovered_CatalogResult(Recovered_CatalogStatus status, Recovered_TableObservation source,
        Recovered_LoadDecision? decision, Recovered_SelectorState state, string[] selectorSources,
        T[] rows, int sourceRows = 0, int sourceColumns = 0, int candidates = 0)
    {
        Status = status; Profile = source.Profile; SourceSha256 = source.SourceSha256;
        CalculatedGitBlobSha1 = source.CalculatedGitBlobSha1; SourceByteCount = source.ByteCount;
        SelectorDecision = decision; SelectorStateAfter = state; _selectorSources = (string[])selectorSources.Clone();
        _rows = (T[])rows.Clone(); SourceRowCount = sourceRows; SourceColumnCount = sourceColumns; CandidateCount = candidates;
    }
    public T[] Recovered_CopyRows() => (T[])_rows.Clone(); // T has no mutable public state.
    public string[] Recovered_CopySelectorSourceHashes() => (string[])_selectorSources.Clone();
}
