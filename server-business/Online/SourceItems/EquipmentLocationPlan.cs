using System.Collections.Immutable;
namespace Jianxia2.BusinessHost.SourceItems;

// Independent candidate model. No production Store, ownership grant or equip admission.
public sealed record EquipmentPlanInstance(string Id,int Generation,int NativePosition);
public abstract record EquipmentPlanLocation;
public sealed record EquipmentPlanBag(int Cell):EquipmentPlanLocation;
public sealed record EquipmentPlanWorn(int Position):EquipmentPlanLocation;
public sealed record EquipmentPlanState(string Owner,long Revision,int Capacity,
    ImmutableDictionary<string,EquipmentPlanInstance> Instances,
    ImmutableDictionary<string,EquipmentPlanLocation> Locations);
public sealed record EquipmentLocationPlan(EquipmentPlanState Before,EquipmentPlanState After);
public static class EquipmentLocationPlanner
{
    public static void Validate(EquipmentPlanState state)
    {
        if(state is null||string.IsNullOrWhiteSpace(state.Owner)||state.Revision<0||state.Capacity is <1 or >4096||state.Instances is null||state.Locations is null||state.Instances.Count>8192||state.Instances.Count!=state.Locations.Count)throw Bad("shape");
        if(!Ordinal(state.Instances.KeyComparer)||!Ordinal(state.Locations.KeyComparer))throw Bad("identity_comparer");
        var bags=new HashSet<int>();var worn=new HashSet<int>();
        foreach(var (id,item) in state.Instances)
        {
            if(item is null||!Identity(id)||item.Id!=id||item.Generation<=0||item.NativePosition<0||!state.Locations.TryGetValue(id,out var location))throw Bad("instance");
            switch(location)
            {
                case EquipmentPlanBag b when b.Cell>=0&&b.Cell<state.Capacity&&bags.Add(b.Cell):break;
                case EquipmentPlanWorn w when w.Position==item.NativePosition&&worn.Add(w.Position):break;
                default:throw Bad("location");
            }
        }
    }
    // Caller must independently establish eligibility before adopting a proposal.
    // Expected target is required even when empty (null); stale replacements never overwrite.
    public static EquipmentLocationPlan Equip(EquipmentPlanState state,string owner,long revision,string id,int generation,int sourceCell,string? expectedTarget)
    {
        Check(state,owner,revision,id,generation);
        if(expectedTarget is not null&&!Identity(expectedTarget))throw Bad("target_identity");
        var item=state.Instances[id];
        if(state.Locations[id] is not EquipmentPlanBag source||source.Cell!=sourceCell)throw Bad("source_changed");
        string? target=state.Locations.FirstOrDefault(x=>x.Value is EquipmentPlanWorn w&&w.Position==item.NativePosition).Key;
        if(target!=expectedTarget)throw Bad("target_changed");
        var locations=state.Locations.SetItem(id,new EquipmentPlanWorn(item.NativePosition));
        if(target is not null)locations=locations.SetItem(target,new EquipmentPlanBag(source.Cell));
        return Finish(state,locations);
    }
    public static EquipmentLocationPlan Unequip(EquipmentPlanState state,string owner,long revision,string id,int generation,int targetCell)
    {
        Check(state,owner,revision,id,generation);
        if(state.Locations[id] is not EquipmentPlanWorn)throw Bad("not_equipped");
        if(targetCell<0||targetCell>=state.Capacity||state.Locations.Values.Any(x=>x is EquipmentPlanBag b&&b.Cell==targetCell))throw Bad("target_unavailable");
        return Finish(state,state.Locations.SetItem(id,new EquipmentPlanBag(targetCell)));
    }
    private static void Check(EquipmentPlanState state,string owner,long revision,string id,int generation)
    {
        Validate(state);
        if(state.Owner!=owner||state.Revision!=revision||revision==long.MaxValue)throw Bad("owner_or_revision");
        if(!Identity(id)||!state.Instances.TryGetValue(id,out var item)||item.Generation!=generation)throw Bad("instance_changed");
    }
    private static EquipmentLocationPlan Finish(EquipmentPlanState before,ImmutableDictionary<string,EquipmentPlanLocation> locations)
    {
        var after=before with{Revision=checked(before.Revision+1),Locations=locations};Validate(after);
        return new(before,after); // Exact same immutable ownership dictionary, no quantity/ledger changes.
    }
    private static bool Ordinal(IEqualityComparer<string> comparer)=>ReferenceEquals(comparer,StringComparer.Ordinal)||ReferenceEquals(comparer,EqualityComparer<string>.Default);
    public static bool Identity(string? value)=>value is{Length:64}&&value.All(c=>c is >='0' and <='9' or >='a' and <='f');
    private static InvalidDataException Bad(string code)=>new("equipment_location_plan_"+code);
}
