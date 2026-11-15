using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
public static class OrdinaryBagMoveOp { public const ushort Move=2423, Reply=2424; }
// NEW witnessed singleton SWAP at the existing storage keeper. Empty targets are unsupported.
public sealed record OrdinaryBagMoveCommand(
    [property:JsonRequired]int Generation,
    [property:JsonRequired]long ExpectedActorRevision,
    [property:JsonRequired]long ExpectedPlayerRevision,
    [property:JsonRequired]long ExpectedMoveRevision,
    [property:JsonRequired]int SourceCell,
    [property:JsonRequired]int TargetCell,
    [property:JsonRequired]long SourceInstance,
    [property:JsonRequired]int SourceGeneration,
    [property:JsonRequired]long TargetInstance,
    [property:JsonRequired]int TargetGeneration);
public sealed record OrdinaryBagMoveRequest : Versioned
{
    [JsonRequired] public string Session {get;init;}="";
    [JsonRequired] public OrdinaryBagMoveCommand Command {get;init;}=null!;
}
public sealed record OrdinaryBagMoveAck(
    [property:JsonRequired]string RequestId,
    [property:JsonRequired]OrdinaryBagMoveCommand Command,
    [property:JsonRequired]long MoveRevision);
public sealed record OrdinaryBagMoveReply : Versioned
{
    [JsonRequired] public bool Accepted {get;init;}
    [JsonRequired] public bool Saved {get;init;}
    [JsonRequired] public bool WasReplay {get;init;}
    [JsonRequired] public string Outcome {get;init;}="unknown"; // committed / rejected / unknown
    [JsonRequired] public string Code {get;init;}="";
    public OrdinaryBagMoveAck? Acknowledgement {get;init;}
    public OrdinaryStorageState? State {get;init;}
}
public static class OrdinaryBagMoveRules
{
    public const int MaximumReceipts=256;
    public static bool Shape(OrdinaryBagMoveCommand? q)=>q is not null&&q.Generation>0&&
        q.ExpectedActorRevision>=1&&q.ExpectedPlayerRevision>=1&&q.ExpectedMoveRevision is >=0 and <MaximumReceipts&&
        q.SourceCell is >=0 and <64&&q.TargetCell is >=0 and <64&&q.SourceCell!=q.TargetCell&&
        q.SourceInstance>0&&q.SourceGeneration==1&&q.TargetInstance>0&&q.TargetInstance!=q.SourceInstance&&
        q.TargetGeneration==1;
}
