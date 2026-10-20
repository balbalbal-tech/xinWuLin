using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// Unlike the unavailable sword producer, this named producer consumes the
// already-registered actual staff1010 owner. No CaptureFuhu/attack alias.
internal static class WuxiangSnapshotProducer
{
    internal sealed record Capture(WuxiangInputs Inputs,long RootRevision,
        object Owner,object Item,object Player,object Actor);
    internal static Capture FromOwner(OnlineState state,uint id,long rootRevision)
    {
        if(rootRevision<1||!MobileBladeRootCombatPolicy.WorldEnabled(state)||
            MobileTumoEquipmentPolicy.View(state,id) is not{Approved:true,Type:MobileWuxiangContract.WeaponType})
            throw new InvalidOperationException("wuxiang_actual_staff_required");
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileWuxiangContract.WeaponType);
        var player=state.AdventurePlayers[id];var actor=state.Gameplay.Actors[id];
        return new(BuildInput(state,id,owner.Revision),rootRevision,owner,item,player,actor);
    }
    private static WuxiangInputs BuildInput(OnlineState state,uint id,long equipmentRevision)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileWuxiangContract.WeaponType);
        var player=state.AdventurePlayers[id];var actor=state.Gameplay.Actors[id];
        if(equipmentRevision<1||equipmentRevision>owner.Revision)throw new InvalidDataException("wuxiang_equipment_revision");
        var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(actor.Level,player.Route);
        // Reuse only the explicit current NEW attribute projection. The weapon
        // source instance/seed/packed values remain captured in this own witness.
        string hash=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{
            Policy="NEW-wuxiang-real-staff-owner-source-v1",Character=id,Generation=owner.Generation,
            Revision=equipmentRevision,Item=item,Level=actor.Level,player.Route,Attributes=attributes
        },BusinessStore.Json))).ToLowerInvariant();
        var input=new WuxiangInputs(actor.Level,player.Route,attributes.Vitalty21,item.Guid,item.Type,
            MobileWuxiangContract.GsWeaponMask,equipmentRevision,hash);
        _=MobileWuxiangLedger.InitialPool(input);
        return input;
    }
    internal static void ValidateHistorical(OnlineState state,uint id,WuxiangInputs inputs)
    {
        if(inputs!=BuildInput(state,id,inputs.EquipmentRevision))
            throw new InvalidDataException("wuxiang_persistent_source_inputs");
    }
    internal static void ValidateCurrent(OnlineState state,uint id,long rootRevision,Capture capture)
    {
        var current=FromOwner(state,id,rootRevision);
        if(rootRevision!=capture.RootRevision||current.Inputs!=capture.Inputs||
            !ReferenceEquals(current.Owner,capture.Owner)||!ReferenceEquals(current.Item,capture.Item)||
            !ReferenceEquals(current.Player,capture.Player)||!ReferenceEquals(current.Actor,capture.Actor))
            throw new InvalidOperationException("wuxiang_source_owner_retired");
    }
}
