using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// NEW bounded protocol controller. The retained WarehouseForm is source UI, not evidence of a recovered item controller.
internal static class OrdinaryStorageEnvelope
{
    internal const string Policy = "new-ordinary-storage279-24-singleton-v1";
    internal static bool TryReply(Packet packet, out OrdinaryStorageReply reply)
    {
        reply=null!;
        try
        {
            if(packet.Opcode!=OrdinaryStorageOp.Reply)return false;
            using var document=JsonDocument.Parse(packet.Payload);var root=document.RootElement;
            if(!AdventureEnvelope.Object(root,"version","requestId","requestOpcode","accepted","saved","wasReplay","code","state"))return false;
            var state=root.GetProperty("state");
            if(state.ValueKind!=JsonValueKind.Null)
            {
                if(!StateShape(state))return false;
            }
            var parsed=packet.Json<OrdinaryStorageReply>();
            if(parsed.Version!=1||parsed.RequestId is not {Length:>0 and <=128}||parsed.Code is not {Length:<=256}||
                parsed.RequestOpcode is not (OrdinaryStorageOp.Open or OrdinaryStorageOp.Transfer)||parsed.Accepted&&parsed.State is null||
                parsed.WasReplay&&(!parsed.Accepted||parsed.RequestOpcode!=OrdinaryStorageOp.Transfer)||parsed.State is {} s&&!Valid(s))return false;
            reply=parsed;return true;
        }
        catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
    internal static bool StateShape(JsonElement state)
    {
        string[] keys=["characterId","generation","actorRevision","playerRevision","policyId","session","capacity","unlocked","stored","depositable","bagItems"];
        if(state.TryGetProperty("bagMoveRevision",out _))keys=[..keys,"bagMoveRevision"];
        if(state.TryGetProperty("bagMoveEnabled",out _))keys=[..keys,"bagMoveEnabled"];
        if(state.TryGetProperty("bagMoveEligibleInstances",out _))keys=[..keys,"bagMoveEligibleInstances"];
        if(state.TryGetProperty("bandageDiscardRevision",out _))keys=[..keys,"bandageDiscardRevision"];
        if(state.TryGetProperty("bandageDiscardEligibleInstances",out _))keys=[..keys,"bandageDiscardEligibleInstances"];
        if(state.TryGetProperty("bagEmptyMoveRevision",out _))keys=[..keys,"bagEmptyMoveRevision"];
        if(state.TryGetProperty("bagEmptyMoveEligibleCells",out _))keys=[..keys,"bagEmptyMoveEligibleCells"];
        if(!AdventureEnvelope.Object(state,keys))return false;
        foreach(string key in new[]{"stored","depositable","bagItems"})
        {
            var items=state.GetProperty(key);
            if(items.ValueKind!=JsonValueKind.Array||items.GetArrayLength()>(key=="stored"?24:64))return false;
            foreach(var item in items.EnumerateArray())
                if(!AdventureEnvelope.Object(item,"instanceId","generation","name","slot","weight","genre","detail","particular","quantity","sourceCatalogSha256"))return false;
        }
        return true;
    }
    internal static bool Valid(OrdinaryStorageState s)=>s.CharacterId>0&&s.Generation>0&&s.ActorRevision>0&&s.PlayerRevision>0&&
        s.PolicyId==Policy&&s.Session is {Length:32}&&s.Session.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c))&&
        s.BagEmptyMoveRevision is >=0 and <=OrdinaryBagEmptyMoveRules.MaximumReceipts&&s.BagEmptyMoveEligibleCells is {Count:<=1}&&s.BagEmptyMoveEligibleCells.All(c=>c is >=0 and <64&&!s.BagItems.Any(i=>i.Slot==c))&&
        s.BandageDiscardRevision is >=0 and <=OrdinaryBandageDiscardRules.MaximumReceipts&&s.BandageDiscardEligibleInstances is {Count:<=64}&&
        s.BandageDiscardEligibleInstances.Distinct().Count()==s.BandageDiscardEligibleInstances.Count&&s.BandageDiscardEligibleInstances.All(id=>s.Depositable.Any(i=>i.InstanceId==id&&i.Quantity==1&&i.Genre==1&&i.Detail==0&&i.Particular==1))&&
        s.BagMoveEligibleInstances is{Count:<=64}&&s.BagMoveEligibleInstances.Distinct().Count()==s.BagMoveEligibleInstances.Count&&s.BagMoveEligibleInstances.All(id=>s.Depositable.Any(i=>i.InstanceId==id))&&s.BagMoveRevision is >=0 and <=OrdinaryBagMoveRules.MaximumReceipts&&s.Capacity==24&&s.Unlocked&&s.Stored is {Count:<=24}&&s.Depositable is {Count:<=64}&&s.BagItems is {Count:<=64}&&
        s.Stored.All(i=>ItemValid(i)&&i.Slot<24&&i.Quantity==1)&&s.BagItems.All(ItemValid)&&
        s.Depositable.All(i=>ItemValid(i)&&i.Quantity==1&&s.BagItems.Contains(i))&&
        s.Stored.Select(i=>i.Slot).Distinct().Count()==s.Stored.Count&&s.BagItems.Select(i=>i.Slot).Distinct().Count()==s.BagItems.Count&&
        s.Depositable.Select(i=>i.InstanceId).Distinct().Count()==s.Depositable.Count&&
        s.Stored.Concat(s.BagItems).Select(i=>i.InstanceId).Distinct().Count()==s.Stored.Count+s.BagItems.Count;
    private static bool ItemValid(OrdinaryStorageItem? item)=>item is {InstanceId:>0,Generation:1,Name.Length:>0 and <=256,Slot:>=0 and <64,Weight:>=0,Genre:>=0,Detail:>=0,Particular:>0,Quantity:>0,SourceCatalogSha256.Length:64}&&
        item.SourceCatalogSha256.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    internal static bool SameContents(OrdinaryStorageState a,OrdinaryStorageState b)=>
        a.BagEmptyMoveRevision==b.BagEmptyMoveRevision&&a.BagEmptyMoveEligibleCells.SequenceEqual(b.BagEmptyMoveEligibleCells)&&
        a.BandageDiscardRevision==b.BandageDiscardRevision&&a.BandageDiscardEligibleInstances.Order().SequenceEqual(b.BandageDiscardEligibleInstances.Order())&&
        a.BagMoveEligibleInstances.Order().SequenceEqual(b.BagMoveEligibleInstances.Order())&&a.BagMoveEnabled==b.BagMoveEnabled&&a.BagMoveRevision==b.BagMoveRevision&&a.Capacity==b.Capacity&&a.Unlocked==b.Unlocked&&a.PolicyId==b.PolicyId&&
        a.Stored.OrderBy(i=>i.Slot).SequenceEqual(b.Stored.OrderBy(i=>i.Slot))&&a.Depositable.OrderBy(i=>i.Slot).SequenceEqual(b.Depositable.OrderBy(i=>i.Slot))&&a.BagItems.OrderBy(i=>i.Slot).SequenceEqual(b.BagItems.OrderBy(i=>i.Slot));
}
