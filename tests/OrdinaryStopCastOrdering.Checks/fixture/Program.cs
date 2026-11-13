using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class Program
{
    public static void Main()
    {
        StopCastInput.RequireValidInputs();
        Console.WriteLine("PASS STOP_CAST input_validity_real_envelopes");
        BusinessMain.RunChecks();
    }
}
public partial class BusinessMain
{
    private static int Checks;
    private static void Check(bool ok,string label)
    {if(!ok)throw new InvalidOperationException(label);Checks++;Console.WriteLine("PASS STOP_CAST "+label);}
    private static BusinessMain Setup(bool nonzeroCooldown=false)
    {
        Godot.Time.Now=1000;
        var b=new BusinessMain();
        var s=StopCastInput.Baseline();
        if(nonzeroCooldown)s=s with{ServerTimeMs=100,CooldownUntilMs=1000};
        if(!ActiveSkillEnvelope.Valid(s))throw new InvalidOperationException("setup state invalid");
        b._adventure=new AdventureView();
        b._inAdventure=true;
        b._cachedBusinessState=new(){CharacterId=7,Generation=1,GsMap=100,Revision=2,
            Level=1,Name="controlled Stop/cast",Saved=true,Adventure=StopCastInput.Player()};
        b._adventureMovement=StopCastInput.Movement(1);
        b._ordinaryCombatState=StopCastInput.Owner(s);
        b._ordinaryCombatFresh=true;
        b._ordinaryCombatNextRead=ulong.MaxValue; // Existing QA pattern: no read-refresh transport in this scope.
        b._activeSkillOpen=b._ordinaryActiveSkill=b._ordinaryTargetSelected=true;
        b._activeSkillState=s;
        if(!b._activeSkillCooldown.Observe(s))throw new InvalidOperationException("setup cooldown");
        b.RefreshOrdinaryCombatCast();
        return b;
    }
    private static string LastId(BusinessMain b,ushort opcode)=>b.Sent.Last(x=>x.Opcode==opcode).Request.RequestId;
    private static void StopReply(BusinessMain b,long revision)
    {
        var command=(AdventureStopRequest)b.Sent.Last(x=>x.Opcode==AdventureMovementOp.Stop).Request;
        b.HandleAdventureMovementPacket(StopCastInput.Packet(AdventureMovementOp.Reply,
            StopCastInput.StopReply(command.RequestId,revision,command.Sequence)));
    }
    internal static void RunChecks()
    {
        Checks=0;
        {
            var b=Setup(true);var state=b._activeSkillState;long epoch=b._activeSkillEpoch;
            b.StopAdventureMovement();
            Check(b.Sent.Count==1&&b.Sent[0].Opcode==AdventureMovementOp.Stop
                &&b.Ancillary.Contains("click:explicit_movement_stop"),"g1_stop_only_no_skill_cancel");
            Check(b._activeSkillEpoch==epoch&&ReferenceEquals(state,b._activeSkillState)
                &&b._activeSkillCooldown.HasSnapshot&&b._activeSkillCooldown.RemainingMs==900,"g1_stop_keeps_authority");
            Godot.Time.Now+=100;b.RefreshOrdinaryCombatCast();
            Check(b._ui.Remaining==800&&!b.CanSendActiveSkill(ActiveSkillOp.Cast)
                &&b._ui.Feedback.StartsWith("请先停止行走并等待位置确认"),"g1_pending_position_blocks_cast_with_countdown");
            StopReply(b,1);b.RefreshOrdinaryCombatCast();
            Check(b._pendingAdventureMovement is null&&b._activeSkillEpoch==epoch
                &&ReferenceEquals(state,b._activeSkillState)&&b._activeSkillCooldown.RemainingMs==800
                &&b._ui.Remaining==800&&b._adventure.ApplyCount==0,"g1_equal_position_retains");
        }
        {
            var b=Setup();long epoch=b._activeSkillEpoch;
            b.CastActiveSkill(35);string castId=LastId(b,ActiveSkillOp.Cast);b.StopAdventureMovement();
            Check(b.Sent.Count==2&&b._pendingActiveSkill?.Id==castId
                &&b._pendingAdventureMovement is not null,"g2_cast_then_stop_both_tracked");
            b.HandleActiveSkillPacket(StopCastInput.Packet(ActiveSkillOp.Reply,StopCastInput.Reply(castId)));
            Check(b._pendingActiveSkill is null&&!b._pending.ContainsKey(castId)
                &&b._activeSkillState?.PendingCastId=="35-7-1-1"&&b._ordinaryCombatState?.PositionRevision==2
                &&b._adventureMovement?.PositionRevision==1&&b._activeSkillCooldown.RemainingMs==900
                &&b._activeSkillReceipts.ContainsCast("35-7-1-1")&&b._adventure.ApplyCount==1,"g2_valid_cast_admitted_advances_owner");
            StopReply(b,2);b.RefreshOrdinaryCombatCast();
            Check(b._activeSkillEpoch==epoch&&b._activeSkillState?.PendingCastId=="35-7-1-1"
                &&b._ordinaryCombatState?.PositionRevision==2&&b._adventureMovement?.PositionRevision==2
                &&b._activeSkillCooldown.HasSnapshot&&b._activeSkillCooldown.RemainingMs==900
                &&b._ui.Feedback.StartsWith("服务器已接受施放"),"g2_equal_current_owner_not_retired");
            Godot.Time.Now+=100;
            b.HandleActiveSkillPacket(StopCastInput.Packet(ActiveSkillOp.Changed,StopCastInput.Accepted()));
            Check(b._activeSkillCooldown.RemainingMs==800&&b._ui.Remaining==800
                &&b._adventure.ApplyCount==1&&b._activeSkillEpoch==epoch,"g2_duplicate_sample_no_restart_or_effect");
            b.StopAdventureMovement();StopReply(b,3);
            Check(b._activeSkillEpoch==epoch+1&&!b._activeSkillOpen&&!b._ordinaryCombatFresh
                &&b._activeSkillState is null&&!b._activeSkillCooldown.HasSnapshot
                &&!b._activeSkillReceipts.ContainsCast("35-7-1-1")
                &&b._ui.Displayed is null&&b._ui.Remaining==0&&b._ui.ClearCount>0,"g2_greater_revision_retires_state_cooldown_hud");
            Check(b.Sent.Count(x=>x.Opcode==ActiveSkillOp.Cast)==1
                &&b.Sent.Count(x=>x.Opcode==AdventureMovementOp.Stop)==2
                &&b.Sent.Count==3&&b._adventure.ApplyCount==1,"g2_no_retry_or_fabricated_cancel");
        }
        {
            var b=Setup();long epoch=b._activeSkillEpoch;
            b.CastActiveSkill(35);string oldId=LastId(b,ActiveSkillOp.Cast);
            var oldPacket=StopCastInput.Packet(ActiveSkillOp.Reply,StopCastInput.Reply(oldId));
            b.StopAdventureMovement();StopReply(b,3);
            Check(b._pendingActiveSkill is null&&!b._pending.ContainsKey(oldId)
                &&b._activeSkillEpoch==epoch+1&&b._activeSkillState is null
                &&!b._activeSkillCooldown.HasSnapshot&&b._ui.Remaining==0,"g3_stop_first_retires_old_wait");
            // Explicit fixture re-ownership, not an executed server refresh pipeline.
            var current=StopCastInput.Accepted() with{PlayerRevision=3,PositionRevision=3};
            var owner=StopCastInput.Owner(current);
            if(!OrdinaryCombatEnvelope.Valid(owner))throw new InvalidOperationException("reopen owner invalid");
            b._ordinaryCombatState=owner;b._ordinaryCombatFresh=true;b._ordinaryCombatNeedsRefresh=false;
            b.EnsureOrdinaryActiveSkill();
            string freshId=LastId(b,ActiveSkillOp.StateRequest);var fresh=b._pendingActiveSkill;
            Check(fresh is not null&&fresh.Id==freshId&&freshId!=oldId&&fresh.PositionRevision==3
                &&fresh.Epoch==epoch+1&&b._pending[freshId].Opcode==ActiveSkillOp.StateRequest,"g3_new_state_request_current_owner");
            if(!ActiveSkillEnvelope.TryRead(oldPacket,out _,out var oldReply)||oldReply?.Accepted!=true)
                throw new InvalidOperationException("old reply must be valid before admission rejection");
            b.HandleActiveSkillPacket(oldPacket);
            Check(ReferenceEquals(fresh,b._pendingActiveSkill)&&b._pending.ContainsKey(freshId)
                &&!b._pending.ContainsKey(oldId)&&b._activeSkillState is null
                &&!b._activeSkillCooldown.HasSnapshot&&b._adventure.ApplyCount==0,"g3_old_valid_cast_cannot_consume_new_state");
            b.HandleActiveSkillPacket(StopCastInput.Packet(ActiveSkillOp.State,current with{RequestId=freshId}));
            Check(b._pendingActiveSkill is null&&!b._pending.ContainsKey(freshId)
                &&b._activeSkillState?.PositionRevision==3&&b._activeSkillCooldown.HasSnapshot
                &&b._adventure.ApplyCount==0&&b._adventure.SeedCount==1,"g3_new_state_admitted_without_replaying_cast");
            Check(b.Sent.Count==3&&b.Sent.Count(x=>x.Opcode==ActiveSkillOp.Cast)==1
                &&b.Sent.Count(x=>x.Opcode==AdventureMovementOp.Stop)==1
                &&b.Sent.Count(x=>x.Opcode==ActiveSkillOp.StateRequest)==1,"g3_no_automatic_recast");
        }
        Console.WriteLine("RESULT STOP_CAST groups=3 assertions="+Checks+" dto_gate=1 production_changes=0");
    }
}
