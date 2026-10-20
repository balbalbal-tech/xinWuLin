using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed record SelfSupportSession(MobileSelection Scope,MobilePlayerSenderLease Lease,MobileSelfSupportCast Receipt,
        MobileSpellStage Stage,long Started,long MovementSerial);
    private readonly Dictionary<long,SelfSupportSession> _mobileSelfSupportSessions=[];
    private readonly Dictionary<long,string> _mobileSelfSupportAvailability=[];
    private bool MobileSelfSupportBusy(Peer peer)=>_mobileSelfSupportSessions.ContainsKey(peer.Id)||
        peer.MobileWorld is{} scope&&MobileSelfSupportPolicy.Find(_store.State,scope.Character)?.Casts.LastOrDefault()?.Status=="pending";
    private void RetireMobileSelfSupport(Peer peer)
    {_mobileSelfSupportSessions.Remove(peer.Id);_mobileSelfSupportAvailability.Remove(peer.Id);}
    private MobileSelfSupportState? MobileSelfSupportView(Peer peer,long now)
    {
        if(!MobileBladeRootCombatEnabled||!TumoOwner(peer,out var scope))return null;
        var owner=MobileSelfSupportPolicy.Find(_store.State,scope.Character);var last=owner?.Casts.LastOrDefault();
        string session=TumoSessionFor(peer).Token;int map=checked((int)scope.Map.MobileMapId);
        bool weapon=MobileSelfSupportContract.WeaponAllowed(MobileTumoEquipmentPolicy.View(_store.State,scope.Character));
        bool alive=_store.State.MobileMetricRecords[scope.Character].Resources.Hp>0&&!MobilePlayerIsDead(peer);
        bool active=alive&&weapon&&last is not null&&MobileSelfSupportLedger.Active(last,now,session,map,MobileSelfSupportPolicy.Deaths(_store.State,scope.Character));
        bool pending=_mobileSelfSupportSessions.TryGetValue(peer.Id,out var held)&&ReferenceEquals(held.Scope,scope);
        string status=!AllBusinessSaved?"save_pending":!alive?"dead":pending||last?.Status=="pending"||MobileWuxiangBlocksSupport(peer,now)?"busy":!weapon?"weapon_required":
            owner?.Casts.Count>=MobileSelfSupportContract.MaximumCasts?"capacity_exhausted":now<MobileSelfSupportLedger.ReadyAt(owner)?"cooldown":!TumoIdle(scope)?"moving":RootMedicinePending(peer)||
            _store.State.MobileTumoCasts![scope.Character].Casts.LastOrDefault()?.Status=="pending"?"busy":
            scope.Registry.CaptureMetric(scope.Runtime!).Resources.Mp<MobileSelfSupportContract.ManaCost?"mana_insufficient":"ready";
        return new(){Granted=true,Available=status=="ready",Revision=owner is null?0:owner.Casts.Count+owner.Casts.Count(c=>c.Status!="pending"),LastAcceptedMs=last?.AcceptedMs??0,
            ReadyAtMs=MobileSelfSupportLedger.ReadyAt(owner),ActiveUntilMs=active?last!.AcceptedMs+MobileSelfSupportContract.DurationMs:0,
            PendingSerial=pending?held!.Receipt.Serial:0,PendingInstance=pending?held!.Stage.InstanceId:0,Status=status};
    }
    // Return false only when this is not the one closed support identity.
    private bool TryHandleMobilePlayerSelfSupport(Peer peer,LegacyPacket packet)
    {
        var request=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
        if(request.SpellId!=MobileSelfSupportContract.DisplaySkillId)return false;
        bool committed=false;
        try
        {
            if(!MobileBladeRootCombatEnabled||!TumoOwner(peer,out var scope,true)||!AllBusinessSaved||_unpublishedRecoveryRequired)
                throw new InvalidOperationException("support_owner_unavailable");
            if(request.SpellSerial==0||request.Target!=scope.Hero)throw new InvalidOperationException("support_self_target_required");
            var session=TumoSessionFor(peer);var metric=scope.Registry.CaptureMetric(scope.Runtime!);
            var position=MetricWire(metric.State.Position);long now=Now;
            string hash=Convert.ToHexString(SHA256.HashData(packet.Payload));
            string operation=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{MobileSelfSupportContract.PolicyId}|{scope.Character}|{session.Token}|{request.SpellSerial}")));
            if(MobileSelfSupportPolicy.Find(_store.State,scope.Character)?.Casts.SingleOrDefault(c=>c.OperationId==operation) is{} replay)
            {
                committed=true;if(replay.RequestHash!=hash)throw new InvalidOperationException("support_replay_conflict");
                PublishMobileTumoState(peer);return true; // No stage, mana debit, duration refresh or cooldown reset.
            }
            var availability=MobileSelfSupportView(peer,now);
            if(availability is not{Available:true})throw new InvalidOperationException("support_"+(availability?.Status??"owner_unavailable"));
            if(request.SpeedEpoch!=scope.SpeedEpoch)throw new InvalidOperationException("support_speed_epoch");
            // Match the existing ordinary caster-position tolerance. A stopped
            // predicted path may end within 1m of its authoritative stop point.
            // Both fields still refer to this exact self GUID, never an NPC.
            if(!PracticeNear(position,request.Position,1)||!PracticeNear(position,request.TargetPosition,1))
                throw new InvalidOperationException("support_position");
            if(!MobileTargetCastDirection.IsLegal(request.Direction))throw new InvalidOperationException("support_direction");
            var mana=scope.Registry.PrepareSelfSupportMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp);
            var runtime=scope.Runtime;var lease=scope.PlayerConnection!;var weapon=_store.State.MobileTumoWeapons![scope.Character];
            void Validate()
            {
                scope.Registry.ValidateMetricMana(mana);
                if(peer.IsClosing||!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||
                    !ReferenceEquals(_store.State.MobileTumoWeapons![scope.Character],weapon)||!TumoIdle(scope)||MobileSelfSupportBusy(peer))
                    throw new InvalidOperationException("support_accept_scope_changed");
            }
            var receipt=CommitTumo(peer,next=>MobileSelfSupportPolicy.StageAccept(next,scope.Character,checked((int)lease.CharacterGeneration),
                operation,hash,request.SpellSerial,now,session.Token,checked((int)scope.Map.MobileMapId),metric.Resources.Mp,metric.Resources.MaxMp),Validate);
            committed=true;
            try{scope.Registry.ApplyMetricMana(mana);PublishMobilePracticeMana(peer,scope,mana.MpAfter,mana.MaxMp);}
            catch{EnterMobileGlobalRecovery();throw;}
            ulong instance=MobileSelfSupportLedger.Instance(scope.Character,receipt.Sequence);
            var stage=new MobileSpellStage(scope.Hero,position,request.Direction,instance,MobileSelfSupportContract.DisplaySkillId,1,scope.Hero,position,request.SpellSerial,0,0,0,1);
            _mobileSelfSupportSessions[peer.Id]=new(scope,lease,receipt,stage,_time.GetTimestamp(),session.MovementSerial);
            SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(193,stage));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(194,stage));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,stage with{AnimationTime=MobileSelfSupportContract.CastMs}));
            PublishMobileTumoState(peer);
        }
        catch(Exception e)when(e is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired)EnterMobileGlobalRecovery();
            else if(!peer.IsClosing)
            {
                if(!committed&&request.SpellSerial!=0)SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,0,1)));
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("金钟罩未执行："+e.Message));
                PublishMobileTumoState(peer,code:e.Message);
            }
        }
        return true;
    }
    private void TickMobileSelfSupport()
    {
        if(!MobileBladeRootCombatEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        foreach(var peer in _peers.Values.ToArray())
        {
            try
            {
            if(!TumoOwner(peer,out var scope))continue;
            var last=MobileSelfSupportPolicy.Find(_store.State,scope.Character)?.Casts.LastOrDefault();
            if(last is not{Status:"pending"})
            {
                if(_mobileSelfSupportSessions.Remove(peer.Id,out var finished)&&ReferenceEquals(finished.Scope,scope))
                    SendSelfSupportStop(peer,scope,finished,true);
                var view=MobileSelfSupportView(peer,Now);string key=$"{view?.Status}:{view?.ActiveUntilMs}:{view?.ReadyAtMs}";
                if(_mobileSelfSupportAvailability.GetValueOrDefault(peer.Id)!=key)
                {_mobileSelfSupportAvailability[peer.Id]=key;PublishMobileTumoState(peer);}
                continue;
            }
            bool current=_mobileSelfSupportSessions.TryGetValue(peer.Id,out var held)&&ReferenceEquals(held.Scope,scope)&&ReferenceEquals(held.Lease,scope.PlayerConnection)&&held.Receipt.Sequence==last.Sequence;
            string reason=!current?"cold_load":MobilePlayerIsDead(peer)?"death":
                !MobileSelfSupportContract.WeaponAllowed(MobileTumoEquipmentPolicy.View(_store.State,scope.Character))?"weapon_changed":
                TumoSessionFor(peer).MovementSerial!=held!.MovementSerial||!TumoIdle(scope)?"movement":"";
            if(reason==""&&_time.GetElapsedTime(held!.Started,_time.GetTimestamp()).TotalMilliseconds<MobileSelfSupportContract.StopMs)continue;
            if(reason=="")reason="completed";
            CommitTumo(peer,next=>MobileSelfSupportPolicy.StageEnd(next,scope.Character,last.Sequence,Math.Max(Now,last.AcceptedMs+(reason=="completed"?MobileSelfSupportContract.StopMs:0)),reason));
            _mobileSelfSupportSessions.Remove(peer.Id);
            if(current&&!peer.IsClosing)
            {
                SendSelfSupportStop(peer,scope,held!,reason!="completed");
            }
            PublishMobileTumoState(peer);
            }
            catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
            {
                // A timer must never retry an uncertain save or leak an exception
                // past the existing root loop. Recovery retires live authority.
                EnterMobileGlobalRecovery();return;
            }
        }
    }
    private void SendSelfSupportStop(Peer peer,MobileSelection scope,SelfSupportSession held,bool cancelled)
    {
        var s=held.Stage;var metric=scope.Registry.CaptureMetric(scope.Runtime!);
        SendMobile(peer,MobileWorldCodec.EncodeSpellStop(new(s.Caster,MetricWire(metric.State.Position),s.Direction,s.InstanceId,s.SpellId,s.Level,s.Target,s.TargetPosition,s.SpellSerial,0,cancelled,0)));
    }
    private MobileSelfSupportMitigation? MobileSelfSupportMitigationFor(Peer peer,MobileSelection scope,long now,int damage)
    {
        if(MobilePlayerIsDead(peer)||!MobileSelfSupportContract.WeaponAllowed(MobileTumoEquipmentPolicy.View(_store.State,scope.Character)))return null;
        if(_mobileSelfSupportSessions.TryGetValue(peer.Id,out var held)&&
            (!ReferenceEquals(held.Scope,scope)||held.MovementSerial!=TumoSessionFor(peer).MovementSerial||!TumoIdle(scope)))return null;
        return MobileSelfSupportLedger.Mitigate(MobileSelfSupportPolicy.Find(_store.State,scope.Character),now,TumoSessionFor(peer).Token,
            checked((int)scope.Map.MobileMapId),MobileSelfSupportPolicy.Deaths(_store.State,scope.Character),damage);
    }
}
