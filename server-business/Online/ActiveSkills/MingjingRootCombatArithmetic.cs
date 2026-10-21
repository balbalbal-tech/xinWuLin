using System.Security.Cryptography;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Exact source2367 arithmetic behind a separate sealed NEW ordinary policy.
// This unit alone never grants skills, debits resources or dispatches children.
internal static class MingjingRootCombatArithmetic
{
    internal const string Contract="NEW-mingjing2367-L1-real1010-Type1-five256-primary-recovery-v1";
    internal const string SourceLuaGitBlob="edc450f79f72df18673e4dc2a7e94df7d43b6ff7";
    internal const int ManaCost=10;
    internal const string CanonicalRules="source2367-mobile11049-L1-MP10-monster-AtoE256-F0-M0-X0-Y0-Z0-PA0-PB20-PC0-PD100-PX100|source-GsType1-DamageType1-Series0-UseAR1-GSweapon256-Unity512|source-ValidObject128-Missile603-count3-wait20-Sub2372-prob30-factor20|source-five-MISSLE-fields-retained-skill_param1=-66-skill_param2=66-vanish_after_collide=1-damage_interval=-1-collide_npc_missle=0|NEW-current-life-NPC-primary-only-no-projectile-or-child-dispatch-no-MISSLE-field-execution|actual1010-GS0,8,86-instance3-source-item-rebuild-and-Type1-projection|NEW-explicit-five10-L1-route0-Dacheng-accuracy120-hitcap95|NEW-Type1-known-fixed4-internal3-penetration10-neutral100-critical0-destiny0|NEW-no-attack-or-weapon-sample-zero-external-draw|NEW-independent-hit-factor-critical-LCG3877+29573-not-original-global-stream|source-movable-not-cancelable-not-implemented|NEW-ordinary-adapter-supplies-distinct-sealed-attribute-witness-no-implicit-default-or-learning";
    private static readonly Lazy<TumoSourceConfiguration> Source=new(()=>
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        byte[] table=File.ReadAllBytes(Path.Combine(root,"native","skills.txt"));
        if(table.Length!=470245||!Convert.ToHexString(SHA256.HashData(table)).Equals("6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("mingjing_source_table_pin");
        return MingjingSourceConfig.Read(2367,1,File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),File.ReadAllBytes(Path.Combine(root,"mingjing","2367.lua")));
    });
    internal static void ValidateSource()=>_=Source.Value;
    internal static LuohanMagicAttackSnapshot Capture(OnlineState state,uint id)=>LuohanRootCombatArithmetic.CaptureFuhu(state,id);
    internal static void ValidateSnapshot(OnlineState state,uint id,LuohanMagicAttackSnapshot? s)=>LuohanRootCombatArithmetic.ValidateFuhuSnapshot(state,id,s);
    private static ExplicitZeroAttackDomain Domain()=>ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
    internal static void ValidatePreparedStaff(LuohanMagicAttackSnapshot s)
    {
        if(s.Version!=1||s.InventoryRevision<1||s.PlayerLevel!=1||s.PlayerRoute!=0||s.Detail!=8||s.Durability!=70||s.WeaponGuid==0||s.WeaponSerial!=s.WeaponGuid||s.SourceInstanceId!=3||s.SourceGeneration!=1||s.Attributes!=BladeRootCombatArithmetic.ProjectTestAttributes(1,0))throw new NotSupportedException("mingjing_real_staff_finite_domain");
        var rebuilt=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.StaffTemplate,s.ItemSeed,s.CreationTime);
        if(s.PhysicalPacked!=rebuilt.PhysicalPacked||s.MagicPacked!=rebuilt.MagicPacked||s.WeaponSeries!=rebuilt.Series)throw new InvalidDataException("mingjing_real_staff_source_item");
        var projected=SourceAttack.Project(new(5,s.PlayerRoute,s.Attributes,new(true,1,true,s.Detail,s.Durability,1,s.PhysicalPacked,s.MagicPacked),s.WeaponSeries),Domain());
        if(s.Physical!=projected.Physical||s.Magic!=projected.Magic)throw new InvalidDataException("mingjing_real_staff_projection");
    }
    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        ValidateSource();ValidatePreparedStaff(s);
        if(!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health)||hp<1||hp>health.MaxHp)throw new NotSupportedException("mingjing_known_current_monster_health_domain");
        var a=s.Attributes;int raw=MingjingSourceConfig.RawL1(new(a.Strength18,a.Vitalty21,a.Dexterity19,a.Energy20,a.Observe22));
        int chance=TrainingArithmetic.Probability(new(0,20,0,100,100,0,0,1));
        int rate=TrainingArithmetic.HitRate(new(BladeRootCombatArithmetic.DachengAccuracy(grant),0,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(probabilitySeed,rate);uint probability=hit.NextSeed;int draws=1;
        ProbabilityDraw? factor=null;BladeRootCombatSettlement? settlement=null;ActiveDamageTrace? type1=null;
        if(!hit.Passed)return Trace("miss");
        factor=TrainingArithmetic.DrawProbability(probability,chance);probability=factor.Value.NextSeed;draws++;
        if(!factor.Value.Passed)return Trace("factor_miss");
        // Resolved five-attribute factor, never a fabricated attack sample or
        // replacement sourceX100/sourceZ125. Use the distinct Type1 defense order.
        int preDefense=Math.Max(TrainingArithmetic.ApplyIdentityCap(raw,0),1);
        var defense=ActiveSkillArithmetic.Defense(preDefense,4,3,10);
        int series=TrainingArithmetic.SeriesFactor(0,0);long afterSeries=checked(defense.Residual*series/100);
        var attributes=new CriticalAttributes(0,0,0,0,0,0);int criticalChance=TrainingArithmetic.CriticalChance(attributes);
        var critical=TrainingArithmetic.DrawProbability(probability,criticalChance);
        int bonus=critical.Passed?TrainingArithmetic.CriticalDamageBonus(attributes):0;
        long afterCritical=critical.Passed?checked(afterSeries*(100+bonus)/100):afterSeries;
        int destiny=TrainingArithmetic.DestinyPerThousand(new(0,0));long afterDestiny=checked(afterCritical*destiny/1000);
        int damage=checked((int)Math.Min(Math.Max(afterDestiny,1),hp));
        type1=new(0,raw,preDefense,defense,series,afterSeries,criticalChance,critical.Draw,bonus,afterCritical,destiny,afterDestiny,damage,hp,hp-damage,critical.NextSeed);
        probability=critical.NextSeed;draws++;
        settlement=new(preDefense,defense.Fixed,defense.Percent,defense.Applied,checked((int)defense.Residual),series,criticalChance,critical,bonus,destiny,damage,hp,hp-damage);
        return Trace("hit");
        BladeRootCombatTrace Trace(string outcome)=>new(Contract,2367,11049,1,s.PlayerLevel,s.PlayerRoute,a,raw,chance,rate,probabilitySeed,probability,draws,hit,factor,settlement,hp,settlement?.HpAfter??hp,settlement?.Damage??0,outcome)
        {DachengPassive=grant,MagicAttack=new(s,externalSeed,externalSeed,0,null,null,null,null,null,null,type1)};
    }
}
