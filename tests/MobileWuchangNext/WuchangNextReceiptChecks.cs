using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

// Called once after a real completed double impact and a real leave after its
// first impact. All mutations below use private clones, never the live RNG/HP.
internal static class WuchangNextReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);
        var all=state.MobileTumoCasts![id].Casts;
        var chosen=all.FirstOrDefault(c=>c.Status=="resolved"&&c.SourceSkillId==28&&c.RootImpact is not null&&c.FollowupImpact?.Trace.Outcome=="hit")
            ??throw new InvalidOperationException("wuchang_next_checks_need_real_second_hit");
        var cancelled=all.FirstOrDefault(c=>c.Status=="cancelled"&&c.SourceSkillId==28&&c.RootImpact is not null&&c.FollowupImpact is null&&c.FollowupSkipReason is null)
            ??throw new InvalidOperationException("wuchang_next_checks_need_real_cancel_after_first");
        var first=chosen.RootImpact!;var second=chosen.FollowupImpact!;var snapshot=chosen.PhysicalAttack!;
        var health=MobileBladeRootEnduranceContract.TargetHealth;int generation=state.AdventurePlayers[id].CharacterGeneration;int checks=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException("wuchang-next-clone:"+name);checks++;Console.WriteLine("PASS wuchang-next-clone "+name);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        void Replace(OnlineState s,Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {var ledger=s.MobileTumoCasts![id];var rows=ledger.Casts.ToList();rows[checked((int)chosen.Sequence-1)]=edit(rows[checked((int)chosen.Sequence-1)]);s.MobileTumoCasts[id]=ledger with{Casts=rows};}
        bool Invalid(Action<OnlineState> edit)
        {var s=Clone();edit(s);try{MobileTumoDemoPolicy.Validate(s);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException){return true;}}
        bool RejectNoMutation(OnlineState s,Action action,string? code=null)
        {
            string before=JsonSerializer.Serialize(s,BusinessStore.Json);bool rejected=false;
            try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){rejected=code is null||e.Message==code;}
            return rejected&&before==JsonSerializer.Serialize(s,BusinessStore.Json);
        }
        OnlineState BeforeFirst()
        {
            var s=Clone();var ledger=s.MobileTumoCasts![id];var prefix=ledger.Casts.Where(c=>c.Sequence<chosen.Sequence).ToList();
            var prior=prefix.SelectMany(c=>new[]{c.RootImpact,c.FollowupImpact}).OfType<StoredMobileBladeRootImpact>().ToArray();
            long ended=prefix.Count(c=>c.Status!="pending");
            prefix.Add(chosen with{Status="pending",Reason="",EndedMs=0,RootImpact=null,FollowupImpact=null,
                FirstImpactAcceptedCoreFrame=null,FollowupDueAcceptedCoreFrame=null,FollowupSkipReason=null});
            s.MobileTumoCasts[id]=ledger with{Casts=prefix,NextSequence=chosen.Sequence+1,Revision=1+prefix.Count+prior.Length+ended};
            var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{Revision=1+prior.Length,
                ProbabilitySeed=first.Trace.SeedBefore,ExternalSeed=first.Trace.PhysicalAttack!.ExternalSeedBefore,
                DrawCount=prior.Sum(x=>(long)x.Trace.DrawCount),ExternalDrawCount=prior.Sum(x=>(long)(x.Trace.PhysicalAttack?.ExternalDrawCount??0))};
            var metric=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Mp=chosen.MpAfter}};
            MobileTumoDemoPolicy.Validate(s);return s;
        }
        StoredMobileBladeRootImpact First(OnlineState s,int? hp=null)=>MobileBladeRootCombatPolicy.StageImpact(s,id,generation,chosen.Sequence,
            first.ResolvedMs,first.Frame,first.TargetSessionEpoch,first.TargetCreation,first.TargetRevision,hp??first.Trace.HpBefore,chosen.TargetUid,first.AcceptedCoreFrame!.Value);
        StoredMobileBladeRootImpact Second(OnlineState s,long core,long? creation=null)=>MobileBladeRootCombatPolicy.StageFollowupImpact(s,id,generation,chosen.Sequence,
            second.ResolvedMs,second.Frame,second.TargetSessionEpoch,creation??second.TargetCreation,second.TargetRevision,second.Trace.HpBefore,chosen.TargetUid,core);
        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        Check(MobileTumoDemoPolicy.CastVersion(exact)==29&&exact.MobileBladeRootCombats![id].Version==29&&
            exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&JsonSerializer.Serialize(exact,BusinessStore.Json)==original&&
            all.All(c=>c.SourceSkillId==28&&c.ManaCost==6&&c.MpAfter==c.MpBefore-6)&&
            chosen.FirstImpactAcceptedCoreFrame==first.AcceptedCoreFrame&&chosen.FollowupDueAcceptedCoreFrame==first.AcceptedCoreFrame+11&&
            second.AcceptedCoreFrame>=chosen.FollowupDueAcceptedCoreFrame&&second.Trace.SourceSkillId==1910&&second.Trace.DisplaySkillId==11041,
            "v29-one-blade-cost6-once-two-source-ordinals-and-cold-roundtrip");

        var a=BeforeFirst();Check(First(a)==first&&Second(a,second.AcceptedCoreFrame!.Value)==second&&
            WuchangNextCombatArithmetic.Resolve(snapshot,second.Trace.HpBefore,second.Trace.SeedBefore,second.Trace.PhysicalAttack!.ExternalSeedBefore,health,chosen.DachengPassive)==second.Trace&&
            second.Trace.SeedBefore==first.Trace.SeedAfter&&second.Trace.PhysicalAttack.ExternalSeedBefore==first.Trace.PhysicalAttack!.ExternalSeedAfter&&
            second.Trace.PhysicalAttack.SampledAttack is int attack&&second.Trace.RawFactor==checked(attack*140)/100&&
            second.Trace.PhysicalAttack.Snapshot==snapshot&&a.MobileMetricRecords[id].Resources.Mp==chosen.MpAfter,
            "exact1910-X140-continuous-two-RNG-same-accepted-attack-no-second-cost");
        MobileTumoDemoPolicy.StageEnd(a,id,chosen.Sequence,chosen.EndedMs,false,chosen.Reason);MobileTumoDemoPolicy.Validate(a);

        var early=BeforeFirst();First(early);long due=chosen.FollowupDueAcceptedCoreFrame!.Value;
        Check(RejectNoMutation(early,()=>Second(early,due-1))&&RejectNoMutation(early,()=>Second(early,due,second.TargetCreation+1))&&
            RejectNoMutation(early,()=>MobileTumoDemoPolicy.StageEnd(early,id,chosen.Sequence,second.ResolvedMs,false,"too_early_normal"))&&
            Second(early,due).AcceptedCoreFrame==due&&RejectNoMutation(early,()=>Second(early,due)),
            "actual-core11-threshold-cross-creation-and-duplicate-rejected-without-mutation");
        MobileTumoDemoPolicy.Validate(early);

        bool RejectParentProbability()
        {
            var records=new TumoSourceRecord[]{new("SKILL_MAGIC_DAMAGE_ATTRIB",1,WuchangRootFactor.DamageVector),
                new("SKILL_MAGIC_DAMAGE_ATTRIB",2,WuchangRootFactor.KnockbackVector)};
            try{WuchangNextCombatArithmetic.ValidateSource(new(1910,1,records,null));return false;}
            catch(NotSupportedException){return true;}
        }
        Check(RejectParentProbability()&&Invalid(s=>Replace(s,c=>c with{FollowupDueAcceptedCoreFrame=c.FollowupDueAcceptedCoreFrame-1}))&&
            Invalid(s=>Replace(s,c=>c with{FollowupImpact=second with{AcceptedCoreFrame=chosen.FollowupDueAcceptedCoreFrame-1}}))&&
            Invalid(s=>Replace(s,c=>c with{FollowupImpact=second with{Trace=second.Trace with{SourceSkillId=28}}}))&&
            Invalid(s=>Replace(s,c=>c with{FollowupImpact=second with{Trace=second.Trace with{PhysicalAttack=second.Trace.PhysicalAttack! with{ExternalSeedBefore=second.Trace.PhysicalAttack!.ExternalSeedBefore^1}}}}))&&
            Invalid(s=>Replace(s,c=>c with{FollowupImpact=second with{TargetCreation=second.TargetCreation+1}})),
            "childPB0-not-parentPB20-cold-frame-source-seed-and-target-tamper-rejected");

        var leave=BeforeFirst();First(leave);uint seed=leave.MobileBladeRootCombats![id].ProbabilitySeed;uint? ext=leave.MobileBladeRootCombats[id].ExternalSeed;
        MobileTumoDemoPolicy.StageEnd(leave,id,chosen.Sequence,first.ResolvedMs,true,"private_clone_leave");MobileTumoDemoPolicy.Validate(leave);
        Check(cancelled.RootImpact is not null&&cancelled.FollowupImpact is null&&
            RejectNoMutation(leave,()=>Second(leave,due))&&leave.MobileBladeRootCombats[id].ProbabilitySeed==seed&&leave.MobileBladeRootCombats[id].ExternalSeed==ext&&
            leave.MobileTumoCasts![id].Casts.Last().RootImpact==first,
            "real-leave-and-clone-cold-retain-first-never-replay-second");

        // Private-only deterministic hit seed. Real TCP neither changes seed nor
        // requires a lethal first outcome; this is the explicit skip edge proof.
        var lethal=BeforeFirst();
        if(first.Trace.Outcome!="hit")
        {
            // Use a separate zero-prefix clone so both seed owners remain exact.
            var ledger=lethal.MobileTumoCasts![id];var current=ledger.Casts.Last();
            lethal.MobileTumoCasts[id]=ledger with{Casts=[current with{Sequence=1}],NextSequence=2,Revision=2};
            uint hitSeed=Enumerable.Range(0,100).Select(n=>(uint)n).First(n=>ZhanmoRootCombatArithmetic.ResolveSource(28,snapshot,1,n,first.Trace.PhysicalAttack!.ExternalSeedBefore,health,chosen.DachengPassive).Outcome=="hit");
            var r=lethal.MobileBladeRootCombats![id];lethal.MobileBladeRootCombats[id]=r with{InitialProbabilitySeed=hitSeed,ProbabilitySeed=hitSeed,InitialExternalSeed=first.Trace.PhysicalAttack!.ExternalSeedBefore,ExternalSeed=first.Trace.PhysicalAttack.ExternalSeedBefore,DrawCount=0,ExternalDrawCount=0,Revision=1};
        }
        long seq=lethal.MobileTumoCasts![id].Casts.Last().Sequence;
        var kill=MobileBladeRootCombatPolicy.StageImpact(lethal,id,generation,seq,first.ResolvedMs,first.Frame,first.TargetSessionEpoch,first.TargetCreation,first.TargetRevision,1,chosen.TargetUid,first.AcceptedCoreFrame!.Value);
        var killed=lethal.MobileTumoCasts[id].Casts.Last();
        MobileTumoDemoPolicy.StageEnd(lethal,id,seq,first.ResolvedMs,false,"private_clone_first_lethal");MobileTumoDemoPolicy.Validate(lethal);
        Check(kill.Trace.HpAfter==0&&killed.FollowupSkipReason==MobileBladeRootCombatContract.FirstImpactLethalSkip&&killed.FollowupImpact is null&&
            RejectNoMutation(lethal,()=>MobileBladeRootCombatPolicy.StageFollowupImpact(lethal,id,generation,seq,second.ResolvedMs,second.Frame,first.TargetSessionEpoch,first.TargetCreation,second.TargetRevision,1,chosen.TargetUid,due)),
            "private-first-lethal-explicit-skip-no-corpse-followup");

        bool Old(int version,string runtime,string hash)
        {var s=Clone();s.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};return MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(s)&&
            RejectNoMutation(s,()=>MobileTumoDemoPolicy.Open(s,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);}
        Check(MobileBladeRootCombatPolicy.LegacyCatalog10Hash=="ddd29dc0cbff45f8ad442fbc415abed3d7abd174795993360d4ffd4cc8d0ebb7"&&
            MobileBladeRootCombatPolicy.LegacyCatalog10FieldHash=="bed5766ed73a4578f24f1182bbbe17961e04f551a34a367f8bc2dcc9de188dae"&&
            MobileBladeRootCombatPolicy.LegacyCatalog10EnduranceHash=="6a5916eb19e258df90c630c4224315ca3ae11f2928e2b6bad429a926e94189fe"&&
            Old(24,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog10Hash)&&
            Old(25,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog10FieldHash)&&
            Old(26,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog10EnduranceHash),
            "sealed135-exact-old-three-hashes-new-fresh-no-migration");

        uint missSeed=Enumerable.Range(0,100).Select(n=>(uint)n).First(n=>!TrainingArithmetic.DrawProbability(n,95).Passed);
        var miss=WuchangNextCombatArithmetic.Resolve(snapshot,1440,missSeed,first.Trace.PhysicalAttack!.ExternalSeedBefore,health,chosen.DachengPassive);
        Check(miss is{Outcome:"miss",SourceSkillId:1910,Damage:0,DrawCount:1,RawFactor:null}&&
            miss.PhysicalAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,EvaluatedRawFactor:null}&&
            miss.PhysicalAttack.ExternalSeedBefore==miss.PhysicalAttack.ExternalSeedAfter&&
            Invalid(s=>Replace(s,c=>c with{FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip}))&&
            Invalid(s=>Replace(s,c=>c with{FollowupImpact=null}))&&
            BladeRootEnduranceDefinitions.Find(11038)!.Followup==MobileBladeRootCombatContract.DamoFollowup&&
            MobileBladeRootCombatContract.DamoFollowup.DelayAcceptedCoreFrames==18&&
            BladeRootEnduranceDefinitions.Find(11038)==BladeRootEnduranceDefinitions.Catalog10All.Single(d=>d.SourceSkillId==31)&&
            original==JsonSerializer.Serialize(state,BusinessStore.Json),
            "private1910-miss-no-external-draw-skip-incomplete-normal-and-Damo18-preserved");
        return checks;
    }
}
