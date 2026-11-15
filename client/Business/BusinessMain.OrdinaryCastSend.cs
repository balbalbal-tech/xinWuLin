using Jianxia2.Shared;
using Jianxia2.Client.Networking;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private sealed record OrdinaryCastSendFence(GameConnection Transport,long Connection,long Authentication,
        long Epoch,uint Character,int? Generation,ActiveSkillState? State,AdventureMovementState? Movement,ActiveSkillCastRequest Request)
    {public ActiveSkillPending? Pending {get;set;} public BusinessMain.Pending? Owner {get;set;}}
    private OrdinaryCastSendFence CaptureOrdinaryCastSend(ActiveSkillCastRequest request)=>new(
        _connection,_connectionGeneration,_authenticationGeneration,_activeSkillEpoch,_selected,
        _cachedBusinessState?.Generation,_activeSkillState,_adventureMovement,request);
    private bool OrdinaryCastSendCurrent(OrdinaryCastSendFence fence)
    {
        var request=fence.Request;
        // Do not rerun CanSend: the pending record below is this admitted send's own record.
        // Local deselection is not cancellation of an already formed cast intent.
        return ReferenceEquals(fence.Transport,_connection)&&fence.Transport.Connected&&
            fence.Connection==_connectionGeneration&&fence.Authentication==_authenticationGeneration&&
            fence.Epoch==_activeSkillEpoch&&fence.Character==_selected&&fence.Generation==_cachedBusinessState?.Generation&&
            _authenticated&&!_leaving&&_inAdventure&&_ui.Page=="adventure"&&_ordinaryActiveSkill&&_activeSkillOpen&&
            ReferenceEquals(fence.State,_activeSkillState)&&ReferenceEquals(fence.Movement,_adventureMovement)&&
            _adventureMovement is{Saved:true,Moving:false} movement&&_pendingAdventureMovement is null&&
            request.MovementSession==movement.Session&&request.PositionRevision==movement.PositionRevision&&
            _pendingActiveSkill is{} pending&&ReferenceEquals(fence.Pending,pending)&&pending.Id==request.RequestId&&pending.Opcode==ActiveSkillOp.Cast&&
            pending.Epoch==fence.Epoch&&pending.Character==fence.Character&&pending.Generation==fence.Generation&&
            pending.MovementSession==request.MovementSession&&pending.PositionRevision==request.PositionRevision&&
            pending.Revision==request.ExpectedRevision&&pending.Sequence==request.CastSequence&&
            pending.Target==request.TargetId&&pending.TargetGeneration==request.TargetGeneration&&pending.SkillId==request.SkillId&&
            pending.RabbitTarget==request.RabbitTarget&&pending.PracticeTarget==request.PracticeTarget&&
            Match(request.RequestId,ActiveSkillOp.Cast,out var owner)&&ReferenceEquals(fence.Owner,owner)&&owner.Character==fence.Character;
    }
    private void RetireUnsentOrdinaryCast(OrdinaryCastSendFence fence)
    {
        // This branch precedes SendAsync. Never retire another request or call a UI setter here.
        if(fence.Pending is{} pending&&ReferenceEquals(pending,_pendingActiveSkill)&&pending.Id==fence.Request.RequestId)
            _pendingActiveSkill=null;
        if(_pending.TryGetValue(fence.Request.RequestId,out var owner)&&ReferenceEquals(owner,fence.Owner))
            _pending.Remove(fence.Request.RequestId);
    }
}
