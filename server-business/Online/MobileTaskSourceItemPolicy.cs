using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost;

// Current task-only ownership. Never fabricates a RootOwner or an allocator counter.
internal static class MobileTaskSourceItemPolicy
{
    internal static SourceItemGrantContext Context(StarterStoryMobileV2Catalog catalog,StoredAdventurePlayer p,
        StarterStoryDefinition task,StarterStoryAction action,int sequence,long revisionAfter,long acceptedMs)
    {
        string operation=SourceItemCatalog.Digest(FormattableString.Invariant($"task-finish\n{catalog.Identity}\n{p.CharacterId}\n{p.CharacterGeneration}\n{task.Id}\n{action.SourceId}"));
        string request=SourceItemCatalog.Digest(FormattableString.Invariant($"task-finish-source-action\n{operation}\n{task.SourceRuleIdentity}\n{task.ToKey}\n{action.Text}\n{action.SourceName}"));
        return new(sequence,task.Id,action.SourceId,task.SourceRuleIdentity!,operation,request,p.CharacterId,p.CharacterGeneration,
            checked(revisionAfter-1),revisionAfter,acceptedMs);
    }
    internal static IReadOnlyList<SourceItemGrantReceipt> Receipts(StoredAdventurePlayer p)=>
        Array.AsReadOnly(p.MobileTaskFlow!.Receipts.SelectMany(r=>r.ItemGrants).ToArray());
    // Structural owner membership for generic profile admission. Source authorization
    // is separately replayed by MobileTaskFlowPolicy before every load/commit.
    internal static bool InventoryShape(StoredAdventurePlayer p)
    {
        var i=p.Inventory;var grants=Receipts(p);
        if(i is null||i.Version!=1||i.StorageSlots is not null||i.Items is null||i.Equipment is not{Count:0}||i.BagSlots is not{Count:64}||
            i.Items.Count!=grants.Count||grants.Select(g=>g.InstanceId).Distinct().Count()!=grants.Count||
            grants.Select(g=>g.InitialBagCell).Distinct().Count()!=grants.Count||i.BagSlots.Count(x=>x!=0)!=grants.Count)return false;
        foreach(var g in grants)
            if(g.InitialBagCell is <0 or >=64||g.Context.OwnerId!=p.CharacterId||g.Context.OwnerGeneration!=p.CharacterGeneration||
                !i.Items.TryGetValue(g.InstanceId,out var item)||item is null||i.BagSlots[g.InitialBagCell]!=g.InstanceId||
                item.InstanceId!=g.InstanceId||item.Generation!=g.InstanceGeneration||item.Quantity!=g.Quantity||item.EquipmentSlot!=0||
                item.Genre!=g.Key.Genre||item.Detail!=g.Key.Detail||item.Particular!=g.Key.Particular||item.Name!=g.Name||
                item.Weight!=g.Weight||item.RequiredLevel!=g.RequiredLevelMetadata||item.SourceCatalogSha256!=g.DefinitionIdentity)return false;
        return true;
    }
    internal static long CommittedTime(StoredAdventurePlayer p)=>
        p.MobileTaskFlow!.Receipts.Select(r=>r.AcceptedMs).Concat(p.OrdinaryGrowth?.Receipts.SelectMany(r=>new[]{r.AcceptedUnixMs,r.Timer.CompletedUnixMs})??Array.Empty<long>())
            .Append(p.CreatedUtc.ToUnixTimeMilliseconds()).Max();
    internal static void ValidateTimes(StoredAdventurePlayer p)
    {
        var events=p.MobileTaskFlow!.Receipts.Select(r=>(Revision:r.PlayerRevision,Time:r.AcceptedMs)).ToList();
        foreach(var g in p.OrdinaryGrowth?.Receipts??[]){events.Add((g.ExpectedPlayerRevision+1,g.AcceptedUnixMs));if(g.Timer.Completed)events.Add((g.Timer.CompletedPlayerRevision,g.Timer.CompletedUnixMs));}
        long priorRevision=0,priorTime=p.CreatedUtc.ToUnixTimeMilliseconds();
        foreach(var e in events.OrderBy(e=>e.Revision))
        {if(e.Revision<=priorRevision||e.Time<priorTime||e.Time>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())throw new InvalidDataException("mobile_task_event_clock_or_revision");priorRevision=e.Revision;priorTime=e.Time;}
    }
}
