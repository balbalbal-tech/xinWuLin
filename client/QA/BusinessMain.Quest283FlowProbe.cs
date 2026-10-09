using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private sealed record Quest283FlowObservation(string Kind,ulong Tick,ushort Opcode,string RequestId,string OperationId,
        bool? Accepted,bool? Saved,string Phase,string Code,long? ExpectedActor,long? ExpectedPlayer,long? ExpectedPosition,
        long? ReplyActor,long? ReplyPlayer,long? ReplyPosition,long? LocalActor,long? LocalPlayer,long? LocalPosition,
        bool DeadlineExpired,long Connection,long Authentication,long Epoch);
    private Action<Quest283FlowObservation>? _quest283FlowForQa;
    partial void ObserveQuest283Flow(string kind,Quest283Pending? owner,Quest283Reply? reply)
    {
        if(_quest283FlowForQa is null)return;
        _quest283FlowForQa(new(kind,Time.GetTicksMsec(),reply?.RequestOpcode??owner?.Opcode??0,
            reply?.RequestId??owner?.Request.RequestId??"",reply?.OperationId??(owner?.Request as Quest283CommitRequest)?.OperationId??"",
            reply?.Accepted,reply?.Saved,reply?.State?.Phase??"",reply?.Code??"",owner?.ActorRevision,owner?.PlayerRevision,owner?.PositionRevision,
            reply?.State?.ActorRevision,reply?.State?.PlayerRevision,reply?.State?.PositionRevision,_cachedBusinessState?.Revision,
            _adventureWorld?.Self.Revision,_adventureMovement?.PositionRevision,Quest283OwnerDeadlineExpired(Time.GetTicksMsec()),
            _connectionGeneration,_authenticationGeneration,_quest283Epoch));
    }
}
