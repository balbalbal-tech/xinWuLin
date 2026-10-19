using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

// GS2's original common ordinary Lua is physical Type0/X100. The real glove
// instance also has a magic pair, but this entry never selects Type1 sampling.
internal static class OrdinaryGloveRootCombatArithmetic
{
    internal const string Contract="NEW-root-GS2-L1-real-glove-Type0-source74-v1";
    internal const string SourceSkillsSha256="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string SourceLuaSha256="b2d12b8bdea5ef17bc9b9c5c4e4746e1d5c414d47fce24c56e59ebcd7a258df1";
    internal const string SourceMissilesSha256="1f0b77e29fbed3d69d36134eb90c0b4f8439f5de9f08f60a27b502702ecb2870";
    internal const string CanonicalRules="GS2-L1-Type0-Series7-UseAR1-X100-PB0-PD100-PX100;source-skills="+SourceSkillsSha256+
        ";source-commonLua="+SourceLuaSha256+";source-missile74="+SourceMissilesSha256+";"+
        "source-WeaponLimit1-real1005-GS0,0,3-detail0-instance2-generation1;NEW-bit-rule-not-native-complete-admission;"+
        "actual-level1-route0-NEW-fivebase10-known-zero-modifiers-no-pet;source-kind5-physical5+template20..40-rebuilt-by-actual-itemSeed-creationTime;"+
        "source-Type0-actor-sample-two-P0-overrides-rawPhysicalWeapon-factor100-critical;hit5prob2external-miss1prob0external;"+
        "NEW-independent-private-root-seeds;NEW-DachengAccuracy120-dodge0-source-hitcap95;"+
        "NEW-fixeddef4-percent3-penetration10-Series7-indices0,0-critical0-destiny0;"+
        "source-wait6-order2-one-missile74-Life2-W1H1-Speed0;NEW-speed100-lifeModifier0-Corevisit-clock-delay5-life11;"+
        "NEW-accepted-target-sourcecell-placement-native>>5-current-creation;zero-MP-Gas;NEW-frequency1067ms;"+
        "source-mobile11001-stage0,667,400,0;NEW-normal197-atleast1067;NEW-role1011-real1005-bridge-to-role1031-default11001;"+
        "no-child-state-or-other-weapons;GS1-empty-and-GS3-blade-values-unchanged";
    internal static BasicAttackSourceRow Row(int skill,int level)
    {
        if(skill!=2||level!=1)throw new NotSupportedException("ordinary_glove_source_outside_2_L1");
        return new(2,1,0,100,96,17,74,6,1,"damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100");
    }
    internal static void ValidateSource()
    {
        if(Row(2,1)!=new BasicAttackSourceRow(2,1,0,100,96,17,74,6,1,
            "damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100")||
           GloveBasicAttackMissileSource.Allocation(2,1)!=new BasicAttackMissileSource.Missile(74,1,1,5,11)||MobileLuohanWeaponCatalog.Detail!=0)
            throw new InvalidDataException("ordinary_glove_exact_GS2_source");
    }
    private static ExplicitZeroAttackDomain Domain()=>ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
    private static ProjectedPlayerAttack Project(BladePhysicalAttackSnapshot s)=>SourceAttack.Project(
        new(5,s.PlayerRoute,s.Attributes,new(true,1,true,s.Detail,s.Durability,1,s.PhysicalPacked,s.MagicPacked),s.WeaponSeries),Domain());
    internal static bool IsEquipped(OnlineState state,uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        return MobileTumoEquipmentPolicy.View(state,id) is{Known:true,Approved:true,Type:MobileLuohanWeaponCatalog.Type};
    }
    internal static BladePhysicalAttackSnapshot Capture(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!IsEquipped(state,id))
            throw new InvalidOperationException(MobileBladeGloveBasicAttackContract.WeaponRequiredError);
        return CaptureSource(state,id);
    }
    private static BladePhysicalAttackSnapshot CaptureSource(OnlineState state,uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileLuohanWeaponCatalog.Type);
        int level=state.Gameplay.Actors[id].Level,route=state.AdventurePlayers[id].Route;
        var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(level,route);
        var snapshot=new BladePhysicalAttackSnapshot(1,owner.Revision,item.Guid,item.Serial,item.SourceInstanceId,item.SourceGeneration,
            item.ItemSeed,item.CreationTime,MobileLuohanWeaponCatalog.Detail,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,
            item.Series,level,route,attributes,default,default);
        var projected=Project(snapshot);return snapshot with{Physical=projected.Physical,Magic=projected.Magic};
    }
    internal static void ValidateSnapshot(OnlineState state,uint id,BladePhysicalAttackSnapshot? snapshot)
    {
        if(snapshot is null)throw new InvalidDataException("ordinary_glove_physical_snapshot_required");
        var current=CaptureSource(state,id);
        // Historical casts remain valid after legal later swaps. Their exact
        // source instance/seed/time/quality pairs must remain immutable.
        if(snapshot.InventoryRevision<1||snapshot.InventoryRevision>current.InventoryRevision||
           (snapshot with{InventoryRevision=current.InventoryRevision})!=current)
            throw new InvalidDataException("ordinary_glove_physical_snapshot_identity");
    }
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        var rebuilt=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.GloveTemplate,snapshot.ItemSeed,snapshot.CreationTime);
        if(snapshot.PhysicalPacked!=rebuilt.PhysicalPacked||snapshot.MagicPacked!=rebuilt.MagicPacked||
           snapshot.WeaponSeries!=rebuilt.Series||snapshot.Durability!=rebuilt.MaximumDurability)
            throw new InvalidDataException("ordinary_glove_actual_source_instance");
        return ZhanmoRootCombatArithmetic.ResolveOrdinaryGlove(snapshot,hp,probabilitySeed,externalSeed,health,grant);
    }
}

// GS2's original row independently identifies74 and the same wait/order/shape.
// Delegate the already-closed74 single-visit machine; keep the original GS1 API.
internal static class GloveBasicAttackMissileSource
{
    internal const string ClockAdapter=BasicAttackMissileSource.ClockAdapter;
    internal static BasicAttackMissileSource.Missile Allocation(int skill,int level)
    {
        var row=OrdinaryGloveRootCombatArithmetic.Row(skill,level);
        var original=BasicAttackSource.Row(1,1);
        if(row.MissilePrototype!=original.MissilePrototype||row.MissileWaitRaw!=original.MissileWaitRaw||row.MissileCount!=original.MissileCount)
            throw new InvalidDataException("ordinary_glove_source74_allocation");
        return BasicAttackMissileSource.Allocation(1,1);
    }
    internal static BasicAttackMissileSource.TickAction InspectTick(long dispatchFrame,long frame,long? activationFrame,long? collisionFrame)
    {
        _=Allocation(2,1);
        return BasicAttackMissileSource.InspectTick(dispatchFrame,frame,activationFrame,collisionFrame);
    }
}
