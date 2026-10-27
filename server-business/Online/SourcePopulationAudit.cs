using Jianxia2.Shared.ConfiguredWorld;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessScripts;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;

namespace Jianxia2.BusinessHost;

public sealed record SourcePopulationAuditOverlay([property:JsonRequired]int SourceGsMapId,[property:JsonRequired]SourceWorldLooseInput[] Files);
public sealed record SourcePopulationAuditInput([property:JsonRequired]int Version,[property:JsonRequired]string Kind,
    [property:JsonRequired]string SourceRevisionSha1,[property:JsonRequired]string MapsPath,[property:JsonRequired]string MapsPackageSha256,
    [property:JsonRequired]SourceWorldLooseInput[] LooseFiles,[property:JsonRequired]SourcePopulationCatalogReference PopulationCatalog,
    [property:JsonRequired]SourcePopulationAuditOverlay[] MapOverlays);

public sealed partial class SourceWorldStartup
{
    internal static (byte[] Bytes,int Failures) AuditPopulationSources(string inputPath)
    {
        if(!Path.IsPathFullyQualified(inputPath))throw new InvalidDataException("population_audit_absolute_input");
        byte[] input=ReadBounded(inputPath,65536);
        byte[] jsonInput=NewConfiguredJsonInput.Snapshot(input);
        using(var doc=JsonDocument.Parse(jsonInput,new JsonDocumentOptions{MaxDepth=12}))RequireUnique(doc.RootElement);
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=12,WriteIndented=true};
        var c=JsonSerializer.Deserialize<SourcePopulationAuditInput> (jsonInput,json)??throw new InvalidDataException("population_audit_input");
        if(c.Version!=1||c.Kind!=SourcePopulationAudit.Kind||c.SourceRevisionSha1!=New_GsSpawnCatalogReader.EvidenceRevision||
            !Path.IsPathFullyQualified(c.MapsPath)||
            c.LooseFiles is null||c.LooseFiles.Length!=4||c.LooseFiles.Any(x=>x is null)||c.PopulationCatalog is null||
            c.MapOverlays is null||c.MapOverlays.Length>10000||c.MapOverlays.Any(x=>x is null||x.Files is null)||
            c.MapOverlays.Select(x=>x.SourceGsMapId).Distinct().Count()!=c.MapOverlays.Length)throw new InvalidDataException("population_audit_shape");
        string[] required=["\\maps\\map_list.ini","\\settings\\npcs.txt","\\settings\\npc\\npc_replace_name_old.txt","\\settings\\npc\\npc_replace_name_new.txt"];
        if(!c.LooseFiles.Select(x=>x.VirtualPath).Order(StringComparer.Ordinal).SequenceEqual(required.Order(StringComparer.Ordinal)))throw new InvalidDataException("population_audit_base_files");
        var population=SourcePopulationCatalog.Load(c.PopulationCatalog);
        if(c.MapOverlays.Any(x=>!population.SourceMapIds.Contains(x.SourceGsMapId)))throw new InvalidDataException("population_audit_unknown_overlay_map");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        byte[] pakBytes=ReadBounded(c.MapsPath,128*1024*1024);string actualPackageSha256=Convert.ToHexString(SHA256.HashData(pakBytes)).ToLowerInvariant();var pak=new Recovered_KapkArchive(pakBytes);
        var baseFiles=new List<Recovered_LooseMemoryFile>();var baseSourceEvidence=new List<object>();
        foreach(var file in c.LooseFiles)
        {
            if(!Path.IsPathFullyQualified(file.Path))throw new InvalidDataException("population_audit_absolute_source");
            byte[] bytes=ReadBounded(file.Path,16*1024*1024);
            if(file.Gzip){using var stream=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);using var output=new MemoryStream();byte[] block=new byte[8192];int n;while((n=stream.Read(block))>0){if(output.Length+n>16*1024*1024)throw new InvalidDataException("population_audit_inflated_budget");output.Write(block,0,n);}bytes=output.ToArray();}
            string actualSourceSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            baseFiles.Add(new(gbk.GetBytes(file.VirtualPath),bytes,"observed-source-file/"+actualSourceSha256));
            baseSourceEvidence.Add(new{file.VirtualPath,sha256=actualSourceSha256,declaredSha256=file.Sha256});
        }
        var rows=new List<object>();int failures=0;
        foreach(int mapId in population.SourceMapIds)
        {
            var configured=population.RequireMap(mapId);var loose=new List<Recovered_LooseMemoryFile>(baseFiles);
            var inputs=c.MapOverlays.SingleOrDefault(x=>x.SourceGsMapId==mapId)?.Files;
            var overlays=AddMapSourceOverlays(inputs is {Length:0}?null:inputs,true,loose);
            var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"observed-source/maps_s.pak",pak)],loose);
            // Input evidence is read from the same immutable VFS as the real reader, never inferred from the configured pin.
            var evidence=configured.Source.GetProperty("sources").EnumerateObject().Where(x=>x.Value.ValueKind!=JsonValueKind.Null).Select(x=>{
                string path=x.Value.GetProperty("path").GetString()!;bool found=source.TryRead(gbk.GetBytes(path),out var read);
                return new {kind=x.Name,path,configuredSha256=x.Value.GetProperty("sha256").GetString(),actualSha256=found?Convert.ToHexString(SHA256.HashData(read!.Bytes)).ToLowerInvariant():null,actualBytes=found?(int?)read!.Bytes.Length:null};
            }).ToArray();
            bool matched=false;string? failure=null;int? ini=null,dat=null,fixedCount=null,missingRegions=null;
            try
            {
                var original=New_GsSpawnCatalogReader.Read(source,mapId,c.SourceRevisionSha1);
                var consumed=new HashSet<string>(StringComparer.Ordinal);
                foreach(var s in original.Sources)if(source.TryRead(gbk.GetBytes(s.VirtualPath),out var read)&&read!.Origin.Kind==Recovered_FileOriginKind.LooseMemory&&overlays.ContainsKey(read.Origin.SourceId))consumed.Add(read.Origin.SourceId);
                if(consumed.Count!=overlays.Count)throw new InvalidDataException("population_audit_unused_overlay");
                configured.RequireOriginalCatalog(original);matched=true;ini=original.Sorts.Count;dat=original.DynamicRecords.Count;fixedCount=original.Regions.Sum(r=>r.FixedNpcs.Count);missingRegions=original.Regions.Count(r=>r.Source is null);
            }
            catch(New_GsCatalogException e){failure=e.Message;}
            catch(InvalidDataException e) when(e.Message.StartsWith("source_population_",StringComparison.Ordinal)){failure=e.Message;}
            if(!matched)failures++;
            rows.Add(new {mapId,configured.SourceStem,readerMatched=matched,failureCode=failure,actualIniSorts=ini,actualDatRecords=dat,actualFixedRecords=fixedCount,missingOptionalRegions=missingRegions,
                configuredIniSorts=configured.DynamicDeclarations.Count,configuredDatRecords=configured.DynamicRecords.Count,configuredFixedRecords=configured.MaterializedFixedRecords,sourceInputs=evidence,
                overlayConsumptionChecked=matched, runtimeReady=false});
        }
        byte[] result=JsonSerializer.SerializeToUtf8Bytes(new {kind=SourcePopulationAudit.Kind,inputSha256=Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant(),c.SourceRevisionSha1,mapsPackageSha256=actualPackageSha256,digestMeaning="observed_snapshot_not_preset_artifact",declaredMapsPackageSha256=c.MapsPackageSha256,actualMapsPackageSha256=actualPackageSha256,
            populationConfigurationSha256=population.ConfigurationSha256,baseSourcePins=baseSourceEvidence,baseSourceMetadata=c.LooseFiles.Select(x=>new{x.VirtualPath,declaredSha256=x.Sha256}),mapsChecked=rows.Count,readerMatched=rows.Count-failures,readerRejected=failures,maps=rows,
            productionEnabled=false,nativeRootsAllocated=false,listenerOpened=false,gameRun=false},json);
        if(result.Length>16*1024*1024)throw new InvalidDataException("population_audit_report_budget");return(result,failures);
    }
}

