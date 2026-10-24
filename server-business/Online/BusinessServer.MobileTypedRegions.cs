using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;
using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private New_MobileWorldRegionSet? _mobileTypedWorlds;
    private readonly Dictionary<uint,NewMobileRuntimeRegistry.TypedRegionMembership> _mobileTypedMembers=new();
    private readonly Dictionary<MobileSelection,MobileTypedState> _mobileTypedStates=new();
    private sealed class MobileTypedState
    {
        internal NewMobileRuntimeRegistry.TypedRegionLease? Lease;
        internal NewMobileRuntimeRegistry.TypedRegionDetachedMember? Ticket;
        internal string? Unsupported;
    }
    // NEW bounded deployment only. No packet recipient selection uses this state.
    private void InitializeMobileTypedRegions(string packagePath)
    {
        if(!MobileBoundedPortalLifetimeEnabled&&!MobileFemaleEquipmentEnabled&&!SingleMapPlayerEnabled)return;
        byte[] bytes=File.ReadAllBytes(packagePath);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=TransferWorldCatalog.PackageSha256)
            throw new InvalidDataException("typed_region_package_identity");
        var pak=new Recovered_KapkArchive(bytes);
        byte[] Read(byte[] path)
        {
            if(!pak.TryFind(path,out var entry)||entry.DecodedSize>65536)throw new InvalidDataException("typed_region_source_missing");
            return pak.Extract(entry);
        }
        var mapList=Read("\\maps\\map_list.ini"u8.ToArray());
        var originalDeployment=Read("\\maps\\worldset_1.ini"u8.ToArray());
        // NEW finite one/two-world deployment projection. Keep selected original keys in
        // first-source order (and duplicates); never map-ID-sort loaded slots.
        var lines=new List<string>{"[WorldList]"};bool section=false;
        foreach(string line in Encoding.Latin1.GetString(originalDeployment).Split(['\r','\n']))
        {
            if(line.StartsWith('[')){section=line=="[WorldList]";continue;}
            if(!section)continue;
            int equals=line.IndexOf('=');if(equals<0)continue;
            if(line[..equals]=="World_100"||!MobileFemaleEquipmentEnabled&&line[..equals]=="World_105")lines.Add(line);
        }
        var inputs=new List<New_MobileWorldSource>();
        foreach(uint id in MobileFemaleEquipmentEnabled?new uint[]{25}:new uint[]{25,8})
        {
            var nav=MobileFemaleEquipmentEnabled?_mobileMetricNavigation!:_mobilePortalNavigations![id];
            string stem=id==25?"BDADC4CFC7F85CC8AAD6DD":"BDADC4CFC7F85CC8AAD6DDB8AECEF7";
            inputs.Add(new(nav,Read(Convert.FromHexString("5C6D6170735C"+stem+"2E776F72"))));
        }
        try
        {
            _mobileTypedWorlds=New_MobileWorldRegionSet.Load(mapList,Encoding.Latin1.GetBytes(string.Join('\n',lines)),1,[1],inputs);
            if(_mobileTypedWorlds.Count!=(MobileFemaleEquipmentEnabled?1:2))throw new InvalidDataException("typed_region_profile_world_count");
            foreach(var input in inputs)
            {
                var world=_mobileTypedWorlds.FindBySourceMapId(input.Navigation.Map.SourceGsMapId)
                    ??throw new InvalidDataException("typed_region_world_assignment_missing");
                _mobileTypedMembers.Add(input.Navigation.Map.MobileMapId,(MobileFemaleEquipmentEnabled?_mobileRegistry!:_mobilePortalRegistries[input.Navigation.Map.MobileMapId])
                    .CreateTypedRegionMembership(world,NewRegionObserverDomain.DisabledForFiniteAvatarDeployment));
            }
        }
        catch{DisposeMobileTypedRegions();throw;}
    }
    private void InitializeSingleMapTypedRegions(SourceSingleMapStartup startup)
    {
        var input=startup.Prepared;
        try
        {
            _mobileTypedWorlds=New_MobileWorldRegionSet.LoadSingleMap(input.MapList,input.Worldset,input.Navigation,
                input.Wor,input.WorSha256,input.Stem);
            var world=_mobileTypedWorlds.FindBySourceMapId(startup.Plan.Definition.SourceGsMapId)
                ??throw new InvalidDataException("single_map_typed_world_missing");
            _mobileTypedMembers.Add(startup.Plan.Definition.MobileMapId,_mobileRegistry!.CreateTypedRegionMembership(world,
                NewRegionObserverDomain.DisabledForFiniteAvatarDeployment));
        }
        catch { DisposeMobileTypedRegions(); throw; }
    }
    private void AttachMobileTypedRegion(MobileSelection scope)
    {
        if(!MobileBoundedPortalLifetimeEnabled&&!MobileFemaleEquipmentEnabled&&!SingleMapPlayerEnabled)return;
        if(!_mobileTypedStates.TryGetValue(scope,out var state)){state=new();_mobileTypedStates.Add(scope,state);}
        if(state.Lease is not null||state.Unsupported is not null)throw new InvalidOperationException("typed_region_scope_not_attachable");
        state.Lease=_mobileTypedMembers[scope.Instance.MapId].Attach(scope.Runtime??throw new InvalidOperationException("typed_region_runtime_missing"),state.Ticket);
        state.Ticket?.Dispose();state.Ticket=null;
    }
    private void RefreshMobileTypedRegions()
    {
        if(!MobileBoundedPortalLifetimeEnabled&&!MobileFemaleEquipmentEnabled&&!SingleMapPlayerEnabled)return;
        foreach(var (scope,state) in _mobileTypedStates.ToArray())
        {
            if(!scope.Ready||state.Lease is null||state.Unsupported is not null)continue;
            if(scope.Runtime is null||!scope.Registry.IsLive(scope.Runtime))
            {state.Lease.Dispose();state.Lease=null;state.Unsupported="typed_region_runtime_retired";continue;}
            try{state.Lease.Refresh();}
            catch(NotSupportedException error) when(error.Message=="current_metric_source_point_outside_supported_wor")
            {
                // Stop representing this source, once. Never clamp or leave a
                // stale region member, and never fail the same projection every tick.
                state.Lease.Dispose();state.Lease=null;state.Unsupported=error.Message;
            }
        }
    }
    private void ValidateMobileTypedRegionForTransfer(MobileSelection scope)
    {
        if(!MobileBoundedPortalLifetimeEnabled&&!MobileFemaleEquipmentEnabled&&!SingleMapPlayerEnabled)return;
        if(!_mobileTypedStates.TryGetValue(scope,out var state)||state.Lease is null||state.Unsupported is not null)
            throw new NotSupportedException("typed_region_transfer_source_unavailable");
        _=state.Lease.Inspect();
    }
    private NewMobileRuntimeRegistry.TypedRegionDetachedMember? DetachMobileTypedRegionForTransfer(MobileSelection scope)
    {
        if(!MobileBoundedPortalLifetimeEnabled)return null;
        ValidateMobileTypedRegionForTransfer(scope);
        var state=_mobileTypedStates[scope];var ticket=state.Lease!.DetachForTransfer();state.Lease=null;
        return ticket;
    }
    private void StageMobileTypedRegionTicket(MobileSelection scope,NewMobileRuntimeRegistry.TypedRegionDetachedMember ticket)
    {
        if(_mobileTypedStates.ContainsKey(scope))throw new InvalidOperationException("typed_region_target_already_staged");
        _mobileTypedStates.Add(scope,new(){Ticket=ticket});
    }
    private void RetireMobileTypedRegion(MobileSelection scope)
    {
        if(!_mobileTypedStates.Remove(scope,out var state))return;
        try{state.Lease?.Dispose();}finally{state.Ticket?.Dispose();}
    }
    private void DisposeMobileTypedRegions()
    {
        foreach(var scope in _mobileTypedStates.Keys.ToArray())RetireMobileTypedRegion(scope);
        foreach(var members in _mobileTypedMembers.Values)members.Dispose();
        _mobileTypedMembers.Clear();_mobileTypedWorlds?.Dispose();_mobileTypedWorlds=null;
    }
    internal NewTypedRegionMembershipInspection MobileTypedRegionInspection(uint character)
    {
        lock(_gate)
        {
            var scope=_peers.Values.Select(x=>x.MobileWorld).Single(x=>x?.Character==character)!;
            if(!_mobileTypedStates.TryGetValue(scope,out var state)||state.Lease is null)
                throw new NotSupportedException(state?.Unsupported??"typed_region_not_ready");
            return state.Lease.Inspect();
        }
    }
    internal NewMobileCurrentSourcePoint MobileTypedRegionCurrentSourcePoint(uint character)
    {
        lock(_gate)
        {
            var scope=_peers.Values.Select(x=>x.MobileWorld).Single(x=>x?.Character==character)!;
            _=MobileTypedRegionInspection(character);
            return scope.Registry.CreateSourcePointReader(scope.Runtime!,_mobileTypedMembers[scope.Instance.MapId].World).Capture();
        }
    }
    internal (int Worlds,int Attached,int Pending,int Unsupported) MobileTypedRegionCounts
    {get{lock(_gate)return(_mobileTypedWorlds?.Count??0,_mobileTypedStates.Values.Count(x=>x.Lease is not null),
        _mobileTypedStates.Values.Count(x=>x.Ticket is not null),_mobileTypedStates.Values.Count(x=>x.Unsupported is not null));}}
}

