using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
using EquipmentSource=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Prepared exact source adapters, NOT registration or ownership admission.
// The ordinary inventory/catalog transaction must supply a validated actual
// source instance and enforce selected equipped8/9 before any future caller.
internal static class RootWeaponCombatArithmetic
{
    internal const string StickContract="NEW-stick116-L1-real1009-Type0-C55E45X80-selected-primary-v1";
    internal const string SpearContract="NEW-spear722-L1-real1006-Type0-X30-selected-primary-v1";
    internal const string CanonicalRules="source116-MP3-C55E45X80-PB20-PD100-PX100-F0-comment-not-active;source722-MP3-X30-PB20-PD100-PX100;"+
        "source-Type0-Series7-UseAR1-weapon32-or64-distinct-Unity64-or128;"+
        "source-ordinary-real1009-GS0,5,29-instance8-and1006-GS0,6,97-instance9-original-template-seed-time;"+
        "NEW-level1-route0-fivebase10-known-zero-owner-modifiers-no-pet-active1;"+
        "source-kind5-Type0-mode0-actor-sample-two-P0-overrides-rawWeapon;"+
        "NEW-private-independent-external1664525+1013904223-probability3877+29573;"+
        "NEW-Dacheng-accuracy120-dodge0-effectiveLevelDiff0-source-hitcap95;"+
        "NEW-Type0-fixeddef4-percent3-penetration10-Series7-indices0,0-critical0-destiny0;"+
        "NEW-single-selected-current-life-primary-not116-Next242-Sub243-missile69-or722-Next746-three-missile400;"+
        "NOT-ADMITTED-inventory-NPC-learning-cost-cooldown-wire-persistence-hooks-pending";
    internal sealed record Spec(int Source,int Display,uint Type,int Detail,long Instance,uint Prefix,string Contract);
    internal static Spec Specification(int source)=>source switch
    {116=>new(116,11806,1009,5,8,0x6B000000,StickContract),722=>new(722,11026,1006,6,9,0x6C000000,SpearContract),_=>throw new NotSupportedException("root_weapon_only116_722")};
    private static readonly Lazy<SourceDamageLifeParameters> Stick=new(()=>Read(116));
    private static readonly Lazy<SourceDamageLifeParameters> Spear=new(()=>Read(722));
    private static SourceDamageLifeParameters Read(int source)
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        var c=RootWeaponSourceConfig.ReadOriginalLiteral(source,1,File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),File.ReadAllBytes(Path.Combine(root,"root-weapons",source+".lua")));
        ValidateConfiguration(c);
        var parameters=SourceDamageLifeParameters.Parse(c.Records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"&&r.Value.StartsWith("damage_life,",StringComparison.Ordinal)));
        if(parameters.Maximum!=0)throw new NotSupportedException("root_weapon_factor_cap_not_admitted");
        return parameters;
    }
    internal static void ValidateSource(){_=Stick.Value;_=Spear.Value;}
    internal static void ValidateConfiguration(TumoSourceConfiguration c)
    {
        _=Specification(c.SkillId);
        if(c.Level!=1||c.ManaPointCost!=3||c.Records is null)throw new InvalidDataException("root_weapon_configuration_domain");
        TumoSourceRecord[] expected=c.SkillId==116?
        [new("SKILL_LEVEL_BASE_ATTRIB",1,"skill_burst_time,12"),new("SKILL_LEVEL_BASE_ATTRIB",2,"skill_nextskill_wait_time,4"),new("SKILL_LEVEL_BASE_ATTRIB",3,"skill_sub_skill1_probability,0"),new("SKILL_LEVEL_BASE_ATTRIB",4,"skill_sub_skill1_factor,0"),new("SKILL_LEVEL_COST_ATTRIB",1,"cost_mana_point,3"),new("SKILL_LEVEL_MISSLE_ATTRIB",1,"skill_missle_num,1"),new("SKILL_MAGIC_DAMAGE_ATTRIB",1,"damage_life,0,0,55,0,45,0,0,80,0,0,0,20,0,100,100")]:
        [new("SKILL_LEVEL_BASE_ATTRIB",1,"skill_burst_time,36"),new("SKILL_LEVEL_COST_ATTRIB",1,"cost_mana_point,3"),new("SKILL_LEVEL_MISSLE_ATTRIB",1,"skill_missle_num,3"),new("SKILL_MAGIC_DAMAGE_ATTRIB",1,"damage_life,0,0,0,0,0,0,0,30,0,0,0,20,0,100,100")];
        if(!c.Records.SequenceEqual(expected))throw new InvalidDataException("root_weapon_exact_source_records");
    }
    private static ExplicitZeroAttackDomain Domain()=>ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
    private static ProjectedPlayerAttack Project(BladePhysicalAttackSnapshot s)=>SourceAttack.Project(new(5,s.PlayerRoute,s.Attributes,new(true,1,true,s.Detail,s.Durability,1,s.PhysicalPacked,s.MagicPacked),s.WeaponSeries),Domain());
    internal static BladePhysicalAttackSnapshot CapturePreparedSource(int source,uint character,StoredTumoWeaponInstance item,long revision)
    {
        var spec=Specification(source);
        if(character is 0 or >0xFFFFFF || item is null||item.Type!=spec.Type||item.Guid!=(spec.Prefix|character)||item.Serial!=item.Guid||
            item.SourceInstanceId!=spec.Instance||item.SourceGeneration!=1||item.SourceSha256!=MobileIronSpearPolicy.SourceSha256||item.RebuildSha256!=MobileWeaponInstancePolicy.RebuildSha256||
            item.MaximumDurability!=70||item.CurrentDurability!=70||item.Grant is null||item.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(item.Grant.AcceptedMs))
            throw new InvalidDataException("root_weapon_prepared_actual_source_item");
        var s=new BladePhysicalAttackSnapshot(1,revision,item.Guid,item.Serial,item.SourceInstanceId,item.SourceGeneration,item.ItemSeed,item.CreationTime,spec.Detail,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,BladeRootCombatArithmetic.ProjectTestAttributes(1,0),default,default);
        var p=Project(s);s=s with{Physical=p.Physical,Magic=p.Magic};ValidateSnapshotShape(spec,s);return s;
    }
    // 'current' must itself come from the already validated ordinary source
    // owner. This permits revision growth, never substituting a new source item.
    internal static void ValidateHistoricalSnapshot(int source,BladePhysicalAttackSnapshot accepted,BladePhysicalAttackSnapshot current)
    {
        var spec=Specification(source);ValidateSnapshotShape(spec,accepted);ValidateSnapshotShape(spec,current);
        if(accepted.InventoryRevision>current.InventoryRevision||(accepted with{InventoryRevision=current.InventoryRevision})!=current)throw new InvalidDataException("root_weapon_historical_source_changed");
    }
    private static void ValidateSnapshotShape(Spec spec,BladePhysicalAttackSnapshot s)
    {
        if(s.Version!=1||s.InventoryRevision is <1 or >1_000_000_000||s.PlayerLevel!=1||s.PlayerRoute!=0||s.Detail!=spec.Detail||s.Durability!=70||s.WeaponGuid!=(spec.Prefix|(s.WeaponGuid&0xFFFFFF))||(s.WeaponGuid&0xFFFFFF)==0||s.WeaponSerial!=s.WeaponGuid||s.SourceInstanceId!=spec.Instance||s.SourceGeneration!=1||s.Attributes!=BladeRootCombatArithmetic.ProjectTestAttributes(1,0))throw new NotSupportedException("root_weapon_finite_snapshot_domain");
        var built=EquipmentSource.RebuildOrdinaryWeapon(MobileWeaponInstancePolicy.Resolve(spec.Type).Fields,s.ItemSeed,s.CreationTime);
        if(s.PhysicalPacked!=built.PhysicalPacked||s.MagicPacked!=built.MagicPacked||s.WeaponSeries!=built.Series)throw new InvalidDataException("root_weapon_rebuild_mismatch");
        var projected=Project(s);if(projected.Physical!=s.Physical||projected.Magic!=s.Magic)throw new InvalidDataException("root_weapon_projected_source_mismatch");
    }
    // Source admission remains above; this projection only removes duplicated numeric constants.
    private static SourceDamageLifeParameters DamageParameters(int source)
        =>source switch{116=>Stick.Value,722=>Spear.Value,_=>throw new NotSupportedException("root_weapon_factor_source")};
    internal static int EvaluateRaw(int source,int attack,int weapon,GsFoundation.PlayerBaseAttributes.ProjectedFiveAttributes a)
    {
        var parameters=DamageParameters(source);
        if(attack is <0 or >1_000_000||weapon is <0 or >1_000_000||a!=BladeRootCombatArithmetic.ProjectTestAttributes(1,0))throw new NotSupportedException("root_weapon_factor_finite_domain");
        var coefficients=parameters.Coefficients;
        return TrainingArithmetic.Factor(new(new(a.Strength18,a.Vitalty21,a.Dexterity19,a.Energy20,a.Observe22),coefficients,attack,weapon,1));
    }
    internal static BladeRootCombatTrace Resolve(int source,BladePhysicalAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        var spec=Specification(source);ValidateSource();ValidateSnapshotShape(spec,s);
        if(!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health)||hp<1||hp>health.MaxHp)throw new NotSupportedException("root_weapon_target_health_domain");
        var projected=Project(s);int rate=TrainingArithmetic.HitRate(new(BladeRootCombatArithmetic.DachengAccuracy(grant),0,0,0,10,10,5,95));var hit=TrainingArithmetic.DrawProbability(probabilitySeed,rate);
        uint probability=hit.NextSeed,external=externalSeed;int draws=1,externalDraws=0;int? actorDraw=null,weaponDraw=null,attack=null,weapon=null,raw=null;
        ProbabilityDraw? maximum=null,midpoint=null,factor=null;BladeRootCombatSettlement? settled=null;
        if(!hit.Passed)return Trace("miss");
        int Rand(){external=unchecked(external*1664525u+1013904223u);int value=(int)(external>>1);externalDraws++;if(externalDraws==1&&s.Physical.Minimum!=s.Physical.Maximum)actorDraw=value;else weaponDraw=value;return value;}
        uint Lcg(uint limit){if(limit!=100)throw new InvalidDataException("root_weapon_override_limit");var n=TrainingArithmetic.DrawProbability(probability,0);probability=n.NextSeed;draws++;if(maximum is null)maximum=n;else if(midpoint is null)midpoint=n;else throw new InvalidDataException("root_weapon_override_count");return(uint)n.Draw;}
        var sample=SourceAttack.Sample(projected,Domain(),0,0,Rand,Lcg);
        if(sample.ProbabilityLcgDraws!=2||sample.Values.ExternalRandDraws!=externalDraws)throw new InvalidDataException("root_weapon_source_sample_count");
        attack=sample.Values.Attack;weapon=sample.Values.Weapon;raw=EvaluateRaw(source,attack.Value,weapon.Value,s.Attributes);
        var parameters=DamageParameters(source);
        int chance=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,attack.Value,0,1));if(chance!=100)throw new InvalidDataException("root_weapon_factor_chance");
        factor=TrainingArithmetic.DrawProbability(probability,chance);probability=factor.Value.NextSeed;draws++;
        if(!factor.Value.Passed)return Trace("factor_miss");
        if(TrainingArithmetic.SeriesFactor(0,0)!=100)throw new InvalidDataException("root_weapon_source_series7_table");
        settled=BladeRootCombatArithmetic.SettleKnownRawFactor(raw.Value,hp,probability);probability=settled.CriticalDraw.NextSeed;draws++;return Trace("hit");
        BladeRootCombatTrace Trace(string outcome)=>new(spec.Contract,source,spec.Display,1,1,0,s.Attributes,raw,100,rate,probabilitySeed,probability,draws,hit,factor,settled,hp,settled?.HpAfter??hp,settled?.Damage??0,outcome)
        {DachengPassive=grant,PhysicalAttack=new(s,externalSeed,external,externalDraws,actorDraw,weaponDraw,maximum,midpoint,attack,weapon,raw)};
    }
}
