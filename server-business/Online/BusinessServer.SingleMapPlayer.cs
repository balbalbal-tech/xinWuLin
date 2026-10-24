using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileMetric;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.Lifecycle;
namespace Jianxia2.BusinessHost;

internal static class SingleMapPlayerStorePolicy
{
    internal const string Migration="NEW-fresh-single-map-player-metric-v1";
    internal const string PersistentMigration="NEW-persistent-single-map-player-metric-v1";
    internal static string MigrationFor(SourceSingleMapPlayerIdentity? identity)=>SourceSingleMapPlayerContract.IsPersistent(identity)?PersistentMigration:Migration;
    internal static bool Binding(OnlineState state,uint id)
    {
        var identity=state.SingleMapPlayerIdentity;var map=state.SingleMapPlayerMap;
        if(identity is null||map is null||identity.Domain!=state.SingleMapIdentity||map.WorldPolicy!=SourceSingleMapDisplayProfile.Profile+":"+identity.Domain.PlanSha256||
            !MobileRuntimePolicy.BaseEligible(state,id,preserveActualHp:true)||!state.AdventurePlayers.TryGetValue(id,out var player)||player.MovementProfileId!=map.WorldPolicy||player.MovementProfileRevision!=1||player.Position.Map!=map.SourceGsMapId)return false;
        if(!state.MobileMetricRecords.TryGetValue(id,out var metric))return player.Position==MobileMetricStorePolicy.Mirror(new(map.SpawnX,map.SpawnZ),map);
        return ReferenceEquals(metric.PreparedSingleMap,map)&&metric.WorldPolicy==map.WorldPolicy&&metric.Migration==MigrationFor(identity)&&
            MobileMetricStorePolicy.Mirror(MobileMetricStorePolicy.Point(metric),map)==player.Position;
    }
}

