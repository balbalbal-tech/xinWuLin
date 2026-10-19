using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

// GS6's original common ordinary Lua is physical Type0/X100. The real staff
// instance also has a magic pair, but this entry never selects Type1 sampling.
internal static class OrdinaryStaffRootCombatArithmetic
{
    internal const string Contract="NEW-root-GS6-L1-real-staff-Type0-source1-v1";
    internal const string SourceSkillsSha256="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string SourceLuaSha256="b2d12b8bdea5ef17bc9b9c5c4e4746e1d5c414d47fce24c56e59ebcd7a258df1";
    internal const string SourceMissilesSha256="1f0b77e29fbed3d69d36134eb90c0b4f8439f5de9f08f60a27b502702ecb2870";
    internal const string CanonicalRules="GS6-L1-Type0-Series7-UseAR1-X100-PB0-PD100-PX100;source-skills="+SourceSkillsSha256+
        ";source-commonLua="+SourceLuaSha256+";source-missile1="+SourceMissilesSha256+";"+
        "source-WeaponLimit256-real1010-GS0,8,86-detail8-instance3-generation1;NEW-bit-rule-not-native-complete-admission;"+
        "actual-level1-route0-NEW-fivebase10-known-zero-modifiers-no-pet;source-kind5-physical5+template13..27-rebuilt-by-actual-itemSeed-creationTime;"+
        "source-Type0-actor-sample-two-P0-overrides-rawPhysicalWeapon-factor100-critical;hit5prob2external-miss1prob0external;"+
        "NEW-independent-private-root-seeds;NEW-DachengAccuracy120-dodge0-source-hitcap95;"+
        "NEW-fixeddef4-percent3-penetration10-Series7-indices0,0-critical0-destiny0;"+
        "source-wait6-order2-one-missile1-Life2-W5H5-Speed0;NEW-speed100-lifeModifier0-Corevisit-clock-delay5-life11;"+
        "NEW-accepted-target-sourcecell-placement-native>>5-current-creation;source-5x5-Xouter-Yinner-center-minus2-to-plus2;NEW-selected-target-only-no-actor-enumeration-no-selection-RNG;zero-MP-Gas;NEW-frequency1000ms;"+
        "source-mobile11277-stage0,500,433,0;NEW-normal197-atleast1000;NEW-role1011-real1010-bridge-to-role1021-default11277;"+
        "no-child-state-or-other-weapons;GS1-empty-GS2-glove-GS3-blade-values-unchanged";
    internal static BasicAttackSourceRow Row(int skill,int level)
    {
        if(skill!=6||level!=1)throw new NotSupportedException("ordinary_staff_source_outside_6_L1");
        return new(6,1,0,100,144,17,1,6,1,"damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100");
    }
    internal static void ValidateSource()
    {
        if(Row(6,1)!=new BasicAttackSourceRow(6,1,0,100,144,17,1,6,1,
            "damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100")||
           StaffBasicAttackMissileSource.Allocation(6,1)!=new BasicAttackMissileSource.Missile(1,5,5,5,11)||MobileFuhuWeaponCatalog.Detail!=8)
            throw new InvalidDataException("ordinary_staff_exact_GS6_source");
    }
    private static ExplicitZeroAttackDomain Domain()=>ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
    private static ProjectedPlayerAttack Project(BladePhysicalAttackSnapshot s)=>SourceAttack.Project(
        new(5,s.PlayerRoute,s.Attributes,new(true,1,true,s.Detail,s.Durability,1,s.PhysicalPacked,s.MagicPacked),s.WeaponSeries),Domain());
    internal static bool IsEquipped(OnlineState state,uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        return MobileTumoEquipmentPolicy.View(state,id) is{Known:true,Approved:true,Type:MobileFuhuWeaponCatalog.Type};
    }
    internal static BladePhysicalAttackSnapshot Capture(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!IsEquipped(state,id))
            throw new InvalidOperationException(MobileBladeStaffBasicAttackContract.WeaponRequiredError);
        return CaptureSource(state,id);
    }
    private static BladePhysicalAttackSnapshot CaptureSource(OnlineState state,uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileFuhuWeaponCatalog.Type);
        int level=state.Gameplay.Actors[id].Level,route=state.AdventurePlayers[id].Route;
        var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(level,route);
        var snapshot=new BladePhysicalAttackSnapshot(1,owner.Revision,item.Guid,item.Serial,item.SourceInstanceId,item.SourceGeneration,
            item.ItemSeed,item.CreationTime,MobileFuhuWeaponCatalog.Detail,item.CurrentDurability,item.PhysicalPacked,item.MagicPacked,
            item.Series,level,route,attributes,default,default);
        var projected=Project(snapshot);return snapshot with{Physical=projected.Physical,Magic=projected.Magic};
    }
    internal static void ValidateSnapshot(OnlineState state,uint id,BladePhysicalAttackSnapshot? snapshot)
    {
        if(snapshot is null)throw new InvalidDataException("ordinary_staff_physical_snapshot_required");
        var current=CaptureSource(state,id);
        // Historical casts remain valid after legal later swaps. Their exact
        // source instance/seed/time/quality pairs must remain immutable.
        if(snapshot.InventoryRevision<1||snapshot.InventoryRevision>current.InventoryRevision||
           (snapshot with{InventoryRevision=current.InventoryRevision})!=current)
            throw new InvalidDataException("ordinary_staff_physical_snapshot_identity");
    }
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        var rebuilt=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.StaffTemplate,snapshot.ItemSeed,snapshot.CreationTime);
        if(snapshot.PhysicalPacked!=rebuilt.PhysicalPacked||snapshot.MagicPacked!=rebuilt.MagicPacked||
           snapshot.WeaponSeries!=rebuilt.Series||snapshot.Durability!=rebuilt.MaximumDurability)
            throw new InvalidDataException("ordinary_staff_actual_source_instance");
        return ZhanmoRootCombatArithmetic.ResolveOrdinaryStaff(snapshot,hp,probabilitySeed,externalSeed,health,grant);
    }
}

