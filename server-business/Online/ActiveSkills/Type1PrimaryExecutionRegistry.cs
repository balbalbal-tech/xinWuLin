// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Collections.ObjectModel;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// A fixed, lazy once-per-process equivalent registration of six existing L1 capabilities.
// Semantic capability bindings preserve the existing world/receipt contract.
// Artifact formatting is not admission authority.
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
    // schema, legacy compatibility identity and capability bindings have been validated.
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
        // Caller-owned input may change concurrently. Parse the same private snapshot.
        byte[] snapshotBytes=bytes.ToArray();
        using var doc=JsonDocument.Parse(SourceAssetBytes.Json(snapshotBytes),new JsonDocumentOptions{MaxDepth=8});var root=doc.RootElement;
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
            // Required bounded audit strings remain data, not execution credentials.
            _=Text(row,"sourceSha256");_=Text(row,"tableLineSha256");
            if(runtime is null||runtime.DisplaySkillId!=display)
                throw new InvalidDataException("type1_registry_source_identity");
            // Preserve exact skill/provider/receipt ownership without sealing JSON bytes.
            var binding=id switch
            {
                35=>("luohan","NEW-luohan35-L1-real-glove-Type1-primary-v1","glove","source-initial-writes"),
                36=>("jiaye","NEW-jiaye36-L1-real-glove-Type1-primary-v1","glove","source-initial-writes"),
                38=>("weituo","NEW-weituo38-L1-real-glove-Type1-primary-v1","glove","source-initial-writes"),
                39=>("wenshu","NEW-wenshu39-L1-real-glove-Type1-primary-v1","glove","source-initial-writes"),
                41=>("daxumi","NEW-daxumi41-L1-real-glove-Type1-ID4-primary-v1","glove","existing-daxumi-witness"),
                46=>("fuhu","NEW-fuhu46-L1-real-staff-Type1-X70Z90-primary-v1","staff","source-initial-writes"),
                _=>throw new InvalidDataException("type1_registry_ownership")
            };
            if(key!=binding.Item1||Text(row,"contract")!=binding.Item2||Text(row,"snapshot")!=binding.Item3||Text(row,"defense")!=binding.Item4)
                throw new InvalidDataException("type1_registry_ownership");
            entries.Add(new(id,display,Text(row,"contract"),snapshot,defense,validate));
        }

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
