using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

// Eight private-clone groups, linked into the existing finite TCP project.
internal static class FuhuRootReceiptChecks
{
    internal static int Run(OnlineState state,uint id)
    {
        string original=JsonSerializer.Serialize(state,BusinessStore.Json);
        var rows=state.MobileTumoCasts![id].Casts;
        var normal=rows.Single(c=>c.SourceSkillId==46&&c.Status=="resolved");
        var cancelled=rows.Single(c=>c.SourceSkillId==46&&c.Status=="cancelled");
        var blade=rows.Single(c=>c.SourceSkillId==2359&&c.Status=="resolved");
        var definition=MobileTumoDemoPolicy.DefinitionFor(state,normal);
        int generation=state.AdventurePlayers[id].CharacterGeneration,checks=0;
        var health=MobileBladeRootCombatPolicy.HealthPolicy(state);
        void Check(bool value,string name){if(!value)throw new InvalidOperationException("fuhu-root-clone:"+name);checks++;Console.WriteLine("PASS fuhu-root-clone "+name);}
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
                Revision=1+kept.Count+impacts.Length+kept.Count(c=>c.Status!="pending"),Gas=10,GasRevision=1};
            var metric=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Mp=kept.Count==0?rows[0].MpBefore:kept[^1].MpAfter}};
            MobileTumoDemoPolicy.Validate(s);return s;
        }
        void Equip(OnlineState s,uint type)
        {
            if(MobileTumoEquipmentPolicy.View(s,id) is{Approved:true} current&&current.Type==type)return;
            var item=MobileTumoEquipmentPolicy.Bag(s,id).Single(x=>x.Item.TypeId==type);
            MobileTumoEquipmentPolicy.StageSwap(s,id,item.Slot,uint.MaxValue,true);
        }
        string Token(string tag)=>Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes("private-fuhu-clone-"+tag)));
        StoredMobileTumoCast Accept(OnlineState s,long now,string tag)
        {
            var metric=s.MobileMetricRecords[id];return MobileTumoDemoPolicy.StageAccept(s,id,generation,Token(tag),Token("request-"+tag),123456789,now,
                metric.Resources.Mp,metric.Resources.MaxMp,normal.TargetCreation,definition,normal.TargetSessionEpoch,normal.TargetUid);
        }
        var exact=Clone();MobileTumoDemoPolicy.Validate(exact);
        var owner=exact.MobileTumoWeapons![id];var inventory=exact.AdventurePlayers[id].Inventory;
        Check(rows.Count==3&&normal.RootImpact is not null&&normal.FollowupImpact is null&&cancelled.RootImpact is null&&
            MobileTumoDemoPolicy.CastVersion(exact)==50&&exact.MobileBladeRootCombats![id].Version==50&&
            owner.Version==3&&owner.Item.Type==1001&&owner.Glove is{Type:1005,SourceInstanceId:2,SourceGeneration:1}&&
            owner.Staff is{Type:1010,SourceInstanceId:3,SourceGeneration:1}&&owner.Staff.Guid==MobileFuhuWeaponCatalog.WireGuid(id)&&
            inventory.BagSlots.Count==64&&inventory.Items.Count==3&&inventory.NextInstanceId==4&&
            MobileTumoEquipmentPolicy.Instances(owner).Select(x=>x.Guid).Distinct().Count()==3&&
            MobileTumoDemoPolicy.Gas(exact,id) is{Current:10,Maximum:10,Revision:1}&&
            rows.Sum(c=>c.MpBefore-c.MpAfter)==17&&rows.All(c=>c.GasCost==0&&c.GasBefore==c.GasAfter&&c.TargetDefense is null)&&
            rows.Where(c=>c.SourceSkillId==46).All(c=>c.MpBefore-c.MpAfter==8&&c.ManaCost==8&&c.MagicAttack is{Detail:8,SourceInstanceId:3}&&c.PhysicalAttack is null)&&
            blade.MpBefore-blade.MpAfter==1,"actual-three-roots-three-source-instances-MP17-Gas10-cold-v50");

        var wrong=Prefix(0);long now=rows[0].AcceptedMs;Equip(wrong,1001);
        bool wrongBlade=RejectNoMutation(wrong,()=>Accept(wrong,now,"wrong-blade"),MobileLuohanRootContract.WeaponRequiredError);
        Equip(wrong,1005);bool wrongGlove=RejectNoMutation(wrong,()=>Accept(wrong,now,"wrong-glove"),MobileLuohanRootContract.WeaponRequiredError);
        MobileTumoEquipmentPolicy.StageSwap(wrong,id,10,uint.MaxValue,false);
        bool empty=RejectNoMutation(wrong,()=>Accept(wrong,now,"empty"),MobileLuohanRootContract.WeaponRequiredError);
        Equip(wrong,1010);
        Check(wrongBlade&&wrongGlove&&empty&&MobileTumoEquipmentPolicy.View(wrong,id) is{Known:true,Approved:true,Type:1010,BagSlot:-1}&&
            MobileTumoEquipmentPolicy.Bag(wrong,id).Select(x=>x.Item.TypeId).Order().SequenceEqual(new uint[]{1001,1005})&&
            MobileTumoEquipmentPolicy.Equipped(wrong,id).Single().Slot==10,"source-staff-required-both-old-weapons-and-empty-refused-atomic-swap");

        var bounded=Prefix(0);Equip(bounded,1010);var metric=bounded.MobileMetricRecords[id];
        bounded.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Mp=7}};
        bool low=RejectNoMutation(bounded,()=>Accept(bounded,now,"MP7"),"mobile_tumo_mana_or_weapon");
        bounded.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Mp=8}};
        var beforeRng=bounded.MobileBladeRootCombats![id];var accepted=Accept(bounded,now,"MP8");
        var ended=MobileTumoDemoPolicy.StageEnd(bounded,id,accepted.Sequence,now,true,"private_clone_cancel");
        Equip(bounded,1005);string before=JsonSerializer.Serialize(bounded,BusinessStore.Json);
        var replay=MobileTumoDemoPolicy.StageAccept(bounded,id,generation,accepted.OperationId,accepted.RequestHash,accepted.Serial,0,0,0,
            accepted.TargetCreation,definition,accepted.TargetSessionEpoch,accepted.TargetUid);
        MobileTumoDemoPolicy.Validate(bounded);
        Check(low&&accepted.MpBefore==8&&accepted.MpAfter==0&&accepted.GasCost==0&&accepted.GasBefore==accepted.GasAfter&&
            replay==ended&&before==JsonSerializer.Serialize(bounded,BusinessStore.Json)&&bounded.MobileBladeRootCombats[id]==beforeRng&&
            RejectNoMutation(bounded,()=>MobileTumoDemoPolicy.StageAccept(bounded,id,generation,accepted.OperationId,Token("conflict"),accepted.Serial,now,0,110,
                accepted.TargetCreation,definition,accepted.TargetSessionEpoch,accepted.TargetUid),"mobile_tumo_cast_replay_conflict"),
            "exact-MP8-insufficient-atomic-replay-before-weapon-no-Gas-or-cancel-refund");

        var source=Clone();var staff=MobileTumoEquipmentPolicy.Instance(source,id,1010);
        var rebuilt=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.StaffTemplate,staff.ItemSeed,staff.CreationTime);
        var bad=Clone();var o=bad.MobileTumoWeapons![id];bad.MobileTumoWeapons[id]=o with{Staff=o.Staff! with{MagicPacked=o.Staff!.MagicPacked+1}};
        bool invalidStaff=RejectNoMutation(bad,()=>MobileTumoEquipmentPolicy.ValidatePlayer(bad,id));
        Check(staff.SourceInstanceId==3&&staff.CurrentDurability==70&&staff.MaximumDurability==70&&staff.PhysicalPacked==rebuilt.PhysicalPacked&&staff.MagicPacked==rebuilt.MagicPacked&&
            staff.CreationTime==MobileWeaponInstancePolicy.TimeSeconds(staff.Grant.AcceptedMs)&&staff.Grant.Kind==MobileFuhuWeaponCatalog.InitialGrant&&
            inventory.Items[3] is{Genre:0,Detail:8,Particular:86,Weight:30,RequiredLevel:1,EquipmentSlot:2}&&invalidStaff,
            "third-instance-original-template-seed-time-receipt-cold-rebuild-and-tamper-rejection");

        var snapshot=normal.MagicAttack!;FuhuRootCombatArithmetic.ValidateSource();
        var hit=Enumerable.Range(0,4096).Select(seed=>FuhuRootCombatArithmetic.Resolve(snapshot,health.MaxHp,(uint)seed,12345,health,normal.DachengPassive)).First(t=>t.Outcome=="hit");
        var miss=Enumerable.Range(0,4096).Select(seed=>FuhuRootCombatArithmetic.Resolve(snapshot,health.MaxHp,(uint)seed,12345,health,normal.DachengPassive)).First(t=>t.Outcome=="miss");
        var sampled=hit.MagicAttack!;
        var expected=ActiveSkillArithmetic.ResolveFactor(sampled.SampledAttack!.Value,health.MaxHp,
            sampled.MidpointOverrideDraw!.Value.NextSeed,70,4,3,10,sourceZ:90,sampledWeapon:sampled.SampledWeapon);
        Check(hit.PhysicalAttack is null&&hit.SourceSkillId==46&&hit.DisplaySkillId==11046&&hit.HitRate==95&&hit.DrawCount==5&&
            sampled.ExternalDrawCount==2&&sampled.DaxumiAmplifier is null&&sampled.Type1Settlement==expected&&expected.SeriesFactor==100&&
            hit.RawFactor==sampled.SampledAttack*70/100+90&&hit.RawFactor==expected.Factor&&hit.Damage==expected.Damage&&
            sampled.MaximumOverrideDraw==TrainingArithmetic.DrawProbability(hit.FactorDraw!.Value.NextSeed,0)&&
            sampled.MidpointOverrideDraw==TrainingArithmetic.DrawProbability(sampled.MaximumOverrideDraw!.Value.NextSeed,0)&&
            miss.Damage==0&&miss.HpBefore==miss.HpAfter&&miss.DrawCount==1&&miss.RawFactor is null&&
            miss.MagicAttack is{ExternalDrawCount:0,SampledAttack:null,SampledWeapon:null,Type1Settlement:null,DaxumiAmplifier:null} m&&m.ExternalSeedBefore==m.ExternalSeedAfter,
            "private-Type1-true-staff-X70-plus-flatZ90-NEW-hit95-neutral100-double-RNG-miss");

        Check(Invalid(c=>c with{SourceSkillId=35})&&Invalid(c=>c with{Requirement=null})&&Invalid(c=>c with{ManaCost=0})&&
            Invalid(c=>c with{GasCost=2})&&Invalid(c=>c with{GasBefore=null})&&Invalid(c=>c with{MpAfter=c.MpBefore})&&
            Invalid(c=>c with{MagicAttack=null})&&Invalid(c=>c with{MagicAttack=c.MagicAttack! with{Detail=0}})&&
            Invalid(c=>c with{MagicAttack=c.MagicAttack! with{SourceInstanceId=2}})&&
            Invalid(c=>c with{MagicAttack=c.MagicAttack! with{WeaponGuid=MobileLuohanWeaponCatalog.WireGuid(id)}})&&
            Invalid(c=>c with{MagicAttack=c.MagicAttack! with{MagicPacked=c.MagicAttack!.MagicPacked+1}})&&
            Invalid(c=>{var i=c.RootImpact!;var t=i.Trace;return c with{RootImpact=i with{Trace=t with{MagicAttack=t.MagicAttack! with{ExternalSeedAfter=unchecked(t.MagicAttack!.ExternalSeedAfter+1)}}}};}),
            "cold-rejects-wrong-source-weapon-cost-and-frozen-magic-RNG-tamper");

        var swapped=Clone();Equip(swapped,1005);MobileTumoDemoPolicy.Validate(swapped);
        var first=normal.RootImpact!;var recomputed=FuhuRootCombatArithmetic.Resolve(normal.MagicAttack!,first.Trace.HpBefore,
            first.Trace.SeedBefore,first.Trace.MagicAttack!.ExternalSeedBefore,health,normal.DachengPassive);
        var glove=LuohanRootCombatArithmetic.Capture(swapped,id);
        var old=LuohanRootCombatArithmetic.Resolve(glove,health.MaxHp,hit.SeedBefore,12345,health,normal.DachengPassive);
        Check(recomputed==first.Trace&&normal.MagicAttack!.InventoryRevision<=MobileTumoEquipmentPolicy.Find(swapped,id)!.Revision&&
            swapped.MobileTumoCasts![id].Casts[checked((int)normal.Sequence-1)]==normal&&
            old.SourceSkillId==35&&old.MagicAttack!.Snapshot.Detail==0&&old.MagicAttack.Snapshot.SourceInstanceId==2&&old.DrawCount==5&&old.MagicAttack.DaxumiAmplifier is null&&
            cancelled.GasAfter==MobileTumoDemoPolicy.Gas(state,id)&&cancelled.FollowupImpact is null&&cancelled.CooldownReadyAtMs==cancelled.AcceptedMs+4500&&
            BladeRootEnduranceDefinitions.All.Count==13&&BladeActionDefinitions.All.All(d=>d.Requirement is null),
            "historical-staff-replays-after-glove-swap-old35-branch-cancel-keeps-MP-CD");

        bool Old(int version,string runtime,string hash)
        {var s=Clone();s.MobileTumoWorld=new(){Version=version,Policy=runtime,Sha256=hash};return MobileBladeRootCombatPolicy.IsLegacyCatalogWorld(s)&&
            RejectNoMutation(s,()=>MobileTumoDemoPolicy.Open(s,true,true,true,false,true),MobileBladeRootCombatContract.CatalogFreshError);}
        Check(MobileBladeRootCombatPolicy.LegacyCatalog17Hash=="17c40cae7ad688cc74fb173caaf3d8557d6b4b9692e11c0bc3465aaef48b3c45"&&
            MobileBladeRootCombatPolicy.LegacyCatalog17FieldHash=="5636f4863a7f613604fab10d1932603fe7cb18ff29c261074e3b2a404598b6f8"&&
            MobileBladeRootCombatPolicy.LegacyCatalog17EnduranceHash=="678ff37c084f9fbbed9267624a35260b08f96a1a5455a7871e8eb6946ca51f87"&&
            Old(45,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog17Hash)&&
            Old(46,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog17FieldHash)&&
            Old(47,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.LegacyCatalog17EnduranceHash)&&original==JsonSerializer.Serialize(state,BusinessStore.Json),
            "exact144-legacy45-to47-new-fresh-no-live-state-mutation");
        return checks;
    }
}
