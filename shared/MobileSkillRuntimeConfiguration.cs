using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Immutable startup data. No network setter, reload API, Lua or execution constructor.
public sealed record MobileSkillSourcePin(string LocalPath,string UpstreamPath,string GitBlob,string Sha256,int Bytes);
public sealed record MobileSkillRuntimeRow(int SourceSkillId,int DisplaySkillId,int Level,string Mechanism,int TableLine,string TableLineSha256,MobileSkillSourcePin Source,int ManaCost);
internal sealed record MobileSkillExecutionTemplate(int SourceSkillId,int DisplaySkillId,int Level,string Mechanism,int TableLine,string TableLineSha256,MobileSkillSourcePin OriginalSource,MobileBladeActionDefinition Standard,MobileBladeActionDefinition Endurance);
internal sealed record MobileSkillExecutionTemplates(MobileSkillSourcePin Table,MobileSkillSourcePin Helper,MobileSkillExecutionTemplate[] Rows);
internal sealed record MobileSkillCostManifest(int SchemaVersion,string Repository,string OriginalGsCommit,string SourceProfile,string Description,MobileSkillSourcePin Table,MobileSkillSourcePin Helper,MobileSkillRuntimeRow[] Rows);
public sealed class MobileSkillRuntimeConfiguration
{
    public const string OriginalGsCommit="5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string RelativePath="config/runtime-skill-costs.json";
    private const string TemplateSha256="E8C7F7E2BAB281EB0E4161089BBCA94DCC40222458123C9939BE9DE9A1BCFA47";
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=16};
    private static readonly Lazy<MobileSkillExecutionTemplates> Templates=new(ReadTemplates);
    private static readonly object StartupGate=new();
    private static MobileSkillRuntimeConfiguration? startup;
    public static bool IsInitialized{get{lock(StartupGate)return startup is not null;}}
    public static MobileSkillRuntimeConfiguration Current{get{lock(StartupGate)return startup??=Load(Path.Combine(AppContext.BaseDirectory,RelativePath));}}
    // The Godot entry point resolves its explicit external deployment path before
    // constructing presentation/network objects. A different second load fails.
    public static void InitializeFromFile(string path)
    {
        var candidate=Load(path);
        lock(StartupGate){if(startup is not null&&startup.Identity!=candidate.Identity)throw new InvalidDataException("skill_cost_configuration_already_loaded");startup??=candidate;}
    }
    public string Identity{get;}
    public string SourceProfile{get;}
    public string Description{get;}
    public string ConfigurationPath{get;}
    public MobileSkillSourcePin Table{get;}
    public MobileSkillSourcePin Helper{get;}
    public IReadOnlyList<MobileSkillRuntimeRow> Rows{get;}
    private MobileSkillRuntimeConfiguration(MobileSkillCostManifest value,string identity,string path)
    {Identity=identity;SourceProfile=value.SourceProfile;Description=value.Description;Table=value.Table;Helper=value.Helper;Rows=Array.AsReadOnly(value.Rows.ToArray());ConfigurationPath=path;}
    public static MobileSkillRuntimeConfiguration Load(string path)
    {
        path=Path.GetFullPath(path);
        if(!File.Exists(path))throw new InvalidDataException("skill_cost_configuration_missing");
        var info=new FileInfo(path);if(info.Length is <=0 or >65536)throw new InvalidDataException("skill_cost_configuration_size");
        var bytes=File.ReadAllBytes(path);return Parse(bytes,path);
    }
    public static MobileSkillRuntimeConfiguration Parse(byte[] bytes,string sourceLabel="validated-memory-input")
    {
        if(bytes.Length is <=0 or >65536)throw new InvalidDataException("skill_cost_configuration_size");
        try
        {
            using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});Unique(document.RootElement);
            var value=JsonSerializer.Deserialize<MobileSkillCostManifest>(bytes,Json)??throw new InvalidDataException("skill_cost_configuration_shape");
            var owned=Templates.Value;
            if(value.SchemaVersion!=1||value.Repository!="balbalbal-tech/gs"||value.OriginalGsCommit!=OriginalGsCommit||value.SourceProfile is not("original-gs" or "NEW-test-variant")||value.Description is not{Length:>0 and <=256}||value.Table!=owned.Table||value.Helper!=owned.Helper||value.Rows is null||value.Rows.Length!=owned.Rows.Length)throw new InvalidDataException("skill_cost_configuration_header");
            if(value.Rows.Any(r=>r is null)||value.Rows.Select(r=>r.SourceSkillId).Distinct().Count()!=value.Rows.Length)throw new InvalidDataException("skill_cost_configuration_duplicate");
            foreach(var row in value.Rows)
            {
                var basis=owned.Rows.SingleOrDefault(x=>x.SourceSkillId==row.SourceSkillId);
                if(basis is null||row.DisplaySkillId!=basis.DisplaySkillId||row.Level!=basis.Level||row.Mechanism!=basis.Mechanism||row.TableLine!=basis.TableLine||row.TableLineSha256!=basis.TableLineSha256||row.ManaCost is <1 or >1000000)throw new InvalidDataException("skill_cost_configuration_capability");
                var pin=row.Source;
                if(pin is null||pin.LocalPath!=basis.OriginalSource.LocalPath||pin.UpstreamPath!=basis.OriginalSource.UpstreamPath||pin.Bytes is <=0 or >262144||!Hex(pin.Sha256,64)||!Hex(pin.GitBlob,40))throw new InvalidDataException("skill_cost_configuration_source");
                if(value.SourceProfile=="original-gs"&&(pin!=basis.OriginalSource||row.ManaCost!=basis.Standard.ManaCost))throw new InvalidDataException("skill_cost_configuration_original_claim");
            }
            return new(value,Convert.ToHexString(SHA256.HashData(bytes)),sourceLabel);
        }
        catch(JsonException e){throw new InvalidDataException("skill_cost_configuration_json",e);}
    }
    internal static MobileSkillExecutionTemplate Template(int source)=>Templates.Value.Rows.Single(x=>x.SourceSkillId==source);
    private static MobileSkillExecutionTemplates ReadTemplates()
    {
        using var stream=typeof(MobileSkillRuntimeConfiguration).Assembly.GetManifestResourceStream("MobileSkillRuntime.ExecutionTemplates")??throw new InvalidDataException("skill_cost_execution_templates_missing");
        using var buffer=new MemoryStream();stream.CopyTo(buffer);var bytes=buffer.ToArray();
        if(Convert.ToHexString(SHA256.HashData(bytes))!=TemplateSha256)throw new InvalidDataException("skill_cost_execution_templates_identity");
        return JsonSerializer.Deserialize<MobileSkillExecutionTemplates>(bytes,Json)??throw new InvalidDataException("skill_cost_execution_templates_shape");
    }
    private static bool Hex(string? value,int n)=>value is not null&&value.Length==n&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static void Unique(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.Ordinal);foreach(var p in value.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("skill_cost_configuration_duplicate_property");Unique(p.Value);}}
        else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())Unique(item);
    }
}
