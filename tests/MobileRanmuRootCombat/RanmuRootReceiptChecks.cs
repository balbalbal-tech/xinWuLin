using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

// Once after27 has naturally hit twice non-lethally, the old three roots
// were accepted, and an existing root naturally killed the target. No MP refill.
// Negative edits and deterministic miss probes use private clones only.
internal static class RanmuRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string before=JsonSerializer.Serialize(state,BusinessStore.Json);
        var completed=state.MobileTumoCasts![id].Casts.Where(c=>c.RootImpact is not null&&c.Status!="pending").ToArray();
        var ranmu=completed.Where(c=>c.SourceSkillId==27&&c.RootImpact!.Trace is{Outcome:"hit",HpAfter:>0}).ToArray();
        if(ranmu.Length<2||!new[]{2359,2360,24}.All(skill=>completed.Any(c=>c.SourceSkillId==skill))||
           !completed.Any(c=>c.RootImpact!.Trace is{Outcome:"hit",HpAfter:0}))
            throw new InvalidOperationException("ranmu_checks_require_real_four_roots_and_two_nonlethal27_hits");
        var chosen=ranmu[0];var snapshot=chosen.PhysicalAttack!;var impact=chosen.RootImpact!;
        var sample=impact.Trace.PhysicalAttack!;var health=MobileBladeRootEnduranceContract.TargetHealth;
        int checks=0;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException("ranmu_root_clone:"+name);checks++;Console.WriteLine("PASS ranmu-root-clone "+name);}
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
            catch(InvalidDataException){return true;}catch(NotSupportedException){return true;}
        }
        bool NoMutationReject(OnlineState clone,Action action,string? exactCode=null)
        {
            string saved=JsonSerializer.Serialize(clone,BusinessStore.Json);bool rejected=false;
            try{action();}catch(InvalidDataException e){rejected=exactCode is null||e.Message==exactCode;}
            catch(InvalidOperationException e){rejected=exactCode is null||e.Message==exactCode;}
            return rejected&&saved==JsonSerializer.Serialize(clone,BusinessStore.Json);
        }
        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        Check(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(exact)&&MobileTumoDemoPolicy.CastVersion(exact)==11&&
            exact.MobileBladeRootCombats![id].Version==11&&exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&
            completed.Where(c=>c.SourceSkillId is 2359 or 2360).All(c=>c.PhysicalAttack is null&&c.RootImpact!.Trace.PhysicalAttack is null)&&
            JsonSerializer.Serialize(exact,BusinessStore.Json)==before,"catalog5-v11-roundtrip-one-blade-four-roots");

        Check(Reject(s=>Replace(s,c=>c with{PhysicalAttack=null}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{WeaponGuid=snapshot.WeaponGuid+1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{ItemSeed=snapshot.ItemSeed^1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{Physical=snapshot.Physical with{Minimum=snapshot.Physical.Minimum+1}}})),
            "accepted-real-blade-and-projection-frozen");

        var replay=RanmuRootCombatArithmetic.Resolve(snapshot,impact.Trace.HpBefore,impact.Trace.SeedBefore,sample.ExternalSeedBefore,health);
        var rawWeapon=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(snapshot.PhysicalPacked);
        int expectedExternalDraws=(snapshot.Physical.Minimum==snapshot.Physical.Maximum?0:1)+(rawWeapon.Minimum==rawWeapon.Maximum?0:1);
        Check(replay==impact.Trace&&sample.SampledAttack is{} attack&&sample.SampledWeapon is not null&&
            sample.EvaluatedRawFactor==checked(attack*200)/100&&impact.Trace.RawFactor==sample.EvaluatedRawFactor&&
            sample.MaximumOverrideDraw is{Passed:false}&&sample.MidpointOverrideDraw is{Passed:false}&&
            sample.ExternalDrawCount==expectedExternalDraws&&
            impact.Trace.DrawCount==5,"real-X200-source-order-two-RNG-replay");

        Check(Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{ExternalSeedBefore=sample.ExternalSeedBefore^1}}}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{SampledAttack=sample.SampledAttack+1}}}}))&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{ExternalDrawCount=rng.ExternalDrawCount+1};})&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{InitialExternalSeed=null};}),
            "sample-seeds-values-and-owner-count-required");

        Check(chosen.ManaCost==5&&chosen.MpAfter==chosen.MpBefore-5&&
            completed.All(c=>c.ManaCost==(c.SourceSkillId==27?5:c.SourceSkillId==24?2:1)&&c.MpAfter==c.MpBefore-c.ManaCost)&&
            Reject(s=>Replace(s,c=>c with{ManaCost=1}))&&
            Reject(s=>Replace(s,c=>c with{ConfigurationDigest=BladeRootCombatDefinitions.Ranmu.ConfigurationDigest}))&&
            Reject(s=>Replace(s,c=>c with{DefinitionId=MobileBladeRootCombatContract.TumoDefinitionId})),
            "source-MP5-and-four-exact-source-costs-and-world-digests");

        bool Old(int version,string runtime,string hash)
        {
            var old=Clone();old.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};
            return MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(old)&&NoMutationReject(old,
                ()=>MobileTumoDemoPolicy.Open(old,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);
        }
        Check(MobileBladeRootCombatPolicy.LegacyHash=="664079bef47caca285186873a4ff32bc7799412fe63eb16a45f5783d7b57bc94"&&
            MobileBladeRootCombatPolicy.LegacyFieldHash=="ec7578ef1905f09323639543a5fece2cf7ee4655dbfe5506ed31f5eb2892f903"&&
            MobileBladeRootCombatPolicy.LegacyEnduranceHash=="eae31a419bbbb3e728b9b3a5e4772748821c5026ce5c2a4d55f0b2620711e2d3"&&
            Old(3,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyHash)&&
            Old(4,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyFieldHash)&&
            Old(5,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyEnduranceHash)&&
            MobileBladeRootCombatPolicy.LegacyCatalog4Hash=="4bd8950367064246a5469754ab4150b268172403a7ad3f033e1bf960be782bb0"&&
            MobileBladeRootCombatPolicy.LegacyCatalog4FieldHash=="c5a1c286808a7fd4f92f19e8f6dcaa3f781d7d65fa90b6aacd96007dec2aefce"&&
            MobileBladeRootCombatPolicy.LegacyCatalog4EnduranceHash=="1279060d5637284c65ac97420beaa2254d1ab7d58816af348520cd77207eb042"&&
            Old(6,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog4Hash)&&
            Old(7,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog4FieldHash)&&
            Old(8,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog4EnduranceHash),
            "six-sealed-legacy-hashes-exact-new-fresh-message-no-migration");

        uint missSeed=Enumerable.Range(0,100).Select(x=>(uint)x).First(seed=>!TrainingArithmetic.DrawProbability(seed,95).Passed);
        var miss=RanmuRootCombatArithmetic.Resolve(snapshot,1440,missSeed,sample.ExternalSeedBefore,health);
        var old24=ZhanmoRootCombatArithmetic.Resolve(snapshot,impact.Trace.HpBefore,impact.Trace.SeedBefore,sample.ExternalSeedBefore,health);
        bool UnknownSourceRejects()
        {
            try{ZhanmoRootCombatArithmetic.ResolveSource(26,snapshot,1440,missSeed,sample.ExternalSeedBefore,health);return false;}
            catch(NotSupportedException){return true;}
        }
        Check(miss is{Outcome:"miss",Damage:0,DrawCount:1,RawFactor:null}&&miss.PhysicalAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,EvaluatedRawFactor:null}&&
            miss.PhysicalAttack.ExternalSeedBefore==miss.PhysicalAttack.ExternalSeedAfter&&UnknownSourceRejects()&&
            replay.Contract==RanmuRootCombatArithmetic.Contract&&old24.Contract==ZhanmoRootCombatArithmetic.Contract&&
            old24.PhysicalAttack is{} oldSample&&oldSample.SampledAttack is int oldAttack&&
            old24.RawFactor==checked(oldAttack*180)/100&&
            (oldSample with{EvaluatedRawFactor=null})==(sample with{EvaluatedRawFactor=null})&&
            old24.SeedAfter==replay.SeedAfter&&old24.DrawCount==replay.DrawCount&&
            completed.Where(c=>c.SourceSkillId!=27).All(c=>
            {
                var t=c.RootImpact!.Trace;
                return c.SourceSkillId==24?
                    ZhanmoRootCombatArithmetic.Resolve(c.PhysicalAttack!,t.HpBefore,t.SeedBefore,t.PhysicalAttack!.ExternalSeedBefore,health)==t:
                    BladeRootCombatArithmetic.Resolve(t.SourceSkillId,t.DisplaySkillId,t.SkillLevel,t.ActualPlayerLevel,t.ActualPlayerRoute,t.HpBefore,t.SeedBefore,health)==t;
            }),"pure-miss-and-closed-source-specs-share-draws-but-preserve-X180-and-old-roots");

        var unequipped=Clone();MobileTumoEquipmentPolicy.StageSwap(unequipped,id,10,uint.MaxValue,false);MobileTumoDemoPolicy.Validate(unequipped);
        var duplicate=Clone();
        Check(unequipped.MobileTumoCasts![id]==state.MobileTumoCasts![id]||
            JsonSerializer.Serialize(unequipped.MobileTumoCasts[id],BusinessStore.Json)==JsonSerializer.Serialize(state.MobileTumoCasts![id],BusinessStore.Json),
            "completed-source-snapshot-survives-later-legal-unequip");
        if(!NoMutationReject(duplicate,()=>MobileBladeRootCombatPolicy.StageImpact(duplicate,id,duplicate.AdventurePlayers[id].CharacterGeneration,
            chosen.Sequence,impact.ResolvedMs,impact.Frame,impact.TargetSessionEpoch,impact.TargetCreation,impact.TargetRevision,impact.Trace.HpBefore,chosen.TargetUid))||
           JsonSerializer.Serialize(state,BusinessStore.Json)!=before)throw new InvalidOperationException("ranmu_live_or_duplicate_mutation");
        return checks;
    }
}
