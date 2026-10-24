using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.GS;
using Jianxia2.BusinessScripts;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed record SourceWorldLooseInput(string VirtualPath,string Path,bool Gzip,string Sha256);
public sealed record SourceWorldLaunchConfiguration(int Version,string Profile,string SourceRevisionSha1,
    string SourceInventorySha256,string MapsPackageSha256,string NavigationSha256,string ExpectedPlanSha256,
    string VisualCatalogPath,string VisualEvidencePath,SourceWorldLooseInput[] LooseFiles,
    int? LaunchSchemaVersion=null,SourceRuntimeMapBindingReference? RuntimeMapBinding=null,
    SourcePopulationCatalogReference? PopulationCatalog=null,string? VisualEvidenceSha256=null,SourceFixedPopulationConfiguration? FixedPopulation=null,int? PlanVersion=null,SourceWorldPopulationLimitsConfiguration? PopulationLimits=null,string? DynamicCatalogMode=null,string? InputPinMode=null,
    [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] SourceFixedShopPreviewConfiguration? ShopPreview=null,
    [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] SourceWorldLooseInput[]? MapSourceOverlays=null,
    [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] SourceJoinExclusionConfiguration? JoinExclusions=null,
    [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? ReaderCompatibilityMode=null,
    [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] SourceFixedTextPreviewConfiguration? TextPreview=null,
    [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] SourceFixedTaskAdapterConfiguration? FixedTasks=null);

/// <summary>Validated immutable startup snapshot. Reading this never opens a save or listener.</summary>
public sealed partial class SourceWorldStartup
{
    public const string VerifiedInventorySha256="3b2f7785a5bc0128106f7131504ebae17786645d3c7b52634e03f6645eced4bd";
    public const string VerifiedNavigationSha256="554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47";
    public const int RetainedFixtureCount=4;
    private bool singleMapSnapshot;
    public string ConfigurationPath {get;}
    public SourceWorldPlan Plan {get;}
    public SourceWorldPlanV2? PlanV2 {get;}
    public bool FixedWorldV2Mode {get;}
    public bool ExplicitSourcePins {get;}
    public string? ReaderCompatibilityMode=>resolvedConfiguration.ReaderCompatibilityMode;
    public SourceWorldBudgetRequirements RuntimeBudgetRequirements=>PlanV2?.CombinedBudget??Plan.Budget;
    public SourceRuntimeMapBindingPlan RuntimeMapBindings {get;}
    public SourcePopulationCatalog? PopulationCatalog {get;}
    public SourceFixedPopulationPlan? FixedPopulation {get;}
    public SourceRuntimeMapBinding RuntimeMapBinding=>RuntimeMapBindings.ActiveSourceDisplayBinding;
    public SourceFixedShopPreviewCatalog? ShopPreview {get;}
    public SourceFixedTextPreviewCatalog? TextPreview {get;}
    public SourceWorldIdentity Identity {get;}
    public SourceWorldPublicContract PublicContract {get;}
    private readonly string mapsPath,navigationPath;
    private readonly SourceWorldLaunchConfiguration resolvedConfiguration;
    private readonly string configurationInputSha256;
    private SourceWorldStartup(string config,string maps,string nav,SourceWorldPlan plan,SourceRuntimeMapBindingPlan bindings,SourcePopulationCatalog? population,SourceFixedPopulationPlan? fixedPopulation,SourceWorldPlanV2? planV2,SourceVisualCatalog dynamicVisuals,bool fixedWorldV2,bool explicitSourcePins,SourceWorldLaunchConfiguration configuration,string inputSha256)
    {
        resolvedConfiguration=configuration;configurationInputSha256=inputSha256;
        ExplicitSourcePins=explicitSourcePins;FixedWorldV2Mode=fixedWorldV2;ConfigurationPath=config;mapsPath=maps;navigationPath=nav;Plan=plan;RuntimeMapBindings=bindings;PopulationCatalog=population;FixedPopulation=fixedPopulation;PlanV2=planV2;
        bool presentationV2=dynamicVisuals.IsDynamicPresentationV2;
        var visuals=plan.Templates.Where(t=>t.PresentationDescriptor is not null&&t.Capabilities.StationaryDisplayPlan).ToArray();
        var templates=visuals.Select((t,i)=>{var v=t.PresentationDescriptor!;return new SourceNpcWireTemplate(i,t.SourceIdentitySha256,t.IdentitySha256,
            t.SourceTemplateLookupHash,v.DescriptorId,v.PrototypeId,v.ModelId,plan.Sorts.First(s=>ReferenceEquals(s.Template,t)).DisplayName,t.NativeTemplateInitialLevel,t.InitialHp,t.VisualBindingKind,t.MappedVisualIdentitySha256,t.FallbackPolicySha256);}).ToArray();
        Identity=new(presentationV2?SourceWorldWire.PresentationVersion:SourceWorldWire.Version,presentationV2?SourceWorldWire.PresentationProfile:SourceWorldWire.Profile,plan.SourceInventoryIdentitySha256,planV2?.IdentitySha256??plan.IdentitySha256,
            fixedWorldV2||presentationV2?dynamicVisuals.ConfigurationSha256:visuals.Select(t=>t.VisualCatalogIdentitySha256).Distinct().Single(),plan.PlacementPolicyIdentitySha256,plan.DisplayPolicyIdentitySha256);
        SourceWorldWire.ValidateIdentity(Identity);PublicContract=new(Identity,templates);
        FixedPublicContract=CreateFixedPublicContract();
        InitializeFixedTasks(configuration.FixedTasks);
        if(fixedWorldV2&&FixedPublicContract is null)throw new InvalidDataException("fixed_world_v2_contract_required");
        if(configuration.ShopPreview is not null)
        {
            if(planV2 is null||fixedPopulation is null||FixedPublicContract is null)throw new InvalidDataException("fixed_shop_preview_requires_fixed_v2");
            ShopPreview=SourceFixedShopPreviewCatalog.Compile(configuration.ShopPreview,fixedPopulation,FixedPublicContract);
        }
        if(configuration.TextPreview is not null)
        {
            if(planV2 is null||fixedPopulation is null||FixedPublicContract is null)throw new InvalidDataException("fixed_text_preview_requires_fixed_v2");
            TextPreview=SourceFixedTextPreviewCatalog.Compile(configuration.TextPreview,fixedPopulation,FixedPublicContract);
        }
    }
    public NewMobilePopulationBudget Budget()
    {
        var budget=RuntimeBudgetRequirements;
        return NewMobilePopulationBudget.CreateExplicit(budget.DynamicAttemptCapacity,
            checked(budget.FixedRecordCapacity+budget.RetainedOrdinaryCapacity),budget.PlayerCapacity,budget.ApprovedAdmissionBytes);
    }
    public SourceWorldStartup Revalidate(string maps,string nav)
    {
        if(singleMapSnapshot)throw new InvalidOperationException("single_map_snapshot_no_path_revalidation");
        if(Path.GetFullPath(maps)!=mapsPath||Path.GetFullPath(nav)!=navigationPath)throw new InvalidDataException("source_world_startup_input_changed");
        var current=Load(ConfigurationPath,maps,nav);
        if(current.FixedTaskContacts?.Identity!=FixedTaskContacts?.Identity||current.FixedTaskResourceRoot!=FixedTaskResourceRoot||current.ReaderCompatibilityMode!=ReaderCompatibilityMode||current.Plan.Map.ReadCompatibilityProfile!=Plan.Map.ReadCompatibilityProfile||current.PlanV2?.JoinExclusions?.IdentitySha256!=PlanV2?.JoinExclusions?.IdentitySha256||current.TextPreview?.Identity!=TextPreview?.Identity||current.ShopPreview?.Identity!=ShopPreview?.Identity||current.ExplicitSourcePins!=ExplicitSourcePins||current.FixedWorldV2Mode!=FixedWorldV2Mode||current.FixedPublicContract?.Identity!=FixedPublicContract?.Identity||current.FixedPopulation?.IdentitySha256!=FixedPopulation?.IdentitySha256||current.PopulationCatalog?.ConfigurationSha256!=PopulationCatalog?.ConfigurationSha256||current.RuntimeMapBindings.IdentitySha256!=RuntimeMapBindings.IdentitySha256||current.Identity!=Identity||!current.PublicContract.Templates.SequenceEqual(PublicContract.Templates))throw new InvalidDataException("source_world_startup_identity_changed");
        return current;
    }
    public static SourceWorldStartup Load(string configPath,string mapsPath,string navigationPath)
        =>LoadCore(configPath,mapsPath,navigationPath,false);
    private static SourceWorldStartup LoadCore(string configPath,string mapsPath,string navigationPath,bool preparationOnly,SourceSingleMapPopulationPreparation? singleMap=null)
    {
        foreach(string p in new[]{configPath,mapsPath,navigationPath})if(!Path.IsPathFullyQualified(p))throw new InvalidDataException("source_world_absolute_input_required");
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8};
        byte[] Read(string path,int limit)=>singleMap is null?ReadBounded(path,limit):singleMap.Read(path,limit);
        var configBytes=Read(configPath,65536);
        using(var document=JsonDocument.Parse(configBytes,new JsonDocumentOptions{MaxDepth=8}))
        {
            RequireUnique(document.RootElement);
            if(!preparationOnly&&document.RootElement.EnumerateObject().Any(p=>p.Name.Equals("kind",StringComparison.OrdinalIgnoreCase)||p.Name.Equals("inputs",StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("source_world_preparation_envelope_not_runnable");
        }
        SourceWorldLaunchConfiguration c;
        if(preparationOnly)
        {
            var envelope=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(configBytes,json)??throw new InvalidDataException("source_preparation_envelope");
            if(envelope.Version!=1||envelope.Kind!=SourceWorldContractPreparation.Kind||envelope.Inputs is null)
                throw new InvalidDataException("source_preparation_kind");
            c=envelope.Inputs;
            if(c.ExpectedPlanSha256 is not null||c.FixedPopulation?.ExpectedPlanSha256 is not null)
                throw new InvalidDataException("source_preparation_derived_pins_must_be_omitted");
        }
        else c=JsonSerializer.Deserialize<SourceWorldLaunchConfiguration>(configBytes,json)??throw new InvalidDataException("source_world_configuration");
        if(c.InputPinMode is not (null or "explicit-source-v2"))throw new InvalidDataException("source_world_input_pin_mode");
        bool explicitSourcePins=c.InputPinMode=="explicit-source-v2";
        if(c.ReaderCompatibilityMode is not (null or SourceSpawnMapIdentity.MissingNpcSortsZeroProfile))
            throw new InvalidDataException("source_world_reader_compatibility_mode");
        if(c.ReaderCompatibilityMode is not null&&(c.PlanVersion!=2||!explicitSourcePins))
            throw new InvalidDataException("source_world_reader_compatibility_explicit_v2_required");
        if(c.JoinExclusions is not null&&(c.PlanVersion!=2||!explicitSourcePins))
            throw new InvalidDataException("source_join_exclusion_explicit_v2_required");
        if(explicitSourcePins&&(c.PlanVersion!=2||c.LaunchSchemaVersion!=2||singleMap is null&&c.RuntimeMapBinding is null))
            throw new InvalidDataException("source_world_explicit_pin_inputs_required");
        // New values are expected fingerprints, never trust-on-existence. Below we still read/hash
        // package + loose inputs, rebuild the exact source inventory, and hash the actual nav bytes.
        _=SourceWorldPlanningIdentity.Hex(c.SourceInventorySha256,64,"configured_inventory_sha");
        _=SourceWorldPlanningIdentity.Hex(c.NavigationSha256,64,"configured_navigation_sha");
        bool dynamicPresentationV2=c.DynamicCatalogMode=="source-presentation-v2";
        if(c.Version!=(dynamicPresentationV2?SourceWorldWire.PresentationVersion:SourceWorldWire.Version)||c.Profile!=(dynamicPresentationV2?SourceWorldWire.PresentationProfile:SourceWorldWire.Profile)||c.SourceRevisionSha1!=New_GsSpawnCatalogReader.EvidenceRevision||
            (!explicitSourcePins&&(c.SourceInventorySha256!=VerifiedInventorySha256||c.NavigationSha256!=VerifiedNavigationSha256))||c.MapsPackageSha256!=TransferWorldCatalog.PackageSha256||
            c.LooseFiles is null||c.LooseFiles.Length!=4||c.LooseFiles.Any(x=>x is null))throw new InvalidDataException("source_world_configuration_pin");
        if(c.DynamicCatalogMode is not (null or "fixed-world-v2" or "source-presentation-v2"))throw new InvalidDataException("source_dynamic_catalog_mode");
        bool fixedWorldV2=c.DynamicCatalogMode=="fixed-world-v2";
        if(dynamicPresentationV2&&(c.PlanVersion!=2||!explicitSourcePins||c.VisualEvidenceSha256 is null))throw new InvalidDataException("dynamic_presentation_explicit_v2_required");
        if(fixedWorldV2&&(c.PlanVersion!=2||c.FixedPopulation?.Initialization is null||c.VisualEvidenceSha256 is null))
            throw new InvalidDataException("fixed_world_v2_explicit_inputs_required");
        var limits=SourceWorldPopulationLimits.Resolve(c.PopulationLimits,singleMap is not null);
        var bindings=singleMap?.Bindings??SourceRuntimeMapBindingLoader.Load(c.LaunchSchemaVersion,c.RuntimeMapBinding);
        var binding=bindings.ActiveSourceDisplayBinding;
        if(!explicitSourcePins&&bindings.UsesExplicitAffineConfiguration)throw new InvalidDataException("source_world_explicit_projection_opt_in_required");
        // Original GS files remain the authoritative generic source. Optional portable shards
        // add explicit NEW runtime policies; absent reference preserves the existing launch contract.
        var population=c.PopulationCatalog is null?null:SourcePopulationCatalog.Load(c.PopulationCatalog);
        if(population is not null && population.RuntimeBindingConfigurationSha256!=bindings.ConfigurationSha256)
            throw new InvalidDataException("source_population_runtime_binding_configuration_changed");
        foreach(var configuredBinding in bindings.Bindings)
            population?.RequireMap(configuredBinding.SourceGsMapId).RequireBinding(configuredBinding);
        byte[] pakBytes=Read(mapsPath,128*1024*1024);RequireHash(pakBytes,c.MapsPackageSha256);
        byte[] navBytes=Read(navigationPath,16*1024*1024);RequireHash(navBytes,c.NavigationSha256);
        var pak=new Recovered_KapkArchive(pakBytes);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        string[] required=["\\maps\\map_list.ini","\\settings\\npcs.txt","\\settings\\npc\\npc_replace_name_old.txt","\\settings\\npc\\npc_replace_name_new.txt"];
        if(!c.LooseFiles.Select(x=>x.VirtualPath).Order(StringComparer.Ordinal).SequenceEqual(required.Order(StringComparer.Ordinal)))throw new InvalidDataException("source_world_loose_manifest");
        var loose=new List<Recovered_LooseMemoryFile>();
        foreach(var item in c.LooseFiles)
        {
            if(!Path.IsPathFullyQualified(item.Path))throw new InvalidDataException("source_world_loose_path");
            byte[] bytes=Read(item.Path,16*1024*1024);
            if(item.Gzip){using var input=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);using var output=new MemoryStream();byte[] block=new byte[8192];int count;while((count=input.Read(block))>0){if(output.Length+count>16*1024*1024)throw new InvalidDataException("source_world_decompressed_budget");output.Write(block,0,count);}bytes=output.ToArray();}
            RequireHash(bytes,item.Sha256);loose.Add(new(gbk.GetBytes(item.VirtualPath),bytes,"verified-source-file/"+item.Sha256));
        }
        var declaredOverlays=AddMapSourceOverlays(c.MapSourceOverlays,explicitSourcePins,loose);
        var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"verified-source/maps_s.pak",pak)],loose);
        var catalog=c.ReaderCompatibilityMode is null?New_GsSpawnCatalogReader.Read(source,binding.SourceGsMapId,c.SourceRevisionSha1):
            New_GsSpawnCatalogReader.ReadWithMissingNpcSortsZero(source,binding.SourceGsMapId,c.SourceRevisionSha1);
        var configuredPopulation=population?.RequireMap(binding.SourceGsMapId);
        configuredPopulation?.RequireOriginalCatalog(catalog);
        var consumedOverlays=new HashSet<string>(StringComparer.Ordinal);
        var files=catalog.Sources.Select(s=>{
            if(!source.TryRead(gbk.GetBytes(s.VirtualPath),out var read))throw new InvalidDataException("source_world_input_disappeared");
            if(read!.Origin.Kind==Recovered_FileOriginKind.LooseMemory&&declaredOverlays.ContainsKey(read.Origin.SourceId))
                consumedOverlays.Add(read.Origin.SourceId);
            return SourceSpawnFileDigest.Capture(s.VirtualPath,read.Bytes,s.ContentSha256);
        }).Append(SourceSpawnFileDigest.Capture("data/maps_s.pak",pakBytes,c.MapsPackageSha256)).ToArray();
        if(consumedOverlays.Count!=declaredOverlays.Count)
            throw new InvalidDataException("source_map_overlay_not_consumed:"+string.Join("|",declaredOverlays.Where(p=>!consumedOverlays.Contains(p.Key)).Select(p=>p.Value).Order(StringComparer.Ordinal)));
        var map=new SourceSpawnMapIdentity(c.SourceRevisionSha1,binding.SourceGsMapId,catalog.MapStem,files,catalog.ReadCompatibilityProfile);
        binding.RequireSourceInventory(map);
        if(map.IdentitySha256!=c.SourceInventorySha256)throw new InvalidDataException("source_world_inventory_pin");
        if(!Path.IsPathFullyQualified(c.VisualCatalogPath)||!Path.IsPathFullyQualified(c.VisualEvidencePath))throw new InvalidDataException("source_world_visual_path");
        var visualConfig=Read(c.VisualCatalogPath,SourceVisualCatalog.MaximumJsonBytes);
        var visualEvidence=Read(c.VisualEvidencePath,SourceVisualCatalog.MaximumJsonBytes);
        var visuals=dynamicPresentationV2?SourceVisualCatalog.LoadForDynamicPresentation(visualConfig,visualEvidence,c.VisualEvidenceSha256!):fixedWorldV2?SourceVisualCatalog.LoadForFixedWorldV2(visualConfig,visualEvidence,c.VisualEvidenceSha256!):c.VisualEvidenceSha256 is null?SourceVisualCatalog.Load(visualConfig,visualEvidence):
            SourceVisualCatalog.Load(visualConfig,visualEvidence,c.VisualEvidenceSha256);
        var nav=singleMap?.Domain.Navigation??MetricNavigation.LoadSnapshot(navBytes,navigationPath.EndsWith(".gz",StringComparison.OrdinalIgnoreCase),binding.MobileMap);
        var display=new SourceWorldDisplayAdmission(binding.RequireDisplayProjection(),c.NavigationSha256,p=>nav.Contains(new(p.X,p.Z)));
        if(c.FixedPopulation?.MembershipProfile is not null&&c.PlanVersion!=2)
            throw new InvalidDataException("fixed_membership_requires_plan_v2");
        if(c.PlanVersion is not (null or 1 or 2)||c.PlanVersion==2&&c.FixedPopulation is null)
            throw new InvalidDataException("source_world_explicit_v2_fixed_configuration_required");
        var exclusions=c.JoinExclusions is null?null:SourceJoinExclusionPolicy.Compile(c.JoinExclusions,catalog,map);
        var options=limits.Options;
        var placement=new SourceAnchorCyclePreviewV1(map.IdentitySha256,limits.Options.MaximumDynamicAttempts,limits.NonDefaultIdentitySha256);
        var plan=c.PlanVersion==2?SourceWorldPlanner.CompileDynamicPartV2(catalog,map,visuals,options,placement,display,configuredPopulation?.RuntimePolicy,exclusions,c.ReaderCompatibilityMode):
            SourceWorldPlanner.Compile(catalog,map,visuals,options,placement,display,configuredPopulation?.RuntimePolicy);
        if(fixedWorldV2&&visuals.Bindings.Count==0&&(plan.Sorts.Count!=0||plan.Templates.Count!=0||plan.Attempts.Count!=0))
            throw new InvalidDataException("fixed_world_v2_empty_catalog_with_dynamic_source");
        int sourceFixedCount=checked(catalog.Regions.Sum(r=>r.FixedNpcs.Count));
        SourceFixedPopulationPlan? fixedPopulation=null;
        if(c.FixedPopulation is {} fixedConfig)
        {
            if(!Path.IsPathFullyQualified(fixedConfig.VisualCatalogPath)||!Path.IsPathFullyQualified(fixedConfig.VisualEvidencePath))
                throw new InvalidDataException("fixed_population_absolute_visual_paths");
            // Independent catalog: never add fixed mappings to the old dynamic wire catalog,
            // whose exact template-count closure remains unchanged for old receivers.
            var fixedVisuals=SourceVisualCatalog.LoadForFixedPopulation(Read(fixedConfig.VisualCatalogPath,SourceVisualCatalog.MaximumJsonBytes),
                Read(fixedConfig.VisualEvidencePath,SourceVisualCatalog.MaximumJsonBytes),fixedConfig.VisualEvidenceSha256);
            if(fixedVisuals.Bindings.Any(b=>b.Client.PresentationKind!=SourceVisualPresentationKind.FixedIdleOnly))
                throw new InvalidDataException("fixed_population_catalog_capability");
            fixedPopulation=preparationOnly?
                SourceFixedPopulationPlan.CompileForContractPreparation(fixedConfig,catalog,map,fixedVisuals,source,
                    binding.RequireDisplayProjection(),c.NavigationSha256,p=>nav.Contains(new(p.X,p.Z)),c.PlanVersion==2?sourceFixedCount:plan.Budget.FixedRecordCapacity,c.ReaderCompatibilityMode):
                SourceFixedPopulationPlan.Compile(fixedConfig,catalog,map,fixedVisuals,source,
                    binding.RequireDisplayProjection(),c.NavigationSha256,p=>nav.Contains(new(p.X,p.Z)),c.PlanVersion==2?sourceFixedCount:plan.Budget.FixedRecordCapacity,c.ReaderCompatibilityMode);
        }
        var planV2=c.PlanVersion==2?new SourceWorldPlanV2(plan,fixedPopulation!,sourceFixedCount,exclusions):null;
        string expectedIdentity=planV2?.IdentitySha256??plan.IdentitySha256;
        if(!preparationOnly&&expectedIdentity!=c.ExpectedPlanSha256)throw new InvalidDataException("source_world_plan_pin:expected="+c.ExpectedPlanSha256+":actual="+expectedIdentity);
        return new(Path.GetFullPath(configPath),Path.GetFullPath(mapsPath),Path.GetFullPath(navigationPath),plan,bindings,population,fixedPopulation,planV2,visuals,fixedWorldV2,explicitSourcePins,c,Convert.ToHexString(SHA256.HashData(configBytes)).ToLowerInvariant());
    }
    internal static SourceWorldStartup PrepareSingleMap(SourceSingleMapPopulationPreparation inputs)
    {
        var value=LoadCore(inputs.ConfigurationPath,inputs.MapsPath,inputs.NavigationPath,true,inputs);
        value.singleMapSnapshot=true;return value;
    }
    public void ExportPublicContract(string path)
    {
        if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("source_world_absolute_contract_required");
        byte[] bytes=WireJson.Encode(PublicContract);
        if(File.Exists(path))
        {if(!ReadBounded(path,SourceWorldWire.MaximumFramePayloadBytes).AsSpan().SequenceEqual(bytes))throw new InvalidDataException("source_world_contract_output_exists");}
        else
        {using var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);output.Write(bytes);output.Flush(true);}
        if(FixedPublicContract is not null)ExportFixedPublicContract(path+".fixed.json");
    }
    internal static void RequireUnique(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var property in value.EnumerateObject()){if(!names.Add(property.Name))throw new InvalidDataException("source_world_duplicate_property");RequireUnique(property.Value);}}
        else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())RequireUnique(item);
    }
    internal static byte[] ReadBounded(string path,int limit)
    {
        using var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        long length=input.Length;if(length<1||length>limit)throw new InvalidDataException("source_world_file_budget:"+path);
        byte[] bytes=new byte[checked((int)length)];input.ReadExactly(bytes);
        if(input.ReadByte()!=-1||input.Length!=length)throw new InvalidDataException("source_world_file_changed");return bytes;
    }
    private static void RequireHash(byte[] bytes,string expected)
    {if(expected is not{Length:64}||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=expected)throw new InvalidDataException("source_world_file_sha256");}
}

