using System.Collections.ObjectModel;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.SourceSpawnCatalog;

namespace Jianxia2.BusinessHost;

public enum SourceMonsterConfigurationStatus { Imported, Blocked, Unlinked }
public sealed record SourceMonsterConfigurationReference(string ManifestPath,string ManifestSha256,
    string SupplementPath,string SupplementReceiptPath,string SupplementReceiptSha256);
public sealed record SourceMonsterTemplateConfiguration(string SourceRowId,int PhysicalLine,string RawRowSha256,
    string RawTemplateName,string RawNameGbkHex,uint NativeLookupHash,IReadOnlyList<string> SourceCells);
public readonly record struct SourceMonsterNativePoint(int Index,int FileOffset,int X,int Y);
public sealed record SourceMonsterPlacementConfiguration(string OriginKey,int SourceGsMapId,bool IsFixed,
    SourceMonsterConfigurationStatus Status,string SourceVirtualPath,string SourceSha256,int FileOffset,int RecordIndex,
    string RecordSha256,string DisplayName,string RawTemplateKey,uint RawTemplateHash,New_GsTemplateResolution Resolution,
    IReadOnlyList<string> CandidateTemplateKeys,string? SelectedTemplateKey,string Script,string ScriptRawHex,
    IReadOnlyList<SourceMonsterNativePoint> NativePoints,JsonElement SourceRecord)
{ public bool RuntimeEnabled=>false; }
public sealed record SourceMonsterMapConfiguration(int SourceGsMapId,string SourceMapKey,string SourceStem,
    SourceMonsterConfigurationStatus Status,string? Blocker,IReadOnlyList<SourceMonsterPlacementConfiguration> Placements,
    JsonElement SourceConfiguration)
{ public bool RuntimeEnabled=>false; }

/// <summary>Full source configuration query surface. Never an executable spawn plan or runtime admission.</summary>
public sealed class SourceMonsterConfiguration
{
    public const int MaximumDecodedFileBytes=32*1024*1024;
    private readonly ReadOnlyDictionary<string,SourceMonsterTemplateConfiguration> templates;
    private readonly ReadOnlyDictionary<int,SourceMonsterMapConfiguration> maps;
    public IReadOnlyList<string> TemplateHeaders {get;}
    public string SourceRevisionSha1 {get;}
    public string ManifestSha256 {get;}
    public string SupplementSha256 {get;}
    public IReadOnlyDictionary<string,SourceMonsterTemplateConfiguration> Templates=>templates;
    public IReadOnlyDictionary<int,SourceMonsterMapConfiguration> Maps=>maps;
    public bool RuntimeEnabled=>false;
    private SourceMonsterConfiguration(string revision,string manifestHash,string supplementHash,
        Dictionary<string,SourceMonsterTemplateConfiguration> rows,Dictionary<int,SourceMonsterMapConfiguration> mapRows,string[] headers)
    {TemplateHeaders=Array.AsReadOnly(headers);SourceRevisionSha1=revision;ManifestSha256=manifestHash;SupplementSha256=supplementHash;templates=new(rows);maps=new(mapRows);}
    public SourceMonsterMapConfiguration RequireMap(int sourceGsMapId)=>maps.TryGetValue(sourceGsMapId,out var map)?map:throw Bad("unknown_map");
    public SourceMonsterTemplateConfiguration RequireTemplate(string sourceRowId)=>templates.TryGetValue(sourceRowId,out var row)?row:throw Bad("unknown_template");
    public IReadOnlyList<SourceMonsterPlacementConfiguration> FindDisplayNameCandidates(string name)=>
        Array.AsReadOnly(maps.Values.SelectMany(m=>m.Placements).Where(p=>p.DisplayName==name).OrderBy(p=>p.OriginKey,StringComparer.Ordinal).ToArray());

