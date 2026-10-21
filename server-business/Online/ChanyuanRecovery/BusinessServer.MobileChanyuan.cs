using System.Text.Json;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed class ChanyuanRuntimeSession(MobileSelection scope,NewMobileRuntimeHandle runtime,long timestamp,long unixMs)
    {
        internal readonly MobileSelection Scope=scope;
        internal readonly NewMobileRuntimeHandle Runtime=runtime;
        internal readonly long Started=timestamp,UnixBase=unixMs;
        internal readonly string Identity=Guid.NewGuid().ToString("N");
        internal readonly ChanyuanSession Live=new();
        internal string Activity="",DisplayStatus="unlearned",LastPublished="";
        internal long LastObserved,Sequence;
        internal ChanyuanContact? Contact;
        internal readonly Dictionary<long,ChanyuanPublishedView> Views=[];
        internal readonly Dictionary<string,(string Hash,MobileChanyuanLearningReply Reply)> Requests=[];
    }
    private sealed record ChanyuanPublishedView(long Equipment,long Player,long Actor,string Fingerprint,long Started,object Lease,object Runtime);
    private readonly Dictionary<long,ChanyuanRuntimeSession> _mobileChanyuanSessions=[];
    private bool ChanyuanOwner(Peer peer,out MobileSelection scope)
    {scope=peer.MobileWorld!;return peer.ChanyuanAccepted&&MobileBladeRootCombatEnabled&&TumoOwner(peer,out scope,true);}
    private ChanyuanRuntimeSession ChanyuanSessionFor(Peer peer,MobileSelection scope)
    {
        var runtime=scope.Runtime??throw new InvalidOperationException("chanyuan_runtime_required");
        if(!_mobileChanyuanSessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope)||!ReferenceEquals(session.Runtime,runtime))
            _mobileChanyuanSessions[peer.Id]=session=new(scope,runtime,_time.GetTimestamp(),Now);
        return session;
    }
    private void RetireMobileChanyuan(Peer peer)=>_mobileChanyuanSessions.Remove(peer.Id);
    private void InterruptMobileChanyuan(Peer peer)
    {
        if(!_mobileChanyuanSessions.TryGetValue(peer.Id,out var s))return;
        s.Live.Interrupt();s.Contact=null;s.Views.Clear();s.DisplayStatus="interrupted";
    }
    private void ObserveMobileChanyuanDeath(Peer peer)
    {
        if(!_mobileChanyuanSessions.TryGetValue(peer.Id,out var s)||s.DisplayStatus=="dead")return;
        InterruptMobileChanyuan(peer);s.DisplayStatus="dead";
    }
    // Only durable activity owners and the accepted movement counter participate.
    // Original idle resource/counter/revision changes are deliberately NOT activity.
    private string ChanyuanActivity(Peer peer,MobileSelection scope)
    {
        var m=_store.State.MobileMetricRecords[scope.Character];
        return MobileChanyuanLearningContract.Digest(JsonSerializer.Serialize(new{
            Movement=TumoSessionFor(peer).MovementSerial,Weapon=_store.State.MobileTumoWeapons![scope.Character],
            Cast=_store.State.MobileTumoCasts![scope.Character],m.RootEnemyCombat,m.RootMedicine,m.SelfSupport,m.Wuxiang,
            m.Medicine,m.HpMedicine,m.MedicineShortcut,m.HpMedicineShortcut
        },BusinessStore.Json));
    }
    private ChanyuanBusy ChanyuanBusyState(Peer peer,MobileSelection scope)
    {
        ChanyuanBusy flags=ChanyuanBusy.None;
        if(TumoSessionFor(peer).Cast is not null||_store.State.MobileTumoCasts![scope.Character].Casts.LastOrDefault() is{Status:"pending"}||MobileSelfSupportBusy(peer)||MobileWuxiangPending(peer))flags|=ChanyuanBusy.Cast;
        if(RootMedicinePending(peer))flags|=ChanyuanBusy.Medicine;
        if(!AllBusinessSaved||_store.HasPreparedWholeHold||_store.WholeTransitionUnpublished)flags|=ChanyuanBusy.Save;
        if(_unpublishedRecoveryRequired||_mobileGrowthLease is not null)flags|=ChanyuanBusy.Recovery;
        return flags;
    }
    private ChanyuanBinding CaptureChanyuanBinding(MobileSelection scope,ChanyuanRuntimeSession session,NewMobileMetricSnapshot actual,out ChanyuanSnapshotProducer.Capture source)
    {
        source=ChanyuanSnapshotProducer.FromOwner(_store.State,scope.Character,actual.RootRevision);
        var m=_store.State.MobileMetricRecords[scope.Character];
        return new(scope.Character,checked((int)m.CharacterGeneration),session.Identity,checked((int)scope.Map.MobileMapId),
            BladeObserverCreation(scope),m.RootEnemyCombat?.Deaths.Count??0,source.WeaponGuid,1010,source.EquipmentRevision,
            session.Live.InterruptionEpoch,source.WitnessSha256);
    }
    // Captured once BEFORE the transaction holds its marker. The validate tail
    // explicitly avoids TumoOwner/MobileAuthority/AllBusinessSaved reentry.
    private Action CaptureChanyuanCommitOwner(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,ChanyuanSnapshotProducer.Capture source)
    {
        if(!Monitor.IsEntered(_gate)||!ChanyuanOwner(peer,out var current)||!ReferenceEquals(current,scope)||
            !AllBusinessSaved||_unpublishedRecoveryRequired||_mobileGrowthLease is not null)
            throw new InvalidOperationException("chanyuan_transaction_owner");
        var lease=scope.PlayerConnection!;var registry=scope.Registry;
        var player=_store.State.AdventurePlayers[scope.Character];var actor=_store.State.Gameplay.Actors[scope.Character];
        long playerRevision=player.Revision,actorRevision=actor.Revision;
        return ()=>
        {
            if(!Monitor.IsEntered(_gate)||_disposed||_stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                !peer.ChanyuanAccepted||!HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,this)||
                !_selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||!_peers.TryGetValue(peer.Id,out var held)||!ReferenceEquals(peer,held)||
                !ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.Registry,registry)||
                peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=lease.Character||!ReferenceEquals(scope.PlayerConnection,lease)||
                lease.Link<0||lease.Link>=_mobilePlayerLinks.Length||!ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
                !_store.State.Characters.TryGetValue(lease.Character,out var character)||character.Account!=peer.Account||
                !ReferenceEquals(_store.State.AdventurePlayers[scope.Character],player)||player.Revision!=playerRevision||
                !ReferenceEquals(_store.State.Gameplay.Actors[scope.Character],actor)||actor.Revision!=actorRevision||
                player.CharacterGeneration!=lease.CharacterGeneration||!registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link)||
                RootMedicinePending(peer)||MobileSelfSupportBusy(peer)||MobileWuxiangPending(peer)||TumoSessionFor(peer).Cast is not null)
                throw new InvalidOperationException("chanyuan_publication_owner_stale");
            var backing=registry.InspectPlayerBacking(runtime);var metric=registry.CaptureMetric(runtime);
            if(!ReferenceEquals(backing.PlayerLifetime,lease.PlayerLifetime)||backing.PlayerAddress!=lease.PlayerAddress||
                backing.SlotGeneration!=runtime.SlotGeneration||metric.Resources.Hp<=0||!registry.IsMetricSpatialTransferReady(runtime))
                throw new InvalidOperationException("chanyuan_publication_lifetime");
            ChanyuanSnapshotProducer.ValidateCurrent(_store.State,scope.Character,metric.RootRevision,source);
        };
    }
    // Caller: only after the original SourceReturned heartbeat has been saved,
    // its MP publication completed, and any portal scope transition handled.
    private void PublishChanyuanStatusIfChanged(Peer peer,ChanyuanRuntimeSession session)
    {
        int seconds=session.Live.Window is{} w?(int)Math.Min(10,(w.Samples[^1].NowMs-w.Samples[0].NowMs)/1000):0;
        string signature=session.DisplayStatus+":"+seconds+":"+session.Live.CapacityBlocked;
        if(session.LastPublished==signature)return;
        session.LastPublished=signature;PublishMobileTumoState(peer);
    }
    private void ObserveMobileChanyuan(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime)
    {
        if(!peer.ChanyuanAccepted)return;
        if(!ChanyuanOwner(peer,out var current)||!ReferenceEquals(current,scope)||!ReferenceEquals(scope.Runtime,runtime))
        {RetireMobileChanyuan(peer);return;}
        var session=ChanyuanSessionFor(peer,scope);var m=_store.State.MobileMetricRecords[scope.Character];
        string activity=ChanyuanActivity(peer,scope);
        if(session.Activity!=""&&session.Activity!=activity)InterruptMobileChanyuan(peer);
        session.Activity=activity;
        if(MobileTumoEquipmentPolicy.View(_store.State,scope.Character) is not{Approved:true,Type:1010})
        {if(session.Live.Window is not null)InterruptMobileChanyuan(peer);session.DisplayStatus="weapon_required";PublishChanyuanStatusIfChanged(peer,session);return;}
        double elapsed=_time.GetElapsedTime(session.Started,_time.GetTimestamp()).TotalMilliseconds;
        if(!double.IsFinite(elapsed)||elapsed<0||elapsed>long.MaxValue-session.UnixBase)throw new InvalidOperationException("chanyuan_monotonic_clock");
        long now=checked(session.UnixBase+(long)elapsed);
        if(now<=session.LastObserved)return;session.LastObserved=now;
        var actual=scope.Registry.CaptureMetric(runtime);
        if(m.Resources!=StoredMobileMetricResources.From(actual.Resources))throw new InvalidOperationException("chanyuan_saved_runtime_resources_differ");
        var binding=CaptureChanyuanBinding(scope,session,actual,out var source);
        var queue=scope.Registry.InspectMetricQueue(runtime);
        var sample=new ChanyuanSample(now,m.Revision,actual.RootRevision,actual.Resources.Hp,actual.Resources.Mp,actual.Resources.MaxMp,
            actual.State.Position.X,actual.State.Position.Z,actual.State.Facing.X,actual.State.Facing.Z,
            !actual.State.Moving&&queue.PendingCount==0&&queue.RouteToken is null&&scope.Registry.IsMetricSpatialTransferReady(runtime),ChanyuanBusyState(peer,scope));
        var decision=session.Live.Observe(binding,sample,m.Chanyuan is not null);session.DisplayStatus=decision.Status;
        if(!decision.Due){PublishChanyuanStatusIfChanged(peer,session);return;}
        if(m.Chanyuan!.Ticks.Count>=MobileChanyuanContract.MaximumTicks){session.Live.CapacityRefused();session.DisplayStatus="capacity";PublishChanyuanStatusIfChanged(peer,session);return;}
        var tick=MobileChanyuanLedger.CreateTick(m.Chanyuan.Ticks.Count+1L,decision.Window!);
        var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
        var transition=MobileChanyuanStorePolicy.StageTick(proposal,scope.Character,tick);BusinessStore.Validate(proposal);
        // Check the complete legal proposal BEFORE creating a root capability.
        if(!MobileChanyuanStorePolicy.HasSnapshotRoom(proposal)){session.Live.CapacityRefused();session.DisplayStatus="capacity";PublishChanyuanStatusIfChanged(peer,session);return;}
        var validateOwner=CaptureChanyuanCommitOwner(peer,scope,runtime,source);
        var prepared=scope.Registry.PrepareChanyuanManaRecovery(runtime,actual.RootRevision,actual.Resources.Mp,actual.Resources.MaxMp);
        if(prepared.MpAfter!=tick.MpAfter||prepared.RootRevision!=tick.RootRevisionBefore)throw new InvalidOperationException("chanyuan_actual_preparation_mismatch");
        _store.CommitMobileChanyuanProposal(scope.Character,proposal,transition,
            ()=>{validateOwner();scope.Registry.ValidateChanyuanManaRecovery(prepared);},()=>scope.Registry.ApplyChanyuanManaRecovery(prepared));
        session.Live.Committed();session.DisplayStatus="recovered";
        PublishMobilePracticeMana(peer,scope,prepared.MpAfter,prepared.MaxMp);
        PublishMobileTumoState(peer);
    }
    private MobileChanyuanLearningState? MobileChanyuanView(Peer peer)
    {
        if(!ChanyuanOwner(peer,out var scope))return null;
        var session=ChanyuanSessionFor(peer,scope);var m=_store.State.MobileMetricRecords[scope.Character];var player=_store.State.AdventurePlayers[scope.Character];
        var actor=_store.State.Gameplay.Actors[scope.Character];var owner=MobileTumoEquipmentPolicy.Find(_store.State,scope.Character)!;
        bool busy=ChanyuanBusyState(peer,scope)!=ChanyuanBusy.None;
        bool learned=m.Chanyuan is not null;bool equipped=MobileTumoEquipmentPolicy.View(_store.State,scope.Character) is{Approved:true,Type:1010};
        var contact=session.Contact;bool currentContact=contact is not null&&ChanyuanContactCurrent(peer,session,contact);
        string status=session.Live.CapacityBlocked?"capacity":m.Resources.Hp<=0?"dead":!equipped?"weapon_required":busy?"busy":!learned?"unlearned":m.Resources.Mp==m.Resources.MaxMp?"full":session.DisplayStatus;
        int collected=session.Live.Window is{} w?checked((int)Math.Min(10000,w.Samples[^1].NowMs-w.Samples[0].NowMs)):0;
        var result=new MobileChanyuanLearningState{Sequence=checked(++session.Sequence),EquipmentRevision=owner.Revision,PlayerRevision=player.Revision,
            ActorRevision=actor.Revision,MetricRevision=m.Revision,Learned=learned,CanLearn=!session.Live.CapacityBlocked&&!learned&&!busy&&equipped&&currentContact&&m.Resources.Hp>0&&TumoIdle(scope),
            Busy=busy,Status=status,ContactToken=currentContact?contact!.Token:"",ContactExpiresMs=currentContact?contact!.Expires:0,
            TeacherCreation=currentContact?PracticeCreation(contact!.Creation):0,CompletedWindows=m.Chanyuan?.Ticks.Count??0,CollectedMs=collected};
        if(session.Views.Count>=16)session.Views.Remove(session.Views.Keys.Min());
        session.Views[result.Sequence]=new(owner.Revision,player.Revision,actor.Revision,RootPublishedSemanticFingerprint(_store.State,scope.Character),
            _time.GetTimestamp(),scope.PlayerConnection!,scope.Runtime!);
        return result;
    }
}
