using System.Collections.ObjectModel;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.RegionReceivers;
using Jianxia2.Server.GS.RegionTopology;

namespace Jianxia2.MobileWorldRegions;

// NEW managed binding of actual navigation + original map descriptor + recovered region slots.
// This owns only identity and spatial topology, not original terrain, NPC lists or KSubWorld.
public sealed class New_MobileWorldRegionOwner : IRegionReceiverTopology
{
    private readonly Recovered_RectangularRegionTopology _topology;
    private readonly ReadOnlyCollection<New_MobileRegionOwner> _regions;
    private bool _retired;
    private IRegionReceiverFields? _receiverFields;
    public int WorldIndex { get; }
    public MobileMapDefinition Map { get; }
    public MetricNavigation Navigation { get; }
    public Recovered_MapDescriptor Descriptor { get; }
    public bool IsRetired => _retired;
    public IRegionReceiverFields ReceiverFields
    {
        get { RequireLive(); return System.Threading.Volatile.Read(ref _receiverFields) ?? throw new NotSupportedException("actual_region_receiver_membership_not_bound"); }
    }
    // Explicit NEW provider ownership. Caller serializes provider lifetime with
    // its actual Registry gate. Never synthesize an empty receiver provider.
    public void NewBindReceiverFields(IRegionReceiverFields fields)
    {
        RequireLive(); ArgumentNullException.ThrowIfNull(fields);
        if (System.Threading.Interlocked.CompareExchange(ref _receiverFields,fields,null) is not null)
            throw new InvalidOperationException("world_receiver_fields_already_bound");
    }
    public void NewUnbindReceiverFields(IRegionReceiverFields fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        if (!ReferenceEquals(System.Threading.Interlocked.CompareExchange(ref _receiverFields,null,fields),fields))
            throw new InvalidOperationException("exact_world_receiver_fields_required");
    }
    public IReadOnlyList<New_MobileRegionOwner> Regions { get { RequireLive(); return _regions; } }

    internal New_MobileWorldRegionOwner(int allocatedSlot, MetricNavigation navigation, Recovered_MapDescriptor descriptor)
    {
        if (allocatedSlot < 0 || descriptor.MapId != navigation.Map.SourceGsMapId)
            throw new ArgumentException("world_slot_map_identity_mismatch");
        WorldIndex = allocatedSlot; Navigation = navigation; Map = navigation.Map; Descriptor = descriptor;
        var slots = new New_MobileRegionOwner[descriptor.Rect.Count];
        int i = 0;
        foreach (var coordinate in descriptor.EnumerateRegions()) slots[i] = new(this, i++, coordinate);
        _regions = Array.AsReadOnly(slots);
        _topology = new(this, descriptor.Rect, slots);
    }

    public Recovered_NativeRegionLocation? LocateNativePoint(int nativeX, int nativeY)
    {
        RequireLive();
        return Recovered_NativeRegionLocation.Resolve(_topology, this, nativeX, nativeY);
    }

    public object ReadRegionArray(object world) { RequireLive(); return _topology.ReadRegionArray(world); }
    public object ResolveRegion(object regionArray, int regionIndex) { RequireLive(); return _topology.ResolveRegion(regionArray, regionIndex); }
    public int ReadNeighborIndexAt128(object region, int ordinal) { RequireLive(); return _topology.ReadNeighborIndexAt128(region, ordinal); }
    internal void Retire() => _retired = true;
    internal void RequireLive() { if (_retired) throw new InvalidOperationException("mobile_world_region_owner_retired"); }
}

public sealed class New_MobileRegionOwner
{
    private readonly New_MobileWorldRegionOwner _world;
    private readonly int _index;
    private readonly Recovered_RegionCoordinate _coordinate;
    internal New_MobileRegionOwner(New_MobileWorldRegionOwner world, int index, Recovered_RegionCoordinate coordinate)
    { _world = world; _index = index; _coordinate = coordinate; }
    public New_MobileWorldRegionOwner World { get { _world.RequireLive(); return _world; } }
    public int RegionArrayIndex { get { _world.RequireLive(); return _index; } }
    public Recovered_RegionCoordinate Coordinate { get { _world.RequireLive(); return _coordinate; } }
    public uint PackedRegionIdentity { get { _world.RequireLive(); return unchecked((uint)(ushort)_coordinate.X | ((uint)_coordinate.Y << 16)); } }
    public long OriginX => Coordinate.GsOriginX;
    public long OriginY => Coordinate.GsOriginY;
}
