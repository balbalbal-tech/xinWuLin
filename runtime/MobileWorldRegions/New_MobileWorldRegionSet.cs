using System.Security.Cryptography;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.WorldSlotAllocation;

namespace Jianxia2.MobileWorldRegions;

public sealed record New_MobileWorldSource(MetricNavigation Navigation, byte[] OriginalWorBytes);

// Explicit finite NEW deployment; does not mutate the existing Host registries or native location mirrors.
public sealed class New_MobileWorldRegionSet : IDisposable
{
    private readonly Recovered_WorldSlotAllocation<New_MobileWorldRegionOwner> _allocation;
    private bool _retired;
    private New_MobileWorldRegionSet(int capacity) => _allocation = new(capacity);

    public static New_MobileWorldRegionSet Load(byte[] actualMapList, byte[] deploymentWorldset,
        int serverCount, IReadOnlyList<int> localServerIndices, IReadOnlyList<New_MobileWorldSource> sources)
    {
        ArgumentNullException.ThrowIfNull(actualMapList); ArgumentNullException.ThrowIfNull(deploymentWorldset);
        ArgumentNullException.ThrowIfNull(localServerIndices); ArgumentNullException.ThrowIfNull(sources);
        if (sources.Count is < 1 or > 2) throw new ArgumentException("supported_world_source_count");
        if (actualMapList.Length is <1 or >65536 || deploymentWorldset.Length is <1 or >65536 ||
            localServerIndices.Count is <1 or >64 || sources.Any(x => x is null || x.OriginalWorBytes is null || x.OriginalWorBytes.Length is <1 or >65536))
            throw new ArgumentException("world_source_input_budget");
        if (sources.Count is < 1 or > 2) throw new ArgumentException("supported_world_source_count");
        byte[] mapList = (byte[])actualMapList.Clone(), worldset = (byte[])deploymentWorldset.Clone();
        int[] local = localServerIndices.ToArray();
        var inputs = new Dictionary<int,(MetricNavigation Navigation,byte[] Wor)>();
        foreach (var input in sources)
        {
            ArgumentNullException.ThrowIfNull(input); ArgumentNullException.ThrowIfNull(input.Navigation);
            ArgumentNullException.ThrowIfNull(input.OriginalWorBytes);
            int gs = input.Navigation.Map.SourceGsMapId;
            string expected = (input.Navigation.Map.MobileMapId, gs) switch
            {
                (25,100) => "565CD4B73513DD9C9F60A1B069072D42768C375B9DA65906031576445CDE53A3",
                (8,105) => "94FDC9B047F3F1C6B66C84A59009F487727D76C128CA3C93B1B58878C35F7681",
                _ => throw new NotSupportedException("unverified_mobile_original_world_identity")
            };
            byte[] wor = (byte[])input.OriginalWorBytes.Clone();
            if (Convert.ToHexString(SHA256.HashData(wor)) != expected) throw new InvalidDataException("original_wor_source_identity");
            if (!inputs.TryAdd(gs,(input.Navigation,wor))) throw new ArgumentException("duplicate_world_source");
        }
        var result = new New_MobileWorldRegionSet(inputs.Count);
        try
        {
            result._allocation.Load(worldset,serverCount,local,request =>
            {
                if (!inputs.TryGetValue(request.MapId,out var source))
                    throw new NotSupportedException("deployment_requests_unprovided_actual_world_source");
                var descriptor = Recovered_MapInputs.DescribeMap(request.MapId,mapList,worldset,source.Wor,serverCount,local);
                byte[] expectedStem = Convert.FromHexString(request.MapId == 100 ? "BDADC4CFC7F85CC8AAD6DD" : "BDADC4CFC7F85CC8AAD6DDB8AECEF7");
                if (!descriptor.CopyMapStemBytes().AsSpan().SequenceEqual(expectedStem))
                    throw new InvalidDataException("original_map_list_stem_identity");
                var owner = new New_MobileWorldRegionOwner(request.Slot,source.Navigation,descriptor);
                return new(descriptor,owner); // Success is this real limited owner construction, not full KSubWorld.Load.
            });
            return result;
        }
        catch { result.Dispose(); throw; }
    }

    public static New_MobileWorldRegionSet LoadSingleMap(byte[] actualMapList, byte[] deploymentWorldset,
        MetricNavigation navigation, byte[] originalWor, string expectedWorSha256, byte[] expectedStem)
    {
        ArgumentNullException.ThrowIfNull(actualMapList); ArgumentNullException.ThrowIfNull(deploymentWorldset);
        ArgumentNullException.ThrowIfNull(navigation); ArgumentNullException.ThrowIfNull(originalWor);
        ArgumentNullException.ThrowIfNull(expectedStem);
        if(actualMapList.Length is <1 or >65536 || deploymentWorldset.Length is <1 or >65536 ||
            originalWor.Length is <1 or >65536 || expectedStem.Length is <1 or >1024)
            throw new ArgumentException("single_map_region_input_budget");
        byte[] mapList=(byte[])actualMapList.Clone(), worldset=(byte[])deploymentWorldset.Clone();
        byte[] wor=(byte[])originalWor.Clone(), stem=(byte[])expectedStem.Clone();
        if(navigation.Map.AllowsPortalTravel || navigation.Map.AllowsOrdinaryCreature ||
            Convert.ToHexString(SHA256.HashData(wor)).ToLowerInvariant()!=expectedWorSha256)
            throw new InvalidDataException("single_map_region_identity");
        var result=new New_MobileWorldRegionSet(1);
        try
        {
            result._allocation.Load(worldset,1,[1],request =>
            {
                if(request.MapId!=navigation.Map.SourceGsMapId)throw new InvalidDataException("single_map_region_scope");
                var descriptor=Recovered_MapInputs.DescribeMap(request.MapId,mapList,worldset,wor,1,[1]);
                if(!descriptor.CopyMapStemBytes().AsSpan().SequenceEqual(stem))throw new InvalidDataException("single_map_region_stem");
                return new(descriptor,new New_MobileWorldRegionOwner(request.Slot,navigation,descriptor));
            });
            if(result.Count!=1)throw new InvalidDataException("single_map_region_count");
            return result;
        }
        catch { result.Dispose(); throw; }
    }

    public New_MobileWorldRegionOwner? FindBySourceMapId(int sourceMapId)
    {
        RequireLive();
        int index = _allocation.FindWorldIndex(sourceMapId);
        return index < 0 ? null : _allocation.Slots[index].Owner;
    }
    public New_MobileWorldRegionOwner ResolveWorldIndex(int index)
    {
        RequireLive();
        if (index < 0 || index >= _allocation.Slots.Count) throw new ArgumentOutOfRangeException(nameof(index));
        return _allocation.Slots[index].Owner;
    }
    public int Count { get { RequireLive(); return _allocation.Slots.Count; } }
    private void RequireLive() { if (_retired) throw new InvalidOperationException("mobile_world_region_set_retired"); }
    public void Dispose()
    {
        if (_retired) return;
        _retired = true;
        foreach (var slot in _allocation.Slots) slot.Owner.Retire();
    }
}

