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
        var root=a.Casts.LastOrDefault()??throw new InvalidDataException("root-observer-after-cast");
        var definition=MobileTumoDemoPolicy.DefinitionFor(after,root);
        (int sourceSkillId,int displaySkillId,uint weaponType,string costKind,int cost)=(root.SourceSkillId,root.DisplaySkillId) switch
        {
            (2359,1038)=>(2359,1038,1001u,"mp",1),
            (2360,11027)=>(2360,11027,1001u,"mp",1),
            (24,11036)=>(24,11036,1001u,"mp",2),
            (27,11037)=>(27,11037,1001u,"mp",5),
            (25,11040)=>(25,11040,1001u,"mp",3),
            (28,11041)=>(28,11041,1001u,"mp",6),
            (31,11038)=>(31,11038,1001u,"mp",14),
            (35,11069)=>(35,11069,1005u,"gas",1),
            (36,11070)=>(36,11070,1005u,"gas",1),
            (38,11072)=>(38,11072,1005u,"gas",2),
            (39,11073)=>(39,11073,1005u,"gas",2),
            (41,11075)=>(41,11075,1005u,"gas",2),
            (46,11046)=>(46,11046,1010u,"mp",8),
            _=>throw new InvalidDataException("root-observer-audit-source-display")
        };
        int gasCost=costKind=="gas"?cost:0,manaCost=costKind=="mp"?cost:0;
        var expectedMetric=stage=="accepted"?metricBefore with{Resources=metricBefore.Resources with{Mp=metricBefore.Resources.Mp-manaCost}}:metricBefore;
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
            WithoutRevision(expectedMetric)==WithoutRevision(metricAfter)&&
            WithoutRevision(before.AdventurePlayers[owner])==WithoutRevision(after.AdventurePlayers[owner])&&
            WithoutRevision(before.Gameplay.Actors[owner])==WithoutRevision(after.Gameplay.Actors[owner]),
            "one-owner-transaction-revisions-only-exact-accepted-MP-cost");
        if(stage=="accepted")
        {
            Check(a.Casts.Count==b.Casts.Count+1&&a.NextSequence==b.NextSequence+1&&root.Sequence==b.NextSequence&&
                Json(a.Casts.Take(b.Casts.Count))==Json(b.Casts)&&root.SkillLevel==1&&
                root.Requirement is{} requirement&&requirement.WeaponType==weaponType&&requirement.CostKind==costKind&&requirement.Amount==cost&&
                root.ManaCost==manaCost&&root.GasCost==gasCost,
                "one-appended-source"+sourceSkillId+"-"+costKind+cost+"-root-with-history-preserved");
            Check(gasBefore is not null&&gasAfter==(gasBefore with{Current=gasBefore.Current-gasCost,Revision=gasBefore.Revision+(gasCost>0?1:0)})&&
                root.GasBefore==gasBefore&&root.GasAfter==gasAfter&&root.MpBefore-root.MpAfter==manaCost&&root.MpBefore==metricBefore.Resources.Mp,
                "only-owner-exact-resource-cost-debited-once");
            bool frozenAttack=sourceSkillId switch
            {
                2359 or 2360=>root.PhysicalAttack is null&&root.MagicAttack is null,
                24 or 27 or 25 or 28 or 31=>root.MagicAttack is null&&Json(root.PhysicalAttack)==Json(ZhanmoRootCombatArithmetic.Capture(before,owner)),
                46=>root.PhysicalAttack is null&&Json(root.MagicAttack)==Json(LuohanRootCombatArithmetic.CaptureFuhu(before,owner)),
                _=>root.PhysicalAttack is null&&Json(root.MagicAttack)==Json(LuohanRootCombatArithmetic.Capture(before,owner))
            };
            Check(root.Status=="pending"&&root.EndedMs==0&&root.RootImpact is null&&root.FollowupImpact is null&&frozenAttack&&
                root.Cooldown is{} cooldown&&root.CooldownReadyAtMs==root.AcceptedMs+cooldown.DurationMs,
                "true-current-source-snapshot-and-deadline-frozen-before-impact");
            Check(Json(rngBefore)==Json(rngAfter),"acceptance-does-not-draw-owner-or-observer-RNG");
        }
        else
        {
            var prior=b.Casts.LastOrDefault()??throw new InvalidDataException("luohan-observer-before-cast");
            bool sameHistory=a.Casts.Count==b.Casts.Count&&a.NextSequence==b.NextSequence&&
                Json(a.Casts.Take(a.Casts.Count-1))==Json(b.Casts.Take(b.Casts.Count-1));
            if(stage=="impact")
            {
                bool followup=prior.RootImpact is not null;
                var impact=(followup?root.FollowupImpact:root.RootImpact)??throw new InvalidDataException("root-observer-missing-impact");
                var trace=impact.Trace;var plan=definition.Followup;
                var normalized=followup?root with{FollowupImpact=null}:root with{RootImpact=null,FirstImpactAcceptedCoreFrame=null,FollowupDueAcceptedCoreFrame=null,FollowupSkipReason=null};
                bool timeline=followup?
                    plan is not null&&prior.RootImpact is{} first&&first.Trace.HpAfter>0&&prior.FollowupImpact is null&&
                    root.FollowupSkipReason is null&&root.FollowupDueAcceptedCoreFrame is long due&&impact.AcceptedCoreFrame is long executed&&executed>=due:
                    prior.RootImpact is null&&root.FollowupImpact is null&&
                    (plan is null?root.FirstImpactAcceptedCoreFrame is null&&root.FollowupDueAcceptedCoreFrame is null&&root.FollowupSkipReason is null:
                    root.FirstImpactAcceptedCoreFrame is long initial&&initial>0&&impact.AcceptedCoreFrame==initial&&
                    root.FollowupDueAcceptedCoreFrame==initial+plan.DelayAcceptedCoreFrames&&
                    root.FollowupSkipReason==(trace.HpAfter==0?MobileBladeRootCombatContract.FirstImpactLethalSkip:null));
                Check(sameHistory&&prior.Status=="pending"&&timeline&&Json(normalized)==Json(prior),
                    "one-committed-ordinal"+(followup?2:1)+"-only-with-exact-plan-and-history");
                Check(trace.SourceSkillId==(followup?plan!.SourceSkillId:sourceSkillId)&&trace.DisplaySkillId==displaySkillId&&trace.SkillLevel==1&&
                    impact.TargetUid==MobileBladeRootCombatPolicy.TargetUidFor(after,root)&&impact.TargetSessionEpoch==root.TargetSessionEpoch&&
                    impact.TargetCreation==root.TargetCreation&&impact.TargetRevision>0&&
                    Json(trace.PhysicalAttack?.Snapshot)==Json(root.PhysicalAttack)&&Json(trace.MagicAttack?.Snapshot)==Json(root.MagicAttack)&&
                    trace.HpAfter==trace.HpBefore-trace.Damage,
                    "one-actual-target-creation-and-frozen-owner-attack-snapshot");
                uint? externalBefore=trace.PhysicalAttack?.ExternalSeedBefore??trace.MagicAttack?.ExternalSeedBefore??rngBefore.ExternalSeed;
                uint? externalAfter=trace.PhysicalAttack?.ExternalSeedAfter??trace.MagicAttack?.ExternalSeedAfter??rngBefore.ExternalSeed;
                int externalDraws=trace.PhysicalAttack?.ExternalDrawCount??trace.MagicAttack?.ExternalDrawCount??0;
                Check(trace.SeedBefore==rngBefore.ProbabilitySeed&&externalBefore==rngBefore.ExternalSeed&&
                    Json(rngAfter)==Json(rngBefore with{Revision=rngBefore.Revision+1,ProbabilitySeed=trace.SeedAfter,
                        DrawCount=rngBefore.DrawCount+trace.DrawCount,ExternalSeed=externalAfter,
                        ExternalDrawCount=rngBefore.ExternalDrawCount+externalDraws}),
                    "owner-dual-RNG-advances-once-by-actual-hit-or-miss-trace");
                Check(gasBefore==gasAfter&&root.GasBefore==prior.GasBefore&&root.GasAfter==prior.GasAfter,
                    "ordinal-does-not-charge-Gas-or-MP-again");
            }
            else
            {
                Check(sameHistory&&prior.Status=="pending"&&root.EndedMs>=root.AcceptedMs&&
                    Json(root with{Status=prior.Status,EndedMs=prior.EndedMs,Reason=prior.Reason})==Json(prior),
                    "one-end-preserves-accepted-and-impact-records");
                Check(root.SkillLevel==1&&
                    (root.Status=="resolved"&&MobileBladeRootCombatPolicy.ImpactPlanComplete(after,root)||root.Status=="cancelled"),
                    "normal-requires-complete-plan-or-lethal-skip-cancel-preserves-existing-only");
                Check(gasBefore==gasAfter&&root.Cooldown==prior.Cooldown&&root.CooldownReadyAtMs==prior.CooldownReadyAtMs,
                    "end-keeps-charge-and-original-cooldown");
                Check(Json(rngBefore)==Json(rngAfter),"end-or-cancel-does-not-advance-RNG");
            }
        }
        return count;
    }
}
