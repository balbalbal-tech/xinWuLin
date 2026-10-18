using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

// Once in the real finite chain after24 has naturally hit twice non-lethally,
// both old roots were actually accepted, and a later root killed the target.
// Negative edits and deterministic miss probes use private clones only.
internal static class ZhanmoRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string before=JsonSerializer.Serialize(state,BusinessStore.Json);
        var completed=state.MobileTumoCasts![id].Casts.Where(c=>c.RootImpact is not null&&c.Status!="pending").ToArray();
        var zhanmo=completed.Where(c=>c.SourceSkillId==24&&c.RootImpact!.Trace is{Outcome:"hit",HpAfter:>0}).ToArray();
        if(zhanmo.Length<2||!new[]{2359,2360}.All(skill=>completed.Any(c=>c.SourceSkillId==skill))||
           !completed.Any(c=>c.RootImpact!.Trace is{Outcome:"hit",HpAfter:0}))
            throw new InvalidOperationException("zhanmo_checks_require_real_three_roots_and_two_nonlethal24_hits");
        var chosen=zhanmo[0];var snapshot=chosen.PhysicalAttack!;var impact=chosen.RootImpact!;
        var sample=impact.Trace.PhysicalAttack!;var health=MobileBladeRootEnduranceContract.TargetHealth;
        int checks=0;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException("zhanmo_root_clone:"+name);checks++;Console.WriteLine("PASS zhanmo-root-clone "+name);}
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
        Check(MobileBladeRootCombatPolicy.EnduranceWorldEnabled(exact)&&MobileTumoDemoPolicy.CastVersion(exact)==8&&
            exact.MobileBladeRootCombats![id].Version==8&&exact.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&
            completed.Where(c=>c.SourceSkillId!=24).All(c=>c.PhysicalAttack is null&&c.RootImpact!.Trace.PhysicalAttack is null)&&
            JsonSerializer.Serialize(exact,BusinessStore.Json)==before,"catalog4-v8-roundtrip-one-blade-three-roots");

        Check(Reject(s=>Replace(s,c=>c with{PhysicalAttack=null}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{WeaponGuid=snapshot.WeaponGuid+1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{ItemSeed=snapshot.ItemSeed^1}}))&&
            Reject(s=>Replace(s,c=>c with{PhysicalAttack=snapshot with{Physical=snapshot.Physical with{Minimum=snapshot.Physical.Minimum+1}}})),
            "accepted-real-blade-and-projection-frozen");

        var replay=ZhanmoRootCombatArithmetic.Resolve(snapshot,impact.Trace.HpBefore,impact.Trace.SeedBefore,sample.ExternalSeedBefore,health);
        var rawWeapon=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.DecodePair(snapshot.PhysicalPacked);
        int expectedExternalDraws=(snapshot.Physical.Minimum==snapshot.Physical.Maximum?0:1)+(rawWeapon.Minimum==rawWeapon.Maximum?0:1);
        Check(replay==impact.Trace&&sample.SampledAttack is{} attack&&sample.SampledWeapon is not null&&
            sample.EvaluatedRawFactor==checked(attack*180)/100&&impact.Trace.RawFactor==sample.EvaluatedRawFactor&&
            sample.MaximumOverrideDraw is{Passed:false}&&sample.MidpointOverrideDraw is{Passed:false}&&
            sample.ExternalDrawCount==expectedExternalDraws&&
            impact.Trace.DrawCount==5,"real-X180-source-order-two-RNG-replay");

        Check(Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{ExternalSeedBefore=sample.ExternalSeedBefore^1}}}}))&&
            Reject(s=>Replace(s,c=>c with{RootImpact=impact with{Trace=impact.Trace with{PhysicalAttack=sample with{SampledAttack=sample.SampledAttack+1}}}}))&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{ExternalDrawCount=rng.ExternalDrawCount+1};})&&
            Reject(s=>{var rng=s.MobileBladeRootCombats![id];s.MobileBladeRootCombats[id]=rng with{InitialExternalSeed=null};}),
            "sample-seeds-values-and-owner-count-required");

        Check(chosen.ManaCost==2&&chosen.MpAfter==chosen.MpBefore-2&&
            completed.Where(c=>c.SourceSkillId!=24).All(c=>c.ManaCost==1&&c.MpAfter==c.MpBefore-1)&&
            Reject(s=>Replace(s,c=>c with{ManaCost=1}))&&
            Reject(s=>Replace(s,c=>c with{ConfigurationDigest=BladeRootCombatDefinitions.Zhanmo.ConfigurationDigest}))&&
            Reject(s=>Replace(s,c=>c with{DefinitionId=MobileBladeRootCombatContract.TumoDefinitionId})),
            "source-MP2-and-world-config-not-old-MP1");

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
            Old(5,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyEnduranceHash),
            "three-sealed-legacy-hashes-exact-new-fresh-message-no-migration");

        uint missSeed=Enumerable.Range(0,100).Select(x=>(uint)x).First(seed=>!TrainingArithmetic.DrawProbability(seed,95).Passed);
        var miss=ZhanmoRootCombatArithmetic.Resolve(snapshot,1440,missSeed,sample.ExternalSeedBefore,health);
        Check(miss is{Outcome:"miss",Damage:0,DrawCount:1,RawFactor:null}&&miss.PhysicalAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,EvaluatedRawFactor:null}&&
            miss.PhysicalAttack.ExternalSeedBefore==miss.PhysicalAttack.ExternalSeedAfter&&
            completed.Where(c=>c.SourceSkillId!=24).All(c=>
            {
                var t=c.RootImpact!.Trace;
                return BladeRootCombatArithmetic.Resolve(t.SourceSkillId,t.DisplaySkillId,t.SkillLevel,t.ActualPlayerLevel,t.ActualPlayerRoute,t.HpBefore,t.SeedBefore,health)==t;
            }),"pure-miss-skips-attack-draws-and-old-root-arithmetic-unchanged");

        var unequipped=Clone();MobileTumoEquipmentPolicy.StageSwap(unequipped,id,10,uint.MaxValue,false);MobileTumoDemoPolicy.Validate(unequipped);
        var duplicate=Clone();
        Check(unequipped.MobileTumoCasts![id]==state.MobileTumoCasts![id]||
            JsonSerializer.Serialize(unequipped.MobileTumoCasts[id],BusinessStore.Json)==JsonSerializer.Serialize(state.MobileTumoCasts![id],BusinessStore.Json),
            "completed-source-snapshot-survives-later-legal-unequip");
        if(!NoMutationReject(duplicate,()=>MobileBladeRootCombatPolicy.StageImpact(duplicate,id,duplicate.AdventurePlayers[id].CharacterGeneration,
            chosen.Sequence,impact.ResolvedMs,impact.Frame,impact.TargetSessionEpoch,impact.TargetCreation,impact.TargetRevision,impact.Trace.HpBefore,chosen.TargetUid))||
           JsonSerializer.Serialize(state,BusinessStore.Json)!=before)throw new InvalidOperationException("zhanmo_live_or_duplicate_mutation");
        return checks;
    }
}
