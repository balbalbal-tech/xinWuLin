using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // NEW selected-target-only integration. A source visit advances one branch;
    // wall time can publish195/close an already-retired root but never hit/activate.
    private void TickMobileBasicAttack(bool sourceVisit)
    {
        if(!MobileCombatBasicAttackEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        foreach(var peer in _peers.Values.ToArray())
        {
            if(peer.IsClosing||!MobileBasicFor(peer)||peer.Character is not uint id||peer.MobileWorld is not {Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease} scope||
                !_store.State.MobileMetricRecords.TryGetValue(id,out var metric)||metric.BasicAttack?.Casts.LastOrDefault() is not {Status:"pending"} root)continue;
            int generation=checked((int)lease.CharacterGeneration);
            try
            {
                if(!_mobileBasicCasts.TryGetValue(id,out var held)){CancelMobileBasic(peer,root,"reload");continue;}
                var context=held.Owner;
                if(!ReferenceEquals(context.Scope,scope)||!ReferenceEquals(context.Lease,lease)||context.Sequence!=root.Sequence)
                {CancelMobileBasic(peer,root,"scope");continue;}
                if(MobilePlayerIsDead(peer)){CancelMobileBasic(peer,root,"dead");continue;}
                if(MobileEquipmentExchangePolicy.CurrentWeapon(_store.State,id) is not null){CancelMobileBasic(peer,root,"equipment");continue;}
                if(context.MovementSerial!=_mobilePracticeMovement.GetValueOrDefault(peer.Id)||
                    !PracticeNear(MetricWire(scope.Registry.CaptureMetric(runtime).State.Position),context.Position,.01))
                {CancelMobileBasic(peer,root,"movement");continue;}
                if(MobileBasicAdmission(peer,true) is not null){CancelMobileBasic(peer,root,"source_unavailable");continue;}
                var entry=_mobileOrdinaryMaps?.FindSource(root.Target.TargetUid);
                if(entry is null||!ReferenceEquals(entry.CreationIdentity,context.Creation)||!scope.OrdinaryEntries.Contains(entry)||!scope.Knows(root.Target.TargetUid,context.Creation))
                {CancelMobileBasic(peer,root,"target_retired");continue;}
                // Preserve already-confirmed same-creation corpse animation.
                // Source-frame damage can precede this wall-time presentation.
                if(!held.CastPublished&&Now>=checked(root.AcceptedMs+667))
                {
                    SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,held.Stage with{AnimationTime=400}));
                    _mobileBasicCasts[id]=held=held with{CastPublished=true};
                }
                if(root.RetiredFrame is not null&&Now>=root.OccupiedUntilMs)
                {
                    if(!held.CastPublished)throw new InvalidOperationException("basic_normal_terminal_before195");
                    CommitMobileBasic(peer,next=>_store.StageMobileBasicFinish(next,id,generation,root.Sequence,Now));
                    _mobileBasicCasts.Remove(id);PracticeChanged(peer);continue;
                }
                if(!sourceVisit||root.RetiredFrame is not null)continue;
                long frame=_mobileCore!.Frame;
                var action=BasicAttackMissileSource.InspectTick(root.DispatchFrame,frame,root.ActivatedFrame,root.Impact?.Frame);
                if(action==BasicAttackMissileSource.TickAction.Wait)continue;
                if(action==BasicAttackMissileSource.TickAction.Activate)
                {CommitMobileBasic(peer,next=>_store.StageMobileBasicActivate(next,id,generation,root.Sequence,Now,frame));PracticeChanged(peer);continue;}
                if(action==BasicAttackMissileSource.TickAction.Retire)
                {CommitMobileBasic(peer,next=>_store.StageMobileBasicRetire(next,id,generation,root.Sequence,Now,frame));PracticeChanged(peer);continue;}
                var proof=PrepareMobileBasicTarget(peer,root.Target.TargetUid,false);
                if(!ReferenceEquals(proof.Entry.CreationIdentity,context.Creation))throw new InvalidOperationException("basic_source_creation_changed");
                // Immutable source-cell origin. Leaving it produces no damage/RNG;
                // later accepted visits may observe return, otherwise life11 ends.
                if(proof.Point.Region!=root.Origin.Region||(proof.Point.NativeX>>5)!=(root.Origin.NativeX>>5)||(proof.Point.NativeY>>5)!=(root.Origin.NativeY>>5))continue;
                var committed=CommitMobileBasic(peer,next=>_store.StageMobileBasicImpact(next,id,generation,root.Sequence,Now,frame,PracticeStamp(proof.Health),proof.Point),proof.Validate);
                try
                {
                    proof.Validate();var impact=committed.Impact!;int damage=impact.Trace.Damage?.Damage??0;
                    int hpAfter=impact.Trace.Damage?.HpAfter??impact.TargetBefore.Hp;
                    if(proof.Health.Hp-damage!=hpAfter)throw new InvalidOperationException("basic_health_equation");
                    entry.Creature.ApplyCombatDamage(proof.Health,damage);
                    var snap=entry.Creature.Capture();if(!snap.Live||!ReferenceEquals(snap.CreationIdentity,context.Creation)||snap.ResourceState.Hp!=hpAfter)throw new InvalidOperationException("basic_applied_health_mismatch");
                    var item=new OrdinaryCombatMissileImpact(held.MissileIdentity,frame,1,root.Target.TargetUid,root.Target.CreationGeneration,damage,hpAfter,impact.Trace.Outcome=="hit"?2:1);
                    var view=MobilePracticeView(peer);
                    if(view.BasicAttack?.PendingCastId!=root.OperationId)throw new InvalidOperationException("basic_authorization_must_be_pending");
                    Send(peer,OrdinaryCombatOp.Changed,view with{MissileImpacts=new(context.Serial,context.Instance,view.Generation,view.MovementSession,11001,[item])});
                    SendMobile(peer,MobileWorldCodec.EncodeUnitHurt(new(snap.Guid,scope.Hero,item.AttackResult,damage,hpAfter,11001)));
                }
                catch{EnterMobileGlobalRecovery();throw;}
            }
            catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException)
            {
                if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired){EnterMobileGlobalRecovery();return;}
                try{CancelMobileBasic(peer,root,"source_unavailable");}
                catch{EnterMobileGlobalRecovery();return;}
            }
        }
        if(!sourceVisit)PublishMobileBasicAvailability();
    }
}