    public static SourceMonsterConfiguration Load(SourceMonsterConfigurationReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);
        var gbk=NewEncoding();
        byte[] manifestBytes=ReadPinned(reference.ManifestPath,256*1024,reference.ManifestSha256);
        using var manifest=Json(manifestBytes);var root=manifest.RootElement;
        Require(root.GetProperty("schemaVersion").GetInt32()==1,"manifest_schema");
        string revision=Text(root,"sourceRevisionSha1");Require(revision==New_GsSpawnCatalogReader.EvidenceRevision,"source_revision");
        string directory=Path.GetDirectoryName(Path.GetFullPath(reference.ManifestPath))!;
        var documents=new Dictionary<string,JsonElement>(StringComparer.Ordinal);long totalDecoded=0,totalEncoded=0;
        var entries=root.GetProperty("files");Require(entries.ValueKind==JsonValueKind.Array&&entries.GetArrayLength() is >0 and <=256,"manifest_files_budget");
        foreach(var entry in entries.EnumerateArray())
        {
            string name=Text(entry,"path");Require(name.Length is >0 and <=128&&name.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_' or '.')&&!name.Contains("..",StringComparison.Ordinal)&&name.EndsWith(".json.gz",StringComparison.Ordinal),"chunk_path");
            Require(name=="coverage.json.gz"||name.StartsWith("templates-",StringComparison.Ordinal)||name.StartsWith("placements-",StringComparison.Ordinal),"unknown_chunk_role");
            int encoded=entry.GetProperty("bytes").GetInt32(),decoded=entry.GetProperty("decodedBytes").GetInt32();
            Require(encoded is >0 and <=512*1024&&decoded is >0 and <=MaximumDecodedFileBytes&&Text(entry,"codec")=="gzip","chunk_budget_or_codec");
            totalEncoded=checked(totalEncoded+encoded);totalDecoded=checked(totalDecoded+decoded);Require(totalEncoded<=32L*1024*1024&&totalDecoded<=128L*1024*1024,"bundle_budget");
            byte[] data=ReadPinned(Path.Combine(directory,name),encoded,Text(entry,"sha256"));Require(data.Length==encoded,"chunk_encoded_length");
            byte[] raw=Inflate(data,decoded);Require(Hash(raw)==Text(entry,"decodedSha256"),"chunk_decoded_pin");
            using var document=Json(raw);var value=document.RootElement;
            Require(value.GetProperty("schemaVersion").GetInt32()==1&&Text(value,"sourceRevisionSha1")==revision,"chunk_identity");
            Require(documents.TryAdd(name,value.Clone()),"duplicate_chunk");
        }
        var rows=new Dictionary<string,SourceMonsterTemplateConfiguration>(StringComparer.Ordinal);
        string[]? templateHeaders=null;string? templateTable=null;
        foreach(var document in documents.Where(p=>p.Key.StartsWith("templates-",StringComparison.Ordinal)))
        {
            var value=document.Value;string table=Text(value,"sourceTableSha256");Hex(table,64);
            string[] headers=value.GetProperty("headers").EnumerateArray().Select(x=>x.GetString()??throw Bad("template_header_null")).ToArray();
            Require(headers.Length==54,"template_headers");
            if(templateHeaders is null){templateHeaders=headers;templateTable=table;}
            else Require(templateTable==table&&templateHeaders.SequenceEqual(headers,StringComparer.Ordinal),"template_schema_mismatch");
            foreach(var row in value.GetProperty("templates").EnumerateArray())
            {
                string id=Text(row,"templateKey"),name=Text(row,"rawTemplateName"),rowHash=Text(row,"rawRowSha256"),nameHex=Text(row,"rawNameGbkHex");Hex(rowHash,64);
                int line=row.GetProperty("physicalLine").GetInt32();var cells=row.GetProperty("sourceCells").EnumerateArray().Select(x=>x.GetString()??throw Bad("source_cell_null")).ToArray();
                Require(cells.Length==54&&line>=2&&id==$"npcs:{table}:{line}:{rowHash}"&&cells[0]==name,"template_identity");
                Require(Hash(gbk.GetBytes(string.Join('\t',cells)))==rowHash&&Convert.ToHexString(gbk.GetBytes(name)).ToLowerInvariant()==nameHex,"template_raw_bytes");
                uint nativeHash=row.GetProperty("nativeLookupHash").GetUInt32();Require(nativeHash==New_GsSpawnCatalogReader.NativeTemplateHash(name),"template_native_hash");
                Require(!row.GetProperty("runtimeEnabled").GetBoolean()&&row.GetProperty("clientModel").ValueKind==JsonValueKind.Null,"template_activation");
                Require(rows.Count<10000&&rows.TryAdd(id,new(id,line,rowHash,name,nameHex,nativeHash,Array.AsReadOnly(cells))),"duplicate_or_budget_template");
            }
        }
        var mapSources=new Dictionary<int,JsonElement>();var placements=new Dictionary<int,List<SourceMonsterPlacementConfiguration>>();var origins=new HashSet<string>(StringComparer.Ordinal);
        foreach(var document in documents.Where(p=>p.Key.StartsWith("placements-",StringComparison.Ordinal)))foreach(var map in document.Value.GetProperty("maps").EnumerateArray())
        {
            int id=map.GetProperty("sourceGsMapId").GetInt32();Require(id>0&&mapSources.Count<10000&&!map.GetProperty("runtimeEnabled").GetBoolean()&&Text(map,"sourceRevisionSha1")==revision&&mapSources.TryAdd(id,map.Clone()),"map_identity");
            placements.Add(id,[]);
            if(map.TryGetProperty("status",out var status))Require(status.GetString()=="BLOCKED_STRICT_SOURCE_PARSE"&&!string.IsNullOrWhiteSpace(Text(map,"reason")),"blocked_status");
            else
            {
                foreach(var row in map.GetProperty("dynamicRecords").EnumerateArray())Add(row,id,false,SourceMonsterConfigurationStatus.Imported);
                foreach(var region in map.GetProperty("regions").EnumerateArray())foreach(var row in region.GetProperty("fixedNpcs").EnumerateArray())Add(row,id,true,SourceMonsterConfigurationStatus.Imported);
            }
        }
        Require(documents.TryGetValue("coverage.json.gz",out var coverage),"coverage_missing");
        var coverageIds=new HashSet<int>();foreach(var row in coverage.GetProperty("maps").EnumerateArray())Require(coverageIds.Add(row.GetProperty("sourceGsMapId").GetInt32())&&!row.GetProperty("runtimeEnabled").GetBoolean(),"coverage_identity");
        Require(coverageIds.SetEquals(mapSources.Keys)&&mapSources.Count==coverage.GetProperty("totalMaps").GetInt32()&&rows.Count==coverage.GetProperty("totalTemplateRows").GetInt32(),"coverage_set");
        Require(placements.Values.SelectMany(p=>p).Count(p=>!p.IsFixed)==coverage.GetProperty("dynamicRecords").GetInt32()&&placements.Values.SelectMany(p=>p).Where(p=>!p.IsFixed).Sum(p=>p.NativePoints.Count)==coverage.GetProperty("nativeCandidateAnchors").GetInt32()&&placements.Values.SelectMany(p=>p).Count(p=>p.IsFixed)==coverage.GetProperty("fixedRecords").GetInt32(),"coverage_counts");
        byte[] receiptBytes=ReadPinned(reference.SupplementReceiptPath,8192,reference.SupplementReceiptSha256);using var receipt=Json(receiptBytes);var pin=receipt.RootElement;
        int compressedBytes=pin.GetProperty("encodedBytes").GetInt32(),decodedBytes=pin.GetProperty("decodedBytes").GetInt32();Require(compressedBytes is >0 and <=512*1024&&decodedBytes is >0 and <=MaximumDecodedFileBytes,"supplement_budget");
        string supplementHash=Text(pin,"encodedSha256");byte[] supplement=ReadPinned(reference.SupplementPath,compressedBytes,supplementHash);Require(supplement.Length==compressedBytes,"supplement_length");
        byte[] supplementRaw=Inflate(supplement,decodedBytes);Require(Hash(supplementRaw)==Text(pin,"decodedSha256"),"supplement_decoded_pin");
        using var unlinked=Json(supplementRaw);var u=unlinked.RootElement;
        Require(u.GetProperty("schemaVersion").GetInt32()==1&&Text(u,"kind")=="NEW-source-monster-unlinked-components"&&Text(u,"sourceRevisionSha1")==revision&&u.GetProperty("runtimeEnabledMaps").GetInt32()==0,"supplement_identity");
        var blockedIds=mapSources.Where(p=>p.Value.TryGetProperty("status",out _)).Select(p=>p.Key).ToHashSet();var supplementalIds=new HashSet<int>();
        foreach(var map in u.GetProperty("maps").EnumerateArray())
        {
            int id=map.GetProperty("sourceGsMapId").GetInt32();Require(blockedIds.Contains(id)&&supplementalIds.Add(id)&&Text(map,"sourceMapKey")==revision+":"+id&&Text(map,"sourceRevisionSha1")==revision&&Text(map,"originalBlocker")==Text(mapSources[id],"reason")&&!map.GetProperty("runtimeEnabled").GetBoolean()&&Text(map,"status")=="UNLINKED_SOURCE_RECORDS","unlinked_map_identity");
            foreach(var row in map.GetProperty("dynamicRecords").EnumerateArray())Add(row,id,false,SourceMonsterConfigurationStatus.Unlinked);
            foreach(var row in map.GetProperty("fixedRecords").EnumerateArray())Add(row,id,true,SourceMonsterConfigurationStatus.Unlinked);
        }
        Require(supplementalIds.SetEquals(blockedIds)&&supplementalIds.Count==u.GetProperty("mapCount").GetInt32()&&supplementalIds.Count==pin.GetProperty("mapCount").GetInt32(),"supplement_map_set");
        var extra=placements.Values.SelectMany(x=>x).Where(p=>p.Status==SourceMonsterConfigurationStatus.Unlinked).ToArray();
        Require(extra.Count(p=>!p.IsFixed)==u.GetProperty("dynamicRecords").GetInt32()&&extra.Where(p=>!p.IsFixed).Sum(p=>p.NativePoints.Count)==u.GetProperty("nativeCandidateAnchors").GetInt32()&&extra.Count(p=>p.IsFixed)==u.GetProperty("fixedRecords").GetInt32(),"supplement_counts");
        var maps=mapSources.ToDictionary(p=>p.Key,p=>new SourceMonsterMapConfiguration(p.Key,revision+":"+p.Key,Text(p.Value,"sourceStem"),blockedIds.Contains(p.Key)?SourceMonsterConfigurationStatus.Blocked:SourceMonsterConfigurationStatus.Imported,blockedIds.Contains(p.Key)?Text(p.Value,"reason"):null,Array.AsReadOnly(placements[p.Key].ToArray()),p.Value));
        Require(templateHeaders is not null,"template_headers_missing");
        return new(revision,reference.ManifestSha256,supplementHash,rows,maps,templateHeaders!);

        void Add(JsonElement row,int id,bool fixedRecord,SourceMonsterConfigurationStatus status)
        {
            Require(!row.GetProperty("runtimeEnabled").GetBoolean(),"record_activation");if(status==SourceMonsterConfigurationStatus.Unlinked)Require(Text(row,"status")=="UNLINKED_SOURCE_RECORDS","record_unlinked_status");
            string path=Text(row,"sourceVirtualPath"),sha=Text(row,"sourceSha256"),recordHash=Text(row,"recordSha256");Hex(sha,64);Hex(recordHash,64);
            int offset=row.GetProperty("fileOffset").GetInt32(),index=row.GetProperty("index").GetInt32();Require(offset>=0&&index>=0&&path.StartsWith("\\maps\\",StringComparison.Ordinal),"origin_fields");
            string origin=Text(row,"originKey");Require(origin==$"gs:{id}:{Hash(gbk.GetBytes(path))}:{sha}:{offset}:{index}"&&origins.Count<100000&&origins.Add(origin),"origin_key");
            var t=row.GetProperty("template");string rawKey=Text(t,"rawKey");uint nativeHash=t.GetProperty("rawKeyHash").GetUInt32();Require(nativeHash==New_GsSpawnCatalogReader.NativeTemplateHash(rawKey),"reference_native_hash");
            Require(Enum.TryParse<New_GsTemplateResolution>(Text(t,"resolution"),false,out var resolution)&&Enum.IsDefined(resolution),"template_resolution");
            string[] candidates=t.GetProperty("candidateTemplateKeys").EnumerateArray().Select(x=>x.GetString()??throw Bad("candidate_null")).ToArray();Require(candidates.Length<=10000&&candidates.Distinct(StringComparer.Ordinal).Count()==candidates.Length&&candidates.All(rows.ContainsKey),"template_candidates");
            string? selected=t.TryGetProperty("selectedTemplateKey",out var selectedValue)&&selectedValue.ValueKind!=JsonValueKind.Null?selectedValue.GetString():null;
            Require(selected is null||resolution==New_GsTemplateResolution.Unique&&candidates.Length==1&&candidates[0]==selected,"template_selection");
            var points=fixedRecord?new[]{new SourceMonsterNativePoint(index,offset,row.GetProperty("nativeX").GetInt32(),row.GetProperty("nativeY").GetInt32())}:row.GetProperty("nativeCandidateAnchors").EnumerateArray().Select(p=>new SourceMonsterNativePoint(p.GetProperty("index").GetInt32(),p.GetProperty("fileOffset").GetInt32(),p.GetProperty("x").GetInt32(),p.GetProperty("y").GetInt32())).ToArray();
            Require(points.Length<=100000&&points.All(p=>p.Index>=0&&p.FileOffset>=0),"point_budget");
            placements[id].Add(new(origin,id,fixedRecord,status,path,sha,offset,index,recordHash,Text(row,"displayName"),rawKey,nativeHash,resolution,Array.AsReadOnly(candidates),selected,Text(row,"script"),Text(row,"scriptRawHex"),Array.AsReadOnly(points),row.Clone()));
        }
    }
    private static Encoding NewEncoding(){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);}
    private static byte[] ReadPinned(string path,int maximum,string expected){Hex(expected,64);Require(Path.IsPathFullyQualified(path),"absolute_path");byte[] b=SourceSingleMapPopulationPreparation.ReadPortableRegularFile(Path.GetFullPath(path),maximum);Require(Hash(b)==expected,"file_pin");return b;}
    private static byte[] Inflate(byte[] bytes,int expected){using var input=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);byte[] result=new byte[expected];input.ReadExactly(result);Require(input.ReadByte()==-1,"decoded_length");return result;}
    private static JsonDocument Json(byte[] bytes){var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=64});try{Unique(doc.RootElement);return doc;}catch{doc.Dispose();throw;}}
    private static void Unique(JsonElement value){if(value.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in value.EnumerateObject()){Require(names.Add(p.Name),"duplicate_json_key");Unique(p.Value);}}else if(value.ValueKind==JsonValueKind.Array)foreach(var child in value.EnumerateArray())Unique(child);}
    private static string Text(JsonElement value,string key)=>value.GetProperty(key).GetString()??throw Bad("null_string:"+key);
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Hex(string value,int length)=>Require(value.Length==length&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f'),"hash_syntax");
    private static void Require(bool ok,string code){if(!ok)throw Bad(code);}
    private static InvalidDataException Bad(string code)=>new("source_monster_configuration_"+code);
}

