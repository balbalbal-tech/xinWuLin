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
    internal static void ValidateSource()
    {
        var row=LuohanSource.Row(35,1);
        if(row.SkillId!=35||row.Level!=1||row.DamageX!=95||row.DamageProbabilityB!=20||row.DamageProbabilityX!=100||
           row.UseAr!=1||row.StateZ!=1||row.StateProbabilityX!=25||row.NextWaitRaw!=9||row.MissileCount!=1||
           row.DamageVector!="damage_life,0,0,0,0,0,0,0,95,0,0,0,20,0,100,100"||
           row.StateVector!="state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25")
            throw new InvalidDataException("luohan_root_exact_source35_L1");
        _=SourceType1PrimaryParameters.Current.Require(35,1);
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
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)
        =>ResolvePlan(Type1PrimaryExecutionPlan.Require(35,1),s,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
    // A second named entry, not an open source-X/skill registration path.
    internal static BladeRootCombatTrace ResolveJiaye(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)
        =>ResolvePlan(Type1PrimaryExecutionPlan.Require(36,1),s,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
    internal static BladeRootCombatTrace ResolveWeituo(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)
        =>ResolvePlan(Type1PrimaryExecutionPlan.Require(38,1),s,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
    internal static BladeRootCombatTrace ResolveWenshu(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)
        =>ResolvePlan(Type1PrimaryExecutionPlan.Require(39,1),s,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
    internal static BladeRootCombatTrace ResolveDaxumi(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot targetDefense)
        =>ResolvePlan(Type1PrimaryExecutionPlan.Require(41,1),s,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
    internal static BladeRootCombatTrace ResolveFuhu(LuohanMagicAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)
        =>ResolvePlan(Type1PrimaryExecutionPlan.Require(46,1),s,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
    internal static BladeRootCombatTrace ResolvePlan(Type1PrimaryExecutionPlan plan,LuohanMagicAttackSnapshot s,int hp,
        uint probabilitySeed,uint externalSeed,MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,
        DaxumiTargetDefenseSnapshot? targetDefense=null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        bool daxumi=plan.Defense==Type1PrimaryExecutionPlan.DefenseKind.ExistingDaxumiWitness;
        bool fuhu=plan.Snapshot==Type1PrimaryExecutionPlan.SnapshotKind.Staff;
        plan.ValidateSource();
        SourceTargetDefensePolicy.Validate(targetDefense);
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
        var k=Type1PrimaryKernel.Resolve(plan,projected,Domain(),hp,probabilitySeed,externalSeed,
            new(accuracy,0,0,0,10,10,5,95),targetDefense!.FixedDefense1a,
            targetDefense.InternalPercent9d,targetDefense.ExternalPercent9e,10);
        return new(plan.Contract,plan.SourceId,plan.DisplayId,1,s.PlayerLevel,s.PlayerRoute,s.Attributes,
            k.RawFactor,k.FactorProbability,k.HitRate,probabilitySeed,k.ProbabilitySeedAfter,k.ProbabilityDrawCount,
            k.Hit,k.Factor,k.Settlement,hp,k.Settlement?.HpAfter??hp,k.Settlement?.Damage??0,k.Outcome)
            {DachengPassive=grant,MagicAttack=new(s,externalSeed,k.ExternalSeedAfter,k.ExternalDrawCount,
                k.ActorDraw,k.WeaponDraw,k.MaximumOverride,k.MidpointOverride,k.SampledAttack,k.SampledWeapon,k.Damage)
                {DaxumiAmplifier=daxumi?new(targetDefense!,4,2,k.AmplifierDraw,k.AmplifierPercent):null}};
    }
}
