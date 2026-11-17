using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool TumoHeldTargetCurrent(MobileSelection scope,TumoCast cast,bool allowOwnDeadImpact)
    {
        if(RegisteredTargetsEnabled&&cast.Receipt.RegisteredTarget!=RegisteredReference(cast.Target))return false;
        if(!allowOwnDeadImpact)return KnownTumoTarget(scope,cast.Target.Subject.SourceNpcId) is{} target&&ReferenceEquals(target,cast.Target)&&ReferenceEquals(target.CreationIdentity,cast.TargetCreation);
        // A committed lethal hit may finish its own held root. Never look up a
        // replacement by UID and attach the old root to that new creation.
        var entry=cast.Target;var current=entry.Creature.Capture();
        return scope.Map.MobileMapId==8&&ReferenceEquals(_mobileOrdinaryMaps?.Find(8,entry.Subject.SourceNpcId),entry)&&
            scope.OrdinaryEntries.Contains(entry)&&scope.Knows(entry.Subject.SourceNpcId,cast.TargetCreation)&&entry.Instance==scope.Instance&&
            ReferenceEquals(entry.PlayerRegistry,scope.Registry)&&ReferenceEquals(entry.CreationIdentity,cast.TargetCreation)&&
            current.Live&&ReferenceEquals(current.CreationIdentity,cast.TargetCreation);
    }
    private bool TumoHeldImpactTargetCurrent(MobileSelection scope,TumoCast cast)=>
        TumoHeldTargetCurrent(scope,cast,false)&&MobileRootSkillImpactPolicy.CanDispatch(
            MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(cast.Definition),
            MetricWire(scope.Registry.CaptureMetric(scope.Runtime!).State.Position),cast.Target.Creature.Capture().Position);

    private bool MobileBladeRootReplacementBlocked(MobileOrdinaryMapEntry entry,long generation)=>MobileBladeRootCombatEnabled&&
        TumoTargetAllowed(entry.Subject.SourceNpcId)&&_store.State.MobileTumoCasts!.Values.Any(ledger=>ledger.Casts.LastOrDefault() is{Status:"pending"} root&&
            RootAcceptedTargetUid(root)==entry.Subject.SourceNpcId&&root.TargetSessionEpoch==_mobilePracticeWorldEpoch&&root.TargetCreation==generation);

    private void CommitAndPublishBladeRootImpact(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast root,int ordinal=1,MobileWenshuOrigin? ordinaryPoint=null,long? ordinaryCoreFrame=null)
    {
        bool lieyang=MobileAggregatedQiRecoveryContract.IsLieyangFamily(cast.Definition.DefinitionId);
        bool jingang=MobileAggregatedQiRecoveryContract.IsJingang(cast.Definition.DefinitionId);
        bool triple=MobilePlayerRootBatch2Contract.IsWuyingThree(cast.Definition.DefinitionId);
        if(!MobileBladeRootCombatEnabled||!BladeRootPeerAccepted(peer)||(!cast.CastSent&&!MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(cast.Definition))||!MobileBladeRootCombatContract.MatchesImpactOrdinal(cast.Definition,ordinal)||
            (jingang?!JingangDue(scope,cast,root):lieyang?!LieyangDue(peer,scope,cast,root,ordinal):triple?root.WuyingThree is null||ordinal!=root.WuyingThree.Impacts.Count+1||MobileWuyingThreePolicy.Complete(root.WuyingThree):
                ordinal==1?root.RootImpact is not null:root.RootImpact is null||root.FollowupImpact is not null||root.FollowupSkipReason is not null||
                root.FollowupDueAcceptedCoreFrame is not{} due||_mobileAcceptedFrames<due)||
            RootAcceptedTargetUid(root)!=cast.Target.Subject.SourceNpcId||root.TargetSessionEpoch!=_mobilePracticeWorldEpoch||root.TargetCreation!=PracticeCreation(cast.TargetCreation)||
            !TumoHeldTargetCurrent(scope,cast,false)||!TumoIdle(scope))
            throw new InvalidOperationException("blade_root_impact_admission");
        var entry=cast.Target;var snap=entry.Creature.Capture();
        var knockbackCaster=MobileWuchangKnockbackEnabled&&cast.Definition.SourceSkillId==28&&ordinal==2?scope.Registry.CaptureMetric(scope.Runtime!).State.Position:(MetricPoint?)null;
        var proof=entry.Creature.PrepareCombatHealth(cast.TargetCreation,snap.Revision);
        if(RootHealth(proof)!=MobileBladeRootCombatPolicy.HealthPolicy(_store.State)||
            root.TargetHealth!=(MobileBladeRootEnduranceEnabled?RootHealth(proof):null))
            throw new InvalidOperationException("blade_root_impact_health_policy");
        void ValidateDaxumiDefense()
        {
            if(!SourceTargetDefense.IsPrimarySource(root.SourceSkillId))return;
            if(root.TargetDefense is not{} defense)throw new InvalidOperationException("daxumi_target_defense_missing");
            entry.Creature.ValidateDaxumiTargetDefense(proof,defense,_mobilePracticeWorldEpoch,
                PracticeCreation(cast.TargetCreation),false);
        }
        ValidateDaxumiDefense();
        var weaponOwner=_store.State.MobileTumoWeapons![scope.Character];
        New_CanonicalCreatureState.LieyangSlowHealthLease? slowProof=null;
        void Validate()
        {
            if(slowProof is not null)entry.Creature.ValidateLieyangSlowHealth(slowProof);
            if(lieyang&&!LieyangDue(peer,scope,cast,root,ordinal))throw new InvalidOperationException("lieyang_stale_schedule");
            if(jingang&&!JingangDue(scope,cast,root))throw new InvalidOperationException("jingang_stale_cleanup_schedule");
            entry.Creature.ValidateCombatHealth(proof);
            ValidateDaxumiDefense();
            var weapon=MobileTumoEquipmentPolicy.View(_store.State,scope.Character);
            if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,cast.Lease)||
                !_mobileTumoSessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope)||!ReferenceEquals(session.Cast,cast)||
                session.MovementSerial!=cast.MovementSerial||!TumoHeldTargetCurrent(scope,cast,false)||!TumoIdle(scope)||
                !ReferenceEquals(_store.State.MobileTumoWeapons![scope.Character],weaponOwner)||
                (MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(cast.Definition)?
                    !RootOrdinaryEquipment(scope,cast.Definition)||ordinaryPoint is null||RootBasicTargetPoint(scope,entry)!=ordinaryPoint||ordinaryCoreFrame!=_mobileCore!.Frame:
                    !weapon.Approved||!MobileLuohanRootContract.MatchesEquipment(cast.Definition,weapon)||weapon.WireGuid!=root.WeaponGuid||weapon.Serial!=root.WeaponSerial||
                    !MobileRootSkillImpactPolicy.CanDispatch(false,MetricWire(scope.Registry.CaptureMetric(scope.Runtime!).State.Position),snap.Position)))
                throw new InvalidOperationException("blade_root_impact_stale_owner");
        }
        // LastFrame is this exact NPC's most recently completed source frame,
        // not a fabricated conversion of the NEW millisecond action schedule.
        uint frame=checked((uint)entry.Creature.InspectRuntime().LastFrame);
        // This counter advances only in MobileRegionCoreStage.MainLoop after
        // accepted Core admission; repeated/rejected polls cannot pay the delay.
        long acceptedCoreFrame=_mobileAcceptedFrames;
        uint? targetUid=MobileBladeRootFieldEnabled||MobileBladeRootEnduranceEnabled?entry.Subject.SourceNpcId:null;
        long tripleElapsed=triple&&ordinal>1?WuyingElapsed(cast):0;
        long lieyangElapsed=lieyang?LieyangElapsed(cast):0;
        long jingangElapsed=jingang?JingangElapsed(cast):0;
        var result=CommitTumo(peer,next=>
        {
            var impact=jingang?
            MobileBladeRootCombatPolicy.StageJingangCleanupImpact(next,scope.Character,checked((int)cast.Lease.CharacterGeneration),
                root.Sequence,Now,frame,_mobilePracticeWorldEpoch,PracticeCreation(cast.TargetCreation),proof.Revision,checked((int)proof.Hp),targetUid,jingangElapsed):lieyang?
            MobileBladeRootCombatPolicy.StageLieyangImpact(next,scope.Character,checked((int)cast.Lease.CharacterGeneration),
                root.Sequence,Now,frame,_mobilePracticeWorldEpoch,PracticeCreation(cast.TargetCreation),proof.Revision,checked((int)proof.Hp),targetUid,ordinal,lieyangElapsed):triple?
            MobileBladeRootCombatPolicy.StageWuyingThreeImpact(next,scope.Character,checked((int)cast.Lease.CharacterGeneration),
                root.Sequence,Now,frame,_mobilePracticeWorldEpoch,PracticeCreation(cast.TargetCreation),proof.Revision,checked((int)proof.Hp),targetUid,ordinal,tripleElapsed):ordinal==1?
            MobileBladeRootCombatPolicy.StageImpact(next,scope.Character,
                checked((int)cast.Lease.CharacterGeneration),root.Sequence,Now,frame,_mobilePracticeWorldEpoch,
                PracticeCreation(cast.TargetCreation),proof.Revision,checked((int)proof.Hp),targetUid,acceptedCoreFrame,ordinaryPoint,ordinaryCoreFrame):
            MobileBladeRootCombatPolicy.StageFollowupImpact(next,scope.Character,
                checked((int)cast.Lease.CharacterGeneration),root.Sequence,Now,frame,_mobilePracticeWorldEpoch,
                PracticeCreation(cast.TargetCreation),proof.Revision,checked((int)proof.Hp),targetUid,acceptedCoreFrame);
            if(knockbackCaster is MetricPoint caster)MobileWuchangKnockbackStorePolicy.StageFinal(next,scope.Character,root.Sequence,new(snap.Position.X,snap.Position.Z),caster,snap.Move.IsMoving,Now,checked(proof.Revision+(impact.Trace.Damage>0?1:0)));
            slowProof=StageOrdinaryLieyangSlow(next,scope.Character,entry,proof,impact,ordinal);
            return impact;
        },Validate);
        try
        {
            if(RegisteredTargetsEnabled)RegisteredTargetObservationForTest?.Invoke("before-impact",scope.Character,entry.Subject.SourceNpcId);
            long hp=entry.Creature.ApplyCombatDamage(proof,result.Trace.Damage);
            if(hp!=result.Trace.HpAfter)throw new InvalidOperationException("blade_root_health_publication_mismatch");
            if(RegisteredTargetsEnabled)RegisteredTargetObservationForTest?.Invoke("after-impact",scope.Character,entry.Subject.SourceNpcId);
            CompleteOrdinaryLieyangSlow(peer,scope,cast,slowProof);
        }
        catch{EnterMobileGlobalRecovery();throw;}
        if(triple&&ordinal==1)cast.WuyingFirstImpactTimestamp=_time.GetTimestamp();
        var committed=_store.State.MobileTumoCasts![scope.Character].Casts.Last();
        var witness=new MobileBladeRootImpactWitness{CastSerial=cast.Stage.SpellSerial,CastInstance=cast.Stage.InstanceId,
            DefinitionId=cast.Definition.DefinitionId,TargetUid=entry.Subject.SourceNpcId,TargetCreationGeneration=root.TargetCreation,Ordinal=ordinal,
            FollowupSkipReason=lieyang?(ordinal==1&&result.Trace.HpAfter==0?MobileAggregatedQiRootContract.LethalSkip:null):triple?(MobileBladeRootCombatPolicy.IsLethalThree(committed)?MobilePlayerRootBatch2Contract.LethalSkip:null):ordinal==1?committed.FollowupSkipReason:null,
            AttackResult=result.Trace.Outcome=="hit"?2:1,Damage=result.Trace.Damage,HpBefore=result.Trace.HpBefore,HpAfter=result.Trace.HpAfter,MaximumHp=proof.MaxHp,TargetHealth=root.TargetHealth,RegisteredTarget=root.RegisteredTarget};
        if(!(RegisteredTargetsEnabled?RegisteredSkillTargets.Witness(witness,cast.Definition):MobileBladeRootEnduranceEnabled?(peer.BladeRootEnduranceCampAccepted?MobileBladeEnduranceCampContract.IsWitnessShapeValid(witness):MobileBladeRootEnduranceContract.IsWitnessShapeValid(witness)):MobileBladeRootFieldEnabled?MobileBladeRootFieldContract.IsWitnessShapeValid(witness):MobileBladeRootCombatContract.IsWitnessShapeValid(witness))){EnterMobileGlobalRecovery();throw new InvalidOperationException("blade_root_witness_domain");}
        // Each ordinal has one committed witness and exactly one native176.
        // Later queries return ordinary state, never another witness or damage.
        PublishMobileTumoState(peer,impactWitness:witness);
        var hurt=new MobileUnitHurt(snap.Guid,scope.Hero,witness.AttackResult,witness.Damage,witness.HpAfter,cast.Stage.SpellId);
        SendMobile(peer,MobileWorldCodec.EncodeUnitHurt(hurt));
        PublishMobileBladeObserverImpact(peer,cast,witness,hurt);
        if(knockbackCaster is not null&&committed.WuchangKnockback is not null)StartMobileWuchangKnockback(peer,scope,cast,committed);
        QueueMobileRootEnemyCombat(peer,scope,cast,committed,ordinal,witness);
    }
}
