using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Headgear;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.HeadgearFocus;

internal static class HeadgearFocusHistory
{
    internal static string RequestHash(OrdinaryHeadgearFocusCommand command)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(command,BusinessStore.Json));
    internal static string ReceiptHash(HeadgearLocationReceipt receipt)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(receipt with{ReceiptSha256=""},BusinessStore.Json));
    internal static bool OperationValid(string? id)=>id is{Length:32}&&id.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    internal static HeadgearLocationReceipt? Find(StoredAdventurePlayer p,string operation)=>p.HeadgearFocus?.Receipts.SingleOrDefault(x=>x.Command.OperationId==operation);
    internal static void Validate(StoredAdventurePlayer p,long actorRevision)
    {
        var birth=p.HeadgearFocusBirth;var ledger=p.HeadgearFocus;
        if(birth is null) {if(ledger is not null)throw Bad("birth_missing");return;}
        if(!OrdinaryHeadgearFocusDefinitions.Known(birth.Intent))throw Bad("identity");
        if(ledger is null)
        {
            if(p.HeadgearUse is{} untracked && p.Inventory.Equipment.Values.Contains(untracked.GrantedInstanceId))throw Bad("location_without_ledger");
            return;
        }
        if(ledger.BirthSha256!=HeadgearBirthPolicy.ManifestHash(birth)||ledger.Receipts is not{Count:>0 and <=OrdinaryHeadgearFocusDefinitions.MaximumReceipts}||p.HeadgearUse is not{} issued||issued.Particular!=2||
            !p.Inventory.Items.TryGetValue(issued.GrantedInstanceId,out var cap)||!HeadgearPolicy.IsCap(cap,2))throw Bad("ledger");
        int sequence=0;long priorActor=issued.ExpectedActorRevision+1,priorPlayer=issued.ExpectedPlayerRevision+1,time=birth.CreatedUtc.ToUnixTimeMilliseconds();bool equipped=false;HashSet<string> ids=[];
        foreach(var r in ledger.Receipts)
        {
            if(r is null||r.Command is not{} c||r.Sequence!=++sequence||!OperationValid(c.OperationId)||!ids.Add(c.OperationId)||
                c.CharacterId!=p.CharacterId||c.Generation!=p.CharacterGeneration||!OrdinaryHeadgearFocusDefinitions.Known(c.Identity)||c.Identity!=birth.Intent.Headgear||
                c.InstanceId!=cap.InstanceId||c.InstanceGeneration!=cap.Generation||c.Equip==equipped||
                c.ActorRevision<priorActor||c.PlayerRevision<priorPlayer||c.ActorRevision>=long.MaxValue||c.PlayerRevision>=AdventureInitialPolicy.MaximumRevision||
                r.ActorRevisionAfter!=c.ActorRevision+1||r.PlayerRevisionAfter!=c.PlayerRevision+1||r.ActorRevisionAfter>actorRevision||r.PlayerRevisionAfter>p.Revision||
                r.BagCell<0||r.BagCell>=p.Inventory.BagSlots.Count||r.UnixMs<time||r.UnixMs<0||
                r.RequestSha256!=RequestHash(c)||r.ReceiptSha256!=ReceiptHash(r))throw Bad("receipt");
            equipped=c.Equip;priorActor=r.ActorRevisionAfter;priorPlayer=r.PlayerRevisionAfter;time=r.UnixMs;
        }
        bool located=p.Inventory.Equipment.TryGetValue(OrdinaryHeadgearFocusDefinitions.EquipmentLocation,out long current)&&current==cap.InstanceId;
        if(located!=equipped||p.Inventory.Equipment.Any(x=>x.Value==cap.InstanceId&&x.Key!=OrdinaryHeadgearFocusDefinitions.EquipmentLocation)||
            equipped&&(p.Inventory.BagSlots.Contains(cap.InstanceId)||p.Inventory.StorageSlots?.Contains(cap.InstanceId)==true))throw Bad("location");
        // No storage operation may move a cap while the receipt-derived location is equipped.
        foreach(var transfer in p.OrdinaryStorage?.Receipts.Where(x=>x.InstanceId==cap.InstanceId)??[])
            if(EquippedAt(p,transfer.ExpectedActorRevision,transfer.ExpectedPlayerRevision))throw Bad("equipped_storage");
    }
    private static bool EquippedAt(StoredAdventurePlayer p,long actorCut,long playerCut)
    {
        bool equipped=false;
        foreach(var r in p.HeadgearFocus?.Receipts??[])
        {
            bool actorBefore=r.ActorRevisionAfter<=actorCut,playerBefore=r.PlayerRevisionAfter<=playerCut;
            if(actorBefore!=playerBefore)throw Bad("incoherent_cut");
            if(actorBefore)equipped=r.Command.Equip;
        }
        return equipped;
    }
    internal static HeadgearCombatSnapshot? At(StoredAdventurePlayer p,long actorCut,long playerCut)
    {
        if(p.HeadgearFocusBirth is not{} birth)return null;
        if(actorCut<1||playerCut<1||playerCut>p.Revision)throw Bad("cut");
        var issuance=p.HeadgearUse;
        if(issuance is not null && (issuance.ExpectedActorRevision<actorCut)!=(issuance.ExpectedPlayerRevision<playerCut))throw Bad("issuance_cut");
        bool issued=issuance is not null&&issuance.ExpectedActorRevision<actorCut&&issuance.ExpectedPlayerRevision<playerCut;
        var prior=(p.HeadgearFocus?.Receipts??[]).Where(x=>x.ActorRevisionAfter<=actorCut&&x.PlayerRevisionAfter<=playerCut).LastOrDefault();
        bool equipped=EquippedAt(p,actorCut,playerCut);
        if(equipped&&!issued)throw Bad("equipment_before_issuance");
        return new(HeadgearBirthPolicy.ManifestHash(birth),actorCut,playerCut,issued?issuance!.GrantedInstanceId:0,
            issued?1:0,prior?.Sequence??0,prior?.ReceiptSha256,equipped);
    }
    internal static bool Matches(StoredAdventurePlayer p,HeadgearCombatSnapshot? snapshot,long actorCut,long playerCut)=>
        snapshot==At(p,actorCut,playerCut);
    internal static int AttackInputBonus(HeadgearCombatSnapshot? snapshot)=>snapshot?.Equipped==true?OrdinaryHeadgearFocusDefinitions.AttackInputBonus:0;
    internal static void RequireRetainedPrefix(StoredAdventurePlayer current,StoredAdventurePlayer prefix,long actorCut,long time)
    {
        if(current.HeadgearFocusBirth!=prefix.HeadgearFocusBirth)throw Bad("birth_prefix");
        var old=prefix.HeadgearFocus;var now=current.HeadgearFocus;
        if(old is not null&&(now is null||old.BirthSha256!=now.BirthSha256||old.Receipts.Count>now.Receipts.Count||!old.Receipts.SequenceEqual(now.Receipts.Take(old.Receipts.Count))))throw Bad("history_prefix");
        foreach(var r in now?.Receipts.Skip(old?.Receipts.Count??0)??[])
            if(r.Command.ActorRevision<=actorCut||r.Command.PlayerRevision<=prefix.Revision||r.UnixMs<time)throw Bad("appended_before_prefix");
    }
    private static InvalidDataException Bad(string code)=>new("headgear_"+code);
}
