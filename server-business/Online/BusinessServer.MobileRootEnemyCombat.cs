using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed class RootEnemyEngagement(Peer peer,MobileSelection scope,MobilePlayerSenderLease lease,
        MobileOrdinaryMapEntry npc,long cause,int ordinal,long started)
    {
        internal readonly Peer Peer=peer;
        internal readonly MobileSelection Scope=scope;
        internal readonly MobilePlayerSenderLease Lease=lease;
        internal readonly MobileOrdinaryMapEntry Npc=npc;
        internal readonly object NpcCreation=npc.CreationIdentity;
        internal readonly long Cause=cause,Started=started;
        internal readonly int Ordinal=ordinal;
        internal long LastElapsed;
        internal int Attempts;
        internal int ChasePlans,StoppedPlan;
        internal long LastPlanCoreFrame,NextPlanCoreFrame,StopCoreFrame;
        internal ulong StopCommandSequence;
        internal Jianxia2.MobileMetric.MetricPoint? PlannedTarget;
    }
    private RootEnemyEngagement? _mobileRootEnemyEngagement;
    private readonly Dictionary<uint,long> _mobileRootEnemyObservedThrough=[];
    private bool RootEnemyOwner(Peer peer,out MobileSelection scope)
    {scope=peer.MobileWorld!;return peer.BladeRootEnemyCombatAccepted&&MobileBladeRootCombatEnabled&&TumoOwner(peer,out scope);}
    private void QueueMobileRootEnemyCombat(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast root,int ordinal,MobileBladeRootImpactWitness hit)
    {
        ApplyRootEnemyFetter(peer,scope,cast,root,ordinal,hit);
        ApplyRootEnemyControl(peer,scope,cast,root,ordinal,hit);
        // Wuchang 28 owns a two-hit root. Do not let a new chase mutate the
        // exact target presentation between its primary and child receipt.
        if(MobileWuchangKnockbackEnabled&&MobileBladeRootCombatPolicy.WuchangKnockbackWorldEnabled(_store.State)&&root.SourceSkillId==28&&root.FollowupImpact is null)return;
        if(!peer.BladeRootEnemyCombatAccepted||cast.Target.Subject.SourceNpcId!=MobileBladeEnemyCombatContract.NpcUid||hit.Damage<=0||hit.HpAfter<=0||
            MobileBladeRootCombatPolicy.FirstPositiveBefore(root,ordinal)||root.Sequence<=_mobileRootEnemyObservedThrough.GetValueOrDefault(scope.Character))return;
        _mobileRootEnemyObservedThrough[scope.Character]=root.Sequence; // Rejected causes are consumed; never backfill.
        if(_mobileWuchangKnockbackOwner is not null||_mobileRootEnemyEngagement is not null||!RootEnemyOwner(peer,out var current)||!ReferenceEquals(current,scope)||
            scope.PlayerConnection is not{} lease||KnownTumoTarget(scope,28732) is not{} actual||!ReferenceEquals(actual,cast.Target))return;
        CancelRootEnemyReturnHome(actual);
        _mobileRootEnemyEngagement=new(peer,scope,lease,actual,root.Sequence,ordinal,_time.GetTimestamp());
    }
    private void RetireMobileRootEnemyCombat(Peer peer)
    {
        if(_luohanFetterOwner is{} fetter&&ReferenceEquals(fetter.Peer,peer))RetireLuohanFetter(fetter);
        if(_rootEnemyControlOwner is{} control&&ReferenceEquals(control.Peer,peer))RetireRootEnemyControl(control);
        if(_mobileRootEnemyEngagement is{} held&&ReferenceEquals(held.Peer,peer))RetireRootEnemyEngagement(held);
    }
    private T CommitRootEnemy<T>(Peer peer,Func<OnlineState,T> stage,Action validate)
    {
        if(!AllBusinessSaved||_mobileGrowthLease is not null||!RootEnemyOwner(peer,out var scope))throw new InvalidOperationException("root_enemy_commit_owner");
        uint id=scope.Character;var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
        T result=stage(next);BusinessStore.Validate(next);validate();
        _mobileGrowthLease=scope.PlayerConnection;_mobilePracticeTargetValidator=validate;
        try
        {
            CommitMobileManualGrowth(next,()=>
            {
                player.Hp=next.AdventurePlayers[id].Hp;player.MaxHp=next.AdventurePlayers[id].MaxHp;
                player.Revision=next.AdventurePlayers[id].Revision;actor.Revision=next.Gameplay.Actors[id].Revision;
                _store.State.MobileMetricRecords[id]=next.MobileMetricRecords[id];
                _store.State.MobileTumoCasts=next.MobileTumoCasts;_store.State.MobileBladeRootCombats=next.MobileBladeRootCombats;
            });
        }
        finally{_mobileGrowthLease=null;_mobilePracticeTargetValidator=null;}
        return result;
    }
    private void CompleteMobileRootEnemyCombat()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("root_enemy_gate");
        if(_mobileWuchangKnockbackOwner is not null)return;
        if(_luohanFetterOwner is{} fetter)IsRootEnemyFettered(fetter.Npc);
        if(_rootEnemyControlOwner is{} control)IsRootEnemyControlPaused(control.Npc);
        if(!AllBusinessSaved||_unpublishedRecoveryRequired||_mobileRootEnemyEngagement is not{} held)return;
        var peer=held.Peer;var scope=held.Scope;
        double elapsedDouble=_time.GetElapsedTime(held.Started,_time.GetTimestamp()).TotalMilliseconds;
        if(!double.IsFinite(elapsedDouble)||elapsedDouble<0||elapsedDouble>MobileBladeEnemyCombatContract.MaximumDurationMilliseconds||held.Attempts>=MobileBladeEnemyCombatContract.MaximumAttempts||
            peer.IsClosing||!RootEnemyOwner(peer,out var current)||!ReferenceEquals(current,scope)||!ReferenceEquals(scope.PlayerConnection,held.Lease)||
            scope.Runtime is not{} runtime||MobilePlayerIsDead(peer)||!ReferenceEquals(KnownTumoTarget(scope,28732),held.Npc)||
            !ReferenceEquals(held.Npc.CreationIdentity,held.NpcCreation))
        {RetireRootEnemyEngagement(held);return;}
        var npc=held.Npc.Creature.Capture();var metric=scope.Registry.CaptureMetric(runtime);
        if(metric.Resources.Hp<=0||npc.IsDead){RetireRootEnemyEngagement(held);return;}
        // NEW pause suspends dispatch, not the lifetime/cooldown clock. No queued attacks or catch-up.
        if(IsRootEnemyControlPaused(held.Npc))
        {StopRootEnemyChase(held,held.ChasePlans>held.StoppedPlan);return;}
        if(!PracticeNear(MetricWire(metric.State.Position),npc.Position,MobileBladeEnemyCombatContract.RangeMetres)||
            peer.BladeRootEnemyChaseAccepted&&Jianxia2.MobileMetric.MetricPoint.Distance(held.Npc.Creature.InspectProjectedState().SourcePoint.Metric,metric.State.Position)>MobileBladeEnemyChaseContract.RangeMetres)
        {
            if(!peer.BladeRootEnemyChaseAccepted){RetireRootEnemyEngagement(held);return;}
            AdvanceRootEnemyChase(held,metric.State.Position);return;
        }
        StopRootEnemyChase(held,held.ChasePlans>held.StoppedPlan);
        npc=held.Npc.Creature.Capture();
        long elapsed=checked((long)elapsedDouble);
        if(elapsed-held.LastElapsed<MobileBladeEnemyCombatContract.IntervalMilliseconds)return;
        try
        {
            var npcProof=held.Npc.Creature.PrepareCombatHealth(held.NpcCreation,npc.Revision);
            var record=_store.State.MobileMetricRecords[scope.Character];
            uint seed=record.RootEnemyCombat?.Seed??BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));
            var trace=MobileNpc701RootSource.Resolve(metric.Resources.Hp,seed);
            long acceptedAt=Now;
            var support=MobileSelfSupportMitigationFor(peer,scope,acceptedAt,trace.RawDamage);
            var wuxiangContext=WuxiangCounterContext(peer,scope,acceptedAt);
            var wuxiang=wuxiangContext is null?null:MobileWuxiangStorePolicy.ProposeCounter(_store.State,scope.Character,wuxiangContext,acceptedAt,
                (record.RootEnemyCombat?.Counters.Count??0)+1L,held.Cause,held.Ordinal,
                new MobileRootEnemySnapshot(8,28732,1183,4058,_mobilePracticeWorldEpoch,PracticeCreation(held.NpcCreation),npc.Revision,checked((int)npc.ResourceState.Hp),checked((int)npc.ResourceState.MaxHp)),
                seed,metric.Resources.Hp,elapsed,CaptureRootEnemyChase(held,metric.State.Position),trace.RawDamage);
            if(wuxiang is not null&&support is not null)throw new InvalidOperationException("wuxiang_jinzhong_exclusive");
            int after=metric.Resources.Hp-(wuxiang?.Witness?.AppliedDamage??support?.AppliedDamage??trace.RawDamage);
            Action validateHealth,applyHealth;
            if(after==0)
            {
                var prepared=scope.Registry.PrepareRootEnemyDeath(runtime,metric.RootRevision,metric.Resources.Hp,metric.Resources.MaxHp);
                validateHealth=()=>scope.Registry.ValidateMetricLife(prepared);applyHealth=()=>scope.Registry.ApplyMetricLife(prepared);
            }
            else
            {
                var prepared=scope.Registry.PrepareRootEnemyHealth(runtime,metric.RootRevision,metric.Resources.Hp,metric.Resources.MaxHp,after);
                validateHealth=()=>scope.Registry.ValidateMetricHealth(prepared);applyHealth=()=>scope.Registry.ApplyMetricHealth(prepared);
            }
            void Validate()
            {
                validateHealth();held.Npc.Creature.ValidateCombatHealth(npcProof);
                if(!ReferenceEquals(_mobileRootEnemyEngagement,held)||!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,held.Lease)||
                    !ReferenceEquals(scope.Runtime,runtime)||!scope.Knows(28732,held.NpcCreation)||!ReferenceEquals(_mobileOrdinaryMaps?.Find(8,28732),held.Npc))
                    throw new InvalidOperationException("root_enemy_captured_scope_changed");
            }
            var source=new MobileRootEnemySnapshot(8,28732,1183,4058,_mobilePracticeWorldEpoch,PracticeCreation(held.NpcCreation),npc.Revision,checked((int)npc.ResourceState.Hp),checked((int)npc.ResourceState.MaxHp));
            var receipt=CommitRootEnemy(peer,next=>MobileRootEnemyCombatPolicy.StageCounter(next,scope.Character,checked((int)held.Lease.CharacterGeneration),acceptedAt,
                held.Cause,held.Ordinal,source,seed,metric.Resources.Hp,metric.Resources.MaxHp,elapsed,CaptureRootEnemyChase(held,metric.State.Position),support,wuxiangContext),Validate);
            try
            {
                applyHealth();held.LastElapsed=elapsed;held.Attempts++;
                if(receipt.HpAfter==0)
                {
                    RetireRootEnemyEngagement(held);
                    CancelRootMedicineForDeath(peer);
                    PublishRootEnemyCancelledCast(peer,scope);
                }
                PublishRootEnemyCounter(peer,scope,held.Npc,receipt,RootEnemyFeedbackDirection(npc.Position,metric.State.Position));
                if(receipt.HpAfter==0)PublishRootEnemyLife(peer,scope,true,npc.Guid);
            }
            catch{EnterMobileGlobalRecovery();throw;}
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            RetireRootEnemyEngagement(held);
            if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired){EnterMobileGlobalRecovery();return;}
            if(!peer.IsClosing)SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("测试反击已取消："+error.Message));
        }
    }
    private void PublishRootEnemyCancelledCast(Peer peer,MobileSelection scope)
    {
        if(!_mobileTumoSessions.TryGetValue(peer.Id,out var session)||session.Cast is not{} cast)return;
        var ended=_store.State.MobileTumoCasts![scope.Character].Casts.Last();
        if(ended.Status!="cancelled"||ended.Reason!=MobileRootEnemyCombatPolicy.DeathReason)throw new InvalidOperationException("root_enemy_pending_not_cancelled");
        session.Cast=null;
        var metric=scope.Registry.CaptureMetric(scope.Runtime!);
        SendMobile(peer,MobileWorldCodec.EncodeSpellStop(new(cast.Stage.Caster,MetricWire(metric.State.Position),cast.Stage.Direction,
            cast.Stage.InstanceId,cast.Stage.SpellId,cast.Stage.Level,cast.Stage.Target,cast.Stage.TargetPosition,cast.Stage.SpellSerial,0,true,0)));
        EndMobileBladeObserver(peer,cast,true);
    }
    // NEW committed counter feedback only. Original63 changes the client's persistent
    // facing projection; it does not execute native701 turning or mutate Core motion.
    private static Vector3f? RootEnemyFeedbackDirection(Vector3f source,Jianxia2.MobileMetric.MetricPoint target)
    {
        double dx=target.X-source.X,dz=target.Z-source.Z;
        double length=Math.Sqrt(dx*dx+dz*dz);
        if(!double.IsFinite(length))throw new InvalidOperationException("root_enemy_feedback_direction_finite");
        if(length<0.00001)return null; // NEW degenerate-vector policy: retain the projected heading.
        return new(checked((float)(dx/length)),0,checked((float)(dz/length)));
    }
    private void PublishRootEnemyCounter(Peer owner,MobileSelection target,MobileOrdinaryMapEntry npc,MobileRootEnemyCounterReceipt receipt,Vector3f? feedbackDirection)
    {
        string publication=Guid.NewGuid().ToString("N");long creation=BladeObserverCreation(target);
        foreach(var peer in _peers.Values)
        {
            bool own=ReferenceEquals(peer,owner);
            if(!peer.BladeRootEnemyCombatAccepted||!ReadyRemoteRecipient(peer,out var scope)||scope.Instance!=target.Instance||
                !scope.Knows(28732,npc.CreationIdentity)||!scope.OrdinaryEntries.Contains(npc)||
                !own&&(!scope.KnownPlayers.TryGetValue(target.Character,out var known)||!ReferenceEquals(known,target)))continue;
            long hp=own?receipt.HpAfter:Recovered_SourceHpPercent.Encode(receipt.HpAfter,105);
            var witness=new MobileBladeEnemyImpactWitness{PolicyId=MobileBladeEnemyCombatContract.PolicyId,PolicyVersion=1,PublicationId=publication,
                RecipientCharacterId=scope.Character,RecipientGeneration=checked((int)scope.PlayerConnection!.CharacterGeneration),RecipientMovementSession=TumoSessionFor(peer).Token,
                MapId=8,NpcUid=28732,PrototypeId=1183,ModelId=4058,WorldEpoch=_mobilePracticeWorldEpoch,NpcCreationGeneration=PracticeCreation(npc.CreationIdentity),
                TargetCharacterId=target.Character,TargetCharacterGeneration=checked((int)target.PlayerConnection!.CharacterGeneration),TargetCreationGeneration=creation,
                CounterSequence=receipt.Sequence,OwnerExactHealth=own,AttackResult=receipt.Trace.Outcome=="hit"?2:1,Damage=receipt.AppliedDamage,FinalHp=hp,MaximumHp=own?105:100,SkillId=0};
            if(!MobileBladeEnemyCombatContract.IsWitnessValid(witness))throw new InvalidOperationException("root_enemy_public_witness_shape");
            var hurt=MobileWorldCodec.EncodeUnitHurt(new(target.Hero,npc.Creature.Capture().Guid,witness.AttackResult,witness.Damage,witness.FinalHp,0));
            var health=AttributeCodec.Encode(AttributeCodec.CreateMasked(85,target.Hero,own?ObjectPropertyType.Hero:ObjectPropertyType.Player,
                [new(3,checked((ulong)hp)),new(4,own?105UL:100UL)]));
            var batch=new List<byte[]>(4);
            if(feedbackDirection is{} direction)
            {
                var face=MobileWorldCodec.EncodeObjectFace(new(npc.Creature.Capture().Guid,direction));
                batch.Add(FrameCodec.Encode(face.Opcode,face.Payload));
            }
            batch.Add(FrameCodec.Encode(MobileBladeEnemyCombatContract.Impact,WireJson.Encode(witness)));
            batch.Add(FrameCodec.Encode(hurt.Opcode,hurt.Payload));batch.Add(FrameCodec.Encode(health.Opcode,health.Payload));
            peer.EnqueueOrderedVisibleBatch(batch);
        }
    }
    private void PublishRootEnemyLife(Peer owner,MobileSelection source,bool dead,ObjGuid killer=default)
    {
        var w=new PacketWriter();w.Guid(source.Hero);
        if(dead){w.String16(_store.State.Characters[source.Character].Name);w.Guid(killer);w.String16("无赖");RetireMobilePortalIntent(owner);}
        var packet=new Jianxia2.MobileWorldProtocol.Packet(dead?(ushort)171:(ushort)172,w.ToArray());
        SendMobile(owner,packet);
        foreach(var peer in _peers.Values)
        {
            if(ReferenceEquals(peer,owner)||!ReadyRemoteRecipient(peer,out var scope)||scope.Instance!=source.Instance||
                !scope.KnownPlayers.TryGetValue(source.Character,out var known)||!ReferenceEquals(known,source))continue;
            // Mixed-cap Root selections are refused before runtime admission.
            // Never manufacture83/82 to bypass the observer creation high-water mark.
            if(!peer.BladeRootEnemyCombatAccepted)continue;
            // Revival has no counter176. Publish the actual ratio before172.
            if(!dead)SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(85,source.Hero,ObjectPropertyType.Player,
                [new(3,Recovered_SourceHpPercent.Encode(53,105)),new(4,100)])));
            SendMobile(peer,packet);
        }
    }
    private bool HandleMobileRootEnemyRevive(Peer peer,LegacyPacket packet)
    {
        if(packet.Payload.Length!=1||packet.Payload[0]!=2){peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        try
        {
            if(!RootEnemyOwner(peer,out var scope)||!MobileRootEnemyCombatPolicy.IsDead(_store.State.MobileMetricRecords[scope.Character])||scope.Runtime is not{} runtime)
                throw new InvalidOperationException("root_enemy_revive_current_death_required");
            var metric=scope.Registry.CaptureMetric(runtime);var record=_store.State.MobileMetricRecords[scope.Character];
            var prepared=scope.Registry.PrepareRootEnemyRevive(runtime,metric.RootRevision);
            var receipt=CommitRootEnemy(peer,next=>MobileRootEnemyCombatPolicy.StageRevive(next,scope.Character,checked((int)scope.PlayerConnection!.CharacterGeneration),Now,
                record.RootEnemyCombat!.Deaths[^1].Sequence,2),()=>scope.Registry.ValidateMetricLife(prepared));
            try
            {
                scope.Registry.ApplyMetricLife(prepared);
                PublishMobileRetaliationHealth(peer,scope,receipt.After.Resources.Hp,receipt.After.Resources.MaxHp);
                PublishRootEnemyLife(peer,scope,false);PublishMobileTumoState(peer);
            }
            catch{EnterMobileGlobalRecovery();throw;}
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired)EnterMobileGlobalRecovery();
            else if(!peer.IsClosing)SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("测试复活未执行："+error.Message));
        }
        return true;
    }
}
