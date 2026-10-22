using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record StoredOrdinaryRootMissile(
    [property:JsonRequired] long DispatchFrame,[property:JsonRequired] MobileWenshuOrigin Origin)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? ActivatedFrame{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? ActivatedMs{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? RetiredFrame{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? RetiredMs{get;init;}
}
internal sealed record OrdinaryRootCollision(
    [property:JsonRequired] long CoreFrame,[property:JsonRequired] MobileWenshuOrigin TargetPoint);

// Source74's accepted-Core visit order is persisted independently of NPC
// LastFrame and the two followup skills' accepted-Core counter. Cold validation
// recomputes proofs and seeds only; it never schedules a missile or HP write.
internal static class MobileOrdinaryRootCastPolicy
{
    internal static bool IsOrdinary(StoredMobileTumoCast cast)=>cast.DefinitionId is MobileBladeBasicAttackContract.DefinitionId or MobileBladeBladeBasicAttackContract.DefinitionId or MobileBladeGloveBasicAttackContract.DefinitionId or MobileBladeStaffBasicAttackContract.DefinitionId;
    internal static bool IsCurrentWeaponValid(OnlineState state,uint id,StoredMobileTumoCast cast)
    {
        if(cast.ConfiguredAttack is not null)
        {
            try{ConfiguredWeaponCombatPolicy.RequireCurrent(state,id,cast);return true;}
            catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException){return false;}
        }
        return cast.DefinitionId switch
    {
        MobileBladeBasicAttackContract.DefinitionId=>OrdinaryRootCombatArithmetic.IsEmpty(state,id),
        MobileBladeBladeBasicAttackContract.DefinitionId=>OrdinaryBladeRootCombatArithmetic.IsEquipped(state,id),
        MobileBladeGloveBasicAttackContract.DefinitionId=>OrdinaryGloveRootCombatArithmetic.IsEquipped(state,id),
        MobileBladeStaffBasicAttackContract.DefinitionId=>OrdinaryStaffRootCombatArithmetic.IsEquipped(state,id),
        _=>false
        };
    }
    private static BasicAttackMissileSource.TickAction Inspect(StoredMobileTumoCast cast,long frame,long? activation,long? collision)=>
        cast.DefinitionId switch
        {
            MobileBladeBasicAttackContract.DefinitionId=>BasicAttackMissileSource.InspectTick(cast.OrdinaryMissile!.DispatchFrame,frame,activation,collision),
            MobileBladeBladeBasicAttackContract.DefinitionId=>BladeBasicAttackMissileSource.InspectTick(cast.OrdinaryMissile!.DispatchFrame,frame,activation,collision),
            MobileBladeGloveBasicAttackContract.DefinitionId=>GloveBasicAttackMissileSource.InspectTick(cast.OrdinaryMissile!.DispatchFrame,frame,activation,collision),
            MobileBladeStaffBasicAttackContract.DefinitionId=>StaffBasicAttackMissileSource.InspectTick(cast.OrdinaryMissile!.DispatchFrame,frame,activation,collision),
            _=>throw new InvalidDataException("ordinary_root_source_not_closed")
        };
    internal static bool Complete(StoredMobileTumoCast cast)=>cast.OrdinaryMissile?.RetiredFrame is not null&&
        cast.FollowupImpact is null&&cast.FollowupSkipReason is null;
    internal static int EventCount(StoredMobileTumoCast cast)=>(cast.OrdinaryMissile?.ActivatedFrame is null?0:1)+(cast.OrdinaryMissile?.RetiredFrame is null?0:1);
    internal static void RequireOrigin(MobileWenshuOrigin? point)
    {
        if(point is null||point.MapId!=8||point.Region<0||point.NativeX<0||point.NativeY<0)
            throw new InvalidDataException("ordinary_root_origin");
    }
    internal static void Validate(OnlineState state,uint id,StoredMobileTumoCast cast)
    {
        if(!IsOrdinary(cast))
        {
            if(cast.OrdinaryAttack is not null||cast.OrdinaryMissile is not null||cast.RootImpact?.OrdinaryCollision is not null||cast.FollowupImpact?.OrdinaryCollision is not null)
                throw new InvalidDataException("ordinary_root_fields_forbidden");
            return;
        }
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(MobileTumoDemoPolicy.DefinitionFor(state,cast))||
           cast.MagicAttack is not null||
           cast.FollowupImpact is not null||cast.FirstImpactAcceptedCoreFrame is not null||cast.FollowupDueAcceptedCoreFrame is not null||cast.FollowupSkipReason is not null||
           cast.OrdinaryMissile is not{} missile||missile.DispatchFrame<0)
            throw new InvalidDataException("ordinary_root_receipt_domain");
        if(cast.DefinitionId==MobileBladeBasicAttackContract.DefinitionId)
        {
            if(cast.PhysicalAttack is not null||cast.WeaponGuid!=0||cast.WeaponSerial!=0)
                throw new InvalidDataException("ordinary_root_empty_weapon_snapshot");
            OrdinaryRootCombatArithmetic.ValidateSnapshot(state,id,cast.OrdinaryAttack);
        }
        else if(cast.DefinitionId==MobileBladeStaffBasicAttackContract.DefinitionId)
        {
            if(cast.OrdinaryAttack is not null||cast.WeaponGuid!=MobileFuhuWeaponCatalog.WireGuid(id)||cast.WeaponSerial!=cast.WeaponGuid)
                throw new InvalidDataException("ordinary_root_staff_weapon_snapshot");
            OrdinaryStaffRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
        }
        else if(cast.DefinitionId==MobileBladeGloveBasicAttackContract.DefinitionId)
        {
            if(cast.OrdinaryAttack is not null||cast.WeaponGuid!=MobileLuohanWeaponCatalog.WireGuid(id)||cast.WeaponSerial!=cast.WeaponGuid)
                throw new InvalidDataException("ordinary_root_glove_weapon_snapshot");
            OrdinaryGloveRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
        }
        else if(cast.ConfiguredAttack is not null)ConfiguredWeaponCombatPolicy.ValidateAccepted(state,id,cast);
        else
        {
            if(cast.OrdinaryAttack is not null||cast.WeaponGuid!=MobileTumoWeaponCatalog.WireGuid(id)||cast.WeaponSerial!=cast.WeaponGuid)
                throw new InvalidDataException("ordinary_root_blade_weapon_snapshot");
            ZhanmoRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
        }
        RequireOrigin(missile.Origin);
        long time=cast.AcceptedMs;
        if(missile.ActivatedFrame is long activated)
        {
            if(missile.ActivatedMs is not long activatedMs||activatedMs<time||
               Inspect(cast,activated,null,null)!=BasicAttackMissileSource.TickAction.Activate)
                throw new InvalidDataException("ordinary_root_activation");
            time=activatedMs;
        }
        else if(missile.ActivatedMs is not null||cast.RootImpact is not null)
            throw new InvalidDataException("ordinary_root_missing_activation");
        if(cast.RootImpact is{} impact)
        {
            if(impact.OrdinaryCollision is not{} collision||impact.AcceptedCoreFrame is not null||impact.ResolvedMs<time)
                throw new InvalidDataException("ordinary_root_collision_required");
            RequireCollision(cast,collision.CoreFrame,collision.TargetPoint,false);time=impact.ResolvedMs;
        }
        if(missile.RetiredFrame is long retired)
        {
            if(missile.RetiredMs is not long retiredMs||retiredMs<time||
               Inspect(cast,retired,missile.ActivatedFrame,cast.RootImpact?.OrdinaryCollision?.CoreFrame)!=BasicAttackMissileSource.TickAction.Retire)
                throw new InvalidDataException("ordinary_root_retirement");
            time=retiredMs;
        }
        else if(missile.RetiredMs is not null)throw new InvalidDataException("ordinary_root_retirement_pair");
        if(cast.Status!="pending"&&(cast.EndedMs<time||cast.Status=="resolved"&&
           (!Complete(cast)||cast.EndedMs-cast.AcceptedMs<MobileTumoDemoPolicy.DefinitionFor(state,cast).NormalStopMilliseconds)))
            throw new InvalidDataException("ordinary_root_completion_order");
    }
    internal static void RequireCollision(StoredMobileTumoCast cast,long frame,MobileWenshuOrigin? point,bool requireUnretired=true)
    {
        RequireOrigin(point);
        if(!IsOrdinary(cast)||cast.OrdinaryMissile is not{} missile||missile.ActivatedFrame is null||
           requireUnretired&&missile.RetiredFrame is not null||
           (cast.DefinitionId==MobileBladeStaffBasicAttackContract.DefinitionId?
               !StaffBasicAttackMissileSource.ContainsSelectedCollision(missile.Origin,point):
               point!.Region!=missile.Origin.Region||(point.NativeX>>5)!=(missile.Origin.NativeX>>5)||(point.NativeY>>5)!=(missile.Origin.NativeY>>5))||
           Inspect(cast,frame,missile.ActivatedFrame,null)!=BasicAttackMissileSource.TickAction.ProbeCollision)
            throw new InvalidOperationException("ordinary_root_collision_proof");
    }
    internal static StoredMobileTumoCast Stage(OnlineState next,uint id,long sequence,long now,long frame,bool retire)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(next)||next.MobileTumoCasts?.GetValueOrDefault(id) is not{} owner||
           owner.Generation!=next.AdventurePlayers[id].CharacterGeneration||owner.Version!=MobileTumoDemoPolicy.CastVersion(next)||
           owner.Casts.LastOrDefault() is not{} cast||cast.Sequence!=sequence||cast.Status!="pending"||!IsOrdinary(cast)||
           cast.OrdinaryMissile is not{} missile||now<cast.AcceptedMs||missile.RetiredFrame is not null)
            throw new InvalidOperationException("ordinary_root_lifecycle_owner");
        Validate(next,id,cast);
        long lastTime=cast.RootImpact?.ResolvedMs??missile.ActivatedMs??cast.AcceptedMs;
        if(now<lastTime||!retire&&missile.ActivatedFrame is not null||
           Inspect(cast,frame,missile.ActivatedFrame,cast.RootImpact?.OrdinaryCollision?.CoreFrame)!=
               (retire?BasicAttackMissileSource.TickAction.Retire:BasicAttackMissileSource.TickAction.Activate))
            throw new InvalidOperationException("ordinary_root_lifecycle_order");
        var changed=retire?missile with{RetiredFrame=frame,RetiredMs=now}:missile with{ActivatedFrame=frame,ActivatedMs=now};
        var updated=cast with{OrdinaryMissile=changed};
        var nextOwner=owner with{Revision=checked(owner.Revision+1),Casts=[..owner.Casts.Take(owner.Casts.Count-1),updated]};
        var metric=next.MobileMetricRecords[id];var nextMetric=metric with{Revision=checked(metric.Revision+1)};
        long playerRevision=checked(next.AdventurePlayers[id].Revision+1);
        next.MobileTumoCasts![id]=nextOwner;next.MobileMetricRecords[id]=nextMetric;next.AdventurePlayers[id].Revision=playerRevision;
        return updated;
    }
}
