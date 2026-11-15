using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed class StoredBagMoveLedger
{
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public List<BagMoveReceipt> Receipts {get;set;}=[];
}
internal sealed record BagMoveReceipt([property:JsonRequired]string RequestId,
    [property:JsonRequired]OrdinaryBagMoveCommand Command);
internal static class OrdinaryBagMovePolicy
{
    internal static bool OrdinaryOwner(OnlineState s,StoredAdventurePlayer p)=>
        AdventureInitialPolicy.ProfileValid(p)&&p.MobileTaskFlow is null&&!s.MobileMetricRecords.ContainsKey(p.CharacterId)&&!s.MobileRuntimeRecords.ContainsKey(p.CharacterId)&&
        s.CombatTestWorld?.Players.ContainsKey(p.CharacterId)!=true&&s.MobileTumoWeapons?.ContainsKey(p.CharacterId)!=true&&
        s.MobileFemaleEquipments?.ContainsKey(p.CharacterId)!=true&&s.MobileWeaponSupplies?.ContainsKey(p.CharacterId)!=true&&
        s.MobileWeaponInstances?.ContainsKey(p.CharacterId)!=true&&s.MobileIronSpears?.ContainsKey(p.CharacterId)!=true&&
        !s.MobileEquipmentPreviews.ContainsKey(p.CharacterId)&&!MobileRootMedicinePolicy.HasMedicine(s,p.CharacterId);
    internal static void Validate(OnlineState state,StoredAdventurePlayer p,StoredOrdinaryStorage storage)
    {
        if(storage.BagMoves is not{} moves)return;
        if(!OrdinaryOwner(state,p)||moves.Version!=1||moves.Receipts is not{Count:>0 and <=OrdinaryBagMoveRules.MaximumReceipts})throw Bad("schema");
        OrdinaryBagMoveReplay.Validate(p);
        long previousPlayer=storage.AdoptionRevision-1,previousActor=0;int sequence=0;HashSet<string> ids=[];
        foreach(var r in moves.Receipts)
        {
            if(r is null||!OrdinaryCraftingPolicy.RequestValid(r.RequestId)||!ids.Add(r.RequestId)||!OrdinaryBagMoveRules.Shape(r.Command))throw Bad("receipt");
            var q=r.Command;
            if(q.Generation!=p.CharacterGeneration||q.ExpectedMoveRevision!=sequence++||q.ExpectedPlayerRevision<previousPlayer||q.ExpectedActorRevision<=previousActor||
                q.ExpectedPlayerRevision>=p.Revision||q.ExpectedActorRevision>=state.Gameplay.Actors[p.CharacterId].Revision||
                storage.Receipts.Any(t=>t.RequestId==r.RequestId||t.ExpectedPlayerRevision==q.ExpectedPlayerRevision||t.ExpectedActorRevision==q.ExpectedActorRevision))throw Bad("revision");
            ValidateItem(p,storage,q,q.SourceInstance,q.SourceGeneration);
            if(q.TargetInstance!=0)ValidateItem(p,storage,q,q.TargetInstance,q.TargetGeneration);
            // If no subsequent player mutation exists, this receipt must describe
            // the actual two cells. Later storage/equipment/quest changes retain
            // their own authority and are not inferred from the current cells.
            if(p.Revision==q.ExpectedPlayerRevision+1&&
                (p.Inventory.BagSlots[q.SourceCell]!=q.TargetInstance||p.Inventory.BagSlots[q.TargetCell]!=q.SourceInstance))throw Bad("current_cells");
            previousPlayer=q.ExpectedPlayerRevision+1;previousActor=q.ExpectedActorRevision;
        }
    }
    private static void ValidateItem(StoredAdventurePlayer p,StoredOrdinaryStorage storage,OrdinaryBagMoveCommand q,long instance,int generation)
    {
        // This helper verifies retained consumed-item ownership and its birth cut;
        // it does not append a fake warehouse transfer.
        OrdinaryStoragePolicy.ValidateItemTimeline(p,new("",q.Generation,q.ExpectedActorRevision,q.ExpectedPlayerRevision,instance,generation,false,q.SourceCell,0));
        if(p.HeadgearUse is{} use&&use.Consumed.InstanceId==instance&&q.ExpectedPlayerRevision>=use.ExpectedPlayerRevision)throw Bad("consumed");
        bool stored=false;
        foreach(var transfer in storage.Receipts.Where(x=>x.InstanceId==instance))
        {
            bool playerBefore=transfer.ExpectedPlayerRevision<q.ExpectedPlayerRevision,actorBefore=transfer.ExpectedActorRevision<q.ExpectedActorRevision;
            if(playerBefore!=actorBefore)throw Bad("transfer_cut");
            if(playerBefore)stored=transfer.Deposit;
        }
        if(stored)throw Bad("stored_at_move");
        if(p.HeadgearUse?.GrantedInstanceId==instance&&HeadgearFocus.HeadgearFocusHistory.At(p,q.ExpectedActorRevision,q.ExpectedPlayerRevision)?.Equipped==true)throw Bad("equipped_at_move");
    }
    internal static void RequireRetainedPrefix(StoredAdventurePlayer current,StoredAdventurePlayer before,long actorCut,long playerCut)
    {
        var old=before.OrdinaryStorage?.BagMoves;var now=current.OrdinaryStorage?.BagMoves;
        if(old is not null&&(now is null||old.Version!=now.Version||now.Receipts.Count<old.Receipts.Count))throw Bad("prefix");
        for(int i=0;i<(old?.Receipts.Count??0);i++)
            if(now!.Receipts[i]!=old!.Receipts[i])throw Bad("prefix_receipt");
        foreach(var r in (now?.Receipts??[]).Skip(old?.Receipts.Count??0))
            if(r.Command.ExpectedActorRevision<=actorCut||r.Command.ExpectedPlayerRevision<=playerCut)throw Bad("appended_before_prefix");
    }
    private static InvalidDataException Bad(string reason)=>new("bag_move_"+reason);
}
