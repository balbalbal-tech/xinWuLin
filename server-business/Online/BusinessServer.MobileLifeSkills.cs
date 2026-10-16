using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Original mobile QueryLifeSkillInfo: opcode603, query bit4, RPC sequence.
    // This finite adapter consumes a COMPLETE persisted actor snapshot. Only an
    // actually empty skill set is mapped; nonempty GS/mobile rank mapping remains
    // unavailable and must never be represented by a successful empty response.
    private bool HandleMobileLifeSkillInfo(Peer peer,LegacyPacket packet)
    {
        ulong sequence=0;
        try
        {
            if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_life_skill_gate_required");
            var request=MobileWorldCodec.DecodeLifeSkillInfoRequest(new(603,packet.Payload));
            sequence=request.Sequence;
            if(sequence==0||sequence<=peer.MobileNpcRpcSequence)
                throw new ProtocolException("mobile_life_skill_rpc_replay");
            // The existing NPC RPC and this request use one client sequence
            // producer. This NEW monotonic guard is connection-owned, not a
            // Player skill counter and is not reset on map/role retirement.
            peer.MobileNpcRpcSequence=sequence;
            if(!MobileMetricEnabled||peer.MobileWorld is not{Ready:true,PlayerConnection:{} lease})
            {peer.Close(MobileCloseReason.ScopeExpired);return true;}
            if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer))
                throw new InvalidOperationException("mobile_life_skill_foreign_player");
            if(!AllBusinessSaved)throw new InvalidOperationException("mobile_life_skill_authority_unpublished");
            var token=new ActorToken(lease.Character,checked((int)lease.CharacterGeneration));
            var before=_npc.ActorSnapshot(token);
            RequireEmptyMobileLifeSkillSnapshot(before,lease);
            var after=_npc.ActorSnapshot(token);
            RequireEmptyMobileLifeSkillSnapshot(after,lease);
            if(after.Revision!=before.Revision)
                throw new InvalidOperationException("mobile_life_skill_authority_changed");
            if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!AllBusinessSaved)
                throw new InvalidOperationException("mobile_life_skill_authority_changed");
            SendMobile(peer,MobileWorldCodec.EncodeLifeSkillInfoResponse(Array.Empty<MobileLifeSkillRecord>(),sequence));
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(Exception error) when(error is InvalidOperationException or NotSupportedException or OverflowException)
        {
            // An error response has no successful list body. The client keeps an
            // explicit failed/unloaded state instead of displaying no skills.
            if(!_unpublishedRecoveryRequired&&!peer.IsClosing&&sequence!=0)
                SendMobile(peer,MobileWorldCodec.EncodeRpcResponse(new([],sequence,1,true)));
        }
        return true;
    }
    private static void RequireEmptyMobileLifeSkillSnapshot(LearningActor actor,MobilePlayerSenderLease lease)
    {
        if(actor.Id!=lease.Character||actor.Generation!=lease.CharacterGeneration||actor.Revision<1||actor.Skills is null)
            throw new InvalidOperationException("mobile_life_skill_authority_identity");
        if(actor.Skills.Count!=0)
            throw new NotSupportedException("mobile_life_skill_nonempty_mapping_unavailable");
    }
}
