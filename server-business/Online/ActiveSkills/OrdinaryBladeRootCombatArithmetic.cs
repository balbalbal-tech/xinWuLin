using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Closed GS3 ordinary attack: the original common Lua has X100 and PB0.
// Real source blade projection/sampling is shared, not the GS24 X180 factor.
internal static class OrdinaryBladeRootCombatArithmetic
{
    internal const string Contract="NEW-root-GS3-L1-real-blade-Type0-source71-v1";
    internal const string SourceSkillsSha256="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string SourceLuaSha256="b2d12b8bdea5ef17bc9b9c5c4e4746e1d5c414d47fce24c56e59ebcd7a258df1";
    internal const string SourceMissilesSha256="1f0b77e29fbed3d69d36134eb90c0b4f8439f5de9f08f60a27b502702ecb2870";
    internal const string CanonicalRules="GS3-L1-Type0-Series7-UseAR1-X100-PB0-PD100-PX100;source-skills="+SourceSkillsSha256+
        ";source-commonLua="+SourceLuaSha256+";source-missile71="+SourceMissilesSha256+";"+
        "source-WeaponLimit8-real1001-detail3-instance1-generation1;NEW-bit-rule-not-native-complete-admission;"+
        "actual-level1-route0-NEW-fivebase10-known-zero-modifiers-no-pet;source-kind5-physical5+template20..40-rebuilt-by-actual-itemSeed-creationTime;"+
        "source-Type0-actor-sample-two-P0-overrides-rawWeapon-factor100-critical;hit5prob2external-miss1prob0external;"+
        "NEW-independent-private-root-seeds;NEW-DachengAccuracy120-dodge0-source-hitcap95;"+
        "NEW-fixeddef4-percent3-penetration10-Series7-indices0,0-critical0-destiny0;"+
        "source-wait6-order2-one-missile-Life2-W1H1-Speed0;NEW-speed100-lifeModifier0-Corevisit-clock-delay5-life11;"+
        "NEW-accepted-target-sourcecell-placement-native>>5-current-creation;zero-MP-Gas;NEW-frequency1000ms;"+
        "source-mobile11017-stage0,500,500,0-clip1000;NEW-normal197-atleast1000;no-child-state-or-other-weapons";
    internal static BasicAttackSourceRow Row(int skill,int level)
    {
        if(skill!=3||level!=1)throw new NotSupportedException("ordinary_blade_source_outside_3_L1");
        return new(3,1,0,100,112,17,71,6,1,"damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100");
    }
    internal static void ValidateSource()
    {
        if(Row(3,1)!=new BasicAttackSourceRow(3,1,0,100,112,17,71,6,1,
            "damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100")||
           BladeBasicAttackMissileSource.Allocation(3,1)!=new BasicAttackMissileSource.Missile(71,1,1,5,11)||MobileTumoWeaponCatalog.Detail!=3)
            throw new InvalidDataException("ordinary_blade_exact_GS3_source");
    }
    internal static bool IsEquipped(OnlineState state,uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        return MobileTumoEquipmentPolicy.View(state,id) is{Known:true,Approved:true,Type:MobileTumoWeaponCatalog.Type};
    }
    internal static BladePhysicalAttackSnapshot Capture(OnlineState state,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!IsEquipped(state,id))
            throw new InvalidOperationException(MobileBladeBladeBasicAttackContract.WeaponRequiredError);
        return ZhanmoRootCombatArithmetic.Capture(state,id);
    }
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        // Template endpoints are not final item endpoints. The recovered source
        // quality rebuild consumes the instance seed/time before actor projection.
        var rebuilt=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.Template,snapshot.ItemSeed,snapshot.CreationTime);
        if(snapshot.PhysicalPacked!=rebuilt.PhysicalPacked||snapshot.MagicPacked!=rebuilt.MagicPacked||
           snapshot.WeaponSeries!=rebuilt.Series||snapshot.Durability!=rebuilt.MaximumDurability)
            throw new InvalidDataException("ordinary_blade_actual_source_instance");
        return ZhanmoRootCombatArithmetic.ResolveOrdinaryBlade(snapshot,hp,probabilitySeed,externalSeed,health,grant);
    }
}

// Row71 was compared field-for-field with the original table. Its geometry and
// timing equal row74, but its source identity/admission remain independently closed.
internal static class BladeBasicAttackMissileSource
{
    internal const string ClockAdapter="NEW-one-action-per-accepted-Core-frame;caster-missile-speed100;life-modifier0;not-native-visit-clock";
    internal static BasicAttackMissileSource.Missile Allocation(int skill,int level)
    {
        var row=OrdinaryBladeRootCombatArithmetic.Row(skill,level);
        int delay=checked(row.MissileWaitRaw-1),life=checked(2+delay+4);
        return new(row.MissilePrototype,1,1,delay,life);
    }
    internal static BasicAttackMissileSource.TickAction InspectTick(long dispatchFrame,long frame,long? activationFrame,long? collisionFrame)
    {
        var allocation=Allocation(3,1);
        if(dispatchFrame<0||frame<dispatchFrame||
            activationFrame is{} a&&(a<dispatchFrame||a>frame)||
            collisionFrame is{} c&&(activationFrame is not{} active||c<=active||c>frame))
            throw new InvalidDataException("blade_basic_missile_frame_order");
        long elapsed=checked(frame-dispatchFrame);
        if(collisionFrame is{} collision)return frame>collision?BasicAttackMissileSource.TickAction.Retire:BasicAttackMissileSource.TickAction.Wait;
        if(activationFrame is not{} activated)return elapsed>=allocation.DelayFrames?BasicAttackMissileSource.TickAction.Activate:BasicAttackMissileSource.TickAction.Wait;
        if(frame==activated)return BasicAttackMissileSource.TickAction.Wait;
        return elapsed>=allocation.LifeFrames?BasicAttackMissileSource.TickAction.Retire:BasicAttackMissileSource.TickAction.ProbeCollision;
    }
}
