using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Training;

// Eight private-clone groups in the existing finite TCP project. Private
// exhaustion/known-seed checks do not refill or reseed the live character.
internal static class DaxumiRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);
        var rows=state.MobileTumoCasts![id].Casts;
        var normal=rows.Single(c=>c.SourceSkillId==41&&c.Status=="resolved");
        var cancelled=rows.Single(c=>c.SourceSkillId==41&&c.Status=="cancelled");
        var blade=rows.Single(c=>c.SourceSkillId==2359&&c.Status=="resolved");
        var definition=MobileTumoDemoPolicy.DefinitionFor(state,normal);
        int generation=state.AdventurePlayers[id].CharacterGeneration,checks=0;
        var health=MobileBladeRootCombatPolicy.HealthPolicy(state);
        void Check(bool value,string name){if(!value)throw new InvalidOperationException("daxumi-root-clone:"+name);checks++;Console.WriteLine("PASS daxumi-root-clone "+name);}
        OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)??throw new InvalidDataException("clone_null");
        bool RejectNoMutation(OnlineState s,Action action,string? code=null)
        {
            string before=JsonSerializer.Serialize(s,BusinessStore.Json);bool rejected=false;
            try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException)
            {rejected=code is null||e.Message==code;}
            return rejected&&before==JsonSerializer.Serialize(s,BusinessStore.Json);
        }
        void Replace(OnlineState s,long sequence,Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {var ledger=s.MobileTumoCasts![id];var values=ledger.Casts.ToList();values[checked((int)sequence-1)]=edit(values[checked((int)sequence-1)]);s.MobileTumoCasts[id]=ledger with{Casts=values};}
        bool Invalid(Func<StoredMobileTumoCast,StoredMobileTumoCast> edit)
        {
            var s=Clone();Replace(s,normal.Sequence,edit);
            try{MobileTumoDemoPolicy.Validate(s);return false;}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or OverflowException){return true;}
        }
        OnlineState Prefix(int count)
        {
            var s=Clone();var ledger=s.MobileTumoCasts![id];var kept=ledger.Casts.Take(count).ToList();
            var impacts=kept.SelectMany(c=>new[]{c.RootImpact,c.FollowupImpact}).OfType<StoredMobileBladeRootImpact>().ToArray();
            var rng=s.MobileBladeRootCombats![id];uint seed=rng.InitialProbabilitySeed,external=rng.InitialExternalSeed!.Value;
            foreach(var impact in impacts)
            {seed=impact.Trace.SeedAfter;external=impact.Trace.PhysicalAttack?.ExternalSeedAfter??impact.Trace.MagicAttack?.ExternalSeedAfter??external;}
            s.MobileBladeRootCombats[id]=rng with{ProbabilitySeed=seed,ExternalSeed=external,Revision=1+impacts.Length,
                DrawCount=impacts.Sum(x=>(long)x.Trace.DrawCount),ExternalDrawCount=impacts.Sum(x=>(long)(x.Trace.PhysicalAttack?.ExternalDrawCount??x.Trace.MagicAttack?.ExternalDrawCount??0))};
            s.MobileTumoCasts[id]=ledger with{Casts=kept,NextSequence=kept.Count+1,
                Revision=1+kept.Count+impacts.Length+kept.Count(c=>c.Status!="pending"),Gas=kept.Count==0?10:kept[^1].GasAfter!.Current,
                GasRevision=kept.Count==0?1:kept[^1].GasAfter!.Revision};
            var metric=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Mp=kept.Count==0?rows[0].MpBefore:kept[^1].MpAfter}};
            MobileTumoDemoPolicy.Validate(s);return s;
        }
        void Equip(OnlineState s,uint type)
        {
            if(MobileTumoEquipmentPolicy.View(s,id) is{Approved:true} current&&current.Type==type)return;
            var item=MobileTumoEquipmentPolicy.Bag(s,id).Single(x=>x.Item.TypeId==type);
            MobileTumoEquipmentPolicy.StageSwap(s,id,item.Slot,uint.MaxValue,true);
        }
        string Token(string tag)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("private-daxumi-clone-"+tag)));
        StoredMobileTumoCast Accept(OnlineState s,long now,string tag)
        {
            var metric=s.MobileMetricRecords[id];return MobileTumoDemoPolicy.StageAccept(s,id,generation,Token(tag),Token("request-"+tag),123456789,now,
                metric.Resources.Mp,metric.Resources.MaxMp,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid,normal.TargetDefense);
        }
        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        var owner=exact.MobileTumoWeapons![id];var inventory=exact.AdventurePlayers[id].Inventory;
        Check(rows.Count==3&&normal.RootImpact is not null&&normal.FollowupImpact is null&&cancelled.RootImpact is null&&
            MobileTumoDemoPolicy.CastVersion(exact)==47&&exact.MobileBladeRootCombats![id].Version==47&&
            owner.Version==2&&owner.Item.Type==1001&&owner.Glove is{Type:1005,SourceInstanceId:2,SourceGeneration:1}&&
            owner.Item.Guid==MobileTumoWeaponCatalog.WireGuid(id)&&owner.Glove.Guid==MobileLuohanWeaponCatalog.WireGuid(id)&&
            inventory.BagSlots.Count==64&&inventory.Items.Count==2&&inventory.NextInstanceId==3&&
            owner.Item.Guid!=owner.Glove.Guid&&owner.Item.Serial!=owner.Glove.Serial&&
            MobileTumoDemoPolicy.Gas(exact,id) is{Current:6,Maximum:10,Revision:3}&&
            rows.Sum(c=>c.MpBefore-c.MpAfter)==1&&rows.Sum(c=>c.GasCost)==4&&
            rows.Where(c=>c.SourceSkillId==41).All(c=>c.MpBefore==c.MpAfter&&c.ManaCost==0&&c.GasCost==2&&c.MagicAttack is not null&&c.PhysicalAttack is null)&&
            normal.TargetDefense is not null&&normal.RootImpact!.Trace.MagicAttack!.DaxumiAmplifier!.Snapshot==normal.TargetDefense&&blade.TargetDefense is null&&blade.GasBefore==blade.GasAfter&&blade.GasCost==0&&blade.MpBefore-blade.MpAfter==1,
            "actual-three-roots-two-real-instances-Gas6-MP1-cold-v47");

        var wrong=Prefix(0);Equip(wrong,1001);long now=rows[0].AcceptedMs;
        bool wrongBlade=RejectNoMutation(wrong,()=>Accept(wrong,now,"wrong-blade"),MobileLuohanRootContract.WeaponRequiredError);
        MobileTumoEquipmentPolicy.StageSwap(wrong,id,10,uint.MaxValue,false);
        bool empty=RejectNoMutation(wrong,()=>Accept(wrong,now,"empty"),MobileLuohanRootContract.WeaponRequiredError);
        Equip(wrong,1005);var pair=MobileTumoEquipmentPolicy.Bag(wrong,id).Single().Item;
        Check(wrongBlade&&empty&&MobileTumoEquipmentPolicy.View(wrong,id) is{Known:true,Approved:true,Type:1005,BagSlot:-1}&&
            pair.TypeId==1001&&MobileTumoEquipmentPolicy.Equipped(wrong,id).Single().Slot==10,
            "true-slot10-glove-required-blade-and-empty-rejected-atomic-swap");

        var noMp=Prefix(0);Equip(noMp,1005);var m=noMp.MobileMetricRecords[id];
        noMp.MobileMetricRecords[id]=m with{Resources=m.Resources with{Mp=0}};
        var beforeRng=noMp.MobileBladeRootCombats![id];var accepted=Accept(noMp,now,"no-MP");
        var ended=MobileTumoDemoPolicy.StageEnd(noMp,id,accepted.Sequence,now,true,"private_clone_cancel");
        Equip(noMp,1001);string replayBefore=JsonSerializer.Serialize(noMp,BusinessStore.Json);
        var replay=MobileTumoDemoPolicy.StageAccept(noMp,id,generation,accepted.OperationId,accepted.RequestHash,accepted.Serial,0,0,0,
            accepted.TargetCreation,definition,accepted.TargetSessionEpoch,accepted.TargetUid);
        bool replayExact=replay==ended&&replayBefore==JsonSerializer.Serialize(noMp,BusinessStore.Json);
        MobileTumoDemoPolicy.Validate(noMp);
        Check(accepted.MpBefore==0&&accepted.MpAfter==0&&accepted.GasBefore is{Current:10,Revision:1}&&accepted.GasAfter is{Current:8,Revision:2}&&
            replayExact&&MobileTumoDemoPolicy.Gas(noMp,id) is{Current:8,Revision:2}&&noMp.MobileBladeRootCombats[id]==beforeRng&&
            RejectNoMutation(noMp,()=>MobileTumoDemoPolicy.StageAccept(noMp,id,generation,accepted.OperationId,Token("conflict"),accepted.Serial,now,0,110,
                accepted.TargetCreation,definition,accepted.TargetSessionEpoch,accepted.TargetUid),"mobile_tumo_cast_replay_conflict"),
            "Gas2-at-MP0-replay-before-weapon-clock-no-double-charge-cancel-no-refund");

        var depleted=Prefix(0);Equip(depleted,1005);var initialRng=depleted.MobileBladeRootCombats![id];int initialMp=depleted.MobileMetricRecords[id].Resources.Mp;
        StoredMobileTumoCast? last=null;long at=now;
        for(int i=0;i<5;i++)
        {last=Accept(depleted,at,"exhaust-"+i);MobileTumoDemoPolicy.StageEnd(depleted,id,last.Sequence,at,true,"private_exhaust_cancel");at=last.CooldownReadyAtMs!.Value;}
        MobileTumoDemoPolicy.Validate(depleted);
        Check(MobileTumoDemoPolicy.Gas(depleted,id) is{Current:0,Revision:6}&&last is not null&&
            RejectNoMutation(depleted,()=>Accept(depleted,at,"empty-gas"),MobileLuohanRootContract.GasInsufficientError)&&
            depleted.MobileMetricRecords[id].Resources.Mp==initialMp&&depleted.MobileBladeRootCombats[id]==initialRng&&
            JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(depleted,BusinessStore.Json),BusinessStore.Json)!.MobileTumoCasts![id].Gas==0,
            "private-five-cancels-exhaust-Gas-no-MP-RNG-refill-or-failed-mutation");

        var snapshot=normal.MagicAttack!;var defense=normal.TargetDefense!;
        DaxumiRootCombatArithmetic.ValidateSource();DaxumiRootCombatArithmetic.ValidateDefense(defense);
        var hit=Enumerable.Range(0,4096).Select(seed=>DaxumiRootCombatArithmetic.Resolve(snapshot,health.MaxHp,(uint)seed,12345,health,normal.DachengPassive,defense)).First(t=>t.Outcome=="hit");
        var miss=Enumerable.Range(0,4096).Select(seed=>DaxumiRootCombatArithmetic.Resolve(snapshot,health.MaxHp,(uint)seed,12345,health,normal.DachengPassive,defense)).First(t=>t.Outcome=="miss");
        var sampled=hit.MagicAttack!;var amplifier=sampled.DaxumiAmplifier!;
        var expectedAmplifier=TrainingArithmetic.DrawProbability(hit.HitDraw.NextSeed,100);
        var expectedFactor=TrainingArithmetic.DrawProbability(expectedAmplifier.NextSeed,hit.FactorProbability);
        int group=DaxumiSource.AddEnemyDefensePercent(0,2,defense.ExternalPercent9e,defense.InternalPercent9d);
        var expected=ActiveSkillArithmetic.ResolveFactor(sampled.SampledAttack!.Value,health.MaxHp,
            sampled.MidpointOverrideDraw!.Value.NextSeed,200,defense.FixedDefense1a,defense.InternalPercent9d,10,groupPercent:group,sampledWeapon:sampled.SampledWeapon);
        var oldRoots=new[]{
            (Trace:LuohanRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive),X:95),
            (Trace:JiayeRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive),X:75),
            (Trace:WeituoRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive),X:80),
            (Trace:WenshuRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive),X:70)};
        Check(oldRoots.All(o=>o.Trace.DrawCount==5&&o.Trace.MagicAttack is{} m&&m.DaxumiAmplifier is null&&
                m.SampledAttack==sampled.SampledAttack&&m.SampledWeapon==sampled.SampledWeapon&&m.ExternalSeedAfter==sampled.ExternalSeedAfter&&
                o.Trace.RawFactor==sampled.SampledAttack*o.X/100&&TrainingArithmetic.DrawProbability(o.Trace.SeedAfter,0).NextSeed==hit.SeedAfter)&&
            amplifier.Snapshot==defense&&amplifier.MagicId==4&&amplifier.ResolvedZ==2&&amplifier.Draw==expectedAmplifier&&
            hit.FactorDraw==expectedFactor&&group==6&&amplifier.GroupPercent==group&&
            sampled.MaximumOverrideDraw==TrainingArithmetic.DrawProbability(expectedFactor.NextSeed,0)&&
            hit.PhysicalAttack is null&&hit.SourceSkillId==41&&hit.DisplaySkillId==11075&&hit.HitRate==95&&hit.DrawCount==6&&
            sampled.ExternalDrawCount==2&&sampled.Type1Settlement==expected&&hit.RawFactor==expected.Factor&&hit.Damage==expected.Damage&&
            hit.RawFactor==sampled.SampledAttack*200/100&&expected.PreDefense==expected.Factor*106/100&&
            miss.Damage==0&&miss.HpBefore==miss.HpAfter&&miss.DrawCount==1&&miss.RawFactor is null&&
            miss.MagicAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,Type1Settlement:null,DaxumiAmplifier:{} missingDraw} magicMiss&&
            missingDraw.Snapshot==defense&&missingDraw.Draw is null&&missingDraw.GroupPercent==0&&magicMiss.ExternalSeedBefore==magicMiss.ExternalSeedAfter,
            "private-source-ID4-before-ID10-X200-target-snapshot-group6-Type1-double-RNG-miss-old-four-unchanged");

        Check(Invalid(c=>c with{TargetDefense=null})&&
            Invalid(c=>c with{TargetDefense=c.TargetDefense! with{ExternalPercent9e=4}})&&
            Invalid(c=>c with{TargetDefense=c.TargetDefense! with{Uid=c.TargetDefense!.Uid+1}})&&
            Invalid(c=>c with{TargetDefense=c.TargetDefense! with{CreationGeneration=c.TargetDefense!.CreationGeneration+1}})&&
            Invalid(c=>c with{TargetDefense=c.TargetDefense! with{TargetRevision=0}})&&
            Invalid(c=>{var i=c.RootImpact!;var t=i.Trace;return c with{RootImpact=i with{Trace=t with{MagicAttack=t.MagicAttack! with{DaxumiAmplifier=null}}}};})&&
            Invalid(c=>c with{SourceSkillId=35})&&Invalid(c=>c with{Requirement=null})&&Invalid(c=>c with{GasCost=0})&&Invalid(c=>c with{GasBefore=null})&&
            Invalid(c=>c with{GasAfter=c.GasAfter! with{Current=c.GasAfter!.Current+1}})&&
            Invalid(c=>c with{GasAfter=c.GasAfter! with{Revision=c.GasAfter!.Revision+1}})&&
            Invalid(c=>c with{MagicAttack=null})&&Invalid(c=>c with{MagicAttack=c.MagicAttack! with{MagicPacked=c.MagicAttack!.MagicPacked+1}})&&
            Invalid(c=>c with{MagicAttack=c.MagicAttack! with{WeaponGuid=MobileTumoWeaponCatalog.WireGuid(id)}})&&
            Invalid(c=>{var impact=c.RootImpact!;var trace=impact.Trace;var magic=trace.MagicAttack!;return c with{RootImpact=impact with{Trace=trace with{MagicAttack=magic with{ExternalSeedAfter=unchecked(magic.ExternalSeedAfter+1)}}}};}),
            "cold-rejects-requirement-Gas-snapshot-and-external-RNG-tamper");

        var swapped=Clone();Equip(swapped,1001);MobileTumoDemoPolicy.Validate(swapped);
        var first=normal.RootImpact!;var expectedLive=DaxumiRootCombatArithmetic.Resolve(normal.MagicAttack!,first.Trace.HpBefore,
            first.Trace.SeedBefore,first.Trace.MagicAttack!.ExternalSeedBefore,health,normal.DachengPassive,normal.TargetDefense!);
        Check(expectedLive==first.Trace&&normal.MagicAttack!.InventoryRevision<=MobileTumoEquipmentPolicy.Find(swapped,id)!.Revision&&
            swapped.MobileTumoCasts![id].Casts[checked((int)normal.Sequence-1)]==normal&&
            cancelled.GasAfter==MobileTumoDemoPolicy.Gas(state,id)&&cancelled.FollowupImpact is null&&
            cancelled.CooldownReadyAtMs==cancelled.AcceptedMs+4000&&
            BladeRootEnduranceDefinitions.All.Count==12&&BladeActionDefinitions.All.All(d=>d.Requirement is null),
            "frozen-real-glove-snapshot-replays-after-swap-two-streams-cancel-keeps-Gas-CD");

        bool Old(int version,string runtime,string hash)
        {var s=Clone();s.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};return MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(s)&&
            RejectNoMutation(s,()=>MobileTumoDemoPolicy.Open(s,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);}
        Check(MobileBladeRootCombatPolicy.LegacyCatalog16Hash=="7dcc8471a66fa9810683e12f704afaf465041bc2960bd449125de7c1215dc1df"&&
            MobileBladeRootCombatPolicy.LegacyCatalog16FieldHash=="a26ff1accc6bf2aeeb97fa8b9dabdd69041ce9d6e7019e3cf494bef9c3dd14cb"&&
            MobileBladeRootCombatPolicy.LegacyCatalog16EnduranceHash=="c8d5a69c08baee472824fd6ce4167f66f564c9262cc26e436b53ef49f4eecf75"&&
            Old(42,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog16Hash)&&
            Old(43,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog16FieldHash)&&
            Old(44,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog16EnduranceHash)&&
            original==JsonSerializer.Serialize(state,BusinessStore.Json),
            "exact143-legacy42-to44-new-fresh-no-live-state-mutation");
        return checks;
    }
}
