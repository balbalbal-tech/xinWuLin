using Jianxia2.Shared.ConfiguredWorld;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.GS;
using Jianxia2.BusinessScripts;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

public sealed record SourceJoinAuthoringSelection([property: JsonRequired] int Index,[property: JsonRequired] string Reason);
public sealed record SourceJoinAuthoringMap([property: JsonRequired] int SourceGsMapId,[property: JsonRequired] string SourceInventorySha256,
    [property: JsonRequired] SourceWorldLooseInput[] MapSourceOverlays,[property: JsonRequired] SourceJoinAuthoringSelection[] ExcludedIni,
    [property: JsonRequired] SourceJoinAuthoringSelection[] ExcludedDat);
public sealed record SourceJoinAuthoringInput([property: JsonRequired] int Version,[property: JsonRequired] string Kind,
    [property: JsonRequired] string SourceRevisionSha1,[property: JsonRequired] string MapsPath,[property: JsonRequired] string MapsPackageSha256,
    [property: JsonRequired] SourceWorldLooseInput[] LooseFiles,[property: JsonRequired] SourceJoinAuthoringMap[] Maps);

public sealed partial class SourceWorldStartup
{
    // Only serialized configuration/evidence leaves this source-only preparation path. No unchecked Startup or plan escapes.
    internal static Dictionary<string,byte[]> PrepareJoinExclusionsOnly(string inputPath)
    {
        if(!Path.IsPathFullyQualified(inputPath))throw new InvalidDataException("join_authoring_absolute_input");
        byte[] inputBytes=ReadBounded(inputPath,65536);
        byte[] jsonInput=NewConfiguredJsonInput.Snapshot(inputBytes);
        using(var doc=JsonDocument.Parse(jsonInput,new JsonDocumentOptions{MaxDepth=12}))RequireUnique(doc.RootElement);
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=12,WriteIndented=true};
        var c=JsonSerializer.Deserialize<SourceJoinAuthoringInput> (jsonInput,json)??throw new InvalidDataException("join_authoring_input");
        if(c.Version!=1||c.Kind!=SourceJoinExclusionPreparation.Kind||c.SourceRevisionSha1!=New_GsSpawnCatalogReader.EvidenceRevision||
            !Path.IsPathFullyQualified(c.MapsPath)||
            c.LooseFiles is null||c.LooseFiles.Length!=4||c.LooseFiles.Any(x=>x is null)||c.Maps is null||c.Maps.Length is <1 or >16||
            c.Maps.Any(x=>x is null)||c.Maps.Select(x=>x.SourceGsMapId).Distinct().Count()!=c.Maps.Length)
            throw new InvalidDataException("join_authoring_shape_or_source");
        string[] required=["\\maps\\map_list.ini","\\settings\\npcs.txt","\\settings\\npc\\npc_replace_name_old.txt","\\settings\\npc\\npc_replace_name_new.txt"];
        if(!c.LooseFiles.Select(x=>x.VirtualPath).Order(StringComparer.Ordinal).SequenceEqual(required.Order(StringComparer.Ordinal)))throw new InvalidDataException("join_authoring_base_files");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        byte[] pakBytes=ReadBounded(c.MapsPath,128*1024*1024);string actualPackageSha256=Convert.ToHexString(SHA256.HashData(pakBytes)).ToLowerInvariant();var pak=new Recovered_KapkArchive(pakBytes);
        var baseFiles=new List<Recovered_LooseMemoryFile>();
        foreach(var file in c.LooseFiles)
        {
            if(!Path.IsPathFullyQualified(file.Path))throw new InvalidDataException("join_authoring_absolute_source");
            byte[] bytes=ReadBounded(file.Path,16*1024*1024);
            if(file.Gzip)
            {using var stream=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);using var output=new MemoryStream();byte[] block=new byte[8192];int n;while((n=stream.Read(block))>0){if(output.Length+n>16*1024*1024)throw new InvalidDataException("join_authoring_inflated_budget");output.Write(block,0,n);}bytes=output.ToArray();}
            baseFiles.Add(new(gbk.GetBytes(file.VirtualPath),bytes,"observed-source-file/"+Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()));
        }
        var outputs=new Dictionary<string,byte[]>(StringComparer.Ordinal);var receipts=new List<object>();
        foreach(var request in c.Maps.OrderBy(x=>x.SourceGsMapId))
        {
            if(request.SourceGsMapId<=0||request.MapSourceOverlays is null||request.ExcludedIni is null||request.ExcludedDat is null||
                (long)request.ExcludedIni.Length+request.ExcludedDat.Length is <1 or >SourceJoinExclusionPolicy.MaximumEntries||
                request.ExcludedIni.Any(x=>x is null)||request.ExcludedDat.Any(x=>x is null))throw new InvalidDataException("join_authoring_map_shape");
            _=SourceWorldPlanningIdentity.Hex(request.SourceInventorySha256);
            var loose=new List<Recovered_LooseMemoryFile>(baseFiles);var overlays=AddMapSourceOverlays(request.MapSourceOverlays.Length==0?null:request.MapSourceOverlays,true,loose);
            var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"observed-source/maps_s.pak",pak)],loose);
            var catalog=New_GsSpawnCatalogReader.Read(source,request.SourceGsMapId,c.SourceRevisionSha1);var consumed=new HashSet<string>(StringComparer.Ordinal);
            var files=catalog.Sources.Select(s=>{
                if(!source.TryRead(gbk.GetBytes(s.VirtualPath),out var read))throw new InvalidDataException("join_authoring_source_disappeared");
                if(read!.Origin.Kind==Recovered_FileOriginKind.LooseMemory&&overlays.ContainsKey(read.Origin.SourceId))consumed.Add(read.Origin.SourceId);
                return SourceSpawnFileDigest.Capture(s.VirtualPath,read.Bytes,s.ContentSha256);
            }).Append(SourceSpawnFileDigest.Capture("data/maps_s.pak",pakBytes,actualPackageSha256)).ToArray();
            if(consumed.Count!=overlays.Count)throw new InvalidDataException("join_authoring_unused_overlay");
            var map=new SourceSpawnMapIdentity(c.SourceRevisionSha1,catalog.MapId,catalog.MapStem,files);
            // This binds the user-selected row indices to the exact observed inventory, not a preset resource artifact.
            if(map.IdentitySha256!=request.SourceInventorySha256)throw new InvalidDataException("join_authoring_inventory_pin");
            string prefix="\\maps\\"+catalog.MapStem;
            var ini=request.ExcludedIni.Select(x=>{var row=catalog.Sorts.SingleOrDefault(s=>s.IniIndex==x.Index)??throw new InvalidDataException("join_authoring_unknown_ini");return new SourceExcludedIniSort(row.IniIndex,row.IniNameLine,row.Name,x.Reason);}).ToArray();
            var dat=request.ExcludedDat.Select(x=>{var row=catalog.DynamicRecords.SingleOrDefault(s=>s.Index==x.Index)??throw new InvalidDataException("join_authoring_unknown_dat");return new SourceExcludedDatRecord(row.Index,row.RecordSha256,x.Reason);}).ToArray();
            var policy=SourceJoinExclusionPolicy.Compile(new(1,SourceJoinExclusionPolicy.Profile,catalog.MapId,map.IdentitySha256,
                catalog.Sources.Single(s=>s.VirtualPath==prefix+".ini").ContentSha256,catalog.Sources.Single(s=>s.VirtualPath==prefix+"Npc_S.dat").ContentSha256,ini,dat),catalog,map);
            // This authoring operation never silently completes a partial selection.
            var keptIni=catalog.Sorts.Where(s=>!policy.ExcludesIni(s.IniIndex)).ToArray();
            if(keptIni.Any(s=>s.NativeJoinedDatIndex is null||s.NativeAnchorNumberOperand is null)||
                catalog.DynamicRecords.Any(r=>!policy.ExcludesDat(r.Index)&&!keptIni.Any(s=>s.NativeJoinedDatIndex==r.Index)))
                throw new InvalidDataException("join_authoring_unresolved_remainder");
            var config=new SourceJoinExclusionConfiguration(1,SourceJoinExclusionPolicy.Profile,catalog.MapId,map.IdentitySha256,policy.IniSourceSha256,policy.DatSourceSha256,policy.ExcludedIni.ToArray(),policy.ExcludedDat.ToArray());
            string name="map-"+catalog.MapId.ToString(System.Globalization.CultureInfo.InvariantCulture)+"-join-exclusions.json";
            byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(config,json);if(bytes.Length>65536)throw new InvalidDataException("join_authoring_configuration_budget");outputs.Add(name,bytes);
            receipts.Add(new {catalog.MapId,catalog.MapStem,sourceInventorySha256=map.IdentitySha256,policyIdentitySha256=policy.IdentitySha256,file=name,sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),
                sourceIni=catalog.Sorts.Count,sourceDat=catalog.DynamicRecords.Count,
                ini=catalog.Sorts.OrderBy(s=>s.IniIndex).Select(s=>new {index=s.IniIndex,s.IniNameLine,s.Name,s.NativeJoinedDatIndex,s.NativeAnchorNumberOperand,
                    excluded=policy.ExcludesIni(s.IniIndex),reason=policy.ExcludedIni.SingleOrDefault(x=>x.IniSortIndex==s.IniIndex)?.Reason??"retained: original reader resolved join and anchor operand"}),
                dat=catalog.DynamicRecords.OrderBy(d=>d.Index).Select(d=>new {index=d.Index,d.DisplayName,d.RecordSha256,excluded=policy.ExcludesDat(d.Index),
                    reason=policy.ExcludedDat.SingleOrDefault(x=>x.DatRecordIndex==d.Index)?.Reason??"retained: referenced by retained original INI sort"}),productionEnabled=false});
        }
        outputs.Add("join-policy-preparation-receipt.json",JsonSerializer.SerializeToUtf8Bytes(new {kind=SourceJoinExclusionPreparation.Kind,inputSha256=Convert.ToHexString(SHA256.HashData(inputBytes)).ToLowerInvariant(),c.SourceRevisionSha1,mapsPackageSha256=actualPackageSha256,digestMeaning="observed_snapshot_not_preset_artifact",declaredMapsPackageSha256=c.MapsPackageSha256,actualMapsPackageSha256=actualPackageSha256,maps=receipts,
            originalGsEquivalent=false,productionEnabled=false,nativeRootsAllocated=false,listenerOpened=false,gameRun=false},json));
        if(outputs.Values.Any(b=>b.Length>1024*1024)||outputs.Values.Sum(b=>(long)b.Length)>4*1024*1024)throw new InvalidDataException("join_authoring_bundle_budget");
        return outputs;
    }
}

