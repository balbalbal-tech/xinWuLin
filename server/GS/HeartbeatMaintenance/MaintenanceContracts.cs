using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.HeartbeatMaintenance;

// Raw CURRENT header observations, not empty booleans. Unknown pointer != null pointer.
public sealed record RingHeader(Known<ulong> Next, Known<ulong> Previous);
public sealed record VectorHeader(Known<ulong> Begin, Known<ulong> End, Known<ulong> Capacity);
public sealed record ListHeader(Known<ulong> HeadNext, Known<ulong> HeadPrevious,
    Known<ulong> TailNext, Known<ulong> TailPrevious);
public sealed record TreeHeader(Known<int> Color, Known<ulong> Root, Known<ulong> Left,
    Known<ulong> Right, Known<ulong> Count);
public sealed record MaintenanceCollections
{
    public required object RootLifetime { get; init; }
    public required string Provenance { get; init; }
    public long ObservedRevision { get; init; }
    public RingHeader? RingA50 { get; init; }
    public VectorHeader? VectorA78 { get; init; }
    public VectorHeader? VectorA90 { get; init; }
    public VectorHeader? VectorAA8 { get; init; }
    public ListHeader? ListC58 { get; init; }
    public ListHeader? ListC88 { get; init; }
    public TreeHeader? TreeAC0 { get; init; }
}
public sealed record MaintenancePlayer
{
    public Known<int> Index13C { get; init; }
    public Known<int> PoolCount { get; init; }
    public object? ExpectedPlayerLifetime { get; init; }
    public object? PoolSlotPlayerLifetime { get; init; }
    public Known<int> Field6008 { get; init; }
    public Known<int> Field6010 { get; init; }
}
/// <summary>NEW stable serialized owner snapshot. No ownership or action-boundary authority is
/// conferred by constructing this value. The eventual owner must capture it under its root gate
/// and validate exact lifetime/revision at apply. Scalars remain in its held-root backing.</summary>
public sealed record MaintenanceObservations
{
    public required object RootLifetime { get; init; }
    public required string Provenance { get; init; }
    public long Revision { get; init; }
    public Known<ulong> RootAddress { get; init; }
    public Known<short> Field138C { get; init; }
    public Known<byte> FieldD2 { get; init; }
    public Known<int> FieldF24 { get; init; }
    public Known<int> Field14D0 { get; init; }
    public Known<int> Target12B8 { get; init; }
    public Known<int> Target12BC { get; init; }
    public Known<int> Target12C0 { get; init; }
    public Known<int> Counter18D4 { get; init; }
    public Known<ushort> Word18B4 { get; init; }
    public Known<int> GlobalR12EF08 { get; init; }
    public MaintenanceCollections? Collections { get; init; }
    public MaintenancePlayer? Player { get; init; }
}
public enum MaintenanceTarget { Attribute, Flags1448, Counter18D4, Word18B4 }
public sealed class MaintenanceEffect
{
    internal MaintenanceEffect(uint pc,MaintenanceTarget target,int index,int before,int after,int? operand=null,int? mode=null)
    { PC=pc; Target=target; Index=index; Before=before; After=after; Operand=operand; Mode=mode; }
    public uint PC { get; }
    public MaintenanceTarget Target { get; }
    public int Index { get; }
    public int Before { get; }
    public int After { get; }
    public int? Operand { get; }
    public int? Mode { get; }
}
public sealed record MaintenanceTrace(uint PC,string Operation,int? Index=null,long? Value=null);
public sealed class MaintenancePlan
{
    internal MaintenancePlan(MaintenanceObservations observations,int frame,List<MaintenanceEffect> effects,
        List<MaintenanceTrace> trace,Dictionary<int,int> attrs,int flags,int counter,ushort word)
    { RootLifetime=observations.RootLifetime; Revision=observations.Revision; Frame=frame;
      Effects=Array.AsReadOnly(effects.ToArray()); Trace=Array.AsReadOnly(trace.ToArray());
      FinalAttributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(attrs));
      FinalFlags1448=flags; FinalCounter18D4=counter; FinalWord18B4=word; }
    public object RootLifetime { get; }
    public long Revision { get; }
    public int Frame { get; }
    public IReadOnlyList<MaintenanceEffect> Effects { get; }
    public IReadOnlyList<MaintenanceTrace> Trace { get; }
    public IReadOnlyDictionary<int,int> FinalAttributes { get; }
    public int FinalFlags1448 { get; }
    public int FinalCounter18D4 { get; }
    public ushort FinalWord18B4 { get; }
}
public sealed record MaintenancePreparation(MaintenancePlan? Plan,UnsupportedBoundary? Boundary)
{ public bool Supported=>Plan is not null && Boundary is null; }
