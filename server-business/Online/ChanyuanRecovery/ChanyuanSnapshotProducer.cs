using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// Own source stamp. No reuse of CaptureFuhu, Wuxiang, attack snapshots or Unity masks.
internal static class ChanyuanSnapshotProducer
{
    internal sealed record Capture(ulong WeaponGuid,long EquipmentRevision,string WitnessSha256,long RootRevision,
        object Owner,object Item,object Player,object Actor);
    internal static Capture FromOwner(OnlineState state,uint id,long rootRevision)
    {
        if(rootRevision<1||!MobileBladeRootCombatPolicy.WorldEnabled(state)||
            MobileTumoEquipmentPolicy.View(state,id) is not{Approved:true,Type:MobileChanyuanContract.WeaponType})
            throw new InvalidOperationException("chanyuan_actual_staff_required");
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileChanyuanContract.WeaponType);
        return new(item.Guid,owner.Revision,HistoricalHash(state,id,owner.Revision),rootRevision,
            owner,item,state.AdventurePlayers[id],state.Gameplay.Actors[id]);
    }
    private static string HistoricalHash(OnlineState state,uint id,long equipmentRevision)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state,id);
        var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileChanyuanContract.WeaponType);
        if(equipmentRevision<1||equipmentRevision>owner.Revision)
            throw new InvalidDataException("chanyuan_source_equipment_revision");
        // Exact actual immutable source item instance includes packed/series/seed.
        // Revision belongs to the source item owner, not an attack-snapshot alias.
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{
            Policy="NEW-chanyuan45-source-owned1010-rebuild-v10",Character=id,Generation=owner.Generation,
            Revision=equipmentRevision,Item=item
        },BusinessStore.Json))).ToLowerInvariant();
    }
    internal static void ValidateHistorical(OnlineState state,uint id,ChanyuanBinding binding)
    {
        MobileChanyuanLedger.ValidateBinding(binding);
        var item=MobileTumoEquipmentPolicy.Instance(state,id,MobileChanyuanContract.WeaponType);
        if(binding.Character!=id||binding.Generation!=state.AdventurePlayers[id].CharacterGeneration||
            binding.WeaponGuid!=item.Guid||binding.OwnerWitnessSha256!=HistoricalHash(state,id,binding.EquipmentRevision))
            throw new InvalidDataException("chanyuan_persistent_source_binding");
    }
    internal static void ValidateCurrent(OnlineState state,uint id,long rootRevision,Capture prior)
    {
        var current=FromOwner(state,id,rootRevision);
        if(current.RootRevision!=prior.RootRevision||current.WeaponGuid!=prior.WeaponGuid||
            current.EquipmentRevision!=prior.EquipmentRevision||current.WitnessSha256!=prior.WitnessSha256||
            !ReferenceEquals(current.Owner,prior.Owner)||!ReferenceEquals(current.Item,prior.Item)||
            !ReferenceEquals(current.Player,prior.Player)||!ReferenceEquals(current.Actor,prior.Actor))
            throw new InvalidOperationException("chanyuan_actual_owner_retired");
    }
}
