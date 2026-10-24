using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

// Distinct document kind: never a runtime launch configuration.
public sealed record SourceWorldPreparationEnvelope(int Version,string Kind,SourceWorldLaunchConfiguration Inputs);
internal sealed record SourceWorldPreparedContracts(SourceWorldLaunchConfiguration Launch,SourceWorldPublicContract Dynamic,
    SourceFixedPublicContract? Fixed,string InputEnvelopeSha256,string BindingIdentitySha256,
    SourceFixedShopPreviewPublicContract? ShopPreview=null,SourceFixedOriginPreparation? FixedOrigins=null,SourceJoinExclusionPolicy? JoinExclusions=null,SourceFixedTextPreviewPublicContract? TextPreview=null);

public sealed record SourceFixedOriginPreparation(string Kind,SourceFixedIdentity Identity,
    SourceFixedOriginPreparationRow[] Records,string[] MissingRegions);
public sealed record SourceFixedOriginPreparationRow(string RegionPath,int RecordIndex,string SourceTemplateKey,
    string? OriginIdentitySha256,string? TypedPlanIdentitySha256,string? RegionSha256,int? RecordOffset,
    string? RecordSha256,string? DisplayName,string? ScriptRawHex,bool PreallocationReady,string Blocker);

public sealed partial class SourceWorldStartup
{
    // No public API exposes the unpinned Startup. Only export data leaves the private validation/planning core.
    internal static SourceWorldPreparedContracts PrepareContractsOnly(string envelope,string maps,string navigation,bool exportFixedOrigins=false)
    {
        var prepared=LoadCore(envelope,maps,navigation,true);
        var launch=prepared.resolvedConfiguration with {ExpectedPlanSha256=prepared.Identity.PlanSha256,
            FixedPopulation=prepared.resolvedConfiguration.FixedPopulation is {} fixedInput?
                fixedInput with {ExpectedPlanSha256=prepared.FixedPopulation!.IdentitySha256}:null};
        SourceFixedOriginPreparation? origins=null;
        if(exportFixedOrigins)
        {
            if(prepared.FixedPopulation is not {} population||prepared.FixedPublicContract is not {} fixedContract)
                throw new InvalidDataException("source_preparation_fixed_origins_require_fixed_population");
            // Export only source DTOs, never unchecked Startup, native roots or a usable runtime plan.
            origins=new("NEW-fixed-source-origin-preparation-v1",fixedContract.Identity,
                population.Entries.Select(e=>new SourceFixedOriginPreparationRow(e.RegionPath,e.RecordIndex,e.SourceTemplateKey,
                    e.Plan?.OriginIdentitySha256,e.Plan?.IdentitySha256,e.Plan?.Region.Sha256,e.Plan?.RecordOffset,
                    e.Plan?.RecordSha256,e.Plan?.DisplayName,e.Plan?.ScriptRawHex,e.ReadyForAllocation,e.Blocker)).ToArray(),
                population.MissingRegions.ToArray());
        }
        return new(launch,prepared.PublicContract,prepared.FixedPublicContract,prepared.configurationInputSha256,
            prepared.RuntimeMapBindings.IdentitySha256,prepared.ShopPreview?.PublicContract,origins,prepared.PlanV2?.JoinExclusions,prepared.TextPreview?.PublicContract);
    }
}

