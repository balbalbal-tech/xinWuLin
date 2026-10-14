using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;
/// <summary>Explicit NEW replacement of current scalar observations, including known
/// construction values. Basis records provenance; it does not authenticate admission.
/// Identity/index/FIFO/frame stamps/EF8 timer are never replaceable through this import.</summary>
public sealed record HeldCurrentObservationImport(string Basis);
public enum HeldPrefixDisposition { SourceReturned,UnsupportedPrefix,UnsupportedDispatchOrAction,TailPending5aaada }
public readonly record struct HeldPrefixObservation(uint PC,string Operation,int Offset,ulong? Bits);
/// <summary>Finite source prefix only. TailPending explicitly means a full NPC tick is unsupported.</summary>
public sealed record HeldPrefixResult(HeldPrefixDisposition Disposition,uint BoundaryPc,
    Recovered_HeldNpcHeartbeatResult? Entry,IReadOnlyList<HeldPrefixObservation> PrefixTrace,
    WalkFrameResult? Command,WalkAuthoritySnapshot Snapshot,string Reason)
{
    public bool FullHeartbeatCompleted=>false;
}