// Original missile1 has5x5 collision/damage geometry, unlike71/74's1x1.
// Timing shares the proved formula; this NEW slice examines the selected target
// only, without enumerating actors, choosing other targets, or a selector RNG.
internal static class StaffBasicAttackMissileSource
{
    internal const string ClockAdapter=BasicAttackMissileSource.ClockAdapter;
    internal static BasicAttackMissileSource.Missile Allocation(int skill,int level)
    {
        var row=OrdinaryStaffRootCombatArithmetic.Row(skill,level);
        int delay=checked(row.MissileWaitRaw-1),life=checked(2+delay+4);
        return new(row.MissilePrototype,5,5,delay,life);
    }
    internal static (int X,int Y)[] CollisionCells(MobileWenshuOrigin origin)
    {
        MobileOrdinaryRootCastPolicy.RequireOrigin(origin);
        var cells=new (int X,int Y)[25];int i=0,cx=origin.NativeX>>5,cy=origin.NativeY>>5;
        for(int dx=-2;dx<=2;dx++)for(int dy=-2;dy<=2;dy++)cells[i++]=(checked(cx+dx),checked(cy+dy));
        return cells;
    }
    internal static bool ContainsSelectedCollision(MobileWenshuOrigin? origin,MobileWenshuOrigin? point)
    {
        if(origin is null||point is null||origin.MapId!=8||point.MapId!=8||origin.Region<0||point.Region!=origin.Region||
           origin.NativeX<0||origin.NativeY<0||point.NativeX<0||point.NativeY<0)return false;
        int x=point.NativeX>>5,y=point.NativeY>>5;
        foreach(var cell in CollisionCells(origin))if(cell.X==x&&cell.Y==y)return true;
        return false;
    }
    internal static BasicAttackMissileSource.TickAction InspectTick(long dispatchFrame,long frame,long? activationFrame,long? collisionFrame)
    {
        var allocation=Allocation(6,1);
        if(dispatchFrame<0||frame<dispatchFrame||activationFrame is{} a&&(a<dispatchFrame||a>frame)||
            collisionFrame is{} c&&(activationFrame is not{} active||c<=active||c>frame))
            throw new InvalidDataException("staff_basic_missile_frame_order");
        long elapsed=checked(frame-dispatchFrame);
        if(collisionFrame is{} collision)return frame>collision?BasicAttackMissileSource.TickAction.Retire:BasicAttackMissileSource.TickAction.Wait;
        if(activationFrame is not{} activated)return elapsed>=allocation.DelayFrames?BasicAttackMissileSource.TickAction.Activate:BasicAttackMissileSource.TickAction.Wait;
        if(frame==activated)return BasicAttackMissileSource.TickAction.Wait;
        return elapsed>=allocation.LifeFrames?BasicAttackMissileSource.TickAction.Retire:BasicAttackMissileSource.TickAction.ProbeCollision;
    }
}
