using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.PlayerZeroAttackSource;
using GsFoundation.EquipmentAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record OrdinaryRootAttackSnapshot(
    [property:JsonRequired] int Version,[property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int CharacterGeneration,[property:JsonRequired] long InventoryRevision,
    [property:JsonRequired] int EquipmentSlot2,[property:JsonRequired] int PlayerLevel,
    [property:JsonRequired] int PlayerRoute,[property:JsonRequired] ProjectedFiveAttributes Attributes,
    [property:JsonRequired] AttackPair Physical,[property:JsonRequired] AttackPair Magic);
internal sealed record OrdinaryRootAttackTrace(
    [property:JsonRequired] OrdinaryRootAttackSnapshot Snapshot,
    [property:JsonRequired] uint ExternalSeedBefore,[property:JsonRequired] uint ExternalSeedAfter,
    [property:JsonRequired] int ExternalDrawCount,[property:JsonRequired] BasicAttackImpact SourceTrace);

// Source GS1 X100 and original empty-slot kind5 projection. The five10 inputs,
// zero unknown modifiers, private RNG ownership and defense remain named NEW
// test policy. No old practice 60..101 input or equipped blade sample is used.
internal static class OrdinaryRootCombatArithmetic
{
    internal const string Contract="NEW-root-empty-GS1-L1-projected-five-Type0-source74-v1";
    internal const string CanonicalRules="GS1-L1-Type0-Series7-UseAR1-X100-PD100-PX100;"+
        "sourceLua=b2d12b8bdea5ef17bc9b9c5c4e4746e1d5c414d47fce24c56e59ebcd7a258df1;"+
        "actual-empty-equipment2-slot10-owner-generation-revision;actual-level1-route0;NEW-fivebase10-modifiers0-no-pet;"+
        "source-kind5-route0-physical5..5-magic10..10;source-hit-sample-two-P0-factor-critical;external0;"+
        "NEW-DachengAccuracy120-dodge0-source-hitcap95;NEW-fixeddef4-percent3-penetration10-Series7-indices0,0-critical0-destiny0;"+
        "zero-MP-Gas;independent-NEW-frequency1067ms;no-child-state-missile-other-than74;no-free-resource-or-RNG-reset";
    internal static void ValidateSource()
    {
        if(BasicAttackSource.Row(1,1)!=new BasicAttackSourceRow(1,1,0,100,96,17,74,6,1,
            "damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100")||
           BasicAttackMissileSource.Allocation(1,1)!=new BasicAttackMissileSource.Missile(74,1,1,5,11))
            throw new InvalidDataException("ordinary_root_exact_GS1_source");
    }
    private static ExplicitZeroAttackDomain Domain()=>ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
    private static ProjectedPlayerAttack Project(OrdinaryRootAttackSnapshot s)=>SourceAttack.Project(
        new(5,s.PlayerRoute,s.Attributes,new(true,0,false,0,0,0,0,0),0),Domain());
    internal static bool IsEmpty(OnlineState state,uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        return MobileTumoEquipmentPolicy.CurrentWeapon(state,id) is null&&
            state.AdventurePlayers[id].Inventory.Equipment.GetValueOrDefault(2)==0;
    }
    internal static OrdinaryRootAttackSnapshot Capture(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!IsEmpty(state,id))
            throw new InvalidOperationException(MobileBladeBasicAttackContract.WeaponRequiredError);
        return ProjectSnapshot(state,id);
    }
    private static OrdinaryRootAttackSnapshot ProjectSnapshot(OnlineState state,uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var player=state.AdventurePlayers[id];var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        int level=state.Gameplay.Actors[id].Level,route=player.Route;
        var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(level,route);
        var s=new OrdinaryRootAttackSnapshot(1,id,player.CharacterGeneration,owner.Revision,0,level,route,attrs,default,default);
        var projected=Project(s);return s with{Physical=projected.Physical,Magic=projected.Magic};
    }
    internal static void ValidateSnapshot(OnlineState state,uint id,OrdinaryRootAttackSnapshot? snapshot)
    {
        if(snapshot is null)throw new InvalidDataException("ordinary_root_snapshot_required");
        // Historical acceptance remains true after a later explicit equip. Only
        // Capture/Host commit require the current slot to be empty.
        var current=ProjectSnapshot(state,id);
        if(snapshot.InventoryRevision<1||snapshot.InventoryRevision>current.InventoryRevision||
           (snapshot with{InventoryRevision=current.InventoryRevision})!=current)
            throw new InvalidDataException("ordinary_root_snapshot_identity");
    }
    internal static BladeRootCombatTrace Resolve(OrdinaryRootAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        if(!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health)||hp<1||hp>health.MaxHp||
           s.Version!=1||s.CharacterId==0||s.CharacterGeneration<1||s.InventoryRevision<1||s.EquipmentSlot2!=0||
           s.PlayerLevel!=1||s.PlayerRoute!=0||s.Attributes!=BladeRootCombatArithmetic.ProjectTestAttributes(1,0))
            throw new InvalidDataException("ordinary_root_known_domain");
        var projection=Project(s);
        if(s.Physical!=projection.Physical||s.Magic!=projection.Magic||s.Physical!=new AttackPair(5,5)||s.Magic!=new AttackPair(10,10))
            throw new InvalidDataException("ordinary_root_projection");
        uint external=externalSeed;int externalDraws=0;
        int NextExternal(){external=unchecked(external*1664525u+1013904223u);externalDraws++;return (int)(external>>1);}
        int accuracy=BladeRootCombatArithmetic.DachengAccuracy(grant);
        var source=BasicAttackSource.Resolve(1,1,BasicAttackSource.FiniteContract,
            new(true,s.Physical,0,accuracy,0,4,3,10,0,0),hp,probabilitySeed,NextExternal);
        var hit=TrainingArithmetic.DrawProbability(probabilitySeed,source.HitRate);
        ProbabilityDraw? factor=source.Sample is{} sample?TrainingArithmetic.DrawProbability(sample.SeedAfter,100):null;
        if(source.HitDraw!=hit.Draw||source.FactorDraw!=factor?.Draw||externalDraws!=0||external!=externalSeed)
            throw new InvalidDataException("ordinary_root_source_draw_order");
        var damage=source.Damage;
        BladeRootCombatSettlement? settled=damage is null?null:new(damage.PreDefenseDamage,damage.FixedDefenseAfterPenetration,
            damage.PercentageDefense,damage.AppliedDefense,checked((int)damage.DamageAfterDefense),damage.SeriesFactor,
            damage.CriticalChance,damage.CriticalDraw,damage.CriticalBonus,damage.DestinyPerThousand,damage.Damage,damage.HpBefore,damage.HpAfter);
        return new(Contract,1,11001,1,s.PlayerLevel,s.PlayerRoute,s.Attributes,source.Sample?.Attack,100,source.HitRate,
            probabilitySeed,source.SeedAfter,source.Sample is null?1:5,hit,factor,settled,hp,damage?.HpAfter??hp,damage?.Damage??0,source.Outcome)
            {DachengPassive=grant,OrdinaryAttack=new(s,externalSeed,external,externalDraws,source)};
    }
}
