using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.MobileRegionSampling;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly SourceSingleMapStartup? _singleMapStartup;
    private static void ValidateSingleMapOptions(BusinessServerOptions options)
    {
        BusinessStore.RequireSafeFreshDirectory(options.SaveDirectory);
        var mobile=options.MobileBootstrap??throw new InvalidDataException("single_map_mobile_required");
        var startup=mobile.SingleMap??throw new InvalidDataException("single_map_startup_required");
        var plan=startup.Plan;
        // A complete allowlist, including newly added flags: no accidental capability inheritance.
        if(mobile!=new MobileBootstrapOptions(mobile.Projection,MobileMapId:plan.Definition.MobileMapId,SingleMap:startup) ||
           options!=new BusinessServerOptions(options.ScriptData,options.SaveDirectory,options.MapsPackage,Port:0,MobileBootstrap:mobile))
            throw new InvalidDataException("single_map_host_options_scope");
        if(!Path.IsPathFullyQualified(options.SaveDirectory)||plan.PlayerCapacity!=1||plan.RetainedFixtureCount!=0||
           plan.EnablesTravel||plan.EnablesCombat||plan.EnablesTasks||plan.Identity.Domain!=SourceSingleMapDisplayProfile.PlanDomain||
           !ReferenceEquals(startup.Prepared.Navigation.Map,plan.Definition))throw new InvalidDataException("single_map_host_identity_or_budget");
    }
    private void InitializeSingleMapBootstrap(SourceSingleMapStartup startup)
    {
        if(!ReferenceEquals(startup,_singleMapStartup)||!ReferenceEquals(_mobileMetricNavigation,startup.Prepared.Navigation))
            throw new InvalidDataException("single_map_host_snapshot_identity");
        _mobileActiveMap=startup.Plan.Definition;
        _mobileRegistry=new NewMobileRuntimeRegistry(_mobileMetricNavigation!,NewMobileAdmissionMode.MetricV1,capacity:1,
            readSaveOwnerFrame:ReadMobileSaveOwnerFrame);
        InitializeSingleMapTypedRegions(startup);
        // No retained creature, ordinary spawn, source population, scheduler or game loop.
        _mobileSampler=new StableCurrentRegionSampler(0,0,0,0,0,Array.Empty<StableSourceSubject>());
    }
    public object InspectSingleMapInitialization()
    {
        lock(_gate)
        {
            if(_singleMapStartup is null||!_initializationComplete||_disposed)throw new InvalidOperationException("single_map_not_initialized");
            return new {stage=SourceSingleMapStartup.HostStage,identity=_singleMapStartup.Plan.Identity,
                sourceGsMapId=MobileMap.SourceGsMapId,mobileMapId=MobileMap.MobileMapId,worlds=_worlds.Snapshot().Count,
                typedWorlds=_mobileTypedWorlds?.Count,playerCapacity=1,retainedFixtures=0,hostInitialized=true,
                listenerOpened=_started,clientActivated=false,gameRun=false,populationVerified=false};
        }
    }
}
