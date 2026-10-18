using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // NEW post-durable Player life observer bridge. Audience is the existing
    // exact-known same-instance set, not a recovered GS AOI/death broadcast.
    private void PublishMobileRemotePlayerLife(Peer sourcePeer,bool dead,ObjGuid killer=default,string killerName="")
    {
        // Actual Player life changes require a compatible known-object refresh even
        // when the optional171/172 extension is globally disabled. Authentication
        // keeps CombatRemoteLifeAccepted false in that case, so the83/82 branch
        // below remains the sole observer publication route.
        if(!MobileCombatReviveEnabled)return;
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_remote_life_gate_required");
        try
        {
        if(!AllBusinessSaved||!MobileCombatReviveEnabled||!sourcePeer.CombatReviveAccepted||
            sourcePeer.MobileWorld is not {Runtime:{} runtime,PlayerConnection:{} lease} source||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),sourcePeer))
            throw new InvalidOperationException("mobile_remote_life_publication_owner");
        var actual=source.Registry.CaptureMetric(runtime);
        if(actual.IsPracticeDead!=dead||MobilePlayerIsDead(sourcePeer)!=dead||actual.Resources.MaxHp!=100||
            actual.Resources.Hp!=(dead?0:50)||actual.State.Moving||
            _store.State.AdventurePlayers[source.Character].Hp!=actual.Resources.Hp)
            throw new InvalidOperationException("mobile_remote_life_publication_state");
        if(!ReadyRemoteRecipient(sourcePeer,out var current)||!ReferenceEquals(current,source))return;
        byte ratio=Recovered_SourceHpPercent.Encode(actual.Resources.Hp,actual.Resources.MaxHp);
        var health=AttributeCodec.Encode(AttributeCodec.CreateMasked(85,source.Hero,ObjectPropertyType.Player,
            [new(3,ratio),new(4,100)]));
        var writer=new PacketWriter();writer.Guid(source.Hero);
        if(dead)
        {
            writer.String16(_store.State.Characters[source.Character].Name);
            if(killer!=default){writer.Guid(killer);writer.String16(killerName);}
        }
        var life=new Packet((ushort)(dead?171:172),writer.ToArray());
        foreach(var recipient in _peers.Values)
        {
            if(ReferenceEquals(recipient,sourcePeer)||!ReadyRemoteRecipient(recipient,out var observer)||
                observer.Instance!=source.Instance||!observer.KnownPlayers.TryGetValue(source.Character,out var known)||
                !ReferenceEquals(known,source))continue;
            if(recipient.CombatRemoteLifeAccepted)
            {
                // A matched receiver consumes this Player life extension. Keep
                // ratio publication before the lifecycle message in the same queue.
                SendMobile(recipient,health);SendMobile(recipient,life);
            }
            else
            {
                // Compatibility projection refresh only: the server Player root,
                // slot, lease and selection are unchanged. The existing next real
                // sample/readiness producer recreates82 from the current snapshot.
                observer.KnownPlayers.Remove(source.Character);
                SendMobile(recipient,MobileWorldCodec.EncodeRemoveObject(source.Hero));
            }
        }
        }
        catch
        {
            // Durable life state and actual root have already changed. A failed
            // publication is not an ordinary "request not executed" refusal.
            EnterMobileGlobalRecovery();throw;
        }
    }
}
