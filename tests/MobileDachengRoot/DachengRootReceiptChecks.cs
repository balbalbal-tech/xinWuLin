using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

// One finite real31+172 and2359 chain supplies the receipts. Tampering and
// reinitialization checks below are private clones, never live gameplay changes.
internal static class DachengRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);int checks=0;
        var grant=MobileDachengPassiveContract.Grant;var owner=state.MobileDachengPassives![id];
        var casts=state.MobileTumoCasts![id].Casts;
        var damo=casts.Single(c=>c.SourceSkillId==31&&c.Status=="resolved");
        var tumo=casts.Single(c=>c.SourceSkillId==2359&&c.Status=="resolved");
        var impacts=casts.SelectMany(c=>new[]{c.RootImpact,c.FollowupImpact}).OfType<StoredMobileBladeRootImpact>().ToArray();
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException("dacheng-root-clone:"+name);checks++;Console.WriteLine("PASS dacheng-root-clone "+name);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        bool Invalid(Action<OnlineState> edit)
        {var s=Clone();edit(s);try{MobileTumoDemoPolicy.Validate(s);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException){return true;}}
        bool RejectNoMutation(OnlineState s,Action action,string? error=null)
        {string before=JsonSerializer.Serialize(s,BusinessStore.Json);bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException){rejected=error is null||e.Message==error;}return rejected&&before==JsonSerializer.Serialize(s,BusinessStore.Json);}
        void Replace(OnlineState s,Func<StoredMobileTumoCast,StoredMobileTumoCast> f)
        {var ledger=s.MobileTumoCasts![id];s.MobileTumoCasts[id]=ledger with{Casts=ledger.Casts.Select(c=>c.Sequence==damo.Sequence?f(c):c).ToList()};}
        var cold=Clone();MobileTumoDemoPolicy.Validate(cold);
        Check(MobileTumoDemoPolicy.CastVersion(cold)==26&&MobileDachengPassivePolicy.Snapshot(cold,id)==grant&&
            owner.State is{Revision:2,Selected:true,Retired:false}&&owner.State.Baseline==new DachengBaseValues(100,100,100)&&
            owner.Generation==state.AdventurePlayers[id].CharacterGeneration&&owner.SourceSha256==DachengPassiveSource.ScriptSha256&&
            cold.MobileTumoWeapons![id]==state.MobileTumoWeapons![id]&&cold.MobileEquipmentPreviews.Count==0&&
            cold.AdventurePlayers[id].OrdinaryGrowth is null&&cold.Gameplay.Actors[id].Skills.Count==0&&original==JsonSerializer.Serialize(cold,BusinessStore.Json),
            "v26-source30-grant-rev2-one-true-blade-cold-exact-no-learning-growth-or-duplicate-items");
        Check(Invalid(s=>s.MobileDachengPassives![id]=owner with{Generation=owner.Generation+1})&&
            Invalid(s=>s.MobileDachengPassives![id]=owner with{SourceSha256=new string('0',64)})&&
            Invalid(s=>s.MobileDachengPassives![id]=owner with{State=owner.State with{Revision=3}})&&
            Invalid(s=>s.MobileDachengPassives![id]=owner with{State=owner.State with{Selected=false}})&&
            Invalid(s=>s.MobileDachengPassives![id]=owner with{State=owner.State with{Baseline=new(105,110,120)}})&&
            Invalid(s=>s.MobileDachengPassives!.Remove(id)),
            "owner-generation-source-selected-revision-passive-free-baseline-and-membership-required");
        Check(Invalid(s=>s.AdventurePlayers[id].MaxHp=100)&&
            Invalid(s=>{var m=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=m with{Resources=m.Resources with{MaxMp=100}};})&&
            Invalid(s=>{s.AdventurePlayers[id].Hp=106;var m=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=m with{Resources=m.Resources with{Hp=106}};})&&
            Invalid(s=>Replace(s,c=>c with{MaxMp=100})),
            "player-metric-and-accepted-real-maximums-must-agree-with-grant");
        bool Exact(StoredMobileBladeRootImpact i)
        {
            var t=i.Trace;var h=MobileBladeRootEnduranceContract.TargetHealth;
            var withGrant=t.PhysicalAttack is{} p?ZhanmoRootCombatArithmetic.ResolveSource(t.SourceSkillId,p.Snapshot,t.HpBefore,t.SeedBefore,p.ExternalSeedBefore,h,grant):
                BladeRootCombatArithmetic.Resolve(t.SourceSkillId,t.DisplaySkillId,t.SkillLevel,t.ActualPlayerLevel,t.ActualPlayerRoute,t.HpBefore,t.SeedBefore,h,grant);
            var old=t.PhysicalAttack is{} q?ZhanmoRootCombatArithmetic.ResolveSource(t.SourceSkillId,q.Snapshot,t.HpBefore,t.SeedBefore,q.ExternalSeedBefore,h):
                BladeRootCombatArithmetic.Resolve(t.SourceSkillId,t.DisplaySkillId,t.SkillLevel,t.ActualPlayerLevel,t.ActualPlayerRoute,t.HpBefore,t.SeedBefore,h);
            return t==withGrant&&(t with{DachengPassive=null})==old;
        }
        Check(casts.Count==2&&damo.FollowupImpact is not null&&impacts.Length==3&&
            casts.All(c=>c.DachengPassive==grant&&c.MaxMp==110&&c.MpAfter==c.MpBefore-c.ManaCost)&&
            damo.ManaCost==14&&tumo.ManaCost==1&&impacts.All(i=>i.Trace.DachengPassive==grant&&i.Trace.HitRate==95&&Exact(i))&&
            BladeRootCombatArithmetic.DachengAccuracy(grant)==120&&TrainingArithmetic.HitRate(new(120,0,0,0,10,10,5,95))==95,
            "actual31-172-and2359-freeze-input120-cap95-both-RNG-and-old-settlement-identical");
        Check(Invalid(s=>Replace(s,c=>c with{DachengPassive=null}))&&
            Invalid(s=>Replace(s,c=>c with{DachengPassive=grant with{Accuracy=100}}))&&
            Invalid(s=>Replace(s,c=>c with{RootImpact=c.RootImpact! with{Trace=c.RootImpact!.Trace with{DachengPassive=null}}}))&&
            Invalid(s=>Replace(s,c=>c with{FollowupImpact=c.FollowupImpact! with{Trace=c.FollowupImpact!.Trace with{DachengPassive=grant with{Revision=3}}}})),
            "accepted-and-each-ordinal-passive-snapshot-tamper-rejected");
        var replay=Clone();var resources=replay.MobileMetricRecords[id].Resources;
        var projected=NewDachengPassiveContributions.Project(owner.State,new(DachengKnownInt.FromKnown(resources.Hp),DachengKnownInt.FromKnown(resources.Mp)));
        var repeated=NewDachengPassiveContributions.Select(owner.State,owner.State.Owner,2,true,new(DachengKnownInt.FromKnown(resources.Hp),DachengKnownInt.FromKnown(resources.Mp)));
        var restored=Clone();restored.AdventurePlayers[id].Hp=104;var metric=restored.MobileMetricRecords[id];
        restored.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Hp=104,Mp=109}};
        string retained=JsonSerializer.Serialize(restored,BusinessStore.Json);MobileTumoDemoPolicy.Validate(restored);
        Check(projected.Hp==resources.Hp&&projected.Mp==resources.Mp&&projected.MaxHp==105&&projected.MaxMp==110&&
            retained==JsonSerializer.Serialize(restored,BusinessStore.Json)&&
            !repeated.Changed&&repeated.State==owner.State&&RejectNoMutation(replay,()=>MobileDachengPassivePolicy.InitializeFresh(replay,id)),
            "cold-project-and-idempotent-pure-select-do-not-refill-or-stack-and-live-regrant-rejected");
        bool Old(int version,string runtime,string hash)
        {var s=Clone();s.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};return MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(s)&&
            RejectNoMutation(s,()=>MobileTumoDemoPolicy.Open(s,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);}
        Check(MobileBladeRootCombatPolicy.LegacyCatalog9Hash=="b070a0bc8a20052f416f30e1536c1d292242ebb0264f2474f25fc34126a1bc82"&&
            MobileBladeRootCombatPolicy.LegacyCatalog9FieldHash=="ac7d576930479a0595c7cd47c9f2235e569d0f63dc89adc7fd0334094fa04550"&&
            MobileBladeRootCombatPolicy.LegacyCatalog9EnduranceHash=="dade5ada75b695f4c2bb2ac4ffccea51a1c5d2fc3397b69849818cafe71d7441"&&
            Old(21,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog9Hash)&&
            Old(22,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog9FieldHash)&&
            Old(23,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog9EnduranceHash),
            "sealed134-exact-three-old-markers-report-new-fresh-without-migration");
        var duplicate=Clone();string before=JsonSerializer.Serialize(duplicate,BusinessStore.Json);var definition=MobileTumoDemoPolicy.DefinitionFor(duplicate,damo);
        var prior=MobileTumoDemoPolicy.StageAccept(duplicate,id,owner.Generation,damo.OperationId,damo.RequestHash,damo.Serial,damo.AcceptedMs,
            damo.MpBefore,damo.MaxMp,damo.TargetCreation,definition,damo.TargetSessionEpoch,damo.TargetUid);
        var wrong=Clone();string newOp=casts.All(c=>c.OperationId!=new string('a',64))?new string('a',64):new string('b',64);
        var demo=Clone();demo.MobileTumoWorld=new(){Version=2,Policy=MobileBladeActionContract.RuntimeMode,Sha256=MobileTumoDemoPolicy.Hash};
        bool isolated=RejectNoMutation(demo,()=>MobileDachengPassivePolicy.Snapshot(demo,id));demo.MobileDachengPassives=null;
        Check(prior==damo&&before==JsonSerializer.Serialize(duplicate,BusinessStore.Json)&&
            RejectNoMutation(wrong,()=>MobileTumoDemoPolicy.StageAccept(wrong,id,owner.Generation,newOp,new string('c',64),999,damo.AcceptedMs,
                100,100,damo.TargetCreation,definition,damo.TargetSessionEpoch,damo.TargetUid))&&
            isolated&&MobileDachengPassivePolicy.Snapshot(demo,id) is null&&original==JsonSerializer.Serialize(state,BusinessStore.Json),
            "duplicate-accept-no-cost-wrong100-max-rejected-and-demo22-has-no-grant");
        return checks;
    }
}
