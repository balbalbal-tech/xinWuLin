using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

// Once after31 has naturally hit twice non-lethally, the old six roots
// were accepted, and an existing root naturally killed the target. No MP refill.
// Negative edits and deterministic miss probes use private clones only.
internal static class DamoRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string before=JsonSerializer.Serialize(state,BusinessStore.Json);
        var completed=state.MobileTumoCasts![id].Casts.Where(c=>c.RootImpact is not null&&c.Status!="pending").ToArray();
        var damo=completed.Where(c=>c.SourceSkillId==31&&c.RootImpact!.Trace is{Outcome:"hit",HpAfter:>0}).ToArray();
        if(damo.Length<2||!new[]{2359,2360,24,27,25,28}.All(skill=>completed.Any(c=>c.SourceSkillId==skill))||
           !completed.Any(c=>c.RootImpact!.Trace is{Outcome:"hit",HpAfter:0}))
            throw new InvalidOperationException("damo_checks_require_real_seven_roots_and_two_nonlethal31_hits");
        var chosen=damo[0];var snapshot=chosen.PhysicalAttack!;var impact=chosen.RootImpact!;
        var sample=impact.Trace.PhysicalAttack!;var health=MobileBladeRootEnduranceContract.TargetHealth;
        int checks=0;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException("damo_root_clone:"+name);checks++;Console.WriteLine("PASS damo-root-clone "+name);}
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
        Check(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(exact)&&MobileTumoDemoPolicy.CastVersion(exact)==20&&
            exact.MobileBladeRootCombats![id].Version==20&&exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&
            completed.Where(c=>c.SourceSkillId is 2359 or 2360).All(c=>c.PhysicalAttack is null&&c.RootImpact!.Trace.PhysicalAttack is null)&&
            JsonSerializer.Serialize(exact,BusinessStore.Json)==before,"catalog8-v20-roundtrip-one-blade-seven-roots");

        Check(Reject(s=>Replace(s,c=>c with{PhysicalAttack=null}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{WeaponGuid=snapshot.WeaponGuid+1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{ItemSeed=snapshot.ItemSeed^1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{Physical=snapshot.Physical with{Minimum=snapshot.Physical.Minimum+1}}})),
            "accepted-real-blade-and-projection-frozen");

        var replay=DamoRootCombatArithmetic.Resolve(snapshot,impact.Trace.HpBefore,impact.Trace.SeedBefore,sample.ExternalSeedBefore,health);
        var rawWeapon=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(snapshot.PhysicalPacked);
        int expectedExternalDraws=(snapshot.Physical.Minimum==snapshot.Physical.Maximum?0:1)+(rawWeapon.Minimum==rawWeapon.Maximum?0:1);
        Check(replay==impact.Trace&&sample.SampledAttack is{} attack&&sample.SampledWeapon is not null&&
            sample.EvaluatedRawFactor==checked(attack*120)/100&&impact.Trace.RawFactor==sample.EvaluatedRawFactor&&
            sample.MaximumOverrideDraw is{Passed:false}&&sample.MidpointOverrideDraw is{Passed:false}&&
            sample.ExternalDrawCount==expectedExternalDraws&&
            impact.Trace.DrawCount==5,"real-X120-source-order-two-RNG-replay");

        Check(Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{ExternalSeedBefore=sample.ExternalSeedBefore^1}}}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{SampledAttack=sample.SampledAttack+1}}}}))&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{ExternalDrawCount=rng.ExternalDrawCount+1};})&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{InitialExternalSeed=null};}),
            "sample-seeds-values-and-owner-count-required");

        Check(chosen.ManaCost==14&&chosen.MpAfter==chosen.MpBefore-14&&
            completed.All(c=>c.ManaCost==(c.SourceSkillId==31?14:c.SourceSkillId==28?6:c.SourceSkillId==25?3:c.SourceSkillId==27?5:c.SourceSkillId==24?2:1)&&c.MpAfter==c.MpBefore-c.ManaCost)&&
            Reject(s=>Replace(s,c=>c with{ManaCost=1}))&&
            Reject(s=>Replace(s,c=>c with{ConfigurationDigest=BladeRootCombatDefinitions.Find(11038)!.ConfigurationDigest}))&&
            Reject(s=>Replace(s,c=>c with{DefinitionId=MobileBladeRootCombatContract.TumoDefinitionId})),
            "source-MP14-and-seven-exact-source-costs-and-world-digests");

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
            Old(8,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog4EnduranceHash)&&
            MobileBladeRootCombatPolicy.LegacyCatalog5Hash=="64229a1c48e66cd123ce09f7ae72fc9405a165c857b50a821ee575f17b53703e"&&
            MobileBladeRootCombatPolicy.LegacyCatalog5FieldHash=="4c136ae714ed5ae9d20cb73c5c60ea30e9d8f597b8d993c095159f75db1a77ac"&&
            MobileBladeRootCombatPolicy.LegacyCatalog5EnduranceHash=="440bb67ed542c928f798bc75823dcce515e6e55972712b014af3b54afcd67452"&&
            Old(9,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog5Hash)&&
            Old(10,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog5FieldHash)&&
            Old(11,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog5EnduranceHash)&&
            MobileBladeRootCombatPolicy.LegacyCatalog6Hash=="689449b7ba47f5d52fb3c3ad61814370118d554f2c101f1c2d9a2b99575a9d82"&&
            MobileBladeRootCombatPolicy.LegacyCatalog6FieldHash=="39fcd5aad1bdeb5905c294acf139d82e6d0049b9e1dfc750c63503a3ce338df1"&&
            MobileBladeRootCombatPolicy.LegacyCatalog6EnduranceHash=="2e45da716dfd3f48c567a3238a9ca7ec74c53a4eacd898980ebfb5794dd9e72b"&&
            Old(12,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog6Hash)&&
            Old(13,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog6FieldHash)&&
            Old(14,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog6EnduranceHash)&&
            MobileBladeRootCombatPolicy.LegacyCatalog7Hash=="6ccc118cfa6992f384f4de962f6989ef865e303e4b16009fd091b4f4e2e044e5"&&
            MobileBladeRootCombatPolicy.LegacyCatalog7FieldHash=="5def22000cc808700d9a8a192d75e1e6cf1b9baa97b817d6136471658fdf3749"&&
            MobileBladeRootCombatPolicy.LegacyCatalog7EnduranceHash=="e87a61a9b170ff131afa9ed4b0f95d943383eac782c07fa6ddf9962e08d8ba48"&&
            Old(15,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog7Hash)&&
            Old(16,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog7FieldHash)&&
            Old(17,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog7EnduranceHash),
            "fifteen-sealed-legacy-hashes-exact-new-fresh-message-no-migration");

        uint missSeed=Enumerable.Range(0,100).Select(x=>(uint)x).First(seed=>!TrainingArithmetic.DrawProbability(seed,95).Passed);
        var miss=DamoRootCombatArithmetic.Resolve(snapshot,1440,missSeed,sample.ExternalSeedBefore,health);
        var old24=ZhanmoRootCombatArithmetic.Resolve(snapshot,impact.Trace.HpBefore,impact.Trace.SeedBefore,sample.ExternalSeedBefore,health);
        bool UnknownSourceRejects()
        {
            try{ZhanmoRootCombatArithmetic.ResolveSource(26,snapshot,1440,missSeed,sample.ExternalSeedBefore,health);return false;}
            catch(NotSupportedException){return true;}
        }
        Check(miss is{Outcome:"miss",Damage:0,DrawCount:1,RawFactor:null}&&miss.PhysicalAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,EvaluatedRawFactor:null}&&
            miss.PhysicalAttack.ExternalSeedBefore==miss.PhysicalAttack.ExternalSeedAfter&&UnknownSourceRejects()&&
            replay.Contract==DamoRootCombatArithmetic.Contract&&old24.Contract==ZhanmoRootCombatArithmetic.Contract&&
            old24.PhysicalAttack is{} oldSample&&oldSample.SampledAttack is int oldAttack&&
            old24.RawFactor==checked(oldAttack*180)/100&&
            (oldSample with{EvaluatedRawFactor=null})==(sample with{EvaluatedRawFactor=null})&&
            old24.SeedAfter==replay.SeedAfter&&old24.DrawCount==replay.DrawCount&&
            completed.Where(c=>c.SourceSkillId!=31).All(c=>
            {
                var t=c.RootImpact!.Trace;
                return c.SourceSkillId is int physicalSource && (physicalSource is 24 or 27 or 25 or 28)?
                    ZhanmoRootCombatArithmetic.ResolveSource(physicalSource,c.PhysicalAttack!,t.HpBefore,t.SeedBefore,t.PhysicalAttack!.ExternalSeedBefore,health)==t:
                    BladeRootCombatArithmetic.Resolve(t.SourceSkillId,t.DisplaySkillId,t.SkillLevel,t.ActualPlayerLevel,t.ActualPlayerRoute,t.HpBefore,t.SeedBefore,health)==t;
            }),"pure-miss-and-closed-source-specs-share-draws-but-preserve-24X180-and-old-roots");

        var unequipped=Clone();MobileTumoEquipmentPolicy.StageSwap(unequipped,id,10,uint.MaxValue,false);MobileTumoDemoPolicy.Validate(unequipped);
        var duplicate=Clone();
        Check(unequipped.MobileTumoCasts![id]==state.MobileTumoCasts![id]||
            JsonSerializer.Serialize(unequipped.MobileTumoCasts[id],BusinessStore.Json)==JsonSerializer.Serialize(state.MobileTumoCasts![id],BusinessStore.Json),
            "completed-source-snapshot-survives-later-legal-unequip");
        if(!NoMutationReject(duplicate,()=>MobileBladeRootCombatPolicy.StageImpact(duplicate,id,duplicate.AdventurePlayers[id].CharacterGeneration,
            chosen.Sequence,impact.ResolvedMs,impact.Frame,impact.TargetSessionEpoch,impact.TargetCreation,impact.TargetRevision,impact.Trace.HpBefore,chosen.TargetUid))||
           JsonSerializer.Serialize(state,BusinessStore.Json)!=before)throw new InvalidOperationException("damo_live_or_duplicate_mutation");
        return checks;
    }
}
