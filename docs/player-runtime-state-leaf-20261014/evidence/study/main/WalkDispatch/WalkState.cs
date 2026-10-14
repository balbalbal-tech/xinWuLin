using System.Collections.ObjectModel;
using Jianxia2.Server.GS.Actors;

namespace Jianxia2.Server.GS.WalkDispatch;

/// <summary>NEW explicit knowledge marker. default is unknown, never known zero.</summary>
public readonly record struct Known<T>(bool IsKnown, T Value)
{
    public static Known<T> Of(T value) => new(true, value);
}
public readonly record struct SourceLocation(int Map, int Region, int CellX, int CellY,
    int OffsetX, int OffsetY, sbyte Direction, int BaseX, int BaseY);
public readonly record struct MovementContext(int Word10, int Word14, int Word18, int Word1C);
public readonly record struct PlayerRelation(int OwnerIndex, uint Control5B20, uint Control5B24, byte Companion5B2C);

/// <summary>Caller-supplied source reads at an already reached command boundary.
/// BaseX/BaseY must be actual 5ffd12/6d99d0 results for this exact location.
/// No constructor infers attributes, owner relation, map, callback, or admission.</summary>
public record WalkInitialState
{
    public Known<uint> SourceId { get; init; }
    public Known<int> OwnerIndex { get; init; }
    public Known<int> Flags138 { get; init; }
    public Known<int> Kind15C { get; init; }
    public Known<int> Action140 { get; init; }
    public Known<ulong> Callback148 { get; init; }
    public Known<long> Callback150 { get; init; }
    public Known<byte> DispatchFlag158 { get; init; }
    public Known<int> Flags1448 { get; init; }
    public Known<short> Field14CC { get; init; }
    public Known<int> Counter18B0 { get; init; }
    public Known<int> Idle18C4 { get; init; }
    public Known<int> Counter18CC { get; init; }
    public Known<int> FieldEFC { get; init; }
    public Known<Recovered_RawNpcCommand> C { get; init; }
    public Known<Recovered_RawNpcCommand> D { get; init; }
    public Known<Recovered_RawNpcCommand> S { get; init; }
    public Known<SourceLocation> Location { get; init; }
    public Known<MovementContext> Context { get; init; }
    public Known<PlayerRelation> Player { get; init; }
    public IReadOnlyDictionary<int, int> Attributes { get; init; } = new ReadOnlyDictionary<int,int>(new Dictionary<int,int>());
}
public sealed record WalkSnapshot : WalkInitialState
{
    internal WalkSnapshot(WalkInitialState state, int queueCount) : base(state) => QueueCount = queueCount;
    public int QueueCount { get; }
}
/// <summary>One shared authority. Queue is the caller's existing raw FIFO, not a copy.
/// NEW queue-shared serialization; a claimed state rejects standalone dispatch.</summary>
public sealed class WalkState
{
    public WalkState(Recovered_RawNpcCommandQueue queue, WalkInitialState initial)
    {
        ArgumentNullException.ThrowIfNull(queue); ArgumentNullException.ThrowIfNull(initial);
        ArgumentNullException.ThrowIfNull(initial.Attributes);
        Queue = queue;
        Data = initial with { Attributes = new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(initial.Attributes)) };
    }
    public Recovered_RawNpcCommandQueue Queue { get; }
    internal WalkInitialState Data;
    internal bool Visiting;
    internal object Gate => Queue.SyncRoot;
    private object? _owner;
    internal void ClaimOwner(object owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        lock (Gate)
        {
            if (_owner is not null || Visiting) throw new InvalidOperationException("WalkState already owned or visiting.");
            _owner = owner;
        }
    }
    internal void AssertOwner(object owner)
    {
        if (!ReferenceEquals(_owner, owner) || owner is null)
            throw new InvalidOperationException("Wrong WalkState authority binding.");
    }
    internal void AssertStandalone()
    {
        if (_owner is not null) throw new InvalidOperationException("WalkState is exclusively authority-owned.");
    }
    internal WalkInitialState ReadOwned(object owner)
    {
        AssertOwner(owner);
        if (!System.Threading.Monitor.IsEntered(Gate)) throw new InvalidOperationException("Owner gate required.");
        return Data;
    }
    // NEW narrow commit boundary. Authority prevalidates typed effects and prepares immutable
    // records before invoking this. It may only change fields the recovered step writes.
    internal void ApplyPreparedRootEffects(object owner, WalkInitialState prepared)
    {
        AssertOwner(owner);
        ArgumentNullException.ThrowIfNull(prepared);
        if (!System.Threading.Monitor.IsEntered(Gate)) throw new InvalidOperationException("Owner gate required.");
        if (prepared.SourceId != Data.SourceId || prepared.OwnerIndex != Data.OwnerIndex ||
            prepared.Kind15C != Data.Kind15C || prepared.Flags138 != Data.Flags138 ||
            prepared.Field14CC != Data.Field14CC ||
            prepared.Counter18CC != Data.Counter18CC || prepared.FieldEFC != Data.FieldEFC ||
            prepared.C != Data.C || prepared.D != Data.D || prepared.S != Data.S ||
            prepared.Player != Data.Player || !ReferenceEquals(prepared.Attributes, Data.Attributes) ||
            prepared.Location.IsKnown != Data.Location.IsKnown ||
            (prepared.Location.IsKnown && (prepared.Location.Value.Map != Data.Location.Value.Map ||
                prepared.Location.Value.Region != Data.Location.Value.Region)) ||
            prepared.Context.IsKnown != Data.Context.IsKnown ||
            (prepared.Context.IsKnown && prepared.Context.Value.Word18 != Data.Context.Value.Word18))
            throw new InvalidOperationException("Prepared root effects contain a non-step field change.");
        Data = prepared;
    }
    public WalkSnapshot Snapshot() { lock (Gate) return new(Data, Queue.Count); }
}
public sealed record CommandBoundaryEvidence(long Frame, uint SourceId, string Basis);
public enum UnsupportedKind { MissingKnownValue, Profile, DirectionResolver, ActionStep, IdleRegeneration, ArithmeticDomain }
public sealed record UnsupportedBoundary(uint PC, string Reason, UnsupportedKind Kind = UnsupportedKind.Profile);
public enum DispatchStatus { NoHead, UnsupportedBeforePop, UnsupportedAfterPop, ConsumedWithoutEstablish, EstablishedWithNotificationDisposition }
public enum ActionStatus { NotInvoked, IdleIncremented, Stopped, Unsupported, NewMetricAdvanced }
public sealed record WalkTraceEvent(string Stage, WalkSnapshot Snapshot);
public sealed record WalkVisitResult(long Frame, DispatchStatus DispatchStatus, ActionStatus ActionStatus,
    int Consumed, UnsupportedBoundary? Boundary, IReadOnlyList<WalkTraceEvent> Trace);
