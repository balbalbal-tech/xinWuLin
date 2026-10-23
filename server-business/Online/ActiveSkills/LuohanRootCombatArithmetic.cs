using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.PlayerZeroAttackSource;
using GsFoundation.EquipmentAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record LuohanMagicAttackSnapshot(
    [property:JsonRequired] int Version,[property:JsonRequired] long InventoryRevision,
    [property:JsonRequired] uint WeaponGuid,[property:JsonRequired] uint WeaponSerial,
    [property:JsonRequired] long SourceInstanceId,[property:JsonRequired] int SourceGeneration,
    [property:JsonRequired] uint ItemSeed,[property:JsonRequired] uint CreationTime,
    [property:JsonRequired] int Detail,[property:JsonRequired] ushort Durability,
    [property:JsonRequired] int PhysicalPacked,[property:JsonRequired] int MagicPacked,
    [property:JsonRequired] int WeaponSeries,[property:JsonRequired] int PlayerLevel,
    [property:JsonRequired] int PlayerRoute,[property:JsonRequired] ProjectedFiveAttributes Attributes,
    [property:JsonRequired] AttackPair Physical,[property:JsonRequired] AttackPair Magic);
internal sealed record LuohanMagicAttackTrace(
    [property:JsonRequired] LuohanMagicAttackSnapshot Snapshot,
    [property:JsonRequired] uint ExternalSeedBefore,[property:JsonRequired] uint ExternalSeedAfter,
    [property:JsonRequired] int ExternalDrawCount,[property:JsonRequired] int? AttackExternalDraw,
    [property:JsonRequired] int? WeaponExternalDraw,[property:JsonRequired] ProbabilityDraw? MaximumOverrideDraw,
    [property:JsonRequired] ProbabilityDraw? MidpointOverrideDraw,[property:JsonRequired] int? SampledAttack,
    [property:JsonRequired] int? SampledWeapon,[property:JsonRequired] ActiveDamageTrace? Type1Settlement)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DaxumiRootAmplifierTrace? DaxumiAmplifier {get;init;}
}

