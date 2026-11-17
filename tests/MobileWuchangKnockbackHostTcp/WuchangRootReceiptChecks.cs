using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

// Once after28 has naturally hit twice non-lethally, the old five roots
// were accepted, and an existing root naturally killed the target. No MP refill.
// Negative edits and deterministic miss probes use private clones only.
internal static class WuchangRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string before=JsonSerializer.Serialize(state,BusinessStore.Json);
        var completed=state.MobileTumoCasts![id].Casts.Where(c=>c.RootImpact is not null&&c.Status!="pending").ToArray();
        var wuchang=completed.Where(c=>c.SourceSkillId==28&&c.RootImpact!.Trace is{Outcome:"hit",HpAfter:>0}).ToArray();
        if(wuchang.Length<2||!new[]{2359,2360,24,27,25}.All(skill=>completed.Any(c=>c.SourceSkillId==skill))||
           !completed.Any(c=>c.RootImpact!.Trace is{Outcome:"hit",HpAfter:0}))
            throw new InvalidOperationException("wuchang_checks_require_real_six_roots_and_two_nonlethal28_hits");
        var chosen=wuchang[0];var snapshot=chosen.PhysicalAttack!;var impact=chosen.RootImpact!;
        var sample=impact.Trace.PhysicalAttack!;var health=MobileBladeRootEnduranceContract.TargetHealth;
        int checks=0;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException("wuchang_root_clone:"+name);checks++;Console.WriteLine("PASS wuchang-root-clone "+name);}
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
        Check(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(exact)&&MobileTumoDemoPolicy.CastVersion(exact)==MobileWuchangKnockbackProfileContract.WorldVersion&&
            exact.MobileBladeRootCombats![id].Version==MobileWuchangKnockbackProfileContract.WorldVersion&&exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&
            completed.Where(c=>c.SourceSkillId is 2359 or 2360).All(c=>c.PhysicalAttack is null&&c.RootImpact!.Trace.PhysicalAttack is null)&&
            JsonSerializer.Serialize(exact,BusinessStore.Json)==before,"catalog7-v65-world-and-blade-ledger-roundtrip-one-blade-six-roots");

        Check(Reject(s=>Replace(s,c=>c with{PhysicalAttack=null}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{WeaponGuid=snapshot.WeaponGuid+1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{ItemSeed=snapshot.ItemSeed^1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{Physical=snapshot.Physical with{Minimum=snapshot.Physical.Minimum+1}}})),
            "accepted-real-blade-and-projection-frozen");

        var replay=WuchangRootCombatArithmetic.Resolve(snapshot,impact.Trace.HpBefore,impact.Trace.SeedBefore,sample.ExternalSeedBefore,health);
        var rawWeapon=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(snapshot.PhysicalPacked);
        int expectedExternalDraws=(snapshot.Physical.Minimum==snapshot.Physical.Maximum?0:1)+(rawWeapon.Minimum==rawWeapon.Maximum?0:1);
        bool replayMatches=replay==(impact.Trace with{DachengPassive=null})&&impact.Trace.DachengPassive is{SourceSkillId:30,Active:true};
        bool attackMatches=sample.SampledAttack is{} attack&&sample.EvaluatedRawFactor==checked(attack*140)/100&&impact.Trace.RawFactor==sample.EvaluatedRawFactor;
        bool overrideDraws=sample.MaximumOverrideDraw is{Passed:false}&&sample.MidpointOverrideDraw is{Passed:false};
        bool externalDraws=sample.ExternalDrawCount==expectedExternalDraws&&impact.Trace.DrawCount==5;
        Check(replayMatches&&attackMatches&&sample.SampledWeapon is not null&&
            overrideDraws&&externalDraws,"real-X140-source-order-two-RNG-replay");

        Check(Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{ExternalSeedBefore=sample.ExternalSeedBefore^1}}}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{SampledAttack=sample.SampledAttack+1}}}}))&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{ExternalDrawCount=rng.ExternalDrawCount+1};})&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{InitialExternalSeed=null};}),
            "sample-seeds-values-and-owner-count-required");

        Check(chosen.ManaCost==6&&chosen.MpAfter==chosen.MpBefore-6&&
            completed.All(c=>c.ManaCost==(c.SourceSkillId==28?6:c.SourceSkillId==25?3:c.SourceSkillId==27?5:c.SourceSkillId==24?2:1)&&c.MpAfter==c.MpBefore-c.ManaCost)&&
            Reject(s=>Replace(s,c=>c with{ManaCost=1}))&&
            Reject(s=>Replace(s,c=>c with{ConfigurationDigest=BladeRootCombatDefinitions.Find(11041)!.ConfigurationDigest}))&&
            Reject(s=>Replace(s,c=>c with{DefinitionId=MobileBladeRootCombatContract.TumoDefinitionId})),
            "source-MP6-and-six-exact-source-costs-and-world-digests");

        bool Old(int version,string runtime,string hash)
        {
            var old=Clone();old.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};
            bool legacy=MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(old),rejected=NoMutationReject(old,
                ()=>MobileTumoDemoPolicy.Open(old,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);
            return legacy&&rejected;
        }
        Check(MobileBladeRootCombatPolicy.LegacyHash=="664079bef47caca285186873a4ff32bc7799412fe63eb16a45f5783d7b57bc94"&&
            MobileBladeRootCombatPolicy.LegacyFieldHash=="ec7578ef1905f09323639543a5fece2cf7ee4655dbfe5506ed31f5eb2892f903"&&
            MobileBladeRootCombatPolicy.LegacyEnduranceHash=="ab6d67bec830d81e49850b3fe7f88460c3522fa0313f369d8360a5bb371a7ed7"&&
            Old(3,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyHash)&&
            Old(4,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyFieldHash)&&
            Old(5,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyEnduranceHash)&&
            MobileBladeRootCombatPolicy.LegacyCatalog4Hash=="4bd8950367064246a5469754ab4150b268172403a7ad3f033e1bf960be782bb0"&&
            MobileBladeRootCombatPolicy.LegacyCatalog4FieldHash=="c5a1c286808a7fd4f92f19e8f6dcaa3f781d7d65fa90b6aacd96007dec2aefce"&&
            MobileBladeRootCombatPolicy.LegacyCatalog4EnduranceHash=="65ddd499860152b77c0babad2cf2160da2d3c769f21205d4e57200c8889cfe3f"&&
            Old(6,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog4Hash)&&
            Old(7,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog4FieldHash)&&
            Old(8,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog4EnduranceHash)&&
            MobileBladeRootCombatPolicy.LegacyCatalog5Hash=="64229a1c48e66cd123ce09f7ae72fc9405a165c857b50a821ee575f17b53703e"&&
            MobileBladeRootCombatPolicy.LegacyCatalog5FieldHash=="4c136ae714ed5ae9d20cb73c5c60ea30e9d8f597b8d993c095159f75db1a77ac"&&
            MobileBladeRootCombatPolicy.LegacyCatalog5EnduranceHash=="868ad8692bc18b1e8c7f0597738ab7ec1abff6cc38ee93be649f9415ef1d5c2c"&&
            Old(9,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog5Hash)&&
            Old(10,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog5FieldHash)&&
            Old(11,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog5EnduranceHash)&&
            MobileBladeRootCombatPolicy.LegacyCatalog6Hash=="689449b7ba47f5d52fb3c3ad61814370118d554f2c101f1c2d9a2b99575a9d82"&&
            MobileBladeRootCombatPolicy.LegacyCatalog6FieldHash=="39fcd5aad1bdeb5905c294acf139d82e6d0049b9e1dfc750c63503a3ce338df1"&&
            MobileBladeRootCombatPolicy.LegacyCatalog6EnduranceHash=="094a0024a913df6ca443cd41b19c8372d73fc95b4781ecfd60fe21d31b9b49bc"&&
            Old(12,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog6Hash)&&
            Old(13,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog6FieldHash)&&
            Old(14,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog6EnduranceHash),
            "twelve-sealed-legacy-hashes-exact-new-fresh-message-no-migration");

        uint missSeed=Enumerable.Range(0,100).Select(x=>(uint)x).First(seed=>!TrainingArithmetic.DrawProbability(seed,95).Passed);
        var miss=WuchangRootCombatArithmetic.Resolve(snapshot,health.MaxHp,missSeed,sample.ExternalSeedBefore,health);
        var old24=ZhanmoRootCombatArithmetic.Resolve(snapshot,impact.Trace.HpBefore,impact.Trace.SeedBefore,sample.ExternalSeedBefore,health);
        bool UnknownSourceRejects()
        {
            try{ZhanmoRootCombatArithmetic.ResolveSource(26,snapshot,health.MaxHp,missSeed,sample.ExternalSeedBefore,health);return false;}
            catch(NotSupportedException){return true;}
        }
        Check(miss is{Outcome:"miss",Damage:0,DrawCount:1,RawFactor:null}&&miss.PhysicalAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,EvaluatedRawFactor:null}&&
            miss.PhysicalAttack.ExternalSeedBefore==miss.PhysicalAttack.ExternalSeedAfter&&UnknownSourceRejects()&&
            replay.Contract==WuchangRootCombatArithmetic.Contract&&old24.Contract==ZhanmoRootCombatArithmetic.Contract&&
            old24.PhysicalAttack is{} oldSample&&oldSample.SampledAttack is int oldAttack&&
            old24.RawFactor==checked(oldAttack*180)/100&&
            (oldSample with{EvaluatedRawFactor=null})==(sample with{EvaluatedRawFactor=null})&&
            old24.SeedAfter==replay.SeedAfter&&old24.DrawCount==replay.DrawCount&&
            completed.Where(c=>c.SourceSkillId!=28).All(c=>
            {
                var t=c.RootImpact!.Trace;
                return c.SourceSkillId is int physicalSource && (physicalSource is 24 or 27 or 25)?
                    ZhanmoRootCombatArithmetic.ResolveSource(physicalSource,c.PhysicalAttack!,t.HpBefore,t.SeedBefore,t.PhysicalAttack!.ExternalSeedBefore,health,t.DachengPassive)==t:
                    BladeRootCombatArithmetic.Resolve(t.SourceSkillId,t.DisplaySkillId,t.SkillLevel,t.ActualPlayerLevel,t.ActualPlayerRoute,t.HpBefore,t.SeedBefore,health,t.DachengPassive)==t;
            }),"pure-miss-and-closed-source-specs-share-draws-but-preserve-24X180-and-old-roots");

        var unequipped=Clone();MobileTumoEquipmentPolicy.StageSwap(unequipped,id,10,uint.MaxValue,false);MobileTumoDemoPolicy.Validate(unequipped);
        var duplicate=Clone();
        Check(unequipped.MobileTumoCasts![id]==state.MobileTumoCasts![id]||
            JsonSerializer.Serialize(unequipped.MobileTumoCasts[id],BusinessStore.Json)==JsonSerializer.Serialize(state.MobileTumoCasts![id],BusinessStore.Json),
            "completed-source-snapshot-survives-later-legal-unequip");
        string liveCombatBefore=JsonSerializer.Serialize(new
        {
            Casts=state.MobileTumoCasts![id],
            Rng=state.MobileBladeRootCombats![id]
        },BusinessStore.Json);
        bool duplicateRejectedWithoutCloneMutation=NoMutationReject(duplicate,()=>MobileBladeRootCombatPolicy.StageImpact(duplicate,id,duplicate.AdventurePlayers[id].CharacterGeneration,
            chosen.Sequence,impact.ResolvedMs,impact.Frame,impact.TargetSessionEpoch,impact.TargetCreation,impact.TargetRevision,impact.Trace.HpBefore,chosen.TargetUid));
        string liveCombatAfter=JsonSerializer.Serialize(new
        {
            Casts=state.MobileTumoCasts![id],
            Rng=state.MobileBladeRootCombats![id]
        },BusinessStore.Json);
        if(!duplicateRejectedWithoutCloneMutation||liveCombatAfter!=liveCombatBefore)
            throw new InvalidOperationException("wuchang_live_or_duplicate_mutation");
        return checks;
    }
}
