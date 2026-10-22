using System.Security.Cryptography;
using System.Text;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool HandleMobileBasicCast(Peer peer,MobileSpellCastRequest request)
    {
        bool accepted=false;
        try
        {
            if(!MobileBasicFor(peer))throw new InvalidOperationException("basic_capability_required");
            if(request.SpellSerial==0||request.Target!=ObjGuid.Create(request.Target.Uid,10))throw new InvalidOperationException("basic_request_identity");
            var scope=peer.MobileWorld??throw new InvalidOperationException("basic_scope");uint id=scope.Character;
            if(MobileBasicAdmission(peer,true) is {} denied)throw new InvalidOperationException(denied);
            if(_store.State.MobileMetricRecords[id].BasicAttack?.Casts.LastOrDefault() is {Status:"pending"} stale&&!_mobileBasicCasts.ContainsKey(id))CancelMobileBasic(peer,stale,"reload");
            string operation=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(MobilePracticeSession(peer)+":basic:"+request.SpellSerial)));
            string? intent=MobileConfiguredPoolEnabled?MobileBasicAttackPolicy.Hash(request):null;
            if(MobileConfiguredPoolEnabled)
            {
                var reference=request.ConfiguredTarget??throw new InvalidOperationException("configured_target_reference_required");
                var current=_mobileOrdinaryMaps?.Find(scope.Instance.MapId,request.Target.Uid)??throw new InvalidOperationException("configured_target_missing");
                if(reference.PopulationDigest!=MobileConfiguredSpawnCatalog.Digest||reference.WorldInstance!=scope.Instance.Raw||!MobileBasicTargetAllowed(peer,request.Target.Uid)||reference.CreationGeneration!=PracticeCreation(current.CreationIdentity)||!scope.Knows(request.Target.Uid,current.CreationIdentity))throw new InvalidOperationException("configured_target_reference_stale");
            }
            else if(request.ConfiguredTarget is not null)throw new InvalidOperationException("configured_target_unnegotiated");
            // Preserve the legacy alive/range/position/generation proof before replay.
            if(!MobileConfiguredPoolEnabled)
            {
                var legacy=PrepareMobileBasicTarget(peer,request.Target.Uid,true);
                var metric=scope.Registry.CaptureMetric(scope.Runtime!);
                if(request.SpeedEpoch!=scope.SpeedEpoch||!PracticeNear(request.Position,MetricWire(metric.State.Position),1)||!MobileWanderReportedTarget(peer,legacy.Entry,1,request.TargetPosition)||!MobileTargetCastDirection.IsLegal(request.Direction))throw new InvalidOperationException("basic_position_fence");
                if(_store.State.MobileMetricRecords[id].BasicAttack?.Casts.FirstOrDefault(c=>c.OperationId==operation) is {} old&&old.Target.CreationGeneration!=PracticeCreation(legacy.Entry.CreationIdentity))throw new InvalidOperationException("basic_replay_conflict");
            }
            if(_store.State.MobileMetricRecords[id].BasicAttack?.Casts.FirstOrDefault(c=>c.OperationId==operation) is {} prior)
            {
                if(prior.Target.TargetUid!=request.Target.Uid||prior.IntentSha256!=intent||MobileConfiguredPoolEnabled&&(prior.Target.CreationGeneration!=request.ConfiguredTarget!.CreationGeneration||prior.Target.PopulationDigest!=request.ConfiguredTarget.PopulationDigest))throw new InvalidOperationException("basic_replay_conflict");
                PracticeChanged(peer);return true;
            }
            var proof=PrepareMobileBasicTarget(peer,request.Target.Uid,true);var sample=scope.Registry.CaptureMetric(scope.Runtime!);
            var position=MetricWire(sample.State.Position);
            if(request.SpeedEpoch!=scope.SpeedEpoch||!PracticeNear(request.Position,position,1)||!MobileWanderReportedTarget(peer,proof.Entry,1,request.TargetPosition)||!MobileTargetCastDirection.IsLegal(request.Direction))throw new InvalidOperationException("basic_position_fence");
            var direction=request.Direction;
            uint probability=BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4)),attack=BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));if(attack==0)attack=1;
            var root=CommitMobileBasic(peer,next=>_store.StageMobileBasicRoot(next,id,checked((int)scope.PlayerConnection!.CharacterGeneration),operation,Now,_mobileCore!.Frame,PracticeStamp(proof.Health),proof.Point,probability,attack,intent),proof.Validate);
            // NEW namespace bit keeps independently counted innate roots disjoint from learned skill instances.
            ulong instance=((ulong)id<<32)|(0x80000000u|checked((uint)root.Sequence));
            var owner=new PracticeCastContext(scope,proof.Entry.CreationIdentity,scope.PlayerConnection!,root.Sequence,request.SpellSerial,instance,position,_mobilePracticeMovement.GetValueOrDefault(peer.Id));
            var stage=new MobileSpellStage(scope.Hero,position,direction,instance,11001,1,request.Target,proof.Entry.Creature.Capture().Position,request.SpellSerial,0,0,0,1);
            _mobileBasicCasts[id]=new(owner,stage,checked(++_mobileBasicMissileIdentity),false);accepted=true;
            SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(193,stage));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(194,stage with{AnimationTime=667}));
            PracticeChanged(peer);
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException)
        {
            if(_store.WholeTransitionUnpublished||accepted){EnterMobileGlobalRecovery();return true;}
            if(!peer.IsClosing)
            {
                SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,0,1)));
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("空手普通攻击未执行："+error.Message));PracticeChanged(peer);
            }
        }
        return true;
    }
}
