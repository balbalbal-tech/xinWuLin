using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// A fixed, lazy once-per-process equivalent registration of six existing L1 capabilities.
// The byte seal deliberately prohibits profile edits without a future versioned
// world/receipt identity design. This is NOT arbitrary source-table admission.
internal sealed class Type1PrimaryExecutionRegistry
{
    internal const string ResourceName="Type1Primary.ExecutionRegistry";
    internal const string Sha256="22d0f3e4fe4afea855b80dcf0d065a74b1368324e942763322ab7e641ea465cf";
    private const int MaximumBytes=16384;
    private static readonly Lazy<Type1PrimaryExecutionRegistry> Loaded=new(Load);
    internal static Type1PrimaryExecutionRegistry Current=>Loaded.Value;
    internal sealed record Entry(int SourceId,int DisplayId,string Contract,
        Type1PrimaryExecutionPlan.SnapshotKind Snapshot,Type1PrimaryExecutionPlan.DefenseKind Defense,Action ValidateSource);
    internal IReadOnlyList<Entry> Entries{get;}
    private Type1PrimaryExecutionRegistry(Entry[] entries)=>Entries=Array.AsReadOnly(entries);
    // Code binds capabilities, never IDs. Data selects them only after its closed
    // schema, source identity and fixed-equivalence seal have all been validated.
    private static readonly IReadOnlyDictionary<string,Action> Validators=new ReadOnlyDictionary<string,Action>(new Dictionary<string,Action>(StringComparer.Ordinal)
    {
        ["luohan"]=LuohanRootCombatArithmetic.ValidateSource,
        ["jiaye"]=JiayeRootCombatArithmetic.ValidateSource,
        ["weituo"]=WeituoRootCombatArithmetic.ValidateSource,
        ["wenshu"]=WenshuRootCombatArithmetic.ValidateSource,
        ["daxumi"]=DaxumiRootCombatArithmetic.ValidateSource,
        ["fuhu"]=FuhuRootCombatArithmetic.ValidateSource
    });
    private static Type1PrimaryExecutionRegistry Load()
    {
        using var stream=typeof(Type1PrimaryExecutionRegistry).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("type1_registry_resource_missing");
        using var bytes=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))!=0)
        {if(bytes.Length+count>MaximumBytes)throw new InvalidDataException("type1_registry_size");bytes.Write(buffer,0,count);}
        return Parse(bytes.ToArray());
    }
    internal static Type1PrimaryExecutionRegistry Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("type1_registry_size");
        // Caller-owned input may change concurrently. Parse and seal the same private snapshot.
        byte[] snapshotBytes=bytes.ToArray();
        using var doc=JsonDocument.Parse(snapshotBytes,new JsonDocumentOptions{MaxDepth=8});var root=doc.RootElement;
        Fields(root,"schemaVersion","purpose","entries");
        if(root.GetProperty("schemaVersion").GetInt32()!=1||Text(root,"purpose")!="fixed-equivalent-six-type1-primary-registration-no-new-skill-admission")
            throw new InvalidDataException("type1_registry_header");
        var rows=root.GetProperty("entries");
        if(rows.ValueKind!=JsonValueKind.Array||rows.GetArrayLength()!=6)throw new InvalidDataException("type1_registry_count");
        var entries=new List<Entry>();var ids=new HashSet<int>();var validators=new HashSet<string>(StringComparer.Ordinal);
        foreach(var row in rows.EnumerateArray())
        {
            Fields(row,"sourceSkillId","displaySkillId","level","contract","snapshot","defense","sourceValidator","sourceSha256","tableLineSha256");
            int id=row.GetProperty("sourceSkillId").GetInt32(),display=row.GetProperty("displaySkillId").GetInt32();
            if(id<1||!ids.Add(id)||row.GetProperty("level").GetInt32()!=1)throw new InvalidDataException("type1_registry_entry_domain");
            string key=Text(row,"sourceValidator");
            if(!Validators.TryGetValue(key,out var validate)||!validators.Add(key))throw new InvalidDataException("type1_registry_capability");
            var snapshot=Text(row,"snapshot") switch
            {"glove"=>Type1PrimaryExecutionPlan.SnapshotKind.Glove,"staff"=>Type1PrimaryExecutionPlan.SnapshotKind.Staff,_=>throw new InvalidDataException("type1_registry_snapshot")};
            var defense=Text(row,"defense") switch
            {"source-initial-writes"=>Type1PrimaryExecutionPlan.DefenseKind.SourceInitialWrites,"existing-daxumi-witness"=>Type1PrimaryExecutionPlan.DefenseKind.ExistingDaxumiWitness,_=>throw new InvalidDataException("type1_registry_defense")};
            var runtime=MobileSkillRuntimeConfiguration.Current.Rows.SingleOrDefault(r=>r.SourceSkillId==id&&r.Level==1);
            if(runtime is null||runtime.DisplaySkillId!=display||runtime.Source.Sha256!=Text(row,"sourceSha256")||runtime.TableLineSha256!=Text(row,"tableLineSha256"))
                throw new InvalidDataException("type1_registry_source_identity");
            entries.Add(new(id,display,Text(row,"contract"),snapshot,defense,validate));
        }
        // No candidate becomes executable, even transiently, before the full seal.
        if(!Convert.ToHexString(SHA256.HashData(snapshotBytes)).Equals(Sha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("type1_registry_fixed_equivalence");
        return new(entries.ToArray());
    }
    private static string Text(JsonElement e,string name)=>e.GetProperty(name).ValueKind==JsonValueKind.String&&e.GetProperty(name).GetString() is{Length:>0 and <=256} s
        ?s:throw new InvalidDataException("type1_registry_text");
    private static void Fields(JsonElement e,params string[] expected)
    {
        if(e.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("type1_registry_object");
        var actual=e.EnumerateObject().Select(p=>p.Name).ToArray();
        if(actual.Length!=expected.Length||actual.Distinct(StringComparer.Ordinal).Count()!=actual.Length||actual.Except(expected,StringComparer.Ordinal).Any())
            throw new InvalidDataException("type1_registry_fields");
    }
}
