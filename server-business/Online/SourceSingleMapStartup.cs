using Jianxia2.Shared.ConfiguredWorld;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;
using Jianxia2.GS;
using Jianxia2.MobileMetric;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.SourceMapDefinitions;

namespace Jianxia2.BusinessHost;

// Preparation is immutable input validation, not Host initialization or client admission.
public sealed class SourceSingleMapPreparation
{
    public SourceSingleMapDisplayPlan Plan { get; }
    internal readonly byte[] Package, MapList, Worldset, Wor, Stem, NavigationBytes;
    internal readonly MetricNavigation Navigation;
    internal readonly string WorSha256, SourceStem;
    internal SourceSingleMapPreparation(SourceSingleMapDisplayPlan plan, byte[] package, byte[] mapList,
        byte[] worldset, byte[] wor, byte[] stem, string worSha, string sourceStem, MetricNavigation navigation, byte[] navigationBytes)
    { Plan=plan; Package=package; MapList=mapList; Worldset=worldset; Wor=wor; Stem=stem;
      WorSha256=worSha; SourceStem=sourceStem; Navigation=navigation; NavigationBytes=navigationBytes; }
}

/// <summary>Inputs for the actual BusinessServer deferred startup. No Start, listener, save or roots here.</summary>
public sealed class SourceSingleMapStartup
{
    public const string HostStage="NEW-single-map-host-initialize-only-v1";
    public SourceSingleMapDisplayPlan Plan => Prepared.Plan;
    internal SourceSingleMapPreparation Prepared { get; }
    public SourceSingleMapPopulationPreparation? Population {get;}
    private SourceSingleMapStartup(SourceSingleMapPreparation prepared,SourceSingleMapPopulationPreparation? population=null) { Prepared=prepared; Population=population; }
    /// <summary>Explicit portable witness input, with no default launch or map activation.</summary>
    public static SourceSingleMapPreparation PrepareConfiguredMapPortable(ReadOnlyMemory<byte> catalog, string sourceKey,
        SourceMapDefinitionPlan definitions, ReadOnlyMemory<byte> manifest, string expectedManifestSha256,
        string resourceRoot, ReadOnlyMemory<byte> mapsPackage)
    {
        var selected=SourceMapConfigurationSelection.Select(catalog,sourceKey);
        var witnesses=SourceMapPortableWitnesses.Load(selected,manifest,expectedManifestSha256,resourceRoot);
        return PrepareConfiguredMap(catalog,sourceKey,definitions,witnesses,mapsPackage);
    }
    /// <summary>Generic catalog-selected preparation. Explicit byte witnesses remain mandatory;
    /// unknown source associations cannot enter the existing preparation pipeline.</summary>
    public static SourceSingleMapPreparation PrepareConfiguredMap(ReadOnlyMemory<byte> catalog, string sourceKey,
        SourceMapDefinitionPlan definitions, IReadOnlyDictionary<string,ReadOnlyMemory<byte>> witnesses,
        ReadOnlyMemory<byte> mapsPackage)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        var selected=SourceMapConfigurationSelection.Select(catalog,sourceKey);
        var source=definitions.Find(selected.SourceGsMapId)??throw new InvalidDataException("map_configuration_source_missing");
        if(definitions.IdentitySha256!=selected.DefinitionPlanIdentitySha256||
            source.IdentitySha256!=selected.SourceDefinitionIdentitySha256||source.SourceRevisionSha1!=SourceMapConfigurationSelection.SourceRevision)
            throw new InvalidDataException("map_configuration_definition_identity");
        var bytes=selected.ResolveSnapshots(witnesses,SourceSingleMapDisplayProfile.MaximumConfigurationBytes,
            SourceSingleMapDisplayProfile.MaximumNavigationBytes);
        var prepared=Prepare(bytes.Configuration,selected.ConfigurationSha256,definitions,bytes.Navigation,mapsPackage);
        // DomainPlanSha256 in the resource catalog is historical metadata; the returned
        // plan is derived from these actual owned snapshots, not accepted by a preset ID.
        if(prepared.Plan.Definition.SourceGsMapId!=selected.SourceGsMapId)
            throw new InvalidDataException("map_configuration_domain_identity");
        return prepared;
    }
    public static SourceSingleMapPreparation Prepare(ReadOnlyMemory<byte> configuration, string configurationSha256,
        SourceMapDefinitionPlan definitions, ReadOnlyMemory<byte> navigation, ReadOnlyMemory<byte> mapsPackage)
    {
        if(mapsPackage.Length is <32 or >128*1024*1024)throw new InvalidDataException("single_map_package_budget");
        if(navigation.Length is <1 or >SourceSingleMapDisplayProfile.MaximumNavigationBytes)throw new InvalidDataException("single_map_navigation_budget");
        byte[] navigationSnapshot=navigation.ToArray();
        var plan=SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(configuration,configurationSha256,definitions,navigationSnapshot);
        // The same owned navigation snapshot is decoded once for the Host, never reopened from a path.
        var decodedNavigation=NewConfiguredJsonInput.Snapshot(Jianxia2.Shared.NavigationMesh.DecodePayload(navigationSnapshot,true));
        var nav=MetricNavigation.LoadSnapshot(decodedNavigation,false,plan.Definition);
        byte[] package=mapsPackage.ToArray();
        var definition=definitions.Find(plan.Definition.SourceGsMapId)!;
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        byte[] stem=gbk.GetBytes(definition.SourceStem);
        var archive=new Recovered_KapkArchive(package);
        byte[] Read(byte[] path)
        {
            if(!archive.TryFind(path,out var entry)||entry.DecodedSize is <1 or >65536)throw new InvalidDataException("single_map_metadata_budget");
            return archive.Extract(entry);
        }
        byte[] mapList=Read("\\maps\\map_list.ini"u8.ToArray());
        byte[] wor=Read(gbk.GetBytes("\\maps\\"+definition.SourceStem+".wor"));
        // Bind the actual held package member to TransferWorldCatalog. The definition
        // observed witness is provenance metadata, not a preset accepted-resource hash.
        string worSha=Sha(wor);
        // Explicit NEW one-world deployment, not original server-selection recovery.
        byte[] worldset=Encoding.ASCII.GetBytes($"[WorldList]\nWorld_{plan.Definition.SourceGsMapId}=1\n");
        using var catalog=TransferWorldCatalog.LoadSingleMapSnapshot(package,plan.Definition.SourceGsMapId,definition.SourceStem,worSha);
        return new(plan,package,mapList,worldset,wor,stem,worSha,definition.SourceStem,nav,navigationSnapshot);
    }
    public static SourceSingleMapStartup Load(SourceSingleMapPreparation preparation, SourceSingleMapPlanIdentity expectedIdentity)
    {
        ArgumentNullException.ThrowIfNull(preparation); ArgumentNullException.ThrowIfNull(expectedIdentity);
        if(preparation.Plan.Identity!=expectedIdentity)throw new InvalidDataException("single_map_load_identity");
        return new(preparation);
    }
    public static SourceSingleMapStartup Load(SourceSingleMapPreparation preparation,SourceSingleMapPlanIdentity expectedIdentity,
        SourceSingleMapPopulationPreparation population,SourceSingleMapPopulationIdentity expectedPopulation)
    {
        _=Load(preparation,expectedIdentity);ArgumentNullException.ThrowIfNull(population);
        if(!ReferenceEquals(population.Domain,preparation)||population.Identity!=expectedPopulation)
            throw new InvalidDataException("single_map_population_load_identity");
        return new(preparation,population);
    }
    internal TransferWorldCatalog LoadWorlds()=>TransferWorldCatalog.LoadSingleMapSnapshot(Prepared.Package,
        Plan.Definition.SourceGsMapId,Prepared.SourceStem,Prepared.WorSha256);
    private static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