/// <summary>Read-only source validation and logical planner; output files only. No listener/save/native-root creation.</summary>
public static class SourceWorldContractPreparation
{
    public const string Kind="NEW-source-world-contract-preparation-v1";
    public static void PrepareBundle(string envelope,string maps,string navigation,string outputDirectory,bool exportFixedOrigins=false)
    {
        if(!Path.IsPathFullyQualified(outputDirectory))throw new InvalidDataException("source_preparation_absolute_output");
        string target=Path.GetFullPath(outputDirectory),parent=Path.GetDirectoryName(target)??throw new InvalidDataException("source_preparation_parent");
        if(!Directory.Exists(parent)||Directory.Exists(target)||File.Exists(target))throw new InvalidDataException("source_preparation_output_exists_or_parent_missing");
        var prepared=SourceWorldStartup.PrepareContractsOnly(envelope,maps,navigation,exportFixedOrigins);
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
        var files=new Dictionary<string,byte[]>(StringComparer.Ordinal)
        {
            ["launch.json"]=JsonSerializer.SerializeToUtf8Bytes(prepared.Launch,json),
            ["public-contract.json"]=WireJson.Encode(prepared.Dynamic)
        };
        if(files["launch.json"].Length>65536||files["public-contract.json"].Length>SourceWorldWire.MaximumFramePayloadBytes)throw new InvalidDataException("source_preparation_launch_or_contract_budget");
        if(prepared.Fixed is not null)files.Add("public-contract.json.fixed.json",SourceFixedWire.Encode(prepared.Fixed));
        if(prepared.FixedOrigins is not null)
        {
            byte[] origins=JsonSerializer.SerializeToUtf8Bytes(prepared.FixedOrigins,json);
            files.Add("fixed-source-origins.json",origins);
            files.Add("fixed-source-origins-receipt.json",JsonSerializer.SerializeToUtf8Bytes(new {
                kind="NEW-fixed-source-origin-preparation-v1",identity=prepared.FixedOrigins.Identity,
                file="fixed-source-origins.json",sha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(origins)).ToLowerInvariant(),
                records=prepared.FixedOrigins.Records.Length,preallocationReady=prepared.FixedOrigins.Records.Count(r=>r.PreallocationReady),
                unresolvedOrigins=prepared.FixedOrigins.Records.Count(r=>r.OriginIdentitySha256 is null),
                missingRegions=prepared.FixedOrigins.MissingRegions.Length,
                gameRun=false,nativeRootsAllocated=false,liveCapabilitiesGranted=false},json));
        }
        if(prepared.ShopPreview is not null)
        {
            byte[] preview=SourceFixedShopPreviewWire.Encode(prepared.ShopPreview);
            files.Add("public-contract.json.shop-preview.json",preview);
            files.Add("shop-preview-preparation-receipt.json",JsonSerializer.SerializeToUtf8Bytes(new {
                kind="NEW-fixed-source-shop-preview-preparation-v1",identity=prepared.ShopPreview.Identity,
                publicContractFile="public-contract.json.shop-preview.json",
                publicContractSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(preview)).ToLowerInvariant(),
                sourceCapabilities=prepared.ShopPreview.Capabilities.Length,
                canTransact=false,liveTargetsResolved=false,hostHandshakeRun=false,gameRun=false},json));
        }
        if(prepared.TextPreview is not null)
            files.Add("public-contract.json.text-preview.json",SourceFixedTextPreviewWire.Encode(prepared.TextPreview));
        if(prepared.JoinExclusions is {} exclusions)
            files.Add("join-exclusions-receipt.json",JsonSerializer.SerializeToUtf8Bytes(new {
                kind=SourceJoinExclusionPolicy.Profile,policyIdentitySha256=exclusions.IdentitySha256,
                exclusions.SourceGsMapId,exclusions.SourceInventorySha256,exclusions.IniSourceSha256,exclusions.DatSourceSha256,
                exclusions.ExcludedIni,exclusions.ExcludedDat,dynamicIdentity=prepared.Dynamic.Identity,
                originalGsEquivalent=false,gameRun=false,nativeRootsAllocated=false,listenerOpened=false},json));
        files.Add("preparation-receipt.json",JsonSerializer.SerializeToUtf8Bytes(new {
            kind=Kind,generatorModuleVersionId=typeof(SourceWorldContractPreparation).Assembly.ManifestModule.ModuleVersionId,
            inputEnvelopeSha256=prepared.InputEnvelopeSha256,sourceInventorySha256=prepared.Launch.SourceInventorySha256,
            mapsPackageSha256=prepared.Launch.MapsPackageSha256,navigationSha256=prepared.Launch.NavigationSha256,
            runtimeBindingIdentitySha256=prepared.BindingIdentitySha256,dynamicIdentity=prepared.Dynamic.Identity,
            fixedIdentity=prepared.Fixed?.Identity,gameRun=false,nativeRootsAllocated=false,listenerOpened=false,
            requiresNormalStartupRevalidation=true},json));
        if(files.Values.Any(b=>b.Length>1024*1024))throw new InvalidDataException("source_preparation_output_budget");
        string stage=Path.Combine(parent,".source-contract-"+Guid.NewGuid().ToString("N"));
        if(Directory.Exists(stage)||File.Exists(stage))throw new IOException("source_preparation_stage_collision");
        Directory.CreateDirectory(stage);
        try
        {
            foreach(var entry in files)
            {
                using var stream=new FileStream(Path.Combine(stage,entry.Key),FileMode.CreateNew,FileAccess.Write,FileShare.None);
                stream.Write(entry.Value);stream.Flush(true);
            }
            // Same parent/filesystem; an existing target fails rather than being replaced.
            Directory.Move(stage,target);
        }
        catch(Exception original)
        {
            var failures=new List<Exception>{original};
            foreach(string name in files.Keys)
                try{string path=Path.Combine(stage,name);if(File.Exists(path))File.Delete(path);}catch(Exception cleanup){failures.Add(cleanup);}
            try{if(Directory.Exists(stage))Directory.Delete(stage,false);}catch(Exception cleanup){failures.Add(cleanup);}
            if(failures.Count>1)throw new AggregateException("source_preparation_output_cleanup",failures);
            throw;
        }
    }
}
