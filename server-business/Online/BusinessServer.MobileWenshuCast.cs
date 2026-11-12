using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private long _mobileWenshuAllocationGeneration;
    private MobileWenshuAllocation[] AllocateMobileWenshu(int stage,int rootSkill)
    {
        return Enumerable.Range(0,MobilePracticeMissileSource.MissileCount(rootSkill,stage)).Select(i=>
        {
            var original=MobilePracticeMissileSource.Allocation(rootSkill,stage,i);
            return new MobileWenshuAllocation(new(stage,i,checked(++_mobileWenshuAllocationGeneration)),original.Prototype,original.DelayFrames,original.LifeFrames);
        }).ToArray();
    }
    private static MobileWenshuOrigin WenshuOrigin(MobileWenshuWorldProof proof)=>new(8,
        proof.World.LocateNativePoint(proof.OriginNativeX,proof.OriginNativeY)!.RegionArrayIndex,
        proof.OriginNativeX,proof.OriginNativeY);
    private void AcceptMobileWenshuCast(Peer peer,MobileSpellCastRequest request,MobileOrdinaryMapEntry aim,
        string operation,Vector3f position,Vector3f direction,int rootSkill,ref bool rootCommitted)
    {
        if(!MobileMissileCapability(peer,rootSkill))throw new InvalidOperationException("mobile_wenshu_disabled");
        var scope=peer.MobileWorld!;var lease=scope.PlayerConnection!;uint id=scope.Character;
        var chain=rootSkill==41?RequireMobileDaxumiWindow(peer):null;
        var proof=PrepareMobileWenshuWorld(peer,request.Target.Uid,0,rootSkill);
        if(!proof.Health.TryGetValue(request.Target.Uid,out var aimed))throw new InvalidOperationException("mobile_wenshu_aim_not_eligible");
        var origin=WenshuOrigin(proof);var allocations=AllocateMobileWenshu(0,rootSkill);long now=Now,frame=_mobileCore!.Frame;
        var root=CommitMobilePractice(peer,next=>
        {
            var staged=_store.StageMobilePracticeRoot(next,id,checked((int)lease.CharacterGeneration),operation,now,PracticeStamp(aimed),rootSkill,chain?.SourceSequence);
            return _store.StageMobileWenshuDispatch(next,id,checked((int)lease.CharacterGeneration),staged.Sequence,now,frame,0,origin,allocations,PracticeStamp(aimed));
        },()=>
        {
            ValidateMobileWenshuWorld(peer,proof);
            if(chain is not null)ValidateMobileDaxumiWindow(peer,chain);
        });
        // Publish the commit fact before any later window/publication work can
        // fail. The outer catch must never label this accepted SN as rejected.
        rootCommitted=true;
        // Consume only after a successful durable wholecommit. Rejections leave
        // the bounded window intact; later cancellation never refunds it.
        if(chain is not null)_mobileDaxumiWindows.Remove(peer.Id);
        ulong instance=((ulong)id<<32)|checked((uint)root.Sequence);
        _mobilePracticeCasts[id]=new(scope,aim.CreationIdentity,lease,root.Sequence,request.SpellSerial,instance,position,_mobilePracticeMovement.GetValueOrDefault(peer.Id));
        SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
        // NEW zero castbar duration; the original animation clip is driven once
        // by this real root195. Missile source frames never become fake195s.
        SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,new(scope.Hero,position,direction,instance,MobileMissileDisplay(rootSkill),1,request.Target,request.TargetPosition,request.SpellSerial,0,0,0,1)));
        PracticeChanged(peer);
    }
    private void CancelMobileWenshu(Peer peer,uint id,int generation)
    {
        CommitMobilePractice(peer,next=>_store.StageMobilePracticeCancel(next,id,generation,Now),requireIdle:false);
        _mobilePracticeCasts.Remove(id);PracticeChanged(peer);
    }
    // NEW integration phase: after accepted source Breathe, every map visit,
    // transfers and previously scheduled counterattacks. No wall-clock catchup.
    private void CompleteMobileWenshu()
    {
        if(!MobileCombatPracticeEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        ExpireMobileDaxumiWindows();
        long frame=_mobileCore!.Frame;
        foreach(var peer in _peers.Values.ToArray())
        {
            if(peer.IsClosing||peer.Character is not uint id||peer.MobileWorld is not {Ready:true,Runtime:{} runtime,PlayerConnection:{} lease} scope||
                !_store.State.MobileMetricRecords.TryGetValue(id,out var metric)||metric.PracticeSkill?.Casts.LastOrDefault() is not {Status:"pending"} root||
                !MobilePracticeMissileSource.IsMissileRoot(MobilePracticeSkillPolicy.RootSkill(root)))continue;
            int rootSkill=MobilePracticeSkillPolicy.RootSkill(root);
            int generation=checked((int)lease.CharacterGeneration);
            try
            {
                if(!MobileMissileCapability(peer,rootSkill)||!_mobilePracticeCasts.TryGetValue(id,out var context)||
                    !ReferenceEquals(context.Scope,scope)||!ReferenceEquals(context.Lease,lease)||context.Sequence!=root.Sequence||
                    context.MovementSerial!=_mobilePracticeMovement.GetValueOrDefault(peer.Id)||
                    !PracticeNear(MetricWire(scope.Registry.CaptureMetric(runtime).State.Position),context.Position,0.01))
                {CancelMobileWenshu(peer,id,generation);continue;}
                if(MobilePracticeAdmission(peer,true) is {} denial)throw new InvalidOperationException(denial);
                var events=root.MissileLedger?.Events??throw new InvalidOperationException("mobile_wenshu_ledger_missing");
                var rootDispatch=events.Single(e=>e.Kind=="dispatch"&&e.StageOrdinal==0);
                if(MobilePracticeMissileSource.StageCount(rootSkill)>1&&!events.Any(e=>e.Kind=="dispatch"&&e.StageOrdinal==1)&&frame>=checked(rootDispatch.Frame+MobilePracticeMissileSource.NextWait(rootSkill)))
                {
                    var aim=_mobileOrdinaryMaps?.FindSource(root.Target.TargetUid);
                    if(aim is null||!ReferenceEquals(aim.CreationIdentity,context.Creation))throw new InvalidOperationException("mobile_wenshu_aim_retired");
                    if(!scope.OrdinaryEntries.Contains(aim)||!scope.Knows(root.Target.TargetUid,aim.CreationIdentity))throw new InvalidOperationException("mobile_wenshu_aim_unknown");
                    // ReferenceFrame1 still resolves the same actual creation's
                    // position after death. A corpse is an aim origin, never an
                    // eligible collision/health target.
                    var aimPoint=aim.Creature.InspectProjectedState().SourcePoint;
                    var proof=PrepareMobileWenshuWorldAt(peer,aimPoint.ClassifiedNativeX,aimPoint.ClassifiedNativeY,1,rootSkill);
                    var origin=WenshuOrigin(proof);
                    // ReferenceFrame1 resolves this same actual target creation anew
                    // for the next source stage (184 or182). Earlier stationary missiles keep their own origin.
                    var aimSnapshot=aim.Creature.Capture();
                    var aimStamp=new MobilePracticeTargetStamp(_mobilePracticeWorldEpoch,root.Target.TargetUid,PracticeCreation(aim.CreationIdentity),
                        aimSnapshot.Revision,checked((int)aimSnapshot.ResourceState.Hp),144,9);
                    var allocations=AllocateMobileWenshu(1,rootSkill);
                    root=CommitMobilePractice(peer,next=>_store.StageMobileWenshuDispatch(next,id,generation,root.Sequence,Now,frame,1,origin,allocations,aimStamp),()=>ValidateMobileWenshuWorld(peer,proof));
                    PracticeChanged(peer);
                }
                // Snapshot the dispatch order. Every missile makes at most one
                // source state transition in this accepted visit.
                var dispatched=root.MissileLedger!.Events.Where(e=>e.Kind=="dispatch").ToArray();
                foreach(var dispatch in dispatched)
                foreach(var allocation in dispatch.Allocations!)
                {
                    root=_store.State.MobileMetricRecords[id].PracticeSkill!.Casts.Last();
                    if(root.Status!="pending")break;
                    var history=root.MissileLedger!.Events;
                    if(history.Any(e=>e.Kind=="retire"&&e.Missile==allocation.Key))continue;
                    long? activated=history.FirstOrDefault(e=>e.Kind=="activate"&&e.Missile==allocation.Key)?.Frame;
                    long? collided=history.FirstOrDefault(e=>e.Kind=="collision"&&e.Missile==allocation.Key&&
                        e.DirectCells is not null&&MobileWenshuCollision.Resolve(e.DirectCells,e.SelectionSeedBefore!.Value,true,rootSkill).Selections.Count>0)?.Frame;
                    var action=MobilePracticeMissileSource.InspectTick(rootSkill,allocation.Key.StageOrdinal,allocation.Key.MissileOrdinal,dispatch.Frame,frame,activated,collided);
                    if(action==MobileWenshuCollision.TickAction.Wait)continue;
                    if(action==MobileWenshuCollision.TickAction.Activate)
                    {
                        CommitMobilePractice(peer,next=>_store.StageMobileWenshuActivate(next,id,generation,root.Sequence,Now,frame,allocation.Key));
                        PracticeChanged(peer);continue;
                    }
                    if(action==MobileWenshuCollision.TickAction.Retire)
                    {
                        var retired=CommitMobilePractice(peer,next=>_store.StageMobileWenshuRetire(next,id,generation,root.Sequence,Now,frame,allocation.Key,collided.HasValue?"collision":"expired"));
                        if(rootSkill==38&&retired.Status=="resolved")OpenMobileDaxumiWindow(peer,context,retired);
                        PracticeChanged(peer);continue;
                    }
                    var origin=dispatch.Origin!;
                    var world=PrepareMobileWenshuWorldAt(peer,origin.NativeX,origin.NativeY,allocation.Key.StageOrdinal,rootSkill);
                    var owner=_store.State.MobileMetricRecords[id].PracticeSkill!;
                    var direct=MobileWenshuCollision.Resolve(world.Cells,MobilePracticeMissileSource.Selection(owner,rootSkill),true,rootSkill);
                    IReadOnlyList<MobileWenshuCell> area=direct.Selections.Count==0?Array.Empty<MobileWenshuCell>():world.Cells;
                    int priorImpacts=MobilePracticeSkillPolicy.DamageImpacts(root).Count;
                    var committed=CommitMobilePractice(peer,next=>_store.StageMobileWenshuCollision(next,id,generation,root.Sequence,Now,frame,allocation.Key,world.Cells,area),()=>ValidateMobileWenshuWorld(peer,world));
                    var collision=committed.MissileLedger!.Events.Last();
                    var impacts=collision.Cells!.Select(c=>c.Impact).ToArray();
                    try
                    {
                        ValidateMobileWenshuWorld(peer,world);
                        foreach(var group in impacts.GroupBy(i=>i.TargetBefore.TargetUid))
                        {
                            if(!world.Health.TryGetValue(group.Key,out var hp))throw new InvalidOperationException("mobile_wenshu_unprepared_impact");
                            int damage=checked(group.Sum(i=>i.Damage));
                            if(hp.Hp-damage!=group.Last().HpAfter)throw new InvalidOperationException("mobile_wenshu_aggregate_hp_mismatch");
                            var entry=_mobileOrdinaryMaps!.FindSource(group.Key)!;
                            entry.Creature.ApplyCombatDamage(hp,damage);
                        }
                        PublishMobileWenshuImpacts(peer,context,allocation.Key,frame,priorImpacts,impacts,rootSkill);
                        for(int i=0;i<impacts.Length;i++)
                        {
                            var entry=_mobileOrdinaryMaps!.FindSource(impacts[i].TargetBefore.TargetUid)!;
                            QueueMobileRetaliation(peer,entry,committed,priorImpacts+i);
                        }
                    }
                    catch{EnterMobileGlobalRecovery();throw;}
                    PracticeChanged(peer);
                }
                if(_store.State.MobileMetricRecords[id].PracticeSkill!.Casts.Last().Status!="pending")_mobilePracticeCasts.Remove(id);
            }
            catch(Exception error) when(error is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException)
            {
                if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired){EnterMobileGlobalRecovery();return;}
                try{CancelMobileWenshu(peer,id,generation);}
                catch{EnterMobileGlobalRecovery();return;}
            }
        }
    }
}
