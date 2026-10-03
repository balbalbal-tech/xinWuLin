using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed partial class GameServer
{
    private readonly Dictionary<string,string> _unityExpectedHashes=new(StringComparer.Ordinal);
    private RuntimeConfigurationProvenance _runtimeConfiguration=new();
    private static readonly string[] UnityExportFiles=["unity_bootstrap_text.json","unity_item_icons.json","unity_items.json","unity_monsters.json","unity_npcs.json","unity_quests.json","unity_roles.json","unity_script_literals.json","unity_skills.json"];
    private static string Sha256(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string ValidHash(JsonElement value)
    {
        string hash=value.GetString()??"";if(hash.Length!=64||hash.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("invalid_configuration_hash");return hash.ToLowerInvariant();
    }
    private static Dictionary<string,string> ExportHashes(JsonElement values)
    {
        Dictionary<string,string> result=new(StringComparer.Ordinal);
        foreach(var property in values.EnumerateObject())
            if(!UnityExportFiles.Contains(property.Name,StringComparer.Ordinal)||!result.TryAdd(property.Name,ValidHash(property.Value)))throw new InvalidDataException("invalid_configuration_file_set");
        if(result.Count!=UnityExportFiles.Length)throw new InvalidDataException("incomplete_configuration_file_set");return result;
    }
    private void LoadUnityConfiguration()
    {
        try{LoadUnityConfigurationCore();}
        catch(Exception ex)when(ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException){throw new InvalidDataException("configuration_manifest_invalid",ex);}
    }
    private void LoadUnityConfigurationCore()
    {
        // The existing compiler source lock is copied, never duplicated or rewritten.
        string lockPath=Path.Combine(AppContext.BaseDirectory,"data","unity_sources.lock.json");
        if(!File.Exists(lockPath))throw new InvalidDataException("unity_source_lock_missing");
        if(new FileInfo(lockPath).Length>65536)throw new InvalidDataException("unity_source_lock_too_large");
        using var sourceLock=JsonDocument.Parse(File.ReadAllBytes(lockPath));var locked=sourceLock.RootElement;
        if(locked.GetProperty("schemaVersion").GetInt32()!=1||S(locked,"sourceCommit")!=UnitySourceCommit)throw new InvalidDataException("unity_source_lock_invalid");
        var baseline=ExportHashes(locked.GetProperty("files"));string manifestPath=Path.Combine(UnityDataDirectory,"config-manifest.json");
        if(!File.Exists(manifestPath))
        {
            foreach(var item in baseline)_unityExpectedHashes.Add(item.Key,item.Value);
            VerifyUnityOutputFiles();
            _runtimeConfiguration=new(){ValueAuthority="Unity-unmodified",SourceCommit=UnitySourceCommit,Verification="pinned-baseline-sha256",Notice="原始导出值；已核对固定来源文件摘要。战斗宿主规则另标NEW。"};return;
        }
        if(new FileInfo(manifestPath).Length>4*1024*1024)throw new InvalidDataException("configuration_manifest_too_large");
        byte[] bytes=File.ReadAllBytes(manifestPath);
        using var manifest=JsonDocument.Parse(bytes);var root=manifest.RootElement;
        if(root.GetProperty("schemaVersion").GetInt32()!=1||S(root.GetProperty("baseline"),"sourceCommit")!=UnitySourceCommit)throw new InvalidDataException("configuration_manifest_version_or_source");
        var declaredBaseline=ExportHashes(root.GetProperty("baseline").GetProperty("files"));
        if(baseline.Any(pair=>declaredBaseline[pair.Key]!=pair.Value))throw new InvalidDataException("configuration_baseline_mismatch");
        string authority=S(root,"valueAuthority"),configHash=ValidHash(root.GetProperty("configSha256"));
        if(authority is not ("Unity-unmodified" or "NEW-over-Unity"))throw new InvalidDataException("configuration_authority_invalid");
        var changes=root.GetProperty("changes");if(changes.ValueKind!=JsonValueKind.Array||changes.GetArrayLength()>10000)throw new InvalidDataException("configuration_changes_invalid");
        if((authority=="Unity-unmodified")!=(changes.GetArrayLength()==0))throw new InvalidDataException("configuration_authority_changes_mismatch");
        HashSet<string> fields=[];List<ConfigurationFieldOrigin> origins=[];
        foreach(var change in changes.EnumerateArray())
        {
            string table=S(change,"table"),field=S(change,"field");uint id=U(change,"id");
            bool ValidName(string value)=>value.Length is >=1 and <=64&&value.All(c=>char.IsAsciiLetterOrDigit(c)||c=='_');
            if(!ValidName(table)||!ValidName(field)||S(change,"origin")!="NEW"||string.IsNullOrWhiteSpace(S(change,"reason"))||!fields.Add($"{table}:{id}:{field}"))throw new InvalidDataException("configuration_field_origin_invalid");
            if(origins.Count<32)origins.Add(new(){Table=table,Id=id,Field=field});
        }
        var outputs=ExportHashes(root.GetProperty("outputs"));
        foreach(var pair in outputs)
        {
            if(authority=="Unity-unmodified"&&pair.Value!=baseline[pair.Key])throw new InvalidDataException("unmodified_configuration_changed_bytes");
            _unityExpectedHashes.Add(pair.Key,pair.Value);
        }
        VerifyUnityOutputFiles();
        if(authority=="NEW-over-Unity")
        {
            foreach(string filename in UnityExportFiles)
            {
                using var file=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(UnityDataDirectory,filename)));var provenance=file.RootElement.GetProperty("configurationProvenance");
                if(provenance.GetProperty("schemaVersion").GetInt32()!=1||S(provenance,"valueAuthority")!=authority||S(provenance,"manifest")!="config-manifest.json"||ValidHash(provenance.GetProperty("configSha256"))!=configHash||ValidHash(provenance.GetProperty("baselineSha256"))!=baseline[filename])throw new InvalidDataException("configuration_file_provenance_mismatch");
            }
        }
        _runtimeConfiguration=new(){ValueAuthority=authority,SourceCommit=UnitySourceCommit,ConfigSha256=configHash,ManifestSha256=Sha256(bytes),Verification="pinned-baseline-and-manifest-output-sha256",ChangedFieldCount=changes.GetArrayLength(),FieldOrigins=origins,FieldOriginsTruncated=changes.GetArrayLength()>origins.Count,Notice=authority=="NEW-over-Unity"?"包含人工NEW字段覆盖；原provenance仅表示提取基准，不代表改后数值仍为原版。完整差异以已核对的配置清单为准。":"CSV原样往返；运行文件逐字节匹配固定Unity基准。战斗宿主规则另标NEW。"};
    }
    private void VerifyUnityOutputFiles()
    {
        foreach(var pair in _unityExpectedHashes)
        {
            string path=Path.Combine(UnityDataDirectory,pair.Key);if(!File.Exists(path))throw new InvalidDataException("unity_data_missing:"+pair.Key);
            if(new FileInfo(path).Length>64*1024*1024)throw new InvalidDataException("configuration_output_too_large:"+pair.Key);
            using var stream=File.OpenRead(path);string hash=Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if(hash!=pair.Value)throw new InvalidDataException("configuration_output_hash_mismatch:"+pair.Key);
        }
    }
}
