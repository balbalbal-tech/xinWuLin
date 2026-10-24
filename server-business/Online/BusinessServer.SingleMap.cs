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
    private bool _singleMapPopulationComplete;
    internal IReadOnlyList<uint>? SingleMapOccupiedUidsForTest {get;set;}
    private static void ValidateSingleMapOptions(BusinessServerOptions options)
    {
        BusinessStore.RequireSafeFreshDirectory(options.SaveDirectory);
        var mobile=options.MobileBootstrap??throw new InvalidDataException("single_map_mobile_required");
        var startup=mobile.SingleMap??throw new InvalidDataException("single_map_startup_required");
        var plan=startup.Plan;
        if(mobile.SingleMapPlayer is{} player){SourceSingleMapPlayerContract.Validate(player);if(player.Domain!=plan.Identity||startup.Population?.Identity.PreparationSha256!=player.PopulationPreparationSha256||plan.Projection.MetricUnitsPerScriptX!=0.32||plan.Projection.MetricUnitsPerScriptY!=-0.16)throw new InvalidDataException("single_map_player_profile_domain");}
        // A complete allowlist, including newly added flags: no accidental capability inheritance.
        if(mobile!=new MobileBootstrapOptions(mobile.Projection,MobileMapId:plan.Definition.MobileMapId,SingleMap:startup,SingleMapPlayer:mobile.SingleMapPlayer) ||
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
        _sourceWorldStartup=startup.Population?.Startup;
        if(_sourceWorldStartup is null)
            _mobileRegistry=new NewMobileRuntimeRegistry(_mobileMetricNavigation!,NewMobileAdmissionMode.MetricV1,capacity:1,readSaveOwnerFrame:ReadMobileSaveOwnerFrame);
        else
        {
            _mobilePortalPlayerPool=new NewMobileRuntimeRegistry.SharedPlayerPool(_sourceWorldStartup.Budget());
            _mobileRegistry=_mobilePortalPlayerPool.CreateRegistry(_mobileMetricNavigation!,rootCapacity:1,readSaveOwnerFrame:ReadMobileSaveOwnerFrame);
        }
        InitializeSingleMapTypedRegions(startup);
        if(_sourceWorldStartup is not null)
        {
            var world=_mobileTypedMembers[startup.Plan.Definition.MobileMapId].World;
            try
            {
                _sourceWorldPopulation=SourceWorldPopulation.Create(_sourceWorldStartup,_time,_mobileRegistry!,world,
                    _store.State.Characters.Keys.Concat(SingleMapOccupiedUidsForTest??Array.Empty<uint>()),population=>_sourceWorldPopulation=population);
                SharedProfileFaultForTest?.Invoke("single-map-after-population");
                int expected=0;
                for(int i=0;i<_sourceWorldStartup.Plan.Attempts.Count;i++)
                {
                    var attempt=_sourceWorldStartup.Plan.Attempts[i];
                    bool eligible=attempt.Display.Status==SourceNewDisplayAdmissionStatus.WithinNewNavigation&&attempt.Sort.Template.Capabilities.StationaryDisplayPlan;
                    if(eligible)expected++;
                    if(_sourceWorldPopulation.Outcomes[i].Allocated!=eligible)
                        throw new InvalidDataException("single_map_population_incomplete_allocation");
                }
                int expectedFixed=0;
                var fixedEntries=_sourceWorldStartup.FixedPopulation!.Entries;
                if(_sourceWorldPopulation.FixedOutcomes.Count!=fixedEntries.Count)
                    throw new InvalidDataException("single_map_fixed_outcome_count");
                for(int i=0;i<fixedEntries.Count;i++)
                {
                    bool eligible=fixedEntries[i].ReadyForAllocation;
                    if(eligible)expectedFixed++;
                    if(_sourceWorldPopulation.FixedOutcomes[i].Allocated!=eligible)
                        throw new InvalidDataException("single_map_fixed_incomplete_allocation");
                }
                _mobileOrdinaryMaps=new(_sourceWorldPopulation.Entries,sourcePlan:_sourceWorldStartup.Plan,
                    sourceBinding:_sourceWorldStartup.RuntimeMapBinding,fixedPlan:_sourceWorldStartup.PlanV2!.FixedPart);
                _sourceWorldPopulation.CommitMembership();
                if(_sourceWorldPopulation.Receipts.Count!=expected||_sourceWorldPopulation.Outcomes.Count(x=>x.Attached)!=expected||
                    _sourceWorldPopulation.FixedReceipts.Count!=expectedFixed||_sourceWorldPopulation.FixedOutcomes.Count(x=>x.Attached)!=expectedFixed||
                    _sourceWorldPopulation.Entries.Count!=checked(expected+expectedFixed)||_sourceWorldPopulation.Entries.Any(x=>!x.Creature.Live))
                    throw new InvalidDataException("single_map_population_incomplete_membership");
                _singleMapPopulationComplete=true;
            }
            catch(Exception error)
            {
                if(_mobileOrdinaryMaps is null&&_sourceWorldPopulation is not null)
                    SourceWorldPopulation.CleanupAfterStartupFailure(_sourceWorldPopulation.Entries,error);
                throw;
            }
        }
        // Source roots remain unpublished: no retained fixture, scheduler, observer or game loop.
        _mobileSampler=_mobileOrdinaryMaps?.Find(startup.Plan.Definition.MobileMapId)?.Sampler??new StableCurrentRegionSampler(0,0,0,0,0,Array.Empty<StableSourceSubject>());
        InitializeSingleMapPlayerCore();
    }
    public object InspectSingleMapInitialization()
    {
        lock(_gate)
        {
            if(_singleMapStartup is null||!_initializationComplete||_disposed)throw new InvalidOperationException("single_map_not_initialized");
            return new {stage=SourceSingleMapStartup.HostStage,identity=_singleMapStartup.Plan.Identity,
                sourceGsMapId=MobileMap.SourceGsMapId,mobileMapId=MobileMap.MobileMapId,worlds=_worlds.Snapshot().Count,
                typedWorlds=_mobileTypedWorlds?.Count,playerCapacity=1,retainedFixtures=0,hostInitialized=true,
                listenerOpened=_started,clientActivated=false,gameRun=false,populationVerified=_singleMapPopulationComplete,
                populationIdentity=_singleMapStartup.Population?.Identity,population=_sourceWorldPopulation?.Diagnostics()};
        }
    }
}
