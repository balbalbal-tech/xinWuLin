using System.Security.Cryptography;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed record MobileRetaliationContext(object Scope,MobilePlayerSenderLease Lease,
        object AttackerCreation,uint AttackerUid,long CastSequence,int ImpactIndex,long ScheduledFrame,MobileChaseCapture? Chase=null);
    private readonly Dictionary<uint,MobileRetaliationContext> _mobileRetaliations=[];
    private long _mobileRetaliationFrame;
    private void PublishMobileRetaliationHealth(Peer peer,MobileSelection scope,int hp,int maxHp)
    {
        SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(85,scope.Hero,ObjectPropertyType.Hero,
            [new(3,checked((ulong)hp)),new(4,checked((ulong)maxHp))])));
    }
    private void QueueMobileRetaliation(Peer peer,MobileOrdinaryMapEntry attacker,MobilePracticeRootReceipt root,int? actualImpactIndex=null)
    {
        var impacts=MobilePracticeSkillPolicy.DamageImpacts(root);
        int index=actualImpactIndex??(impacts.Count-1);
        if(!MobileCombatRetaliationEnabled||!peer.CombatRetaliationAccepted||peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
            index<0||index>=impacts.Count||impacts[index].Damage<=0||impacts.Take(index).Any(i=>i.Damage>0)||
            _mobileRetaliations.TryGetValue(scope.Character,out var queued)&&queued.CastSequence==root.Sequence||
            _store.State.MobileMetricRecords[scope.Character].Retaliations is {} saved&&(MobileCombatChaseEnabled?saved.Count>0&&saved[^1].CastSequence>=root.Sequence:saved.Any(r=>r.CastSequence==root.Sequence)))return;
        var actual=attacker.Creature.Capture();
        if(!actual.Live||actual.IsDead||actual.ResourceState.Hp<=0||impacts[index].TargetBefore.TargetUid!=actual.Guid.Uid||impacts[index].TargetBefore.CreationGeneration!=PracticeCreation(actual.CreationIdentity))return;
        var context=new MobileRetaliationContext(scope,lease,attacker.CreationIdentity,actual.Guid.Uid,root.Sequence,index,_mobileRetaliationFrame);
        if(MobileCombatChaseEnabled)
        {
            if(root.Sequence<=_mobileRetaliationObservedThrough.GetValueOrDefault(scope.Character))return;
            _mobileRetaliationObservedThrough[scope.Character]=root.Sequence;
            // One pending cause per actor, including other NPCs. No replacement,
            // no backfill of causes rejected while an earlier chase is pending.
            if(_mobileRetaliations.ContainsKey(scope.Character))return;
            if(MobileCombatChaseTarget(actual.Guid.Uid)){TryCaptureMobileCombatChase(peer,attacker,context);return;}
        }
        _mobileRetaliations[scope.Character]=context;
    }
    private void CompleteMobileRetaliations()
    {
        _mobileRetaliationFrame=checked(_mobileRetaliationFrame+1);
        if(!MobileCombatRetaliationEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        foreach(var (id,context) in _mobileRetaliations.ToArray())
        {
            if(context.ScheduledFrame>=_mobileRetaliationFrame)continue;
            if(context.Chase is not null&&!AdvanceMobileCombatChase(id,context))
            {if(_unpublishedRecoveryRequired)return;continue;}
            ReleaseMobileRetaliation(id,context);
            if(!_peers.TryGetValue(context.Lease.PeerId,out var peer)||!ReferenceEquals(peer,context.Lease.Peer)||peer.IsClosing||!peer.CombatRetaliationAccepted||
                peer.MobileWorld is not {Ready:true,Runtime:{} runtime,PlayerConnection:{} lease} scope||
                !ReferenceEquals(scope,context.Scope)||!ReferenceEquals(lease,context.Lease)||MobilePracticeAdmission(peer,false) is not null)continue;
            try
            {
                var attacker=_mobileOrdinaryMaps?.FindSource(context.AttackerUid);
                if(attacker is null||!ReferenceEquals(attacker.CreationIdentity,context.AttackerCreation)||
                    !scope.OrdinaryEntries.Contains(attacker)||attacker.Instance!=scope.Instance||
                    !scope.Knows(context.AttackerUid,context.AttackerCreation))continue;
                var snap=attacker.Creature.Capture();
                var metric=scope.Registry.CaptureMetric(runtime);
                if(!snap.Live||snap.IsDead||snap.ResourceState.Hp<=0||
                    !PracticeNear(MetricWire(metric.State.Position),snap.Position,MobileNpc701PracticeSource.RangeMetres))continue;
                var ledger=_store.State.MobileMetricRecords[id].Retaliations;
                if(MobileCombatChaseEnabled?ledger is {Count:>0}&&ledger[^1].CastSequence>=context.CastSequence:ledger?.Any(r=>r.CastSequence==context.CastSequence)==true)continue;
                uint seed=ledger is {Count:>0}?ledger[^1].Trace.NextSeed:BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));
                var trace=MobileNpc701PracticeSource.Resolve(metric.Resources.Hp,seed);
                bool lethalDomain=MobileCombatReviveEnabled&&peer.CombatReviveAccepted;
                int hpBefore=metric.Resources.Hp,maxHp=metric.Resources.MaxHp;
                int damage=Math.Min(trace.RawDamage,hpBefore-(lethalDomain?0:1)),after=hpBefore-damage;
                Action validateHealth,applyHealth;
                if(after==0)
                {
                    var deathHealth=scope.Registry.PrepareMetricDeath(runtime,metric.RootRevision,hpBefore,maxHp);
                    validateHealth=()=>scope.Registry.ValidateMetricLife(deathHealth);
                    applyHealth=()=>scope.Registry.ApplyMetricLife(deathHealth);
                }
                else
                {
                    var health=scope.Registry.PrepareMetricHealth(runtime,metric.RootRevision,hpBefore,maxHp,after);
                    validateHealth=()=>scope.Registry.ValidateMetricHealth(health);
                    applyHealth=()=>scope.Registry.ApplyMetricHealth(health);
                }
                var npcProof=attacker.Creature.PrepareCombatHealth(snap.CreationIdentity,snap.Revision);
                void Validate()
                {validateHealth();attacker.Creature.ValidateCombatHealth(npcProof);}
                long now=Now;
                var receipt=CommitMobilePractice(peer,next=>
                {
                    if(after>0)_store.StageMobilePracticeHealth(next,id,checked((int)lease.CharacterGeneration),now,hpBefore,maxHp,after);
                    var proposed=next.MobileMetricRecords[id];
                    var prior=proposed.Retaliations??[];
                    if(MobileCombatChaseEnabled&&prior.Count>0&&prior[^1].CastSequence>=context.CastSequence)throw new InvalidOperationException("mobile_retaliation_cast_order");
                    var item=new MobileRetaliationReceipt(prior.Count+1,context.CastSequence,context.ImpactIndex,now,
                        MobileNpc701PracticeSource.SourceSha256,MobileNpc701PracticeSource.ProfileSha256,
                        PracticeStamp(npcProof),hpBefore,after,damage,seed,trace){LethalPractice=lethalDomain};
                    next.MobileMetricRecords[id]=proposed with{Retaliations=prior.Append(item).ToList()};
                    if(after==0)_store.StageMobilePlayerDeath(next,id,checked((int)lease.CharacterGeneration),now,item.Sequence);
                    return item;
                },Validate,requireIdle:false);
                try{applyHealth();}
                catch{EnterMobileGlobalRecovery();throw;}
                // Original176 has no epoch or verified mobile701 prototype. The
                // NEW spell0 feedback follows durable exact-owner publication.
                SendMobile(peer,MobileWorldCodec.EncodeUnitHurt(new(scope.Hero,snap.Guid,trace.Outcome=="hit"?2:1,receipt.AppliedDamage,receipt.HpAfter,0)));
                PublishMobileRetaliationHealth(peer,scope,receipt.HpAfter,maxHp);
                if(after==0)PublishMobilePlayerDeath(peer,snap.Guid);
            }
            catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException)
            {
                if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired){EnterMobileGlobalRecovery();return;}
                if(!peer.IsClosing)SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement("练习反击未执行："+error.Message));
            }
        }
    }
}