// A closed GS35 L1 primary-only test. Existing Type1 source operations are used
// with explicit NEW L1/zero-modifier inputs; no Type0 settlement or fixed100 attack.
internal static class LuohanRootCombatArithmetic
{
    internal const string Contract="NEW-luohan35-L1-real-glove-Type1-primary-v1";
    internal const string CanonicalRules="source35-mobile11069-L1-damage_life-X95-PB20-PD100-PX100;source-DamageType1-Series7;"+
        "source-cost_gas_point1;NEW-Gas10-no-refill;real-source-glove-0,0,3-durability70-physical20..40-magic17..33;"+
        "NEW-WeaponLimit1-detail0-bit-rule-not-native-learning;actual-level1-route0-NEW-fivebase10-cap0-flat0-percent0-injury0;"+
        "source-player-kind5-project-Type1-mode0-NEW-known-owner-modifiers0-no-pet;"+
        "NEW-shared-root-probability3877+29573-and-independent-external1664525+1013904223;"+
        "hit-then-factor-then-actor-sample-two-P0-overrides-raw-weapon-then-critical;"+
        "source-Type1-ActiveSkillArithmetic-defense-NEW-fixed4-percent3-penetration10;"+
        "NEW-effectiveLevelDiff0-dodge0-Dacheng-accuracy120-source-hitcap95;"+
        "source-Series7-table-NEW-indices0,0-critical0-destiny0;no-fetter-draw-application177178-missile-dispatch";
    private static readonly Lazy<SourceDamageLifeParameters> SourceParameters=new(ReadSourceParameters);
    internal static void ValidateSource(){_=SourceParameters.Value;}
    private static SourceDamageLifeParameters ReadSourceParameters()
    {
        var row=LuohanSource.Row(35,1);
        if(row.SkillId!=35||row.Level!=1||row.DamageX!=95||row.DamageProbabilityB!=20||row.DamageProbabilityX!=100||
           row.UseAr!=1||row.StateZ!=1||row.StateProbabilityX!=25||row.NextWaitRaw!=9||row.MissileCount!=1||
           row.DamageVector!="damage_life,0,0,0,0,0,0,0,95,0,0,0,20,0,100,100"||
           row.StateVector!="state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25")
            throw new InvalidDataException("luohan_root_exact_source35_L1");
        var records=RuntimeSkillCostSource.ReadConfiguredLevel(35,1);
        var damage=records.Where(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
        if(damage.Length!=1||damage[0].Index!=1||damage[0].Value!=row.DamageVector)
            throw new InvalidDataException("luohan_root_lua_damage_identity");
        var parameters=SourceDamageLifeParameters.Parse(new(damage[0].Category,damage[0].Index,damage[0].Value));
        if(parameters.Maximum!=0)throw new NotSupportedException("luohan_root_factor_cap_not_admitted");
        return parameters;
    }
    private static ExplicitZeroAttackDomain Domain()=>ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
    private static ProjectedPlayerAttack Project(LuohanMagicAttackSnapshot s)=>SourceAttack.Project(
        new(5,s.PlayerRoute,s.Attributes,new(true,1,true,s.Detail,s.Durability,1,s.PhysicalPacked,s.MagicPacked),s.WeaponSeries),Domain());
    internal static LuohanMagicAttackSnapshot Capture(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||MobileTumoEquipmentPolicy.View(state,id) is not{Approved:true,Type:MobileLuohanWeaponCatalog.Type})
            throw new InvalidOperationException("luohan_source_glove_equipped_required");
        return CaptureSource(state,id);
    }
    internal static LuohanMagicAttackSnapshot CaptureFuhu(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||MobileTumoEquipmentPolicy.View(state,id) is not{Approved:true,Type:MobileFuhuWeaponCatalog.Type})
            throw new InvalidOperationException("fuhu_source_staff_equipped_required");
        return CaptureSource(state,id,true);
    }
    internal static void ValidateFuhuSnapshot(OnlineState state,uint id,LuohanMagicAttackSnapshot? s)
    {
        if(s is null)throw new InvalidDataException("fuhu_magic_snapshot_required");
        var current=CaptureSource(state,id,true);
        if(s.InventoryRevision<1||s.InventoryRevision>current.InventoryRevision||
           (s with{InventoryRevision=current.InventoryRevision})!=current)
            throw new InvalidDataException("fuhu_magic_snapshot_identity");
    }
    private static LuohanMagicAttackSnapshot CaptureSource(OnlineState state,uint id,bool staff=false)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        var item=MobileTumoEquipmentPolicy.Instance(state,id,staff?MobileFuhuWeaponCatalog.Type:MobileLuohanWeaponCatalog.Type);
        int level=state.Gameplay.Actors[id].Level,route=state.AdventurePlayers[id].Route;
        var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(level,route);
        var s=new LuohanMagicAttackSnapshot(1,owner.Revision,item.Guid,item.Serial,item.SourceInstanceId,item.SourceGeneration,
            item.ItemSeed,item.CreationTime,staff?8:0,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,item.Series,level,route,attrs,default,default);
        var projection=Project(s);return s with{Physical=projection.Physical,Magic=projection.Magic};
    }
    internal static void ValidateSnapshot(OnlineState state,uint id,LuohanMagicAttackSnapshot? s)
    {
        if(s is null)throw new InvalidDataException("luohan_magic_snapshot_required");
        var current=CaptureSource(state,id);
        if(s.InventoryRevision<1||s.InventoryRevision>current.InventoryRevision||
           (s with{InventoryRevision=current.InventoryRevision})!=current)
            throw new InvalidDataException("luohan_magic_snapshot_identity");
    }
    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
        =>ResolveClosed(s,hp,probabilitySeed,externalSeed,health,grant,Primary.Luohan);
    // A second named entry, not an open source-X/skill registration path.
    internal static BladeRootCombatTrace ResolveJiaye(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
        =>ResolveClosed(s,hp,probabilitySeed,externalSeed,health,grant,Primary.Jiaye);
    internal static BladeRootCombatTrace ResolveWeituo(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
        =>ResolveClosed(s,hp,probabilitySeed,externalSeed,health,grant,Primary.Weituo);
    internal static BladeRootCombatTrace ResolveWenshu(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
        =>ResolveClosed(s,hp,probabilitySeed,externalSeed,health,grant,Primary.Wenshu);
    internal static BladeRootCombatTrace ResolveDaxumi(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot targetDefense)
        =>ResolveClosed(s,hp,probabilitySeed,externalSeed,health,grant,Primary.Daxumi,targetDefense);
    internal static BladeRootCombatTrace ResolveFuhu(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
        =>ResolveClosed(s,hp,probabilitySeed,externalSeed,health,grant,Primary.Fuhu);
    private enum Primary { Luohan, Jiaye, Weituo, Wenshu, Daxumi, Fuhu }
    private static BladeRootCombatTrace ResolveClosed(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,Primary source,DaxumiTargetDefenseSnapshot? targetDefense=null)
    {
        bool jiaye=source==Primary.Jiaye,weituo=source==Primary.Weituo,wenshu=source==Primary.Wenshu,daxumi=source==Primary.Daxumi,fuhu=source==Primary.Fuhu;
        if(fuhu)FuhuRootCombatArithmetic.ValidateSource();
        else if(daxumi){DaxumiRootCombatArithmetic.ValidateSource();DaxumiRootCombatArithmetic.ValidateDefense(targetDefense);}
        else if(wenshu)WenshuRootCombatArithmetic.ValidateSource();else if(weituo)WeituoRootCombatArithmetic.ValidateSource();else if(jiaye)JiayeRootCombatArithmetic.ValidateSource();else ValidateSource();
        if(!daxumi&&targetDefense is not null)throw new InvalidDataException("daxumi_defense_forbidden_for_other_root");
        if(!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health)||hp<1||hp>health.MaxHp||s.Version!=1||
           s.PlayerLevel!=1||s.PlayerRoute!=0||s.Detail!=(fuhu?8:0)||s.Durability!=70||s.WeaponGuid==0||s.WeaponSerial!=s.WeaponGuid||
           s.SourceInstanceId!=(fuhu?3:2)||s.SourceGeneration!=1||s.Attributes!=BladeRootCombatArithmetic.ProjectTestAttributes(1,0))
            throw new NotSupportedException("luohan_magic_finite_domain");
        var rebuilt=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(fuhu?MobileTumoEquipmentPolicy.StaffTemplate:MobileTumoEquipmentPolicy.GloveTemplate,s.ItemSeed,s.CreationTime);
        if(s.PhysicalPacked!=rebuilt.PhysicalPacked||s.MagicPacked!=rebuilt.MagicPacked||s.WeaponSeries!=rebuilt.Series)
            throw new InvalidDataException("luohan_magic_source_item");
        var projected=Project(s);
        if(s.Physical!=projected.Physical||s.Magic!=projected.Magic)throw new InvalidDataException("luohan_magic_projection");
        int accuracy=BladeRootCombatArithmetic.DachengAccuracy(grant);
        int rate=TrainingArithmetic.HitRate(new(accuracy,0,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(probabilitySeed,rate);
        uint probability=hit.NextSeed,external=externalSeed;int draws=1,externalDraws=0;
        int? actorDraw=null,weaponDraw=null,attack=null,weapon=null,raw=null;
        ProbabilityDraw? factor=null,maximum=null,midpoint=null;ActiveDamageTrace? type1=null;BladeRootCombatSettlement? settlement=null;
        var parameters=source==Primary.Luohan?SourceParameters.Value:jiaye?JiayeRootCombatArithmetic.Parameters:null;
        int factorProbability=parameters is null?TrainingArithmetic.Probability(new(0,20,0,100,100,0,0,1)):
            TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,0,0,1));
        ProbabilityDraw? amplifier=null;int groupPercent=0;
        if(!hit.Passed)return Trace("miss");
        if(daxumi)
        {
            // Original ID4 precedes ID10; this is a separate probability draw.
            amplifier=TrainingArithmetic.DrawProbability(probability,100);probability=amplifier.Value.NextSeed;draws++;
            if(amplifier.Value.Passed)groupPercent=DaxumiSource.AddEnemyDefensePercent(0,2,targetDefense!.ExternalPercent9e,targetDefense!.InternalPercent9d);
        }
        factor=TrainingArithmetic.DrawProbability(probability,factorProbability);probability=factor.Value.NextSeed;draws++;
        if(!factor.Value.Passed)return Trace("factor_miss");
        int Rand()
        {
            external=unchecked(external*1664525u+1013904223u);int value=(int)(external>>1);externalDraws++;
            if(externalDraws==1&&s.Magic.Minimum!=s.Magic.Maximum)actorDraw=value;else weaponDraw=value;return value;
        }
        uint Lcg(uint limit)
        {
            if(limit!=100)throw new NotSupportedException("luohan_override_limit");
            var next=TrainingArithmetic.DrawProbability(probability,0);probability=next.NextSeed;draws++;
            if(maximum is null)maximum=next;else if(midpoint is null)midpoint=next;else throw new InvalidDataException("luohan_override_count");
            return (uint)next.Draw;
        }
        var sample=SourceAttack.Sample(projected,Domain(),1,0,Rand,Lcg);
        if(sample.ProbabilityLcgDraws!=2||sample.Values.ExternalRandDraws!=externalDraws)throw new InvalidDataException("luohan_sample_count");
        attack=sample.Values.Attack;weapon=sample.Values.Weapon;
        uint criticalSeed=probability;
        type1=ActiveSkillArithmetic.ResolveFactor(attack.Value,hp,criticalSeed,fuhu?70:daxumi?200:wenshu?70:weituo?80:parameters!.Coefficients.X,daxumi?targetDefense!.FixedDefense1a:4,daxumi?targetDefense!.InternalPercent9d:3,10,groupPercent:groupPercent,sourceZ:fuhu?90:0,sampledWeapon:weapon);
        var critical=TrainingArithmetic.DrawProbability(criticalSeed,type1.CriticalChance);
        if(type1.NextSeed!=critical.NextSeed||type1.CriticalDraw!=critical.Draw||type1.SeriesFactor!=100)
            throw new InvalidDataException("luohan_type1_critical_series");
        probability=type1.NextSeed;draws++;raw=type1.Factor;
        settlement=new(type1.PreDefense,type1.Defense.Fixed,type1.Defense.Percent,type1.Defense.Applied,checked((int)type1.Defense.Residual),
            type1.SeriesFactor,type1.CriticalChance,critical,type1.CriticalBonus,type1.Destiny,type1.Damage,type1.HpBefore,type1.HpAfter);
        return Trace("hit");
        BladeRootCombatTrace Trace(string outcome)=>new(fuhu?FuhuRootCombatArithmetic.Contract:daxumi?DaxumiRootCombatArithmetic.Contract:wenshu?WenshuRootCombatArithmetic.Contract:weituo?WeituoRootCombatArithmetic.Contract:jiaye?JiayeRootCombatArithmetic.Contract:Contract,fuhu?46:daxumi?41:wenshu?39:weituo?38:jiaye?36:35,fuhu?11046:daxumi?11075:wenshu?11073:weituo?11072:jiaye?11070:11069,1,s.PlayerLevel,s.PlayerRoute,s.Attributes,raw,factorProbability,rate,
            probabilitySeed,probability,draws,hit,factor,settlement,hp,settlement?.HpAfter??hp,settlement?.Damage??0,outcome)
            {DachengPassive=grant,MagicAttack=new(s,externalSeed,external,externalDraws,actorDraw,weaponDraw,maximum,midpoint,attack,weapon,type1){DaxumiAmplifier=daxumi?new(targetDefense!,4,2,amplifier,groupPercent):null}};
    }
}
