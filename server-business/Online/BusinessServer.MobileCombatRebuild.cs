using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Called only by the explicit practice-request consumer under the Host gate.
    // This is NEW retire/recreate, never the original action6/template reset.
    private object RebuildMobileCombatPracticeTarget(Peer peer,long expectedCreation,uint targetUid=28732)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("combat_rebuild_gate");
        if(MobilePracticeAdmission(peer,true) is {} denial)throw new InvalidOperationException(denial);
        if(!AllBusinessSaved||_unpublishedRecoveryRequired||_mobilePracticeCasts.Count!=0)
            throw new InvalidOperationException("combat_rebuild_pending");
        var scope=peer.MobileWorld!;var maps=_mobileOrdinaryMaps??throw new InvalidOperationException("combat_rebuild_maps");
        if(!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,targetUid,peer.CombatDensityAccepted,peer.CombatFieldAccepted))throw new InvalidOperationException("combat_rebuild_target_capability");
        var old=maps.Find(8,targetUid)??throw new InvalidOperationException("combat_rebuild_target_missing");
        var snap=old.Creature.Capture();
        long generation=PracticeCreation(old.CreationIdentity);
        if(expectedCreation<=0||generation!=expectedCreation)
            throw new InvalidOperationException("combat_rebuild_creation_changed");
        if(_store.State.MobileMetricRecords.Values.Any(m=>m.PracticeSkill?.Casts.LastOrDefault() is {Status:"pending"} c&&
            c.Target.SessionEpoch==_mobilePracticeWorldEpoch&&c.Target.TargetUid==old.Subject.SourceNpcId&&c.Target.CreationGeneration==generation))
            throw new InvalidOperationException("combat_rebuild_target_pending");
        if(scope.Instance!=old.Instance||!scope.OrdinaryEntries.Contains(old)||!scope.Knows(targetUid,old.CreationIdentity)||
            _store.State.MobileMetricRecords[scope.Character].PracticeSkill is null||!snap.Live||!snap.IsDead||snap.ResourceState.MaxHp!=144||
            !ReferenceEquals(snap.CreationIdentity,old.CreationIdentity)||!ReferenceEquals(scope.Registry,old.PlayerRegistry)||
            !PracticeNear(MetricWire(scope.Registry.CaptureMetric(scope.Runtime!).State.Position),snap.Position,4.5))
            throw new InvalidOperationException("combat_rebuild_dead_known_target_required");
        return ReplaceMobileCombatPracticeTarget(old);
    }
    private bool MobileCombatReplacementBlocked(MobileOrdinaryMapEntry old)
    {
        long generation=PracticeCreation(old.CreationIdentity);
        return !AllBusinessSaved||_unpublishedRecoveryRequired||_mobilePracticeCasts.Count!=0||MobileBladeRootReplacementBlocked(old,generation)||
            _store.State.MobileMetricRecords.Values.Any(m=>m.BasicAttack?.Casts.LastOrDefault() is {Status:"pending"} basic&&basic.Target.SessionEpoch==_mobilePracticeWorldEpoch&&basic.Target.TargetUid==old.Subject.SourceNpcId&&basic.Target.CreationGeneration==generation)||
            _store.State.MobileMetricRecords.Values.Any(m=>m.PracticeSkill?.Casts.LastOrDefault() is {Status:"pending"} c&&
                c.Target.SessionEpoch==_mobilePracticeWorldEpoch&&c.Target.TargetUid==old.Subject.SourceNpcId&&c.Target.CreationGeneration==generation);
    }
    private object ReplaceMobileCombatPracticeTarget(MobileOrdinaryMapEntry old)
    {
        if(!Monitor.IsEntered(_gate)||(!MobileCombatPracticeEnabled&&!MobileBladeRootCombatEnabled)||MobileCombatReplacementBlocked(old))
            throw new InvalidOperationException("combat_rebuild_common_admission");
        var maps=_mobileOrdinaryMaps??throw new InvalidOperationException("combat_rebuild_maps");
        var snap=old.Creature.Capture();
        var health=old.Creature.CombatTargetHealth;var gsDomain=old.Creature.GsHealthDomain;
        if(old.Creature.GsLifecycleDomain!=MobileGsNpcLifecycleDomain)throw new InvalidOperationException("combat_rebuild_lifecycle_domain");
        if(!snap.Live||!snap.IsDead||snap.ResourceState.MaxHp!=old.Creature.CombatMaximumHp||
            (gsDomain is null?health!=(MobileBladeRootEnduranceEnabled&&Jianxia2.Shared.MobileBladeEnduranceCampContract.IsTarget(old.Subject.SourceNpcId)?Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth:Jianxia2.Shared.MobileBladeRootEnduranceContract.StandardHealth):gsDomain!=MobileGsNpcHealthDomain)||!ReferenceEquals(snap.CreationIdentity,old.CreationIdentity))
            throw new InvalidOperationException("combat_rebuild_common_dead_owner");
        maps.ValidateCombatReplacement(old);
        var world=old.LoadedWorld??throw new InvalidOperationException("combat_rebuild_world");
        var sampler=old.Sampler;
        // Allocate all scope arrays before terminal mutation. Loading scopes also
        // receive the new entry; they have no known old object to remove.
        var replacements=_peers.Values.Where(p=>p.MobileWorld?.OrdinaryEntries.Contains(old)==true)
            .Select(p=>(Peer:p,Scope:p.MobileWorld!,Entries:p.MobileWorld!.OrdinaryEntries.ToArray())).ToArray();
        foreach(var r in replacements)
        {
            if(r.Scope.Instance!=old.Instance||!ReferenceEquals(r.Scope.Sampler,sampler)||!(r.Peer.CombatPracticeAccepted&&Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,old.Subject.SourceNpcId,r.Peer.CombatDensityAccepted,r.Peer.CombatFieldAccepted)||MobileBladeRootCombatEnabled&&BladeRootPeerAccepted(r.Peer)&&TumoTargetAllowed(old.Subject.SourceNpcId)))
                throw new InvalidOperationException("combat_rebuild_observer_scope");
            if(r.Scope.Ready&&!r.Peer.IsClosing&&(r.Scope.PlayerConnection is not{} lease||
                !TryValidateMobilePlayerSender(lease,out var current)||!ReferenceEquals(current,r.Peer)))
                throw new InvalidOperationException("combat_rebuild_observer_lease");
        }
        MobileOrdinaryMapEntry? fresh=null;
        bool mutationStarted=false;
        try
        {
            // TryRemove first enforces the sampler's actual between-visits gate.
            if(!sampler.TryRemoveSubject(old.Subject))throw new InvalidOperationException("combat_rebuild_subject_missing");
            mutationStarted=true;
            foreach(var r in replacements)
            {
                if(r.Scope.Knows(old.Subject.SourceNpcId,old.CreationIdentity))
                {
                    if(r.Scope.Ready&&!r.Peer.IsClosing)SendMobile(r.Peer,MobileWorldCodec.EncodeRemoveObject(snap.Guid));
                    r.Scope.Forget(old.Subject.SourceNpcId);
                }
            }
            // Exact release before allocation: the selected seven-slot pool can
            // be full, and two live roots may not share the source UID.
            old.Dispose();
            fresh=MobileOrdinaryMapEntry.CreateProjected(snap.Configuration,old.Instance,_time,New_CanonicalCreatureState.CombatDirection(snap.Configuration),old.PlayerRegistry,world,old.Creature.PracticeWanderEnabled,old.Creature.CombatTargetHealth,old.Creature.RootEnemyChaseEnabled,old.Creature.GsHealthDomain,old.Creature.GsLifecycleDomain);
            fresh.BindMapSampler(sampler);
            maps.ReplaceRetiredCombatEntry(old,fresh);
            foreach(var r in replacements)
            {
                for(int i=0;i<r.Entries.Length;i++)if(ReferenceEquals(r.Entries[i],old))r.Entries[i]=fresh;
                r.Scope.OrdinaryEntries=Array.AsReadOnly(r.Entries);
            }
            if(!sampler.TryAddSubject(fresh.Subject))throw new InvalidOperationException("combat_rebuild_subject_admission");
            // The normal source sample opportunity emits82 and marks its exact
            // creation known. No synthetic death/revive or additional82 writer.
            return fresh.CreationIdentity;
        }
        catch
        {
            if(mutationStarted)
            {
                try{fresh?.Dispose();}
                finally{EnterMobileGlobalRecovery();}
            }
            throw;
        }
    }
}
