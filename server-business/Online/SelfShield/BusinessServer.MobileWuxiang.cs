using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed record WuxiangSession(MobileSelection Scope,MobilePlayerSenderLease Lease,WuxiangCast Cast,
        MobileSpellStage Stage,long Started,long MovementSerial);
    private readonly Dictionary<long,WuxiangSession> _mobileWuxiangSessions=[];
    private readonly Dictionary<long,string> _mobileWuxiangAvailability=[];
    private MobileWuxiangState? MobileWuxiangView(Peer peer,long now)
    {
        if(!MobileBladeRootCombatEnabled||!TumoOwner(peer,out var scope))return null;
        var metric=_store.State.MobileMetricRecords[scope.Character];var ledger=metric.Wuxiang;var last=ledger?.Casts.LastOrDefault();
        bool weapon=MobileTumoEquipmentPolicy.View(_store.State,scope.Character) is{Approved:true,Type:1010};
        bool source=weapon&&_store.State.Gameplay.Actors[scope.Character].Level==1&&_store.State.AdventurePlayers[scope.Character].Route==0;
        bool alive=metric.Resources.Hp>0&&!MobilePlayerIsDead(peer);
        bool pending=_mobileWuxiangSessions.TryGetValue(peer.Id,out var held)&&ReferenceEquals(held.Scope,scope);
        bool active=alive&&source&&last is{Phase:WuxiangPhase.Active,Activation:{}}&&
            last.Scope.Session==TumoSessionFor(peer).Token&&last.Scope.Map==scope.Map.MobileMapId&&
            last.Scope.DeathEpoch==MobileSelfSupportPolicy.Deaths(_store.State,scope.Character)&&now<last.Activation.ExpiresMs&&
            MobileWuxiangLedger.Remaining(last)>0;
        var support=MobileSelfSupportPolicy.Find(_store.State,scope.Character)?.Casts.LastOrDefault();
        bool jinzhong=support is not null&&MobileSelfSupportLedger.Active(support,now,TumoSessionFor(peer).Token,
            checked((int)scope.Map.MobileMapId),MobileSelfSupportPolicy.Deaths(_store.State,scope.Character));
        string status=!AllBusinessSaved?"save_pending":!alive?"dead":pending||last?.Phase==WuxiangPhase.Pending||MobileSelfSupportBusy(peer)||jinzhong?"busy":
            !weapon?"weapon_required":!source?"source_unavailable":ledger?.Casts.Count>=MobileWuxiangContract.MaximumCasts?"capacity_exhausted":
            now<MobileWuxiangLedger.ReadyAt(ledger)?"cooldown":!TumoIdle(scope)?"moving":
            RootMedicinePending(peer)||TumoSessionFor(peer).Cast is not null?"busy":metric.Resources.Mp<100?"mana_insufficient":"ready";
        return new(){Granted=true,Available=status=="ready",Revision=last is null?0:MobileWuxiangLedger.TailRevision(last),
            LastAcceptedMs=last?.AcceptedMs??0,ReadyAtMs=MobileWuxiangLedger.ReadyAt(ledger),
            ActiveUntilMs=active?last!.Activation!.ExpiresMs:0,RemainingPool=active?MobileWuxiangLedger.Remaining(last!):0,
            PendingSerial=pending?held!.Cast.Serial:0,PendingInstance=pending?held!.Stage.InstanceId:0,Status=status};
    }
    private bool MobileWuxiangPending(Peer peer)=>_mobileWuxiangSessions.ContainsKey(peer.Id)||
        peer.MobileWorld is{} s&&_store.State.MobileMetricRecords.GetValueOrDefault(s.Character)?.Wuxiang?.Casts.LastOrDefault()?.Phase==WuxiangPhase.Pending;
    private bool MobileWuxiangBlocksSupport(Peer peer,long now)=>peer.MobileWorld is{} s&&
        MobileWuxiangLedger.BlocksOtherSupport(_store.State.MobileMetricRecords.GetValueOrDefault(s.Character)?.Wuxiang,
            now,TumoSessionFor(peer).Token,checked((int)s.Map.MobileMapId),MobileSelfSupportPolicy.Deaths(_store.State,s.Character));
    private WuxiangContext WuxiangContextFor(Peer peer,MobileSelection scope,WuxiangInputs? retained=null)
    {
        var m=_store.State.MobileMetricRecords[scope.Character];var metric=scope.Registry.CaptureMetric(scope.Runtime!);
        if(m.Resources.Hp!=metric.Resources.Hp||m.Resources.Mp!=metric.Resources.Mp||metric.Resources.MaxHp!=105||metric.Resources.MaxMp!=110)
            throw new InvalidOperationException("wuxiang_actual_resources_differ");
        var inputs=retained??WuxiangSnapshotProducer.FromOwner(_store.State,scope.Character,metric.RootRevision).Inputs;
        var busy=(RootMedicinePending(peer)?WuxiangBusy.Medicine:0)|
            (TumoSessionFor(peer).Cast is not null?WuxiangBusy.Attack:0)|
            (MobileSelfSupportBusy(peer)?WuxiangBusy.Jinzhong:0);
        return new(new(scope.Character,checked((int)m.CharacterGeneration),TumoSessionFor(peer).Token,
            checked((int)scope.Map.MobileMapId),BladeObserverCreation(scope),MobileSelfSupportPolicy.Deaths(_store.State,scope.Character)),
            MobileWuxiangStorePolicy.Resources(m),inputs,true,TumoIdle(scope),busy);
    }
    private WuxiangTransition CommitWuxiang(Peer peer,MobileSelection scope,Func<OnlineState,WuxiangTransition> stage,
        Action validateRuntime,Action? applyRuntime=null)
    {
        if(!AllBusinessSaved||_unpublishedRecoveryRequired||_mobileGrowthLease is not null||!TumoOwner(peer,out var current)||!ReferenceEquals(scope,current))
            throw new InvalidOperationException("wuxiang_transaction_owner");
        var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
        var t=stage(next);
        _store.CommitMobileWuxiangProposal(scope.Character,next,t,validateRuntime,applyRuntime??(()=>{}));
        return t;
    }
    // Exact source11057, using the existing187 self request and188/193..197.
    // NEW ordinary demo learning grant, not original faction3/level36 study.
    private bool TryHandleMobilePlayerWuxiang(Peer peer,LegacyPacket packet)
    {
        var request=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
        if(request.SpellId!=MobileWuxiangContract.UnitySpellId)return false;
        bool committed=false;
        try
        {
            if(!MobileBladeRootCombatEnabled||!TumoOwner(peer,out var scope,true)||!AllBusinessSaved||_unpublishedRecoveryRequired)
                throw new InvalidOperationException("wuxiang_owner_unavailable");
            if(request.SpellSerial==0||request.Target!=scope.Hero)throw new InvalidOperationException("wuxiang_self_target_required");
            var metric=scope.Registry.CaptureMetric(scope.Runtime!);var position=MetricWire(metric.State.Position);
            if(request.SpeedEpoch!=scope.SpeedEpoch)throw new InvalidOperationException("wuxiang_speed_epoch");
            if(!PracticeNear(position,request.Position,1)||!PracticeNear(position,request.TargetPosition,1))
                throw new InvalidOperationException("wuxiang_position");
            if(!MobileTargetCastDirection.IsLegal(request.Direction))throw new InvalidOperationException("wuxiang_direction");
            var session=TumoSessionFor(peer);long now=Now;
            string hash=Convert.ToHexString(SHA256.HashData(packet.Payload)).ToLowerInvariant();
            string op=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{MobileWuxiangContract.PolicyId}|{scope.Character}|{session.Token}|{request.SpellSerial}"))).ToLowerInvariant();
            var existing=_store.State.MobileMetricRecords[scope.Character].Wuxiang;
            if(existing?.Casts.SingleOrDefault(c=>c.OperationId==op) is{} replay)
            {
                committed=true;if(replay.RequestHash!=hash)throw new InvalidOperationException("wuxiang_replay_conflict");
                PublishMobileTumoState(peer);
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("无相神功：重复请求已忽略，不重复扣内力。"));return true;
            }
            if(MobileWuxiangView(peer,now) is not{Available:true})
                throw new InvalidOperationException("wuxiang_"+(MobileWuxiangView(peer,now)?.Status??"owner_unavailable"));
            if(MobileWuxiangPending(peer))throw new InvalidOperationException("wuxiang_busy");
            var source=WuxiangSnapshotProducer.FromOwner(_store.State,scope.Character,metric.RootRevision);
            var context=WuxiangContextFor(peer,scope);var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;
            var mana=scope.Registry.PrepareWuxiangMana(runtime,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp);
            void Validate()
            {
                scope.Registry.ValidateMetricMana(mana);
                WuxiangSnapshotProducer.ValidateCurrent(_store.State,scope.Character,scope.Registry.CaptureMetric(runtime).RootRevision,source);
                if(peer.IsClosing||!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Runtime,runtime)||
                    !ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||!TumoIdle(scope)||MobileWuxiangPending(peer)||
                    RootMedicinePending(peer)||TumoSessionFor(peer).Cast is not null)
                    throw new InvalidOperationException("wuxiang_accept_owner_changed");
            }
            var t=CommitWuxiang(peer,scope,next=>MobileWuxiangStorePolicy.StageBegin(next,scope.Character,context,
                new(op,hash,request.SpellSerial,scope.Character,scope.Character,53,now)),Validate,()=>scope.Registry.ApplyMetricMana(mana));
            committed=true;
            // NEW opaque instance partition, disjoint from existing root casts
            // and GS26's high-bit namespace. No new packet layout or opcode.
            ulong instance=((ulong)scope.Character<<32)|0x40000000u|checked((uint)t.Cast.Sequence);
            var stage=new MobileSpellStage(scope.Hero,position,request.Direction,instance,11057,1,scope.Hero,position,request.SpellSerial,0,0,0,1);
            _mobileWuxiangSessions[peer.Id]=new(scope,lease,t.Cast,stage,_time.GetTimestamp(),session.MovementSerial);
            PublishMobilePracticeMana(peer,scope,mana.MpAfter,mana.MaxMp);
            SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(193,stage));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(194,stage));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,stage with{AnimationTime=MobileWuxiangContract.CastMs}));
            BeginMobileWuxiangObserver(peer,_mobileWuxiangSessions[peer.Id]);
            PublishMobileTumoState(peer);
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired){EnterMobileGlobalRecovery();return true;}
            if(!peer.IsClosing)
            {
                if(!committed&&request.SpellSerial!=0)SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,0,1)));
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("无相神功未执行："+error.Message));
                if(TumoOwner(peer,out _))PublishMobileTumoState(peer,code:error.Message);
            }
        }
        return true;
    }
    private void TickMobileWuxiang()
    {
        if(!MobileBladeRootCombatEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        foreach(var peer in _peers.Values.ToArray())
        {
            if(!TumoOwner(peer,out var scope)||_store.State.MobileMetricRecords[scope.Character].Wuxiang?.Casts.LastOrDefault() is not{} cast||
                cast.Phase==WuxiangPhase.Ended)continue;
            try
            {
                var current=WuxiangContextFor(peer,scope,cast.Inputs);
                bool same=cast.Scope==current.Scope;
                bool weapon=same&&MobileTumoEquipmentPolicy.View(_store.State,scope.Character) is{Approved:true,Type:1010}&&
                    WuxiangSnapshotProducer.FromOwner(_store.State,scope.Character,scope.Registry.CaptureMetric(scope.Runtime!).RootRevision).Inputs==cast.Inputs;
                bool held=_mobileWuxiangSessions.TryGetValue(peer.Id,out var live)&&ReferenceEquals(live.Scope,scope)&&
                    ReferenceEquals(live.Lease,scope.PlayerConnection)&&live.Cast.Sequence==cast.Sequence;
                string reason=current.Resources.Hp<=0?"death":!same?"cold_load":!weapon?"weapon_changed":
                    cast.Phase==WuxiangPhase.Pending&&(Now>=cast.AcceptedMs+MobileWuxiangContract.CastMs+MobileWuxiangContract.DurationMs||!held)?"cold_load":
                    cast.Phase==WuxiangPhase.Pending&&(live!.MovementSerial!=TumoSessionFor(peer).MovementSerial||!TumoIdle(scope))?"movement":
                    cast.Activation is{} a&&Now>=a.ExpiresMs?"expired":
                    cast.Phase==WuxiangPhase.Active&&MobileWuxiangLedger.Remaining(cast)==0?"depleted":"";
                if(reason==""&&cast.Phase==WuxiangPhase.Active)continue;
                if(reason==""&&_time.GetElapsedTime(live!.Started,_time.GetTimestamp()).TotalMilliseconds<MobileWuxiangContract.CastMs)continue;
                long now=Math.Max(Now,MobileWuxiangLedger.TailTime(cast));
                var runtime=scope.Runtime!;long rootRevision=scope.Registry.CaptureMetric(runtime).RootRevision;
                void Validate()
                {
                    if(peer.IsClosing||!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Runtime,runtime)||
                        scope.Registry.CaptureMetric(runtime).RootRevision!=rootRevision)
                        throw new InvalidOperationException("wuxiang_terminal_scope_changed");
                }
                var result=CommitWuxiang(peer,scope,next=>reason==""?
                    MobileWuxiangStorePolicy.StageActivate(next,scope.Character,cast.Sequence,current,now):
                    MobileWuxiangStorePolicy.StageEnd(next,scope.Character,cast.Sequence,current,now,reason),Validate);
                _mobileWuxiangSessions.Remove(peer.Id);
                if(held)
                {
                    var s=live!.Stage;
                    var stop=new MobileSpellStop(s.Caster,MetricWire(scope.Registry.CaptureMetric(runtime).State.Position),
                        s.Direction,s.InstanceId,s.SpellId,s.Level,s.Target,s.TargetPosition,s.SpellSerial,0,reason!="",0);
                    SendMobile(peer,MobileWorldCodec.EncodeSpellStop(stop));
                    EndMobileWuxiangObserver(peer,live!,stop);
                }
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement(reason==""?"无相神功生效：NEW有限吸收池1030，30秒。":"无相神功结束："+reason));
                PublishMobileTumoState(peer);
            }
            catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
            {EnterMobileGlobalRecovery();return;}
        }
        foreach(var peer in _peers.Values.ToArray())
        {
            var view=MobileWuxiangView(peer,Now);if(view is null)continue;
            string key=$"{view.Status}:{view.Revision}:{view.ActiveUntilMs}:{view.RemainingPool}:{view.PendingSerial}";
            if(_mobileWuxiangAvailability.GetValueOrDefault(peer.Id)==key)continue;
            _mobileWuxiangAvailability[peer.Id]=key;PublishMobileTumoState(peer);
        }
    }
    private void RetireMobileWuxiang(Peer peer)
    {
        RetireMobileWuxiangObserver(peer);
        // Scope/session identity immediately removes benefit. Persisted pending
        // or active history is retired by the next owned tick, never resumed.
        _mobileWuxiangSessions.Remove(peer.Id);
        _mobileWuxiangAvailability.Remove(peer.Id);
    }
    private WuxiangContext? WuxiangCounterContext(Peer peer,MobileSelection scope,long now)
    {
        var ledger=_store.State.MobileMetricRecords[scope.Character].Wuxiang;
        if(ledger?.Casts.LastOrDefault() is not{Phase:WuxiangPhase.Active} cast||cast.Activation is not{} a||now>=a.ExpiresMs||
            MobileWuxiangLedger.Remaining(cast)==0||MobilePlayerIsDead(peer)||
            MobileTumoEquipmentPolicy.View(_store.State,scope.Character) is not{Approved:true,Type:1010})return null;
        var c=WuxiangContextFor(peer,scope);
        return c.Scope==cast.Scope&&c.Inputs==cast.Inputs?c:null;
    }
}
