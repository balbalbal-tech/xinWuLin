using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private readonly string _mobilePracticeWorldEpoch=Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
    private readonly Dictionary<object,long> _mobilePracticeCreations=new(ReferenceEqualityComparer.Instance);
    private sealed record PracticeCastContext(object Scope,object Creation,MobilePlayerSenderLease Lease,long Sequence,uint Serial,ulong Instance,Vector3f Position,long MovementSerial);
    private readonly Dictionary<uint,PracticeCastContext> _mobilePracticeCasts=[];
    private readonly Dictionary<long,long> _mobilePracticeMovement=[];
    private void MarkMobilePracticeMovement(Peer peer)
    {if(peer.CombatPracticeAccepted)_mobilePracticeMovement[peer.Id]=checked(_mobilePracticeMovement.GetValueOrDefault(peer.Id)+1);}
    private void RetireMobilePractice(Peer peer)
    {
        foreach(var pending in _mobileRetaliations.Where(x=>ReferenceEquals(x.Value.Scope,peer.MobileWorld)).ToArray())CancelMobileRetaliation(pending.Key,pending.Value);
        RetireMobileBasicAttack(peer);
        RetireMobileFuhuTiming(peer);
        RetireMobileLuohanTiming(peer);
        RetireMobileRemoteCombat(peer);
        RetireMobileJiayeTiming(peer);
        _mobileDaxumiWindows.Remove(peer.Id);
        _mobilePracticeLessons.Remove(peer.Id);_mobilePracticeSessions.Remove(peer.Id);_mobilePracticeMovement.Remove(peer.Id);
        foreach(var item in _mobilePracticeCasts.Where(p=>ReferenceEquals(p.Value.Scope,peer.MobileWorld)).ToArray())_mobilePracticeCasts.Remove(item.Key);
    }
    private long PracticeCreation(object identity)
    {if(!_mobilePracticeCreations.TryGetValue(identity,out long value))_mobilePracticeCreations.Add(identity,value=_mobilePracticeCreations.Count+1L);return value;}
    private static bool PracticeNear(Vector3f a,Vector3f b,double range)
    {double x=a.X-b.X,z=a.Z-b.Z;return double.IsFinite(x)&&double.IsFinite(z)&&Math.Abs(a.Y-b.Y)<1&&x*x+z*z<=range*range;}
    private MobileOrdinaryMapEntry PracticeTarget(Peer peer,double range,uint targetUid)
    {
        if(MobilePracticeAdmission(peer,true) is {} denial)throw new InvalidOperationException(denial);
        if(!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,targetUid,peer.CombatDensityAccepted,peer.CombatFieldAccepted))throw new InvalidOperationException("mobile_practice_target_not_enabled");
        var scope=peer.MobileWorld!;var entry=_mobileOrdinaryMaps?.FindSource(targetUid)??throw new InvalidOperationException("mobile_practice_target_missing");
        var npc=entry.Creature.Capture();
        if(!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(targetUid,entry.CreationIdentity)||entry.Instance!=scope.Instance||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||!ReferenceEquals(npc.CreationIdentity,entry.CreationIdentity)||
            !npc.Live||npc.IsDead||npc.ResourceState.Hp<=0||npc.ResourceState.MaxHp!=144)
            throw new InvalidOperationException("mobile_practice_target_unavailable");
        var metric=scope.Registry.CaptureMetric(scope.Runtime!);
        if(!PracticeNear(MetricWire(metric.State.Position),npc.Position,range))throw new InvalidOperationException("mobile_practice_out_of_range");
        return entry;
    }
    private MobilePracticeTargetStamp PracticeStamp(New_CanonicalCreatureState.CombatHealthLease proof)=>
        new(_mobilePracticeWorldEpoch,proof.Guid.Uid,PracticeCreation(proof.CreationIdentity),proof.Revision,checked((int)proof.Hp),144,9);
    private void PracticeChanged(Peer peer)
    {RetireTerminalMobileRemoteCombat(peer);RetireTerminalMobileFuhuTiming(peer);RetireTerminalMobileLuohanTiming(peer);RetireTerminalMobileJiayeTiming(peer);if(!peer.IsClosing){RememberMobileBasicAvailability(peer);Send(peer,OrdinaryCombatOp.Changed,MobilePracticeView(peer));}}
    private bool HandleMobilePracticeCast(Peer peer,Packet packet)
    {
        try
        {
            var request=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
            if(request.SpellId==11001)return HandleMobileBasicCast(peer,request);
            int rootSkill=request.SpellId switch {11069=>35,11070 when peer.CombatSecondAccepted=>36,11046 when peer.CombatFuhuAccepted=>46,11073 when peer.CombatWenshuAccepted=>39,11072 when peer.CombatWeituoAccepted=>38,11075 when peer.CombatDaxumiAccepted=>41,_=>throw new InvalidOperationException("mobile_practice_skill_not_enabled")};
            if(request.Target!=ObjGuid.Create(request.Target.Uid,10)||!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,request.Target.Uid,peer.CombatDensityAccepted,peer.CombatFieldAccepted))throw new InvalidOperationException("mobile_practice_spell_or_target");
            var entry=PracticeTarget(peer,(rootSkill==41?DaxumiSource.Row(41,1).UseRange:rootSkill==38?WeituoSource.Row(38,1).UseRange:PlayableSkillRegistry.Row(rootSkill,1).UseRange)/32d,request.Target.Uid);var scope=peer.MobileWorld!;uint id=scope.Character;
            var metric=scope.Registry.CaptureMetric(scope.Runtime!);var position=MetricWire(metric.State.Position);var direction=MetricWire(metric.State.Facing);
            if(request.SpeedEpoch!=scope.SpeedEpoch||!PracticeNear(request.Position,position,1.0)||
                !MobileWanderReportedTarget(peer,entry,rootSkill,request.TargetPosition)||
                Math.Abs(request.Direction.X-direction.X)>0.01||Math.Abs(request.Direction.Z-direction.Z)>0.01||Math.Abs(request.Direction.Y)>0.01)
                throw new InvalidOperationException("mobile_practice_position_fence");
            var learned=_store.State.MobileMetricRecords[id].PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
            string operation=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(MobilePracticeSession(peer)+":"+request.SpellSerial)));
            if(learned.Casts.FirstOrDefault(c=>c.OperationId==operation) is {} prior)
            {
                if(MobilePracticeSkillPolicy.RootSkill(prior)!=rootSkill||prior.Target.TargetUid!=request.Target.Uid||prior.Target.CreationGeneration!=PracticeCreation(entry.CreationIdentity))
                    throw new InvalidOperationException("mobile_practice_cast_replay_conflict");
                PracticeChanged(peer);return true;
            }
            if(learned.Casts.LastOrDefault() is {Status:"pending"}&&!_mobilePracticeCasts.ContainsKey(id))
                CommitMobilePractice(peer,next=>_store.StageMobilePracticeCancel(next,id,checked((int)scope.PlayerConnection!.CharacterGeneration),Now));
            if(MobilePracticeMissileSource.IsMissileRoot(rootSkill))
            {
                AcceptMobileWenshuCast(peer,request,entry,operation,position,direction,rootSkill);
                return true;
            }
            var before=entry.Creature.Capture();var proof=entry.Creature.PrepareCombatHealth(before.CreationIdentity,before.Revision);
            var mana=rootSkill==46?scope.Registry.PrepareMetricMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp):null;
            void ValidateRoot()
            {
                entry.Creature.ValidateCombatHealth(proof);
                if(mana is not null)scope.Registry.ValidateMetricMana(mana);
            }
            var root=CommitMobilePractice(peer,next=>
            {
                var staged=_store.StageMobilePracticeRoot(next,id,checked((int)scope.PlayerConnection!.CharacterGeneration),operation,Now,PracticeStamp(proof),rootSkill);
                if(mana is not null && (staged.Mana is not {} debit || debit.MpBefore!=mana.MpBefore || debit.MaxMp!=mana.MaxMp || debit.MpAfter!=mana.MpAfter || debit.Cost!=mana.Cost))
                    throw new InvalidOperationException("mobile_practice_mana_proposal_mismatch");
                return staged;
            },ValidateRoot);
            if(mana is not null)
            {
                try
                {
                    scope.Registry.ApplyMetricMana(mana);
                    PublishMobilePracticeMana(peer,scope,mana.MpAfter,mana.MaxMp);
                }
                catch{EnterMobileGlobalRecovery();throw;}
            }
            ulong instance=((ulong)id<<32)|checked((uint)root.Sequence);
            _mobilePracticeCasts[id]=new(scope,before.CreationIdentity,scope.PlayerConnection!,root.Sequence,request.SpellSerial,instance,position,_mobilePracticeMovement.GetValueOrDefault(peer.Id));
            SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
            var presentation=new MobileSpellStage(scope.Hero,position,direction,instance,checked((uint)request.SpellId),1,request.Target,request.TargetPosition,request.SpellSerial,0,checked((uint)MobilePracticeSkillPolicy.ImpactDelayMs(root,0)),0,1);
            if(rootSkill==46&&MobileFuhuTimingFor(peer))BeginMobileFuhuTiming(peer,_mobilePracticeCasts[id],root,presentation);
            else if(rootSkill==35&&MobileLuohanTimingFor(peer))BeginMobileLuohanTiming(peer,_mobilePracticeCasts[id],root,presentation);
            else if(rootSkill==36&&MobileJiayeTimingFor(peer))BeginMobileJiayeTiming(peer,_mobilePracticeCasts[id],root,presentation);
            else SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,presentation));
            PracticeChanged(peer);
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException)
        {
            if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();
            else if(!peer.IsClosing){SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("练习施招未执行："+error.Message));PracticeChanged(peer);}
        }
        return true;
    }
    private void TickMobilePractice()
    {
        if(!MobileCombatPracticeEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        foreach(var peer in _peers.Values.ToArray())
        {
            if(peer.IsClosing||!peer.CombatPracticeAccepted||peer.Character is not uint id||peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
                !_store.State.MobileMetricRecords.TryGetValue(id,out var metric)||metric.PracticeSkill?.Casts.LastOrDefault() is not {Status:"pending"} root)continue;
            if(MobilePracticeMissileSource.IsMissileRoot(MobilePracticeSkillPolicy.RootSkill(root)))continue; // source-frame missile consumer runs after accepted Breathe.
            try
            {
                if(!_mobilePracticeCasts.TryGetValue(id,out var context)||!ReferenceEquals(context.Scope,scope)||!ReferenceEquals(context.Lease,lease)||context.Sequence!=root.Sequence)
                {CommitMobilePractice(peer,next=>_store.StageMobilePracticeCancel(next,id,checked((int)lease.CharacterGeneration),Now),requireIdle:false);PracticeChanged(peer);continue;}
                if(context.MovementSerial!=_mobilePracticeMovement.GetValueOrDefault(peer.Id))
                {CommitMobilePractice(peer,next=>_store.StageMobilePracticeCancel(next,id,checked((int)lease.CharacterGeneration),Now),requireIdle:false);_mobilePracticeCasts.Remove(id);PracticeChanged(peer);continue;}
                int rootSkill=MobilePracticeSkillPolicy.RootSkill(root);
                if(rootSkill==36&&!peer.CombatSecondAccepted||rootSkill==46&&!peer.CombatFuhuAccepted)throw new InvalidOperationException("mobile_practice_skill_capability_retired");
                if(rootSkill==35&&MobileLuohanTimingFor(peer))AdvanceMobileLuohanTiming(peer,context,root);
                if(rootSkill==36&&MobileJiayeTimingFor(peer))AdvanceMobileJiayeTiming(peer,context,root);
                if(Now<root.AcceptedMs+MobilePracticeSkillPolicy.ImpactDelayMs(root,root.NextStage))continue;
                MobileOrdinaryMapEntry entry;
                try
                {
                    entry=PracticeTarget(peer,PlayableSkillRegistry.Row(root.NextStage==0?rootSkill:PlayableSkillRegistry.Child(rootSkill),1).UseRange/32d,root.Target.TargetUid);
                    if(!ReferenceEquals(entry.CreationIdentity,context.Creation)||!PracticeNear(MetricWire(scope.Registry.CaptureMetric(scope.Runtime!).State.Position),context.Position,0.01))
                        throw new InvalidOperationException("mobile_practice_target_or_caster_changed");
                }
                catch(InvalidOperationException)
                {CommitMobilePractice(peer,next=>_store.StageMobilePracticeCancel(next,id,checked((int)lease.CharacterGeneration),Now),requireIdle:false);_mobilePracticeCasts.Remove(id);PracticeChanged(peer);continue;}
                if(rootSkill==46&&MobileFuhuTimingFor(peer))ValidateMobileFuhuTiming(peer,context,root);
                var snap=entry.Creature.Capture();var proof=entry.Creature.PrepareCombatHealth(snap.CreationIdentity,snap.Revision);
                var impact=CommitMobilePractice(peer,next=>_store.StageMobilePracticeImpact(next,id,checked((int)lease.CharacterGeneration),root.Sequence,Now,PracticeStamp(proof)),()=>entry.Creature.ValidateCombatHealth(proof));
                try{entry.Creature.ApplyCombatDamage(proof,impact.Damage);}
                catch{EnterMobileGlobalRecovery();throw;}
                if(rootSkill==46&&MobileFuhuTimingFor(peer))PublishMobileFuhuTiming(peer,context,root);
                // Original176 is the hurt presentation. Only the source85 sampler owns held HP; source171 owns death.
                var hurt=new MobileUnitHurt(snap.Guid,scope.Hero,impact.Trace.Outcome=="hit"?2:1,impact.Damage,impact.HpAfter,checked((uint)(rootSkill==35?11069:rootSkill==36?11070:11046)));
                SendMobile(peer,MobileWorldCodec.EncodeUnitHurt(hurt));
                if(rootSkill is 35 or 36 or 46)PublishMobileRemoteCombatImpact(peer,context,impact,hurt);
                QueueMobileRetaliation(peer,entry,_store.State.MobileMetricRecords[id].PracticeSkill!.Casts.Last());
                PracticeChanged(peer);
                if(_store.State.MobileMetricRecords[id].PracticeSkill!.Casts.Last().Status!="pending")_mobilePracticeCasts.Remove(id);
            }
            catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException)
            {
                if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired){EnterMobileGlobalRecovery();return;}
                // A stage that cannot be proved must never fall through into damage publication.
                try{CommitMobilePractice(peer,next=>_store.StageMobilePracticeCancel(next,id,checked((int)lease.CharacterGeneration),Now),requireIdle:false);_mobilePracticeCasts.Remove(id);PracticeChanged(peer);}
                catch{EnterMobileGlobalRecovery();return;}
            }
        }
    }
}
