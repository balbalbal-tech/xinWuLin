using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.SourceMapDefinitions;

namespace Jianxia2.BusinessHost;

public sealed record SourceSingleMapPopulationIdentity(string Domain,SourceSingleMapPlanIdentity SingleMap,
    string PreparationSha256,string RuntimeBindingSha256,SourceWorldIdentity Population);

/// <summary>Bounded retained inputs to the existing generic source planner. No allocation or listener.</summary>
public sealed class SourceSingleMapPopulationPreparation
{
    public const string IdentityDomain="NEW-single-map-source-population-initialize-v1";
    internal SourceSingleMapPreparation Domain {get;}
    internal SourceRuntimeMapBindingPlan Bindings {get;}
    internal SourceWorldStartup Startup {get;private set;}=null!;
    public SourceSingleMapPopulationIdentity Identity {get;private set;}=null!;
    internal string ConfigurationPath {get;}
    internal string MapsPath {get;}
    internal string NavigationPath {get;}
    private readonly Dictionary<string,byte[]> snapshots=new(StringComparer.Ordinal);
    private SourceSingleMapPopulationPreparation(SourceSingleMapPreparation domain,SourceMapDefinitionPlan definitions,string path)
    {
        Domain=domain;Bindings=SourceRuntimeMapBindingCompiler.FromSingleMap(domain.Plan,definitions);
        ConfigurationPath=Path.GetFullPath(path);
        MapsPath=Path.Combine(Path.GetDirectoryName(ConfigurationPath)!,".retained-single-map-package");
        NavigationPath=Path.Combine(Path.GetDirectoryName(ConfigurationPath)!,".retained-single-map-navigation.gz");
    }
    public static SourceSingleMapPopulationPreparation Prepare(SourceSingleMapPreparation domain,SourceMapDefinitionPlan definitions,
        string envelopePath,string expectedSha256)
    {
        ArgumentNullException.ThrowIfNull(domain);ArgumentNullException.ThrowIfNull(definitions);
        if(!Path.IsPathFullyQualified(envelopePath))throw new InvalidDataException("single_map_population_absolute_path");
        var result=new SourceSingleMapPopulationPreparation(domain,definitions,envelopePath);
        byte[] config=SourceWorldStartup.ReadBounded(envelopePath,65536);
        if(Hash(config)!=expectedSha256)throw new InvalidDataException("single_map_population_configuration_pin");
        using(var raw=JsonDocument.Parse(config,new JsonDocumentOptions{MaxDepth=8}))SourceWorldStartup.RequireUnique(raw.RootElement);
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8};
        var envelope=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(config,options)??throw new InvalidDataException("single_map_population_envelope");
        var c=envelope.Inputs??throw new InvalidDataException("single_map_population_inputs");
        if(envelope.Version!=1||envelope.Kind!=SourceWorldContractPreparation.Kind||c.PlanVersion!=2||c.InputPinMode!="explicit-source-v2"||
            c.RuntimeMapBinding is not null||c.DynamicCatalogMode is not ("source-presentation-v2" or "fixed-world-v2")||c.FixedPopulation is null||c.LooseFiles is not{Length:4}||c.LooseFiles.Any(x=>x is null||x.Gzip)||
            c.MapSourceOverlays is not null||c.JoinExclusions is not null||c.FixedTasks is not null||c.ShopPreview is not null||c.TextPreview is not null||c.PopulationCatalog is not null||c.ReaderCompatibilityMode is not null||
            c.FixedPopulation.MembershipProfile is not null||c.SourceRevisionSha1!=domain.Plan.SourceRevisionSha1||c.NavigationSha256!=domain.Plan.Identity.NavigationSha256)
            throw new InvalidDataException("single_map_population_scope");
        var initialization=c.FixedPopulation.Initialization??throw new InvalidDataException("single_map_fixed_initialization_required");
        bool kind0Positive=initialization.Profile==NewFixedNoncombatPolicy.Kind0PositiveProfile&&
            initialization.InternalLevel==0&&initialization.InternalHp==0&&initialization.AcceptedSourceKinds is{Length:1}&&initialization.AcceptedSourceKinds[0]==0;
        bool legacyKind6=initialization.AcceptedSourceKinds is{Length:1}&&initialization.AcceptedSourceKinds[0]==6;
        bool kind6SourceDefaults=legacyKind6&&initialization.Profile==NewFixedNoncombatPolicy.SourceDefaultsProfile&&initialization.InternalLevel==0&&initialization.InternalHp==0;
        if(c.DynamicCatalogMode=="fixed-world-v2"&&!kind6SourceDefaults)throw new InvalidDataException("single_map_fixed_world_policy_scope");
        if(!kind0Positive&&!legacyKind6)throw new InvalidDataException("single_map_fixed_policy_scope");
        result.snapshots.Add(result.ConfigurationPath,config);
        result.snapshots.Add(result.MapsPath,domain.Package);result.snapshots.Add(result.NavigationPath,domain.NavigationBytes);
        long total=0;
        void Capture(string path,int maximum)
        {
            if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("single_map_population_absolute_input");
            path=Path.GetFullPath(path);
            if(result.snapshots.ContainsKey(path))throw new InvalidDataException("single_map_population_input_alias");
            byte[] bytes=SourceWorldStartup.ReadBounded(path,checked((int)Math.Min(maximum,64L*1024*1024-total)));total=checked(total+bytes.Length);
            if(total>64L*1024*1024)throw new InvalidDataException("single_map_population_input_total_budget");
            result.snapshots.Add(path,bytes);
        }
        foreach(var file in c.LooseFiles)Capture(file.Path,16*1024*1024);
        Capture(c.VisualCatalogPath,16*1024*1024);Capture(c.VisualEvidencePath,16*1024*1024);
        Capture(c.FixedPopulation.VisualCatalogPath,16*1024*1024);Capture(c.FixedPopulation.VisualEvidencePath,16*1024*1024);
        result.Startup=SourceWorldStartup.PrepareSingleMap(result);
        if(c.DynamicCatalogMode=="fixed-world-v2"&&(result.Startup.Plan.Sorts.Count!=0||result.Startup.Plan.Templates.Count!=0||result.Startup.Plan.Attempts.Count!=0))
            throw new InvalidDataException("single_map_fixed_world_requires_empty_dynamic");
        var budget=result.Startup.RuntimeBudgetRequirements;
        if(budget.PlayerCapacity!=1||budget.RetainedOrdinaryCapacity!=0||!(kind0Positive||kind6SourceDefaults&&c.DynamicCatalogMode=="fixed-world-v2")&&result.Startup.FixedPopulation!.ReadyCount!=0)
            throw new InvalidDataException("single_map_population_budget_or_fixed_admission");
        result.Identity=new(IdentityDomain,domain.Plan.Identity,expectedSha256,result.Bindings.IdentitySha256,result.Startup.Identity);
        return result;
    }
    internal byte[] Read(string path,int limit)
    {
        if(!snapshots.TryGetValue(Path.GetFullPath(path),out var bytes)||bytes.Length is <1||bytes.Length>limit)
            throw new InvalidDataException("single_map_population_snapshot_missing_or_budget");
        return bytes;
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