public sealed partial class BusinessServer
{
    internal Action<NewMobileMetricSnapshot,NewMobileMetricQueueInspection>? SingleMapRejectedInputForTest {get;set;}
    private Jianxia2.MobileWorldRegions.New_MobileSourcePointProjection? _singleMapPlayerSourcePoint;
    private bool SingleMapPlayerEnabled=>_mobileOptions?.SingleMapPlayer is not null;
    private bool SingleMapOwnerProgressEnabled=>SourceSingleMapPlayerContract.IsProgress(_mobileOptions?.SingleMapPlayer);
    private bool SingleMapOwnerMotionEnabled=>SourceSingleMapPlayerContract.IsAuthoritative(_mobileOptions?.SingleMapPlayer);
    private bool SingleMapPlayerAuthentication(SourceSingleMapPlayerIdentity? identity)=>identity==_mobileOptions?.SingleMapPlayer;
    private void InitializeSingleMapPlayerCore()
    {
        if(!SingleMapPlayerEnabled)return;
        RequireMobileQueuedSuffixRegistry(_mobileRegistry!);
        _singleMapPlayerSourcePoint=Jianxia2.MobileWorldRegions.New_MobileSourcePointProjection.CreateFiniteNewPolicy(_mobileTypedMembers[_singleMapStartup!.Plan.Definition.MobileMapId].World);
        if(SourceSingleMapPlayerContract.IsPersistent(_mobileOptions!.SingleMapPlayer))
            foreach(var (id,player) in _store.State.AdventurePlayers)
            {
                if(!SingleMapPlayerStorePolicy.Binding(_store.State,id))throw new InvalidDataException("single_map_persistent_loaded_binding");
                var point=_store.State.MobileMetricRecords.TryGetValue(id,out var record)?MobileMetricStorePolicy.Point(record):new MetricPoint(_singleMapStartup.Plan.Definition.SpawnX,_singleMapStartup.Plan.Definition.SpawnZ);
                if(!SingleMapPlayerSegmentAllowed(point,point))throw new InvalidDataException("single_map_persistent_loaded_entry_occupied_or_invalid");
            }
        _mobileClock=CreateMobileFrameClock(_mobileOptions!);
        _mobileCore=new(_mobileClock,new NewMobileRegionCoreStage(this),enableSourceBaselineReset:true,sourceGate:_mobileSourceClock);
        _mobileCore.Init(); // Component-owned deterministic polling only; never Start/loop/listener.
    }
    // NEW metric-point geometry and stationary root exclusion, not recovered native footprint.
    private bool SingleMapPlayerSegmentAllowed(MetricPoint from,MetricPoint to)
    {
        if(!SingleMapPlayerEnabled||_singleMapStartup is null||_mobileMetricNavigation is null||
            !ReferenceEquals(_mobileMetricNavigation,_singleMapStartup.Prepared.Navigation)||!_mobileMetricNavigation.Contains(from)||!_mobileMetricNavigation.Contains(to)||!_mobileMetricNavigation.ContainsSegment(from,to))return false;
        if(_singleMapPlayerSourcePoint is null||_singleMapPlayerSourcePoint.Classify(_mobileMetricNavigation,from) is null||_singleMapPlayerSourcePoint.Classify(_mobileMetricNavigation,to) is null)return false;
        // The owned WOR is a complete rectangular region array, so the affine segment stays in its bounds when both endpoints do.
        double dx=to.X-from.X,dz=to.Z-from.Z,length=dx*dx+dz*dz;
        foreach(var entry in _sourceWorldPopulation!.Entries)
        {
            if(!entry.Creature.Live)throw new InvalidOperationException("single_map_player_population_retired");
            var position=entry.Creature.Capture().Position;
            double t=length==0?0:Math.Clamp(((position.X-from.X)*dx+(position.Z-from.Z)*dz)/length,0,1);
            double x=position.X-(from.X+t*dx),z=position.Z-(from.Z+t*dz);
            if(x*x+z*z<SourceSingleMapPlayerContract.StationaryExclusionRadius*SourceSingleMapPlayerContract.StationaryExclusionRadius)return false;
        }
        return true;
    }
    private bool SingleMapCreationPositionAllowed(AdventurePosition position)
    {
        var map=_singleMapStartup!.Plan.Definition;var point=new MetricPoint(map.SpawnX,map.SpawnZ);
        // Constructor-only preflight of already validated durable records. No runtime is admitted here.
        // InitializeSingleMapPlayerCore subsequently checks every entry against the actual typed world and live NPC roots.
        if(SourceSingleMapPlayerContract.IsPersistent(_store.State.SingleMapPlayerIdentity)&&_singleMapPlayerSourcePoint is null)
        {
            // This profile admits exactly one durable character, not a match against an arbitrary other record.
            if(_store.State.Characters.Count!=1||_store.State.AdventurePlayers.Count!=1)return false;
            var entry=_store.State.AdventurePlayers.Single();
            return _store.State.Characters.ContainsKey(entry.Key)&&entry.Value.Position==position&&SingleMapPlayerStorePolicy.Binding(_store.State,entry.Key)&&
                _singleMapStartup.Prepared.Navigation.Contains(_store.State.MobileMetricRecords.TryGetValue(entry.Key,out var record)?MobileMetricStorePolicy.Point(record):point);
        }
        return position==MobileMetricStorePolicy.Mirror(point,map)&&SingleMapPlayerSegmentAllowed(point,point);
    }
    internal object InspectSingleMapPlayerComponent()
    {
        lock(_gate)
        {
            if(!SingleMapPlayerEnabled||!_initializationComplete)throw new InvalidOperationException("single_map_player_component_required");
            return new {profile=_mobileOptions!.SingleMapPlayer!.Profile,identity=_mobileOptions.SingleMapPlayer,listenerOpened=_started,
                livePlayers=_peers.Values.Count(p=>p.MobileWorld?.Runtime is{} r&&p.MobileWorld.Registry.IsLive(r)),
                readyPlayers=_peers.Values.Count(p=>p.MobileWorld?.Ready==true),typedPlayerMembers=_mobileTypedStates.Values.Count(s=>s.Lease is not null),
                coreFrame=_mobileCore!.Frame,accounts=_store.State.Accounts.Count,characters=_store.State.Characters.Count,
                sourceMap=_singleMapStartup!.Plan.Definition.SourceGsMapId,mobileMap=_singleMapStartup.Plan.Definition.MobileMapId};
        }
    }
}
