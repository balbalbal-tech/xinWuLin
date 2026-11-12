using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using File = System.IO.File;

namespace Jianxia2.Client.QA;

// No Prefab/GameUi/Main construction. System.IO is fixture setup only;
// every consumer assertion calls the two real production classes through public ReadJson.
public partial class LegacySkillJsonReadFixture : Node
{
    private const string Exact="res://assets/ui/source/LegacySkillForm.json";
    private const string Ordinary="res://assets/ui/source/ReadJsonOrdinary.json";
    private const string CaseDifferent="res://assets/ui/source/legacyskillform.json";
    private const string PrefixDifferent="res://assets/ui/source/LegacySkillForm-copy.json";
    private const string OriginalSha="2c76c79703cc8ada3c1c0b1c378180627c06e691c3a30692b9cc674c83a3a43f";
    private const int MiB=1024*1024, CaseCount=31;
    private static readonly UTF8Encoding StrictUtf8=new(false,true);
    private static readonly string[] Writable=[Exact,Ordinary,CaseDifferent,PrefixDifferent];
    private readonly List<object> _results=[];
    private readonly List<object> _loaded=[];
    private readonly HashSet<string> _staged=[];
    private string _project="",_original="",_report="";
    private int _checks;
    private bool _preservedOriginalRechecked;
    private static void Need(bool ok,string message){if(!ok)throw new InvalidOperationException("fixture_gate:"+message);}
    private static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void NoLinks(string path)
    {
        for(string? at=path;at is not null;at=Path.GetDirectoryName(at))
            Need((File.GetAttributes(at)&FileAttributes.ReparsePoint)==0,"link:"+at);
    }
    public override void _Ready()
    {
        try
        {
            Prepare();Identity();Run();
            // Closing each write/read handle is lexical. Re-read preserved input after all mutations.
            Need(Sha(File.ReadAllBytes(_original))==OriginalSha,"preserved official input after all cases");
            _preservedOriginalRechecked=true;
            Need(_checks==CaseCount,"exact completed checks");
            WriteReport("READ_JSON_31_COMPLETE",null);
            GD.Print("PASS LEGACY_SKILL_JSON_READ 31");GetTree().Quit(0);
        }
        catch(Exception ex)
        {
            string detail=ex.GetType().FullName+":"+ex.Message;
            if(detail.Length>2048)detail=detail[..2048];
            try {if(_report!=""&&!File.Exists(_report))WriteReport("FAILED",detail);}
            finally {GD.Print("FAIL LEGACY_SKILL_JSON_READ "+JsonSerializer.Serialize(detail));GetTree().Quit(1);}
        }
    }
    private void Prepare()
    {
        string expected=System.Environment.GetEnvironmentVariable("LEGACY_JSON_TEST_PROJECT")??throw new InvalidOperationException("fixture project unset");
        _project=Path.GetFullPath(ProjectSettings.GlobalizePath("res://")).TrimEnd(Path.DirectorySeparatorChar);
        Need(Path.IsPathFullyQualified(expected)&&_project==Path.GetFullPath(expected).TrimEnd(Path.DirectorySeparatorChar),"exact private project");NoLinks(_project);
        _original=Path.Combine(_project,"inputs","LegacySkillForm.json");NoLinks(_original);
        Need(new FileInfo(_original).Length==8994121&&Sha(File.ReadAllBytes(_original))==OriginalSha,"official preserved local input");
        string report=System.Environment.GetEnvironmentVariable("LEGACY_JSON_REPORT")??throw new InvalidOperationException("report unset");
        Need(report==Path.Combine(Directory.GetParent(_project)!.FullName,"business-result.json")&&!File.Exists(report),"fresh exact report");
        _report=report;
        string stage=Path.Combine(_project,"assets","ui","source");Need(!Directory.Exists(stage)&&!File.Exists(stage),"fresh private synthetic asset directory");
        Directory.CreateDirectory(stage);NoLinks(stage);
        Need(SourceUiResourceAssets.MaximumJsonBytes==4*MiB,"generic cap unchanged");
    }
    private void Identity()
    {
        string path=System.Environment.GetEnvironmentVariable("LEGACY_JSON_CONTRACT")??throw new InvalidOperationException("contract unset");
        string hash=System.Environment.GetEnvironmentVariable("LEGACY_JSON_CONTRACT_SHA256")??"";
        byte[] bytes=File.ReadAllBytes(path);Need(bytes.Length<=32768&&Sha(bytes)==hash,"exact loaded contract");
        using var doc=JsonDocument.Parse(bytes);var root=doc.RootElement;
        Need(root.GetProperty("state").GetString()=="BOUND_TO_ACTUAL_NEW_READJSON_FIXTURE","actual identity required");
        Need(root.GetProperty("scope").GetString()=="REAL_GODOT_FILEACCESS_READJSON_ONLY","identity scope");
        var own=typeof(LegacySkillJsonReadFixture).Assembly;
        Need(typeof(SourceUiResourceAssets).Assembly==own&&typeof(AssetFile).Assembly==own,"actual two production types same tested assembly");
        Need(typeof(SourceUiResourceAssets).FullName=="Jianxia2.Client.UI.SourceUiResourceAssets"&&typeof(AssetFile).FullName=="Jianxia2.Client.World.AssetFile","exact production types");
        string[] names=["LegacySkillJsonReadFixture","GodotSharp","GodotPlugins","System.Private.CoreLib","System.Text.Json"];
        var rows=root.GetProperty("assemblies").EnumerateArray().ToArray();Need(rows.Length==names.Length,"five runtime identities");
        for(int n=0;n<names.Length;n++)
        {
            var e=rows[n];Need(e.GetProperty("name").GetString()==names[n],"ordered module");
            var matches=AppDomain.CurrentDomain.GetAssemblies().Where(assembly=>assembly.GetName().Name==names[n]).ToArray();Need(matches.Length==1,"unique module "+names[n]);var a=matches[0];
            Need(a.FullName==e.GetProperty("full_name").GetString()&&a.ManifestModule.ModuleVersionId.ToString()==e.GetProperty("mvid").GetString(),"full identity "+names[n]);
            string disk=e.GetProperty("path").GetString()!;NoLinks(disk);byte[] raw=File.ReadAllBytes(disk);
            Need(raw.Length==e.GetProperty("bytes").GetInt64()&&Sha(raw)==e.GetProperty("sha256").GetString(),"declared disk bytes "+names[n]);
            _loaded.Add(new {name=names[n],fullName=a.FullName,mvid=a.ManifestModule.ModuleVersionId.ToString(),rawLocation=a.Location,diskPath=disk,diskSha256=Sha(raw),bytes=raw.Length});
        }
        GD.Print("LOADED LEGACY_JSON EXACT 5 MODULES 2 PRODUCTION TYPES");
    }
    private string Local(string resource)
    {
        Need(Writable.Contains(resource,StringComparer.Ordinal),"exact write allowlist");
        string local=Path.GetFullPath(ProjectSettings.GlobalizePath(resource));
        Need(local==Path.Combine(_project,resource[6..])&&local.StartsWith(_project+Path.DirectorySeparatorChar,StringComparison.Ordinal),"owned write path");NoLinks(Path.GetDirectoryName(local)!);return local;
    }
    private void Stage(string resource,byte[] bytes)
    {
        Need(bytes.Length<=9*MiB+1,"synthetic file cap");string local=Local(resource);
        if(_staged.Contains(resource))NoLinks(local);else Need(!File.Exists(local),"new controlled file");
        using(var f=new FileStream(local,_staged.Contains(resource)?FileMode.Truncate:FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.None))f.Write(bytes);
        _staged.Add(resource);
        // This real Godot existence gate avoids accepting a missing/case-mismatched file as a budget rejection.
        Need(Godot.FileAccess.FileExists(resource),"actual Godot staged file exists");
        Need(new FileInfo(local).Length==bytes.Length&&Sha(File.ReadAllBytes(local))==Sha(bytes),"staged actual bytes");
    }
    private static byte[] Padded(int size,int value=1)
    {
        byte[] head=Encoding.UTF8.GetBytes("{\"value\":"+value+"}");Need(size>=head.Length,"padding size");byte[] b=new byte[size];Array.Fill(b,(byte)' ');head.CopyTo(b,0);return b;
    }
    private void Positive(string label,string path,byte[] bytes,bool bom=false)
    {
        Stage(path,bytes);string actual=SourceUiResourceAssets.ReadJson(path);
        byte[] expected=bom?bytes[3..]:bytes;string expectedText=StrictUtf8.GetString(expected);
        Need(actual==expectedText,"full returned text "+label);byte[] returned=StrictUtf8.GetBytes(actual);
        Need(returned.AsSpan().SequenceEqual(expected),"full returned UTF8 bytes "+label);
        using var doc=JsonDocument.Parse(actual);Need(doc.RootElement.ValueKind==JsonValueKind.Object,"positive object root");
        Record(label,path,bytes,"accepted",null,returned.Length,Sha(returned));
    }
    private void Reject(string label,string path,byte[]? bytes,string failure,string? exactMessage=null)
    {
        if(bytes is not null)Stage(path,bytes);
        Exception? caught=null;try{_ = SourceUiResourceAssets.ReadJson(path);}catch(Exception ex){caught=ex;}
        Need(caught is not null,"expected rejection "+label);
        bool ok=failure switch
        {
            "data"=>caught is InvalidDataException&&caught.Message==exactMessage,
            "json"=>caught is JsonException,
            "utf8"=>caught is JsonException||(caught is InvalidDataException&&caught.Message=="ui_json_encoding:"+path&&caught.InnerException is DecoderFallbackException),
            _=>false
        };
        Need(ok,"actual failure type/reason "+label+":"+caught!.GetType().FullName+":"+caught.Message);
        Record(label,path,bytes,"rejected",caught,0,null);
    }
    private void Record(string label,string path,byte[]? input,string result,Exception? ex,int returnedBytes,string? returnedSha)
    {
        _checks++;string? message=ex?.Message;if(message?.Length>1024)message=message[..1024];
        _results.Add(new {index=_checks,label,path,inputBytes=input?.Length,inputSha256=input is null?null:Sha(input),result,exceptionType=ex?.GetType().FullName,exceptionMessage=message,returnedBytes,returnedSha256=returnedSha});
        GD.Print("CHECK LEGACY_JSON "+label);
    }
    private void Run()
    {
        Positive("official_exact_read_full_content",Exact,File.ReadAllBytes(_original));
        Positive("exact_four_mib_plus_one",Exact,Padded(4*MiB+1));
        Positive("exact_nine_mib_boundary",Exact,Padded(9*MiB));
        Reject("exact_nine_mib_plus_one_rejected",Exact,Padded(9*MiB+1),"data","ui_resource_budget:"+Exact);
        Positive("generic_four_mib_boundary",Ordinary,Padded(4*MiB));
        Reject("generic_four_mib_plus_one_rejected",Ordinary,Padded(4*MiB+1),"data","ui_resource_budget:"+Ordinary);
        Positive("authored_same_length_one",Exact,Padded(4*MiB+1,1));
        Positive("authored_same_length_two",Exact,Padded(4*MiB+1,2));
        Reject("case_basename_no_special_cap",CaseDifferent,Padded(4*MiB+1),"data","ui_resource_budget:"+CaseDifferent);
        Reject("prefix_basename_no_special_cap",PrefixDifferent,Padded(4*MiB+1),"data","ui_resource_budget:"+PrefixDifferent);
        Reject("traversal_path_rejected","res://assets/ui/source/../source/LegacySkillForm.json",null,"data","ui_resource_path");
        Reject("backslash_path_rejected","res://assets/ui/source/dir\\LegacySkillForm.json",null,"data","ui_resource_path");
        Reject("empty_segment_path_rejected","res://assets/ui/source//LegacySkillForm.json",null,"data","ui_resource_path");
        Reject("dot_segment_path_rejected","res://assets/ui/source/./LegacySkillForm.json",null,"data","ui_resource_path");
        Reject("colon_path_rejected","res://assets/ui/source/x:LegacySkillForm.json",null,"data","ui_resource_path");
        Reject("outside_prefix_rejected","res://assets/other/LegacySkillForm.json",null,"data","ui_resource_path");
        Reject("non_json_suffix_rejected","res://assets/ui/source/LegacySkillForm.json.txt",null,"data","ui_json_path");
        const string missing="res://assets/ui/source/NotStagedMissing.json";Need(!Godot.FileAccess.FileExists(missing),"missing precondition");
        Reject("missing_file_distinct",missing,null,"data","ui_resource_missing:"+missing);
        Reject("empty_file_budget_rejected",Ordinary,[],"data","ui_resource_budget:"+Ordinary);
        Reject("malformed_json_rejected",Ordinary,"{\"value\":"u8.ToArray(),"json");
        Reject("invalid_utf8_structural_rejected",Ordinary,[255,123,125],"utf8");
        Reject("invalid_utf8_string_rejected",Ordinary,[123,34,120,34,58,34,195,40,34,125],"utf8");
        Reject("nonobject_root_rejected",Ordinary,"[]"u8.ToArray(),"data","asset_json_object_required:"+Ordinary);
        Reject("duplicate_top_rejected",Ordinary,"{\"a\":1,\"a\":2}"u8.ToArray(),"data","duplicate_asset_json_field:"+Ordinary+":a");
        Reject("duplicate_nested_array_rejected",Ordinary,"{\"rows\":[{\"a\":1,\"a\":2}]}"u8.ToArray(),"data","duplicate_asset_json_field:"+Ordinary+":a");
        Positive("shallow_eight_objects_accepted",Ordinary,Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat("{\"x\":",8))+"0"+new string('}',8)));
        Reject("depth_eighty_rejected",Ordinary,Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat("{\"x\":",80))+"0"+new string('}',80)),"json");
        Positive("utf8_bom_removed",Ordinary,[239,187,191,123,34,120,34,58,49,125],true);
        Reject("comment_rejected",Ordinary,"{/*comment*/\"x\":1}"u8.ToArray(),"json");
        Reject("trailing_comma_rejected",Ordinary,"{\"x\":1,}"u8.ToArray(),"json");
        Positive("official_restored_read_full_content",Exact,File.ReadAllBytes(_original));
    }
    private void WriteReport(string status,string? error)
    {
        var data=JsonSerializer.SerializeToUtf8Bytes(new {scope="REAL_GODOT_FILEACCESS_READJSON_ONLY",status,checks=_checks,results=_results,loadedModules=_loaded,originalSha256=OriginalSha,ownedStagedPaths=_staged.OrderBy(x=>x,StringComparer.Ordinal).ToArray(),error,
            preservedOriginalRechecked=_preservedOriginalRechecked,truncationRaceTested=false,prefabConstructed=false,gameUiOrMainConstructed=false,KPageUsableProven=false,authOrStoreProven=false,memoryPeHashOrActualMappedBackingPathProven=false});
        Need(data.Length<=65536,"report cap");using var f=new FileStream(_report,FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.None);f.Write(data);
    }
}
