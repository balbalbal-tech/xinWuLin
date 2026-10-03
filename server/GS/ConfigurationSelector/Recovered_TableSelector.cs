namespace Recovered.GS.ConfigurationSelector;

public enum Recovered_InitialState { ProvenColdStart, UnknownWarmState }
public enum Recovered_LoadRoute
{
    PlainParserSelected, UnsupportedTransform, TableOpenFailed, EmptyTableSuccess, StreamReadFailed,
    UnsupportedWritable, UnsupportedUnknownState, UnsupportedUnknownObservation, UnsupportedObservationBudget
}
public readonly record struct Recovered_LoadDecision(Recovered_LoadRoute Route, bool? SelectedTransform, int ObservationsConsumed);
public readonly record struct Recovered_SelectorState(bool StateKnown, bool Initialized, bool DecodeMode, int KeptPathCount, long InitializationAttempts);

/// <summary>
/// NEW original-control-flow reconstruction only. Not KAes, not a cipher or file loader.
/// All method names are explicit semantic aliases. Query path bytes are never normalized.
/// </summary>
public sealed class Recovered_TableSelector
{
    private readonly object _gate = new(); // NEW call serialization; no original locking claim.
    private readonly bool _stateKnown;
    private bool _initialized, _decodeMode;
    private readonly List<byte[]> _paths = new();
    private readonly List<string> _sourceHashes = new();
    private long _attempts;

    public Recovered_TableSelector(Recovered_InitialState initialState)
    {
        if (!Enum.IsDefined(initialState)) throw new ArgumentOutOfRangeException(nameof(initialState));
        _stateKnown = initialState == Recovered_InitialState.ProvenColdStart;
    }

    public Recovered_SelectorState Recovered_GetState()
    {
        lock (_gate) return new(_stateKnown, _initialized, _decodeMode, _paths.Count, _attempts);
    }
    public string[] Recovered_CopySourceHashes() { lock (_gate) return _sourceHashes.ToArray(); }

    /// <summary>Original init semantics; internal solely for normal lazy init and friend tests, no public hot reload.</summary>
    internal bool Recovered_InitializeKnown(Recovered_SelectorObservation observation)
    {
        lock (_gate)
        {
            if (!_stateKnown || observation.Recovered_Kind == Recovered_ObservationKind.Unknown)
                throw new ArgumentException("Initialization requires a known state and known observation.");
            _attempts++;
            if (observation.Recovered_Kind == Recovered_ObservationKind.KnownOpenFailure) return false;
            if ((long)_paths.Count + observation.Recovered_KeptPathCount > Recovered_SelectorObservation.MaxPaths)
                throw new ArgumentException("NEW cumulative path budget exceeded.");
            string hash = observation.Recovered_SourceSha256!;
            if (!_sourceHashes.Contains(hash) && _sourceHashes.Count >= 32)
                throw new ArgumentException("NEW source-history budget exceeded.");
            if (observation.Recovered_SwitchStatus == 1) _decodeMode = observation.Recovered_SwitchValue == 1;
            for (int i = 0; i < observation.Recovered_KeptPathCount; i++) _paths.Add(observation.Recovered_CopyKeptPath(i));
            if (!_sourceHashes.Contains(hash)) _sourceHashes.Add(hash);
            _initialized = true;
            return true;
        }
    }

    /// <summary>Internal selector null-path edge; factory open failure normally precedes such a path.</summary>
    internal bool Recovered_SelectKnownPath(byte[]? rawPath)
    {
        if (rawPath is null) return false;
        ValidatePath(rawPath);
        lock (_gate)
        {
            if (!_stateKnown || !_initialized) throw new InvalidOperationException("Known initialized state required.");
            return _decodeMode && _paths.Any(p => p.AsSpan().SequenceEqual(rawPath));
        }
    }

    private static void ValidatePath(byte[] path)
    {
        if (path.Length > 8 * 1024 * 1024 || path.AsSpan().IndexOf((byte)0) >= 0)
            throw new ArgumentException("NEW bounded NUL-free raw query path required.");
    }

    public Recovered_LoadDecision Recovered_EvaluateLoad(byte[] rawPath, Recovered_SelectorObservation[] observations,
        bool tableOpened = true, bool writable = false, long byteCount = 1, bool readSucceeded = true)
    {
        ArgumentNullException.ThrowIfNull(rawPath); ArgumentNullException.ThrowIfNull(observations);
        if (rawPath.Length > 8 * 1024 * 1024) throw new ArgumentException("NEW query-size budget exceeded.");
        if (byteCount < 0) throw new ArgumentOutOfRangeException(nameof(byteCount));
        if (observations.Length > 2) throw new ArgumentException("NEW observation budget: at most two per readonly load.");
        var path = (byte[])rawPath.Clone();
        ValidatePath(path); // Validate the owned snapshot, not an externally mutable array.
        var supplied = (Recovered_SelectorObservation[])observations.Clone();
        if (supplied.Any(o => o is null)) throw new ArgumentException("Use an explicit Unknown observation, not null.");
        lock (_gate)
        {
            int consumed = 0;
            if (!tableOpened) return new(Recovered_LoadRoute.TableOpenFailed, false, 0);
            if (writable) return new(Recovered_LoadRoute.UnsupportedWritable, false, 0);
            if (!_stateKnown) return new(Recovered_LoadRoute.UnsupportedUnknownState, null, 0);
            Recovered_LoadRoute? TryLazyInit()
            {
                if (_initialized) return null; // No auto reload; unused observations do not change cached state.
                if (consumed == supplied.Length) return Recovered_LoadRoute.UnsupportedObservationBudget;
                var observation = supplied[consumed++];
                if (observation.Recovered_Kind == Recovered_ObservationKind.Unknown)
                    return Recovered_LoadRoute.UnsupportedUnknownObservation;
                Recovered_InitializeKnown(observation);
                return null;
            }
            var failure = TryLazyInit();
            if (failure.HasValue) return new(failure.Value, null, consumed);
            bool selected = _initialized && Recovered_SelectKnownPath(path);
            if (byteCount == 0) return new(Recovered_LoadRoute.EmptyTableSuccess, selected, consumed);
            if (!readSucceeded) return new(Recovered_LoadRoute.StreamReadFailed, selected, consumed);
            failure = TryLazyInit();
            if (failure.HasValue) return new(failure.Value, selected, consumed);
            // The factory's selected flag is deliberately NOT recomputed after the stream-stage retry.
            return new(_initialized && selected ? Recovered_LoadRoute.UnsupportedTransform : Recovered_LoadRoute.PlainParserSelected,
                       selected, consumed);
        }
    }
}