/// <summary>Read-only production reader audit; never a startup, admission, or executable plan.</summary>
public static class SourcePopulationAudit
{
    /// <summary>Explicit full configuration import for population authoring/query only.
    /// This never creates a runtime policy, allocates a population, or opens a listener.</summary>
    public static SourceMonsterConfiguration LoadImportedConfiguration(SourceMonsterConfigurationReference input)
        => SourceMonsterConfiguration.Load(input);

    public const string Kind="NEW-source-population-reader-audit-v1";
    /// <returns>The number of maps rejected by the original reader or catalog comparison.</returns>
    public static int Prepare(string inputPath,string outputDirectory)
    {
        if(!Path.IsPathFullyQualified(outputDirectory))throw new InvalidDataException("population_audit_absolute_output");
        string target=Path.GetFullPath(outputDirectory),parent=Path.GetDirectoryName(target)!;
        if(!Directory.Exists(parent)||Directory.Exists(target)||File.Exists(target))throw new InvalidDataException("population_audit_output_exists_or_parent_missing");
        var result=SourceWorldStartup.AuditPopulationSources(inputPath);string stage=Path.Combine(parent,".population-audit-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(stage);
        try{using(var stream=new FileStream(Path.Combine(stage,"source-reader-audit.json"),FileMode.CreateNew,FileAccess.Write,FileShare.None)){stream.Write(result.Bytes);stream.Flush(true);}Directory.Move(stage,target);}
        catch(Exception original){var errors=new List<Exception>{original};try{string p=Path.Combine(stage,"source-reader-audit.json");if(File.Exists(p))File.Delete(p);}catch(Exception e){errors.Add(e);}try{if(Directory.Exists(stage))Directory.Delete(stage,false);}catch(Exception e){errors.Add(e);}if(errors.Count>1)throw new AggregateException("population_audit_cleanup",errors);throw;}
        return result.Failures;
    }
}
