using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

// Called once inside the real finite TCP after both skills have naturally hit
// non-lethally and a later root has killed this same practice target. Negative
// edits only affect private clones. No live seed or HP is set by this helper.
internal static class BladeRootEnduranceReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string before=JsonSerializer.Serialize(state,BusinessStore.Json);
        var completed=state.MobileTumoCasts![id].Casts.Where(c=>c.RootImpact is not null&&c.Status!="pending").ToArray();
        if(!new[]{2359,2360}.All(skill=>completed.Any(c=>c.SourceSkillId==skill&&c.RootImpact!.Trace is{Outcome:"hit",HpAfter:>0}))||
           !completed.Any(c=>c.RootImpact!.Trace is{Outcome:"hit",HpAfter:0}))
            throw new InvalidOperationException("endurance_checks_require_two_nonlethal_skills_and_natural_death");
        var chosen=completed.First(c=>c.RootImpact!.Trace is{Outcome:"hit",HpAfter:>0});
        var health=MobileBladeRootEnduranceContract.TargetHealth;
        int checks=0;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException("blade_root_endurance_clone:"+name);checks++;Console.WriteLine("PASS blade-root-endurance-clone "+name);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        void Replace(OnlineState next,Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {
            var owner=next.MobileTumoCasts![id];var values=owner.Casts.ToList();int index=checked((int)chosen.Sequence-1);
            values[index]=edit(values[index]);next.MobileTumoCasts[id]=owner with{Casts=values};
        }
        bool Reject(Action<OnlineState> edit)
        {
            var clone=Clone();edit(clone);
            try{MobileTumoDemoPolicy.Validate(clone);return false;}
            catch(InvalidDataException){return true;}
            catch(NotSupportedException){return true;}
        }
        bool NoMutationReject(OnlineState clone,Action action)
        {
            string snapshot=JsonSerializer.Serialize(clone,BusinessStore.Json);bool rejected=false;
            try{action();}catch(InvalidDataException){rejected=true;}catch(InvalidOperationException){rejected=true;}
            return rejected&&snapshot==JsonSerializer.Serialize(clone,BusinessStore.Json);
        }

        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        Check(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(exact)&&!MobileBladeRootCombatPolicy.SingleWorldEnabled(exact)&&
            !MobileBladeRootCombatPolicy.FieldWorldEnabled(exact)&&MobileTumoDemoPolicy.CastVersion(exact)==5&&
            exact.MobileBladeRootCombats![id].Version==5&&exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&
            completed.All(c=>c.TargetUid==28732&&c.TargetHealth==health&&c.RootImpact!.TargetHealth==health&&c.RootImpact.MaximumHp==1440)&&
            JsonSerializer.Serialize(exact,BusinessStore.Json)==before,"v5-roundtrip-one-blade-health1440");

        Check(Reject(s=>Replace(s,c=>c with{TargetHealth=null}))&&
            new[]{health with{Id="unknown"},health with{Version=2},health with{BaseHp=145},health with{Multiplier=9},health with{MaxHp=144}}.
                All(wrong=>Reject(s=>Replace(s,c=>c with{TargetHealth=wrong}))),"accepted-complete-policy-required");

        Check(Reject(s=>Replace(s,c=>c with{TargetUid=null}))&&Reject(s=>Replace(s,c=>c with{TargetUid=28782}))&&
            Reject(s=>Replace(s,c=>c with{TargetSessionEpoch=null}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetUid=28782}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetCreation=c.TargetCreation+1}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetSessionEpoch=new string('A',31)}})),
            "single28732-epoch-creation-frozen");

        bool SameDefinitionExceptDigest(MobileBladeActionDefinition definition)
        {
            var old=BladeRootCombatDefinitions.Find(definition.DisplaySkillId)!;
            return definition.ConfigurationDigest!=old.ConfigurationDigest&&(definition with{ConfigurationDigest=old.ConfigurationDigest})==old;
        }
        Check(BladeRootEnduranceDefinitions.All.All(SameDefinitionExceptDigest)&&
            Reject(s=>Replace(s,c=>c with{ConfigurationDigest=BladeRootCombatDefinitions.Find(c.DisplaySkillId!.Value)!.ConfigurationDigest}))&&
            Reject(s=>Replace(s,c=>c with{SourceSkillId=c.SourceSkillId==2359?2360:2359}))&&
            Reject(s=>Replace(s,c=>c with{ManaCost=8})),"new-config-digest-same-source-stage-mp1");

        bool ReplayReject(bool wrongHealth)
        {
            var replay=Clone();if(wrongHealth)Replace(replay,c=>c with{TargetHealth=health with{MaxHp=144}});
            return NoMutationReject(replay,()=>MobileTumoDemoPolicy.StageAccept(replay,id,replay.AdventurePlayers[id].CharacterGeneration,
                chosen.OperationId,chosen.RequestHash,chosen.Serial,chosen.AcceptedMs,chosen.MpBefore,chosen.MaxMp,
                chosen.TargetCreation+(wrongHealth?0:1),MobileTumoDemoPolicy.DefinitionFor(replay,chosen),chosen.TargetSessionEpoch,chosen.TargetUid));
        }
        Check(ReplayReject(false)&&ReplayReject(true),"replay-policy-or-creation-conflict-no-mutation");

        Check(Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{TargetHealth=null}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{MaximumHp=144}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{Trace=c.RootImpact!.Trace with{Damage=c.RootImpact!.Trace.Damage+1}}}))&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{DrawCount=rng.DrawCount+1};}),
            "impact-policy-max-and-arithmetic-rng-exact");

        bool OldReject(int version,string runtime,string hash)
        {
            var old=Clone();old.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};
            return NoMutationReject(old,()=>MobileTumoDemoPolicy.Open(old,true,true,true,false,true));
        }
        var current=Clone();
        Check(OldReject(3,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.Hash)&&
            OldReject(4,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.FieldHash)&&
            NoMutationReject(current,()=>MobileTumoDemoPolicy.Open(current,true,true,true))&&
            NoMutationReject(current,()=>MobileTumoDemoPolicy.Open(current,true,true,true,true)),"fresh-v5-no-old-marker-migration");

        var trace=chosen.RootImpact!.Trace;
        var replayed=BladeRootCombatArithmetic.Resolve(trace.SourceSkillId,trace.DisplaySkillId,trace.SkillLevel,
            trace.ActualPlayerLevel,trace.ActualPlayerRoute,trace.HpBefore,trace.SeedBefore,health);
        bool oldBound=false,unknownPolicy=false;
        try{_ = BladeRootCombatArithmetic.Resolve(2359,1038,1,1,0,1440,trace.SeedBefore);}
        catch(NotSupportedException){oldBound=true;}
        try{_ = BladeRootCombatArithmetic.Resolve(2359,1038,1,1,0,1440,trace.SeedBefore,health with{Multiplier=11});}
        catch(NotSupportedException){unknownPolicy=true;}
        // Replay the recorded draw only. Neither this pure projection nor cold
        // ledger validation has a live creature object/health-lease to publish.
        Check(replayed==trace&&oldBound&&unknownPolicy&&JsonSerializer.Serialize(state,BusinessStore.Json)==before,
            "recorded-draw-replay-old144-bound-live-unchanged");
        return checks;
    }
}
