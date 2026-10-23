using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// Offline, bounded source evaluation only. Exported records do not admit casts.
internal static class Program
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    private static int Main(string[] args)
    {
        try { return Run(args); }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException or ArgumentException or InvalidOperationException or KeyNotFoundException or DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        { Console.Error.WriteLine("export_setup_failed:"+e.Message); return 1; }
    }
    private static int Run(string[] args)
    {
        var options=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i+=2)
            if(i+1>=args.Length||!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("option_pairs_required");
        string[] allowed=["--gs-root","--catalog","--index","--pin","--output","--max-jobs","--skill","--level","--start-skill"];
        if(options.Keys.Any(k=>!allowed.Contains(k)))throw new ArgumentException("unknown_option");
        string Required(string key)=>options.TryGetValue(key,out var value)?value:throw new ArgumentException("missing:"+key);
        int Number(string key,int fallback,int max)=>options.TryGetValue(key,out var value)?
            int.TryParse(value,NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n>=1&&n<=max?n:throw new ArgumentException("invalid:"+key):fallback;
        string gs=Path.GetFullPath(Required("--gs-root")),output=Path.GetFullPath(Required("--output"));
        CheckNoLinks(gs);
        if(!Directory.Exists(gs)||Inside(gs,output)||Inside(output,gs))throw new ArgumentException("separate_existing_source_root_required");
        CheckNoLinks(output);Directory.CreateDirectory(output);CheckNoLinks(output);
        int maximumJobs=Number("--max-jobs",100,10000),onlySkill=Number("--skill",0,int.MaxValue),onlyLevel=Number("--level",0,1000),startSkill=Number("--start-skill",1,int.MaxValue);
        using var pin=Document(ReadBounded(Path.GetFullPath(Required("--pin")),65536));
        var p=pin.RootElement;
        if(p.GetProperty("schemaVersion").GetInt32()!=1)throw new InvalidDataException("pin_schema");
        byte[] catalogBytes=ReadBounded(Path.GetFullPath(Required("--catalog")),8*1024*1024);
        byte[] indexBytes=ReadBounded(Path.GetFullPath(Required("--index")),8*1024*1024);
        RequireSha(catalogBytes,Text(p,"catalogSha256"));RequireSha(indexBytes,Text(p,"indexSha256"));
        using var catalog=Document(catalogBytes);using var index=Document(indexBytes);
        string commit=Text(p,"commit"),repository=Text(p,"repository");
        foreach(var d in new[]{catalog.RootElement,index.RootElement})
            if(Text(d.GetProperty("source"),"commit")!=commit||Text(d.GetProperty("source"),"repository")!=repository)
                throw new InvalidDataException("source_version_mismatch");
        var table=p.GetProperty("table");RequireIdentity(ReadBounded(SafePath(gs,Text(table,"path")),2*1024*1024),table);
        byte[] helper=ReadBounded(SafePath(gs,Text(p.GetProperty("helper"),"path")),65536);RequireIdentity(helper,p.GetProperty("helper"));
        string runIdentity=Hash(Encoding.UTF8.GetBytes(commit+":"+Hash(catalogBytes)+":"+Hash(indexBytes)+":"+helper.Length+":"+Hash(helper)+":reader-v1:6x64:100000:2097152:319:"+typeof(Program).Module.ModuleVersionId.ToString("N")));
        var scripts=index.RootElement.GetProperty("scripts").EnumerateArray().ToDictionary(x=>Text(x,"path"),StringComparer.Ordinal);
        var references=index.RootElement.GetProperty("references").EnumerateArray().ToDictionary(x=>x.GetProperty("sourceSkillId").GetInt32());
        int done=0,skipped=0,blocked=0;bool found=false;
        foreach(var row in catalog.RootElement.GetProperty("skills").EnumerateArray())
        {
            int id=row.GetProperty("sourceSkillId").GetInt32();if(id<startSkill||(onlySkill!=0&&id!=onlySkill))continue;found=true;
            int? max=row.GetProperty("maxLevel").ValueKind==JsonValueKind.Null?null:row.GetProperty("maxLevel").GetInt32();
            int first=onlyLevel!=0?onlyLevel:1,last=onlyLevel!=0?onlyLevel:max??1;
            if(last>1000||first<1)throw new InvalidDataException("source_level_budget");
            for(int level=first;level<=last;level++)
            {
                if(done>=maximumJobs){Console.WriteLine($"bounded_batch_complete written={done} skipped={skipped} blocked={blocked}");return blocked==0?0:2;}
                string directory=SafePath(output,id.ToString(CultureInfo.InvariantCulture));Directory.CreateDirectory(directory);CheckNoLinks(directory);
                string destination=SafePath(directory,level.ToString(CultureInfo.InvariantCulture)+".json");
                if(File.Exists(destination))
                {
                    using var previous=Document(ReadBounded(destination,262144));
                    if(Text(previous.RootElement,"runIdentity")!=runIdentity)throw new InvalidDataException("output_run_identity_mismatch");
                    var prior=previous.RootElement;
                    if(Text(prior,"status")!="ok"||prior.GetProperty("schemaVersion").GetInt32()!=1||
                       Text(prior,"authority")!="source-level-records-not-execution-admission"||
                       Text(prior,"sourceCommit")!=commit||prior.GetProperty("sourceSkillId").GetInt32()!=id||prior.GetProperty("level").GetInt32()!=level)
                        throw new InvalidDataException("output_fragment_identity_mismatch");
                    RequireSha(JsonSerializer.SerializeToUtf8Bytes(prior.GetProperty("records"),Json),Text(prior,"recordsSha256"));
                    skipped++;continue;
                }
                string status="ok",reason="";object[] records=[];
                try
                {
                    if(!max.HasValue||max.Value<1||level>max.Value)throw new InvalidDataException("source_level_unavailable");
                    if(!references.TryGetValue(id,out var reference))throw new InvalidDataException("index_reference_missing");
                    string referenceStatus=Text(reference,"status");
                    if(referenceStatus!="indexed-not-downloaded-not-executed")throw new InvalidDataException(referenceStatus);
                    string scriptPath=Text(reference,"path");
                    if(!scripts.TryGetValue(scriptPath,out var source))throw new InvalidDataException("index_script_missing");
                    byte[] script=ReadBounded(SafePath(gs,scriptPath),262144);RequireBlob(script,source);
                    records=OriginalManaBatch.ReadLevel(helper,script,level,max.Value)
                        .Select(x=>(object)new{category=x.Category,index=x.Index,value=x.Value}).ToArray();
                }
                catch(Exception e) when(e is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException or InvalidOperationException)
                { status="blocked";reason=e.GetType().Name+":"+e.Message;if(reason.Length>512)reason=reason[..512];blocked++; }
                string recordsSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(records,Json));
                byte[] result=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,authority="source-level-records-not-execution-admission",runIdentity,sourceCommit=commit,sourceSkillId=id,level,status,reason,recordsSha256,records},Json);
                if(result.Length>262144)throw new InvalidDataException("output_fragment_budget");
                string temporary=SafePath(directory,Guid.NewGuid().ToString("N")+".tmp");
                using(var file=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)){file.Write(result);file.Flush(true);}
                // Failures are immutable attempts, never mistaken for completed fragments.
                string finalPath=status=="ok"?destination:SafePath(directory,level.ToString(CultureInfo.InvariantCulture)+".blocked."+Guid.NewGuid().ToString("N")+".json");
                File.Move(temporary,finalPath,false);done++;
            }
        }
        if(!found)throw new ArgumentException("requested_skill_not_in_source");
        Console.WriteLine($"complete written={done} skipped={skipped} blocked={blocked}");return blocked==0?0:2;
    }
    private static string Text(JsonElement element,string key)=>element.GetProperty(key).GetString()??throw new InvalidDataException("null:"+key);
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void RequireSha(byte[] bytes,string expected)
    {if(expected.Length!=64||!expected.All(char.IsAsciiHexDigit)||!Hash(bytes).Equals(expected,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("source_sha256_mismatch");}
    private static void RequireBlob(byte[] bytes,JsonElement identity)
    {
        string blob=Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob "+bytes.Length.ToString(CultureInfo.InvariantCulture)+"\0").Concat(bytes).ToArray())).ToLowerInvariant();
        if(bytes.Length!=identity.GetProperty("bytes").GetInt32()||blob!=Text(identity,"gitBlob"))throw new InvalidDataException("source_blob_mismatch");
    }
    private static void RequireIdentity(byte[] bytes,JsonElement identity){RequireBlob(bytes,identity);RequireSha(bytes,Text(identity,"sha256"));}
    private static JsonDocument Document(byte[] bytes)=>JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});
    private static byte[] ReadBounded(string path,int maximum)
    {
        CheckNoLinks(path);using var file=File.OpenRead(path);
        if(file.Length<1||file.Length>maximum)throw new InvalidDataException("input_byte_budget");
        byte[] bytes=new byte[checked((int)file.Length)];file.ReadExactly(bytes);return bytes;
    }
    private static bool Inside(string root,string path)=>path.Equals(root,StringComparison.OrdinalIgnoreCase)||path.StartsWith(Path.TrimEndingDirectorySeparator(root)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
    private static string SafePath(string root,string relative)
    {
        if(Path.IsPathRooted(relative)||relative.Split('/','\\').Any(x=>x is "" or "." or ".."))throw new InvalidDataException("unsafe_relative_path");
        string path=Path.GetFullPath(Path.Combine(root,relative.Replace('/',Path.DirectorySeparatorChar)));
        if(!Inside(root,path))throw new InvalidDataException("path_outside_root");CheckNoLinks(path);return path;
    }
    private static void CheckNoLinks(string path)
    {
        for(string? current=Path.GetFullPath(path);current is not null;current=Path.GetDirectoryName(current))
            if(Path.Exists(current)&&(File.GetAttributes(current)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("symlink_not_supported");
    }
}
