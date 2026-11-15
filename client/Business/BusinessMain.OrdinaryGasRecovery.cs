using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private (string Id,ActiveSkillState Before)? _gasRecoveryPending;
    private void RecoverOrdinaryGas(OrdinaryCombatState shown)
    {
        if(!ReferenceEquals(shown,_ordinaryCombatState)||!_ordinaryCombatFresh||_ui.ModalOpen||
            !CanSendOrdinaryCombat(OrdinaryGasRecoveryOp.Recover)||shown is not{Saved:true,Upgrade35.Completed:true,Combat:{Saved:true,Gas:0,MaxGas:10,Target:not null} combat}||
            combat.PendingCastId.Length!=0||combat.NextCastSequence is <2 or >32||_pendingActiveSkill is not null){_ui.SetOrdinaryGasRecoveryBusy(false);return;}
        var t=combat.Target!;
        Send(OrdinaryGasRecoveryOp.Recover,new OrdinaryGasRecoveryRequest{Generation=shown.Generation,MovementSession=shown.MovementSession,
            PositionRevision=shown.PositionRevision,ExpectedActorRevision=shown.ActorRevision,ExpectedPlayerRevision=shown.PlayerRevision,
            ExpectedCombatRevision=combat.Revision,TargetId=t.EntityId,TargetGeneration=t.Generation,TargetRevision=t.Revision,CastSequenceCut=combat.NextCastSequence-1});
        if(_pendingOrdinaryCombat is{Opcode:OrdinaryGasRecoveryOp.Recover} pending){_gasRecoveryPending=(pending.Id,combat);_ui.SetOrdinaryGasRecoveryBusy(true);}
        else _ui.SetOrdinaryGasRecoveryBusy(false);
    }
    private bool GasRecoveryReplyMatches(OrdinaryCombatReply? reply,OrdinaryCombatState? state)
    {
        if(reply is not{RequestOpcode:OrdinaryGasRecoveryOp.Recover,Accepted:true,WasReplay:false})return true;
        return _gasRecoveryPending is{} p&&p.Id==reply.RequestId&&state?.Combat is{} c&&
            c.Revision==p.Before.Revision+1&&c.Gas==10&&c.MaxGas==10&&c.Target==p.Before.Target&&
            c.NextCastSequence==p.Before.NextCastSequence&&c.LastEventId==p.Before.LastEventId&&c.PendingCastId.Length==0&&
            c.CooldownUntilMs==p.Before.CooldownUntilMs&&c.Events.SequenceEqual(p.Before.Events)&&
            (c.GasRecoveries?.Count??0)==(p.Before.GasRecoveries?.Count??0)+1;
    }
}
