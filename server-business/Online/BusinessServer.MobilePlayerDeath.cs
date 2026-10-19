using Jianxia2.MobileWorldProtocol;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool MobilePlayerIsDead(Peer peer)=>peer.Character is uint id&&
        _store.State.MobileMetricRecords.TryGetValue(id,out var record)&&(MobilePlayerDeathPolicy.IsDead(record)||MobileRootEnemyCombatPolicy.IsDead(record));
    private void PublishMobilePlayerDeath(Peer peer,ObjGuid killer)
    {
        var scope=peer.MobileWorld??throw new InvalidOperationException("mobile_player_death_scope");
        RetireMobilePractice(peer);RetireMobilePortalIntent(peer);
        var w=new PacketWriter();w.Guid(scope.Hero);w.String16(_store.State.Characters[scope.Character].Name);
        w.Guid(killer);w.String16("无赖");
        SendMobile(peer,new Jianxia2.MobileWorldProtocol.Packet(171,w.ToArray()));
        PublishMobileRemotePlayerLife(peer,true,killer,"无赖");
    }
    private bool HandleMobilePlayerRevive(Peer peer,LegacyPacket packet)
    {
        if(!MobileCombatReviveEnabled||!peer.CombatReviveAccepted)
        {peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        // Original mobile Default request: exactly one signed byte, value 2.
        if(packet.Payload.Length!=1||packet.Payload[0]!=2)
        {peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        try
        {
            if(!MobilePlayerIsDead(peer)||peer.MobileWorld is not {Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease} scope||
                !ReferenceEquals(ValidateMobilePlayerSender(lease),peer))
                throw new InvalidOperationException("mobile_revive_expected_current_death");
            var record=_store.State.MobileMetricRecords[scope.Character];
            var death=record.PlayerDeath!.Deaths[^1];
            var actual=scope.Registry.CaptureMetric(runtime);
            if(actual.Resources.Hp!=0)throw new InvalidOperationException("mobile_revive_hp_mismatch");
            var prepared=scope.Registry.PrepareMetricRevive(runtime,actual.RootRevision);
            long now=Now;
            CommitMobilePractice(peer,next=>_store.StageMobilePlayerRevive(next,scope.Character,
                checked((int)lease.CharacterGeneration),now,death.Sequence,2),
                ()=>scope.Registry.ValidateMetricLife(prepared),requireIdle:false,allowDeadRevive:true);
            try{scope.Registry.ApplyMetricLife(prepared);}
            catch{EnterMobileGlobalRecovery();throw;}
            PublishMobileRetaliationHealth(peer,scope,50,100);
            var w=new PacketWriter();w.Guid(scope.Hero);
            SendMobile(peer,new Jianxia2.MobileWorldProtocol.Packet(172,w.ToArray()));
            PublishMobileRemotePlayerLife(peer,false);
        }
        catch(Exception e) when(e is InvalidOperationException or InvalidDataException or OverflowException)
        {
            if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired){EnterMobileGlobalRecovery();return true;}
            if(!peer.IsClosing)SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("练习复活未执行："+e.Message));
        }
        return true;
    }
}
