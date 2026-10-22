using System.Globalization;
namespace Jianxia2.Shared;

// NEW explicit source-item location event. Grant ownership and allocation remain in the task grant ledger.
public sealed record SourceItemLocationReceipt(int Sequence,uint OwnerId,int OwnerGeneration,string CatalogIdentity,string PolicyIdentity,
    string OperationId,string RequestHash,long PlayerRevisionBefore,long PlayerRevisionAfter,long AcceptedMs,int Level,bool Equip,
    long InstanceId,int InstanceGeneration,string DefinitionIdentity,int BagCell,int EquipmentSlot,long SwappedInstanceId,
    int SwappedInstanceGeneration,string ReceiptIdentity);
public readonly record struct SourceItemLocation(int BagCell,int EquipmentSlot);
public static class SourceItemLocationContract
{
    public const string Mechanism="NEW-source-fist-location-only-v1";
    public const int MaximumEvents=256;
    public static string ReceiptIdentity(SourceItemLocationReceipt r)=>SourceItemGrantContract.Digest(FormattableString.Invariant(
        $"{Mechanism}\n{r.Sequence}\n{r.OwnerId}\n{r.OwnerGeneration}\n{r.CatalogIdentity}\n{r.PolicyIdentity}\n{r.OperationId}\n{r.RequestHash}\n{r.PlayerRevisionBefore}\n{r.PlayerRevisionAfter}\n{r.AcceptedMs}\n{r.Level}\n{(r.Equip?1:0)}\n{r.InstanceId}\n{r.InstanceGeneration}\n{r.DefinitionIdentity}\n{r.BagCell}\n{r.EquipmentSlot}\n{r.SwappedInstanceId}\n{r.SwappedInstanceGeneration}"));
    public static bool TryReplay(IReadOnlyList<SourceItemGrantCapability>? definitions,IReadOnlyList<SourceItemGrantReceiptView>? grants,
        IReadOnlyList<SourceItemLocationReceipt>? events,uint owner,int generation,long revision,out IReadOnlyDictionary<long,SourceItemLocation> locations)
    {
        var result=new Dictionary<long,SourceItemLocation>();locations=result;
        if(definitions is null||grants is null||events is null||definitions.Any(d=>!SourceItemGrantContract.IsCapabilityValid(d))||
            definitions.Select(d=>d.DefinitionIdentity).Distinct().Count()!=definitions.Count||grants.Count>64||events.Count>MaximumEvents||
            grants.Any(g=>g is null)||events.Any(e=>e is null)||grants.Select(g=>g.InstanceId).Distinct().Count()!=grants.Count||
            owner==0||generation<1||revision<1||events.Select(e=>e.OperationId).Distinct().Count()!=events.Count||events.Where((e,i)=>e.Sequence!=i+1).Any())return false;
        var defs=definitions.ToDictionary(d=>d.DefinitionIdentity);var known=new Dictionary<long,SourceItemGrantReceiptView>();
        long[] bag=new long[64];var equipment=new Dictionary<int,long>();
        var ordered=grants.Select(g=>(Revision:g.PlayerRevisionAfter,Grant:(SourceItemGrantReceiptView?)g,Event:(SourceItemLocationReceipt?)null))
            .Concat(events.Select(e=>(Revision:e.PlayerRevisionAfter,Grant:(SourceItemGrantReceiptView?)null,Event:(SourceItemLocationReceipt?)e))).OrderBy(e=>e.Revision);
        long previousRevision=0,previousTime=0;int sequence=0;
        foreach(var action in ordered)
        {
            long time=action.Grant?.AcceptedMs??action.Event!.AcceptedMs;
            if(action.Revision<=previousRevision||action.Revision>revision||time<previousTime||time>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())return false;
            previousRevision=action.Revision;previousTime=time;
            if(action.Grant is {} g)
            {
                if(g.OwnerId!=owner||g.OwnerGeneration!=generation||g.InstanceId<10||g.InstanceGeneration!=1||g.Quantity!=1||g.PlayerRevisionBefore<1||
                    g.PlayerRevisionAfter!=g.PlayerRevisionBefore+1||!defs.TryGetValue(g.DefinitionIdentity,out var d)||g.SourceIdentity!=d.SourceIdentity||
                    g.CapabilityIdentity!=d.PolicyIdentity||g.ReceiptIdentity!=SourceItemGrantContract.ReceiptIdentity(g)||
                    g.InitialBagCell!=Array.IndexOf(bag,0L)||g.InitialBagCell<0||!known.TryAdd(g.InstanceId,g))return false;
                bag[g.InitialBagCell]=g.InstanceId;result.Add(g.InstanceId,new(g.InitialBagCell,0));continue;
            }
            var e=action.Event!;
            if(e.Sequence!=++sequence||e.OwnerId!=owner||e.OwnerGeneration!=generation||e.PlayerRevisionBefore<1||e.PlayerRevisionBefore==long.MaxValue||
                e.PlayerRevisionAfter!=e.PlayerRevisionBefore+1||e.Level is <1 or >99||!SourceItemGrantContract.Hash(e.OperationId)||
                !SourceItemGrantContract.Hash(e.RequestHash)||!SourceItemGrantContract.Hash(e.CatalogIdentity)||e.ReceiptIdentity!=ReceiptIdentity(e)||
                e.BagCell is <0 or >=64||!known.TryGetValue(e.InstanceId,out var own)||own.InstanceGeneration!=e.InstanceGeneration||
                own.DefinitionIdentity!=e.DefinitionIdentity||!defs.TryGetValue(e.DefinitionIdentity,out var capability)||
                !capability.CanEquip||capability.GrantOnly||e.Level<capability.RequiredLevelMetadata||e.EquipmentSlot!=capability.EquipmentSlot||
                e.PolicyIdentity!=capability.PolicyIdentity)return false;
            if(e.Equip)
            {
                long displaced=equipment.GetValueOrDefault(e.EquipmentSlot);
                if(bag[e.BagCell]!=e.InstanceId||result[e.InstanceId]!=new SourceItemLocation(e.BagCell,0)||displaced!=e.SwappedInstanceId||
                    (displaced==0?e.SwappedInstanceGeneration!=0:!known.TryGetValue(displaced,out var old)||old.InstanceGeneration!=e.SwappedInstanceGeneration))return false;
                bag[e.BagCell]=displaced;equipment[e.EquipmentSlot]=e.InstanceId;result[e.InstanceId]=new(-1,e.EquipmentSlot);
                if(displaced!=0)result[displaced]=new(e.BagCell,0);
            }
            else
            {
                if(e.SwappedInstanceId!=0||e.SwappedInstanceGeneration!=0||e.BagCell!=Array.IndexOf(bag,0L)||
                    equipment.GetValueOrDefault(e.EquipmentSlot)!=e.InstanceId||result[e.InstanceId]!=new SourceItemLocation(-1,e.EquipmentSlot))return false;
                equipment.Remove(e.EquipmentSlot);bag[e.BagCell]=e.InstanceId;result[e.InstanceId]=new(e.BagCell,0);
            }
        }
        return true;
    }
}
