using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool TumoHeldTargetCurrent(MobileSelection scope,TumoCast cast,bool allowOwnDeadImpact)
    {
        if(!allowOwnDeadImpact)return KnownTumoTarget(scope,cast.Target.Subject.SourceNpcId) is{} target&&ReferenceEquals(target,cast.Target)&&ReferenceEquals(target.CreationIdentity,cast.TargetCreation);
        // A committed lethal hit may finish its own held root. Never look up a
        // replacement by UID and attach the old root to that new creation.
        var entry=cast.Target;var current=entry.Creature.Capture();
        return scope.Map.MobileMapId==8&&ReferenceEquals(_mobileOrdinaryMaps?.Find(8,entry.Subject.SourceNpcId),entry)&&
            scope.OrdinaryEntries.Contains(entry)&&scope.Knows(entry.Subject.SourceNpcId,cast.TargetCreation)&&entry.Instance==scope.Instance&&
            ReferenceEquals(entry.PlayerRegistry,scope.Registry)&&ReferenceEquals(entry.CreationIdentity,cast.TargetCreation)&&
            current.Live&&ReferenceEquals(current.CreationIdentity,cast.TargetCreation);
    }
    private bool MobileBladeRootReplacementBlocked(MobileOrdinaryMapEntry entry,long generation)=>MobileBladeRootCombatEnabled&&
        TumoTargetAllowed(entry.Subject.SourceNpcId)&&_store.State.MobileTumoCasts!.Values.Any(ledger=>ledger.Casts.LastOrDefault() is{Status:"pending"} root&&
            RootAcceptedTargetUid(root)==entry.Subject.SourceNpcId&&root.TargetSessionEpoch==_mobilePracticeWorldEpoch&&root.TargetCreation==generation);

    private void CommitAndPublishBladeRootImpact(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast root)
    {
        if(!MobileBladeRootCombatEnabled||!BladeRootPeerAccepted(peer)||!cast.CastSent||root.RootImpact is not null||
            RootAcceptedTargetUid(root)!=cast.Target.Subject.SourceNpcId||root.TargetSessionEpoch!=_mobilePracticeWorldEpoch||root.TargetCreation!=PracticeCreation(cast.TargetCreation)||
            !TumoHeldTargetCurrent(scope,cast,false)||!TumoIdle(scope))
            throw new InvalidOperationException("blade_root_impact_admission");
        var entry=cast.Target;var snap=entry.Creature.Capture();
        var proof=entry.Creature.PrepareCombatHealth(cast.TargetCreation,snap.Revision);
        if(proof.TargetHealth!=MobileBladeRootCombatPolicy.HealthPolicy(_store.State)||
            root.TargetHealth!=(MobileBladeRootEnduranceEnabled?proof.TargetHealth:null))
            throw new InvalidOperationException("blade_root_impact_health_policy");
        var weaponOwner=_store.State.MobileTumoWeapons![scope.Character];
        void Validate()
        {
            entry.Creature.ValidateCombatHealth(proof);
            var weapon=MobileTumoEquipmentPolicy.View(_store.State,scope.Character);
            if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,cast.Lease)||
                !_mobileTumoSessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope)||!ReferenceEquals(session.Cast,cast)||
                session.MovementSerial!=cast.MovementSerial||!TumoHeldTargetCurrent(scope,cast,false)||!TumoIdle(scope)||
                !ReferenceEquals(_store.State.MobileTumoWeapons![scope.Character],weaponOwner)||!weapon.Approved||
                weapon.WireGuid!=root.WeaponGuid||weapon.Serial!=root.WeaponSerial||
                !PracticeNear(MetricWire(scope.Registry.CaptureMetric(scope.Runtime!).State.Position),snap.Position,1.2))
                throw new InvalidOperationException("blade_root_impact_stale_owner");
        }
        // LastFrame is this exact NPC's most recently completed source frame,
        // not a fabricated conversion of the NEW millisecond action schedule.
        uint frame=checked((uint)entry.Creature.InspectRuntime().LastFrame);
        var result=CommitTumo(peer,next=>MobileBladeRootCombatPolicy.StageImpact(next,scope.Character,
            checked((int)cast.Lease.CharacterGeneration),root.Sequence,Now,frame,_mobilePracticeWorldEpoch,
            PracticeCreation(cast.TargetCreation),proof.Revision,checked((int)proof.Hp),MobileBladeRootFieldEnabled||MobileBladeRootEnduranceEnabled?entry.Subject.SourceNpcId:null),Validate);
        try
        {
            long hp=entry.Creature.ApplyCombatDamage(proof,result.Trace.Damage);
            if(hp!=result.Trace.HpAfter)throw new InvalidOperationException("blade_root_health_publication_mismatch");
        }
        catch{EnterMobileGlobalRecovery();throw;}
        var witness=new MobileBladeRootImpactWitness{CastSerial=cast.Stage.SpellSerial,CastInstance=cast.Stage.InstanceId,
            DefinitionId=cast.Definition.DefinitionId,TargetUid=entry.Subject.SourceNpcId,TargetCreationGeneration=root.TargetCreation,Ordinal=1,
            AttackResult=result.Trace.Outcome=="hit"?2:1,Damage=result.Trace.Damage,HpBefore=result.Trace.HpBefore,HpAfter=result.Trace.HpAfter,MaximumHp=proof.MaxHp,TargetHealth=root.TargetHealth};
        if(!(MobileBladeRootEnduranceEnabled?MobileBladeRootEnduranceContract.IsWitnessShapeValid(witness):MobileBladeRootFieldEnabled?MobileBladeRootFieldContract.IsWitnessShapeValid(witness):MobileBladeRootCombatContract.IsWitnessShapeValid(witness))){EnterMobileGlobalRecovery();throw new InvalidOperationException("blade_root_witness_domain");}
        // Single writer: the one-shot witness precedes exactly one native176.
        // Later queries return ordinary state, never another witness or damage.
        PublishMobileTumoState(peer,impactWitness:witness);
        SendMobile(peer,MobileWorldCodec.EncodeUnitHurt(new(snap.Guid,scope.Hero,witness.AttackResult,witness.Damage,witness.HpAfter,cast.Stage.SpellId)));
    }
}
