using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

// Actual same-Host-gate, durable-before-publication snapshots only. The TCP
// Program owns observer packets and leave/reenter evidence; this helper neither
// fabricates a spectator ledger nor resolves damage for a second recipient.
internal static class LuohanObserverReceiptChecks
{
    internal static int CheckTransition(OnlineState before,OnlineState after,uint owner,uint observer,string stage)
    {
        if(stage is not("accepted" or "impact" or "ended")||owner==0||observer==0||owner==observer)
            throw new InvalidOperationException("luohan-observer-audit-arguments");
        string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
        string WithoutRevision<T>(T value)
        {
            var node=JsonSerializer.SerializeToNode(value,BusinessStore.Json)?.AsObject()
                ??throw new InvalidDataException("luohan-observer-audit-json");
            if(!node.Remove("Revision"))throw new InvalidDataException("luohan-observer-audit-revision");
            return node.ToJsonString();
        }
        int count=0;
        void Check(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException("luohan-observer-audit:"+stage+":"+label);
            count++;Console.WriteLine("PASS luohan-observer-audit "+stage+" "+label);
        }
        MobileTumoDemoPolicy.Validate(before);MobileTumoDemoPolicy.Validate(after);
        var b=before.MobileTumoCasts?.GetValueOrDefault(owner)??throw new InvalidDataException("luohan-observer-before-owner");
        var a=after.MobileTumoCasts?.GetValueOrDefault(owner)??throw new InvalidDataException("luohan-observer-after-owner");
        var rngBefore=before.MobileBladeRootCombats![owner];var rngAfter=after.MobileBladeRootCombats![owner];
        var metricBefore=before.MobileMetricRecords[owner];var metricAfter=after.MobileMetricRecords[owner];
        var gasBefore=MobileTumoDemoPolicy.Gas(before,owner);var gasAfter=MobileTumoDemoPolicy.Gas(after,owner);
        string ObserverDomains(OnlineState s)=>Json(new
        {
            Casts=s.MobileTumoCasts![observer],Rng=s.MobileBladeRootCombats![observer],
            Weapon=s.MobileTumoWeapons![observer],Player=s.AdventurePlayers[observer],
            Actor=s.Gameplay.Actors[observer],Metric=s.MobileMetricRecords[observer],
            Passive=s.MobileDachengPassives![observer],Character=s.Characters[observer]
        });
        Check(MobileBladeRootCombatPolicy.WorldEnabled(before)&&MobileBladeRootCombatPolicy.WorldEnabled(after)&&
            before.MobileTumoWorld==after.MobileTumoWorld&&b.Version==a.Version&&b.Character==owner&&a.Character==owner&&
            b.Generation==a.Generation&&a.Generation==after.AdventurePlayers[owner].CharacterGeneration&&
            before.MobileTumoCasts!.ContainsKey(observer)&&after.MobileTumoCasts!.ContainsKey(observer),
            "same-world-two-distinct-character-owners");
        Check(ObserverDomains(before)==ObserverDomains(after),
            "observer-casts-Gas-RNG-equipment-player-actor-metric-passive-unchanged");
        Check(Json(before.MobileTumoWeapons![owner])==Json(after.MobileTumoWeapons![owner])&&
            Json(before.MobileDachengPassives![owner])==Json(after.MobileDachengPassives![owner])&&
            Json(before.Characters[owner])==Json(after.Characters[owner])&&
            Json(b.GasSupplies)==Json(a.GasSupplies)&&b.GasPolicyId==a.GasPolicyId,
            "owner-equipment-passive-character-and-supplies-unchanged");
        Check(a.Revision==b.Revision+1&&metricAfter.Revision==metricBefore.Revision+1&&
            after.AdventurePlayers[owner].Revision==before.AdventurePlayers[owner].Revision+1&&
            after.Gameplay.Actors[owner].Revision==before.Gameplay.Actors[owner].Revision+(stage=="accepted"?1:0)&&
            WithoutRevision(metricBefore)==WithoutRevision(metricAfter)&&
            WithoutRevision(before.AdventurePlayers[owner])==WithoutRevision(after.AdventurePlayers[owner])&&
            WithoutRevision(before.Gameplay.Actors[owner])==WithoutRevision(after.Gameplay.Actors[owner]),
            "one-owner-transaction-revisions-with-no-HP-or-MP-change");
        var root=a.Casts.LastOrDefault()??throw new InvalidDataException("luohan-observer-after-cast");
        (int sourceSkillId,int displaySkillId,int gasCost)=(root.SourceSkillId,root.DisplaySkillId) switch
        {
            (35,11069)=>(35,11069,1),
            (36,11070)=>(36,11070,1),
            (38,11072)=>(38,11072,2),
            (39,11073)=>(39,11073,2),
            _=>throw new InvalidDataException("glove-observer-audit-source-display")
        };
        if(stage=="accepted")
        {
            Check(a.Casts.Count==b.Casts.Count+1&&a.NextSequence==b.NextSequence+1&&root.Sequence==b.NextSequence&&
                Json(a.Casts.Take(b.Casts.Count))==Json(b.Casts)&&root.SkillLevel==1&&
                root.Requirement is{WeaponType:1005,CostKind:"gas"} requirement&&requirement.Amount==gasCost&&
                root.ManaCost==0&&root.GasCost==gasCost,
                "one-appended-source"+sourceSkillId+"-Gas"+gasCost+"-root-with-history-preserved");
            Check(gasBefore is not null&&gasAfter==(gasBefore with{Current=gasBefore.Current-gasCost,Revision=gasBefore.Revision+1})&&
                root.GasBefore==gasBefore&&root.GasAfter==gasAfter&&root.MpBefore==root.MpAfter&&root.MpBefore==metricBefore.Resources.Mp,
                "only-owner-Gas-debited-once-without-MP-debit");
            Check(root.Status=="pending"&&root.EndedMs==0&&root.RootImpact is null&&root.FollowupImpact is null&&root.PhysicalAttack is null&&
                root.MagicAttack is not null&&Json(root.MagicAttack)==Json(LuohanRootCombatArithmetic.Capture(before,owner))&&
                root.Cooldown is{} cooldown&&root.CooldownReadyAtMs==root.AcceptedMs+cooldown.DurationMs,
                "true-current-glove-snapshot-and-deadline-frozen-before-impact");
            Check(Json(rngBefore)==Json(rngAfter),"acceptance-does-not-draw-owner-or-observer-RNG");
        }
        else
        {
            var prior=b.Casts.LastOrDefault()??throw new InvalidDataException("luohan-observer-before-cast");
            bool sameHistory=a.Casts.Count==b.Casts.Count&&a.NextSequence==b.NextSequence&&
                Json(a.Casts.Take(a.Casts.Count-1))==Json(b.Casts.Take(b.Casts.Count-1));
            if(stage=="impact")
            {
                var impact=root.RootImpact??throw new InvalidDataException("luohan-observer-missing-impact");
                var trace=impact.Trace;var magic=trace.MagicAttack??throw new InvalidDataException("luohan-observer-missing-magic-trace");
                Check(sameHistory&&prior.Status=="pending"&&prior.RootImpact is null&&root.FollowupImpact is null&&
                    Json(root with{RootImpact=null})==Json(prior),"one-primary-ordinal-and-no-second-receipt");
                Check(trace.SourceSkillId==sourceSkillId&&trace.DisplaySkillId==displaySkillId&&trace.SkillLevel==1&&
                    impact.TargetUid==MobileBladeRootCombatPolicy.TargetUidFor(after,root)&&impact.TargetSessionEpoch==root.TargetSessionEpoch&&
                    impact.TargetCreation==root.TargetCreation&&impact.TargetRevision>0&&
                    Json(magic.Snapshot)==Json(root.MagicAttack)&&trace.HpAfter==trace.HpBefore-trace.Damage,
                    "one-actual-target-creation-and-frozen-owner-attack-snapshot");
                Check(trace.SeedBefore==rngBefore.ProbabilitySeed&&magic.ExternalSeedBefore==rngBefore.ExternalSeed&&
                    Json(rngAfter)==Json(rngBefore with{Revision=rngBefore.Revision+1,ProbabilitySeed=trace.SeedAfter,
                        DrawCount=rngBefore.DrawCount+trace.DrawCount,ExternalSeed=magic.ExternalSeedAfter,
                        ExternalDrawCount=rngBefore.ExternalDrawCount+magic.ExternalDrawCount}),
                    "owner-dual-RNG-advances-once-by-actual-hit-or-miss-trace");
                Check(gasBefore==gasAfter&&root.GasBefore==prior.GasBefore&&root.GasAfter==prior.GasAfter,
                    "impact-does-not-charge-Gas-again");
            }
            else
            {
                Check(sameHistory&&prior.Status=="pending"&&root.EndedMs>=root.AcceptedMs&&
                    Json(root with{Status=prior.Status,EndedMs=prior.EndedMs,Reason=prior.Reason})==Json(prior),
                    "one-end-preserves-accepted-and-impact-records");
                Check(root.SkillLevel==1&&root.FollowupImpact is null&&
                    (root.Status=="resolved"&&root.RootImpact is not null||root.Status=="cancelled"),
                    "normal-requires-primary-impact-cancel-never-invents-one");
                Check(gasBefore==gasAfter&&root.Cooldown==prior.Cooldown&&root.CooldownReadyAtMs==prior.CooldownReadyAtMs,
                    "end-keeps-charge-and-original-cooldown");
                Check(Json(rngBefore)==Json(rngAfter),"end-or-cancel-does-not-advance-RNG");
            }
        }
        return count;
    }
}
