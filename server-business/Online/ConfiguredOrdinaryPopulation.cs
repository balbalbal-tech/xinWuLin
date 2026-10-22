using Jianxia2.Shared;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;

// This is a NEW stationary placement ledger, not a global native occupancy plane.
// Validate the complete unpublished batch before acquiring any root reservation.
internal static class ConfiguredOrdinaryPopulation
{
    internal static void Preflight(IReadOnlyList<MobileConfiguredSpawnDescriptor> descriptors,New_MobileWorldRegionOwner world,IEnumerable<uint> reserved)
    {
        if(descriptors.Count!=MobileConfiguredSpawnCatalog.Population||world.Map.MobileMapId!=8||world.Descriptor.MapId!=105||world.IsRetired)throw new InvalidDataException("configured_population_world_count");
        var ids=reserved.ToHashSet();var slots=new HashSet<string>();var cells=new HashSet<(int,int,int)>();
        var projection=New_MobileSourcePointProjection.CreateFiniteNewPolicy(world);
        var entry=new MetricPoint(67.41000366210938,7.599999904632568);
        foreach(var d in descriptors)
        {
            MobileConfiguredSpawnCatalog.RequireCanonical(d);
            if(d.Role!=MobileConfiguredSpawnRole.CombatMonster||!ids.Add(d.RuntimeUid)||!slots.Add(d.SlotKey))throw new InvalidDataException("configured_population_identity_overlap");
            var point=new MetricPoint(d.X,d.Z);var source=projection.Classify(world.Navigation,point);
            if(source is null||source.ClassifiedNativeX!=d.NativeX||source.ClassifiedNativeY!=d.NativeY||source.Location.RegionArrayIndex!=d.SourceRegion||source.Location.CellX!=d.CellX||source.Location.CellY!=d.CellY||!cells.Add((d.SourceRegion,d.CellX,d.CellY)))throw new InvalidDataException("configured_population_projection_or_cell");
            if(!world.Navigation.ContainsDisk(point,.42)||!world.Navigation.TryPlan(entry,point,out _,out _))throw new InvalidDataException("configured_population_navigation_clearance");
            foreach(var other in descriptors){if(ReferenceEquals(d,other))continue;if(MetricPoint.Distance(point,new(other.X,other.Z))<5)throw new InvalidDataException("configured_population_spacing");}
        }
    }
    internal static IReadOnlyList<MobileOrdinaryMapEntry> Create(IReadOnlyList<MobileConfiguredSpawnDescriptor> descriptors,InstGuid instance,TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,MobileNpcHealthDomainV2 health,MobileNpcLifecycleDomainV1 lifecycle,IEnumerable<uint> reserved,Action<int>? beforeAllocation=null)
    {
        Preflight(descriptors,world,reserved);var entries=new List<MobileOrdinaryMapEntry>();
        try{for(int i=0;i<descriptors.Count;i++){beforeAllocation?.Invoke(i);entries.Add(MobileOrdinaryMapEntry.CreateConfigured(descriptors[i],instance,time,registry,world,health,lifecycle));}beforeAllocation?.Invoke(descriptors.Count);return Array.AsReadOnly(entries.ToArray());}
        catch{foreach(var entry in entries)entry.Dispose();throw;}
    }
}
public sealed partial class BusinessServer
{
    private bool MobileConfiguredPoolEnabled=>_mobileOptions?.EnableGsNpcHealthV2==true||RegisteredTargetsEnabled;
    private IReadOnlyList<MobileConfiguredSpawnDescriptor> _mobileConfiguredSpawns=Array.Empty<MobileConfiguredSpawnDescriptor>();
    partial void CollectConfiguredTaskNpcDescriptors(List<MobileConfiguredSpawnDescriptor> result);
    private void InitializeConfiguredSpawnDescriptors()
    {
        var list=new List<MobileConfiguredSpawnDescriptor>();CollectConfiguredTaskNpcDescriptors(list);
        foreach(var d in list){MobileConfiguredSpawnCatalog.RequireCanonical(d);if(d.Role!=MobileConfiguredSpawnRole.NonCombatNpc)throw new InvalidDataException("task_spawn_must_be_noncombat");}
        if(MobileConfiguredPoolEnabled)list.AddRange(MobileConfiguredSpawnCatalog.Monsters);
        if(list.Select(d=>d.RuntimeUid).Distinct().Count()!=list.Count)throw new InvalidDataException("configured_spawn_duplicate_registration");
        _mobileConfiguredSpawns=Array.AsReadOnly(list.ToArray());
    }
    private bool MobileBasicTargetAllowed(Peer peer,uint uid)=>MobileConfiguredPoolEnabled
        ?peer.CombatBasicAttackAccepted&&peer.CombatPracticeAccepted&&_mobileConfiguredSpawns.Any(d=>d.RuntimeUid==uid&&d.Role==MobileConfiguredSpawnRole.CombatMonster)
        :MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,uid,peer.CombatDensityAccepted,peer.CombatFieldAccepted);
}
