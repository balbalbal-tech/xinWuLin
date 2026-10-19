using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

// Eight private-clone groups in the existing finite TCP project. Private
// exhaustion/known-seed checks do not refill or reseed the live character.
internal static class WenshuRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);
        var rows=state.MobileTumoCasts![id].Casts;
        var normal=rows.Single(c=>c.SourceSkillId==39&&c.Status=="resolved");
        var cancelled=rows.Single(c=>c.SourceSkillId==39&&c.Status=="cancelled");
        var blade=rows.Single(c=>c.SourceSkillId==2359&&c.Status=="resolved");
        var definition=MobileTumoDemoPolicy.DefinitionFor(state,normal);
        int generation=state.AdventurePlayers[id].CharacterGeneration,checks=0;
        var health=MobileBladeRootCombatPolicy.HealthPolicy(state);
        void Check(bool value,string name){if(!value)throw new InvalidOperationException("wenshu-root-clone:"+name);checks++;Console.WriteLine("PASS wenshu-root-clone "+name);}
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
        string Token(string tag)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("private-wenshu-clone-"+tag)));
        StoredMobileTumoCast Accept(OnlineState s,long now,string tag)
        {
            var metric=s.MobileMetricRecords[id];return MobileTumoDemoPolicy.StageAccept(s,id,generation,Token(tag),Token("request-"+tag),123456789,now,
                metric.Resources.Mp,metric.Resources.MaxMp,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid);
        }
        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        var owner=exact.MobileTumoWeapons![id];var inventory=exact.AdventurePlayers[id].Inventory;
        Check(rows.Count==3&&normal.RootImpact is not null&&normal.FollowupImpact is null&&cancelled.RootImpact is null&&
            MobileTumoDemoPolicy.CastVersion(exact)==44&&exact.MobileBladeRootCombats![id].Version==44&&
            owner.Version==2&&owner.Item.Type==1001&&owner.Glove is{Type:1005,SourceInstanceId:2,SourceGeneration:1}&&
            owner.Item.Guid==MobileTumoWeaponCatalog.WireGuid(id)&&owner.Glove.Guid==MobileLuohanWeaponCatalog.WireGuid(id)&&
            inventory.BagSlots.Count==64&&inventory.Items.Count==2&&inventory.NextInstanceId==3&&
            owner.Item.Guid!=owner.Glove.Guid&&owner.Item.Serial!=owner.Glove.Serial&&
            MobileTumoDemoPolicy.Gas(exact,id) is{Current:6,Maximum:10,Revision:3}&&
            rows.Sum(c=>c.MpBefore-c.MpAfter)==1&&rows.Sum(c=>c.GasCost)==4&&
            rows.Where(c=>c.SourceSkillId==39).All(c=>c.MpBefore==c.MpAfter&&c.ManaCost==0&&c.GasCost==2&&c.MagicAttack is not null&&c.PhysicalAttack is null)&&
            blade.GasBefore==blade.GasAfter&&blade.GasCost==0&&blade.MpBefore-blade.MpAfter==1,
            "actual-three-roots-two-real-instances-Gas6-MP1-cold-v44");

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

        var snapshot=normal.MagicAttack!;WenshuRootCombatArithmetic.ValidateSource();
        var hit=Enumerable.Range(0,4096).Select(seed=>WenshuRootCombatArithmetic.Resolve(snapshot,health.MaxHp,(uint)seed,12345,health,normal.DachengPassive)).First(t=>t.Outcome=="hit");
        var miss=Enumerable.Range(0,4096).Select(seed=>WenshuRootCombatArithmetic.Resolve(snapshot,health.MaxHp,(uint)seed,12345,health,normal.DachengPassive)).First(t=>t.Outcome=="miss");
        var old35=LuohanRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive);
        var old36=JiayeRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive);
        var old38=WeituoRootCombatArithmetic.Resolve(snapshot,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive);
        var sampled=hit.MagicAttack!;var expected=ActiveSkillArithmetic.ResolveFactor(sampled.SampledAttack!.Value,health.MaxHp,
            sampled.MidpointOverrideDraw!.Value.NextSeed,70,4,3,10,sampledWeapon:sampled.SampledWeapon);
        Check(old38.SourceSkillId==38&&old38.DisplaySkillId==11072&&old38.DrawCount==hit.DrawCount&&
            old38.MagicAttack!.SampledAttack==hit.MagicAttack!.SampledAttack&&old38.MagicAttack.SampledWeapon==hit.MagicAttack.SampledWeapon&&
            old38.SeedAfter==hit.SeedAfter&&old38.MagicAttack.ExternalSeedAfter==hit.MagicAttack.ExternalSeedAfter&&
            old38.RawFactor==sampled.SampledAttack*80/100&&old36.SourceSkillId==36&&old36.DisplaySkillId==11070&&old36.DrawCount==hit.DrawCount&&
            old36.MagicAttack!.SampledAttack==hit.MagicAttack!.SampledAttack&&old36.MagicAttack.SampledWeapon==hit.MagicAttack.SampledWeapon&&
            old36.SeedAfter==hit.SeedAfter&&old36.MagicAttack.ExternalSeedAfter==hit.MagicAttack.ExternalSeedAfter&&
            old36.RawFactor==sampled.SampledAttack*75/100&&old35.SourceSkillId==35&&old35.DisplaySkillId==11069&&old35.DrawCount==hit.DrawCount&&
            old35.MagicAttack!.SampledAttack==hit.MagicAttack!.SampledAttack&&old35.MagicAttack.SampledWeapon==hit.MagicAttack.SampledWeapon&&
            old35.SeedAfter==hit.SeedAfter&&old35.MagicAttack.ExternalSeedAfter==hit.MagicAttack.ExternalSeedAfter&&
            old35.RawFactor==sampled.SampledAttack*95/100&&hit.RawFactor==sampled.SampledAttack*70/100&&
            hit.PhysicalAttack is null&&hit.SourceSkillId==39&&hit.DisplaySkillId==11073&&hit.HitRate==95&&hit.DrawCount==5&&
            sampled.ExternalDrawCount==2&&sampled.Type1Settlement==expected&&hit.RawFactor==expected.Factor&&hit.Damage==expected.Damage&&
            sampled.SampledAttack>=snapshot.Magic.Minimum&&sampled.SampledAttack<=snapshot.Magic.Maximum&&
            miss.Damage==0&&miss.HpBefore==miss.HpAfter&&miss.DrawCount==1&&miss.RawFactor is null&&
            miss.MagicAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,Type1Settlement:null} magicMiss&&
            magicMiss.ExternalSeedBefore==magicMiss.ExternalSeedAfter&&normal.FollowupImpact is null,
            "private-known-Type1-source-magic-sample-X70-old35-X95-old36-X75-old38-X80-same-streams-hit-miss-no-fetter184185");

        Check(Invalid(c=>c with{SourceSkillId=35})&&Invalid(c=>c with{Requirement=null})&&Invalid(c=>c with{GasCost=0})&&Invalid(c=>c with{GasBefore=null})&&
            Invalid(c=>c with{GasAfter=c.GasAfter! with{Current=c.GasAfter!.Current+1}})&&
            Invalid(c=>c with{GasAfter=c.GasAfter! with{Revision=c.GasAfter!.Revision+1}})&&
            Invalid(c=>c with{MagicAttack=null})&&Invalid(c=>c with{MagicAttack=c.MagicAttack! with{MagicPacked=c.MagicAttack!.MagicPacked+1}})&&
            Invalid(c=>c with{MagicAttack=c.MagicAttack! with{WeaponGuid=MobileTumoWeaponCatalog.WireGuid(id)}})&&
            Invalid(c=>{var impact=c.RootImpact!;var trace=impact.Trace;var magic=trace.MagicAttack!;return c with{RootImpact=impact with{Trace=trace with{MagicAttack=magic with{ExternalSeedAfter=unchecked(magic.ExternalSeedAfter+1)}}}};}),
            "cold-rejects-requirement-Gas-snapshot-and-external-RNG-tamper");

        var swapped=Clone();Equip(swapped,1001);MobileTumoDemoPolicy.Validate(swapped);
        var first=normal.RootImpact!;var expectedLive=WenshuRootCombatArithmetic.Resolve(normal.MagicAttack!,first.Trace.HpBefore,
            first.Trace.SeedBefore,first.Trace.MagicAttack!.ExternalSeedBefore,health,normal.DachengPassive);
        Check(expectedLive==first.Trace&&normal.MagicAttack!.InventoryRevision<=MobileTumoEquipmentPolicy.Find(swapped,id)!.Revision&&
            swapped.MobileTumoCasts![id].Casts[checked((int)normal.Sequence-1)]==normal&&
            cancelled.GasAfter==MobileTumoDemoPolicy.Gas(state,id)&&cancelled.FollowupImpact is null&&
            cancelled.CooldownReadyAtMs==cancelled.AcceptedMs+3500&&
            BladeRootEnduranceDefinitions.All.Count==11&&BladeActionDefinitions.All.All(d=>d.Requirement is null),
            "frozen-real-glove-snapshot-replays-after-swap-two-streams-cancel-keeps-Gas-CD");

        bool Old(int version,string runtime,string hash)
        {var s=Clone();s.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};return MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(s)&&
            RejectNoMutation(s,()=>MobileTumoDemoPolicy.Open(s,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);}
        Check(MobileBladeRootCombatPolicy.LegacyCatalog15Hash=="7205e1e339b2d53f122a8253d04a9548dd6ff09e86a993daecedb79d8894401e"&&
            MobileBladeRootCombatPolicy.LegacyCatalog15FieldHash=="6a45fa88a91d9b73b6c9b4288cef3dea2f1324cd1af2ab7e1846864bf74c0fcb"&&
            MobileBladeRootCombatPolicy.LegacyCatalog15EnduranceHash=="a4efaec88fd0687fe8d1d969a09719d9036ff74fc922b88fabd94e595a07a595"&&
            Old(39,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog15Hash)&&
            Old(40,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog15FieldHash)&&
            Old(41,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog15EnduranceHash)&&
            original==JsonSerializer.Serialize(state,BusinessStore.Json),
            "exact142-legacy39-to41-new-fresh-no-live-state-mutation");
        return checks;
    }
}
