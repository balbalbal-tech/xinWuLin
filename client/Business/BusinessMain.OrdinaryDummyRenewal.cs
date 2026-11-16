using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private (string Id,int TargetGeneration,long TargetRevision,long CombatRevision)? _dummyRenewalPending;
    private void RenewOrdinaryDummy(OrdinaryCombatState shown)
    {
        if(!ReferenceEquals(shown,_ordinaryCombatState)||!_ordinaryCombatFresh||_ui.ModalOpen||
            !CanSendOrdinaryCombat(OrdinaryDummyRenewalOp.Renew)||shown is not{Saved:true,Upgrade35.Completed:true,Combat:{Saved:true,Target:{Hp:0,Lifecycle:"dead"}} combat}||
            combat.PendingCastId.Length!=0||combat.NextCastSequence is <2 or >32||_pendingActiveSkill is not null)
        {_ui.SetOrdinaryDummyRenewalBusy(false);_ui.SetAdventureNotice("木桩状态已变化，请等待同步后重新选择");return;}
        var target=combat.Target!;var transport=_connection;var movement=_adventureMovement;
        long epoch=_ordinaryCombatEpoch,connection=_connectionGeneration,authentication=_authenticationGeneration,navigation=_ui.CombatTestNavigationRevision;
        uint character=_selected;int? generation=_cachedBusinessState?.Generation;
        Send(OrdinaryDummyRenewalOp.Renew,new OrdinaryDummyRenewalRequest{Generation=shown.Generation,MovementSession=shown.MovementSession,
            PositionRevision=shown.PositionRevision,ExpectedActorRevision=shown.ActorRevision,ExpectedPlayerRevision=shown.PlayerRevision,
            ExpectedCombatRevision=combat.Revision,TargetId=target.EntityId,TargetGeneration=target.Generation,TargetRevision=target.Revision,CastSequenceCut=combat.NextCastSequence-1});
        // A refused slot has no reply to release the UI busy latch. Never reset a successor owner.
        if(!ReferenceEquals(transport,_connection)||!ReferenceEquals(movement,_adventureMovement)||!ReferenceEquals(shown,_ordinaryCombatState)||
            epoch!=_ordinaryCombatEpoch||connection!=_connectionGeneration||authentication!=_authenticationGeneration||
            navigation!=_ui.CombatTestNavigationRevision||character!=_selected||generation!=_cachedBusinessState?.Generation)return;
        if(_pendingOrdinaryCombat is{Opcode:OrdinaryDummyRenewalOp.Renew} pending)
        {_dummyRenewalPending=(pending.Id,target.Generation,target.Revision,combat.Revision);_ui.SetOrdinaryDummyRenewalBusy(true);}
        else if(_pendingOrdinaryCombat is null)_ui.SetOrdinaryDummyRenewalBusy(false);
    }
    private bool DummyRenewalReplyMatches(OrdinaryCombatReply? reply,OrdinaryCombatState? state)
    {
        if(reply is not{RequestOpcode:OrdinaryDummyRenewalOp.Renew,Accepted:true,WasReplay:false})return true;
        return _dummyRenewalPending is{} pending&&pending.Id==reply.RequestId&&state?.Combat is{Target:{} target} combat&&
            target.Generation==pending.TargetGeneration+1&&target.Revision==pending.TargetRevision+1&&target.Hp==target.MaxHp&&
            combat.Revision==pending.CombatRevision+1&&combat.PendingCastId.Length==0&&
            _ordinaryCombatState?.Combat is{} previous&&combat.Gas==previous.Gas&&combat.NextCastSequence==previous.NextCastSequence&&combat.LastEventId==previous.LastEventId;
    }
}