/// <summary>Source-only authoring. Produces unreferenced config candidates, never a launch or runtime-ready plan.</summary>
public static class SourceJoinExclusionPreparation
{
    public const string Kind="NEW-source-join-exclusion-preparation-v1";
    public static void Prepare(string inputPath,string outputDirectory)
    {
        if(!Path.IsPathFullyQualified(outputDirectory))throw new InvalidDataException("join_authoring_absolute_output");
        string target=Path.GetFullPath(outputDirectory),parent=Path.GetDirectoryName(target)??throw new InvalidDataException("join_authoring_parent");
        if(!Directory.Exists(parent)||Directory.Exists(target)||File.Exists(target))throw new InvalidDataException("join_authoring_output_exists_or_parent_missing");
        var files=SourceWorldStartup.PrepareJoinExclusionsOnly(inputPath);
        string stage=Path.Combine(parent,".join-policy-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(stage);
        try
        {
            foreach(var file in files){using var output=new FileStream(Path.Combine(stage,file.Key),FileMode.CreateNew,FileAccess.Write,FileShare.None);output.Write(file.Value);output.Flush(true);}
            Directory.Move(stage,target);
        }
        catch(Exception original)
        {
            var errors=new List<Exception>{original};foreach(string name in files.Keys)try{string p=Path.Combine(stage,name);if(File.Exists(p))File.Delete(p);}catch(Exception e){errors.Add(e);}
            try{if(Directory.Exists(stage))Directory.Delete(stage,false);}catch(Exception e){errors.Add(e);}
            if(errors.Count>1)throw new AggregateException("join_authoring_cleanup",errors);throw;
        }
    }
}
