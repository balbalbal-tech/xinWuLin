using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

// Explicit NEW adapter input, not recovered original global task interception.
// Origin is mandatory: a role/name never selects the first runtime NPC.
internal sealed record SourceFixedTaskContactBinding(string NpcKey,string OriginIdentitySha256,
    string TypedPlanIdentitySha256,string TemplateIdentitySha256,string ScriptRawHex,int SourceMapId,
    string RegionPath,string RegionSha256,int RecordIndex,string RecordSha256,string TemplateKey,string Name);
internal sealed record SourceFixedTaskContactConfiguration(int Version,string Profile,
    string SourceInventorySha256,string FixedPlanSha256,string TaskCatalogIdentity,
    SourceFixedTaskContactBinding[] Bindings,string CoverageMode="complete-map");
internal sealed record SourceFixedTaskContactCapability(string NpcKey,string Name,
    string OriginIdentitySha256,string TypedPlanIdentitySha256,string TemplateIdentitySha256,
    string ScriptRawHex,int SourceMapId,IReadOnlyList<int> AcceptTasks,IReadOnlyList<int> FinishTasks);

// Pure compile-time capability: NOT a live contact proof or permission to call Store.
internal sealed class SourceFixedTaskContactCatalog
{
    internal const string Profile="NEW-explicit-gs100-task261-263-contact-v1";
    private const string TalkHash="ead81f132e327080f33e9c05688397c3a63afa784f8b88c34e343a8961677dfb";
    internal const string CompleteMap="complete-map";
    internal const string ExplicitInstances="NEW-explicit-selected-instances-only-v1";
    internal string CoverageMode {get;}
    internal IReadOnlyList<string> MissingRegions {get;}
    internal bool ClaimsWholeMapUniqueness=>CoverageMode==CompleteMap;
    internal string Identity {get;}
    internal IReadOnlyList<SourceFixedTaskContactCapability> Capabilities {get;}
    private readonly IReadOnlyDictionary<string,SourceFixedAdmission> admissions;
    private SourceFixedTaskContactCatalog(string identity,SourceFixedTaskContactCapability[] caps,Dictionary<string,SourceFixedAdmission> source,string coverage,string[] missing)
    {CoverageMode=coverage;MissingRegions=Array.AsReadOnly(missing);Identity=identity;Capabilities=Array.AsReadOnly(caps);admissions=new ReadOnlyDictionary<string,SourceFixedAdmission>(source);}

    internal SourceFixedTaskContactCapability RequireExactAdmission(SourceFixedAdmission admission)
    {
        ArgumentNullException.ThrowIfNull(admission);
        if(!admissions.TryGetValue(admission.Plan.OriginIdentitySha256,out var held)||!ReferenceEquals(held,admission))
            throw Bad("admission_owner");
        return Capabilities.Single(c=>c.OriginIdentitySha256==admission.Plan.OriginIdentitySha256);
    }

    // null means default read-only, with no new authority created.
    internal static SourceFixedTaskContactCatalog? Compile(SourceFixedTaskContactConfiguration? config,
        SourceFixedPopulationPlan population,StarterStoryMobileV2Catalog tasks,string resourceRoot)
    {
        if(config is null)return null;
        // Snapshot caller-owned collections before validation or identity derivation.
        // Binding records contain only immutable strings and value types; clone each
        // record as well so no caller-owned container or nested object is retained.
        var supplied=config.Bindings;
        if(supplied is null||supplied.Length is <1 or >2)throw Bad("configuration");
        var bindings=(SourceFixedTaskContactBinding[])supplied.Clone();
        for(int i=0;i<bindings.Length;i++)
            bindings[i]=bindings[i] is {} binding ? binding with{} : null!;
        config=config with{Bindings=bindings};
        ArgumentNullException.ThrowIfNull(population);ArgumentNullException.ThrowIfNull(tasks);
        if(config.Version!=1||config.Profile!=Profile||config.SourceInventorySha256!=population.SourceInventorySha256||
            config.FixedPlanSha256!=population.IdentitySha256||config.TaskCatalogIdentity!=tasks.Identity||
            config.Bindings is null||config.Bindings.Length is <1 or >2||config.CoverageMode is not(CompleteMap or ExplicitInstances))
            throw Bad("configuration");
        if(config.CoverageMode==CompleteMap&&population.MissingRegions.Count!=0)throw Bad("incomplete_source_coverage");
        string[] missing=population.MissingRegions.Order(StringComparer.Ordinal).ToArray();
        // Whole source script identity is checked; its original switch/trigger/native
        // dispatch are not executed or claimed. This reviewed profile only allows100.
        byte[] talk=ReadTaskMapSource(Path.Combine(resourceRoot,"original/script/task/global_task/npc_talk.lua"));
        if(talk.Length!=2238||Hash(talk)!=TalkHash)throw Bad("task_map_source");
        var admission=tasks.Story.SourceAdmission??throw Bad("task_source_missing");
        int[] allowed=tasks.Story.Definitions.Keys.Where(id=>tasks.Capability(id)=="").Order().ToArray();
        if(!allowed.SequenceEqual(new[]{261,262,263}))throw Bad("admitted_task_scope");
        var keys=new HashSet<string>(StringComparer.Ordinal);var origins=new HashSet<string>(StringComparer.Ordinal);
        var caps=new List<SourceFixedTaskContactCapability>();var entries=new Dictionary<string,SourceFixedAdmission>(StringComparer.Ordinal);
        foreach(var binding in config.Bindings)
        {
            if(binding is null||!keys.Add(binding.NpcKey)||!origins.Add(binding.OriginIdentitySha256))throw Bad("duplicate_binding");
            var role=tasks.Role(binding.NpcKey)??throw Bad("role");
            var matching=population.Entries.Where(e=>e.Plan?.OriginIdentitySha256==binding.OriginIdentitySha256).ToArray();
            if(matching.Length!=1||matching[0].Preallocation is not{} allocated||matching[0].Plan is not{} plan)throw Bad("origin_not_ready");
            if(plan.Template.Map.SourceGsMapId!=100||binding.SourceMapId!=100||plan.Template.Map.RevisionSha1!=StarterStoryCatalog.SourceCommit||
                plan.Template.Map.IdentitySha256!=config.SourceInventorySha256||plan.IdentitySha256!=binding.TypedPlanIdentitySha256||
                plan.Template.IdentitySha256!=binding.TemplateIdentitySha256||plan.ScriptRawHex!=binding.ScriptRawHex||
                plan.ScriptRawHex.Length==0||plan.DisplayName!=role.Name||plan.DisplayName!=binding.Name||
                plan.Region.VirtualPath!=binding.RegionPath||plan.Region.Sha256!=binding.RegionSha256||
                plan.RecordIndex!=binding.RecordIndex||plan.RecordSha256!=binding.RecordSha256||plan.Template.Key!=binding.TemplateKey)throw Bad("source_binding");
            // Complete-map mode asserts uniqueness. Selected-instance mode asserts no
            // whole-map uniqueness: only the exact explicitly supplied origin is bound.
            if(config.CoverageMode==CompleteMap&&population.Entries.Count(e=>e.Plan?.DisplayName==role.Name)!=1)throw Bad("ambiguous_name");
            byte[] script=Convert.FromHexString(plan.ScriptRawHex);
            if(script.Length<2||script[^1]!=0||script.AsSpan(0,script.Length-1).IndexOf((byte)0)>=0)throw Bad("script_path");
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            string path=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(script[..^1]);
            if(!path.StartsWith("\\script\\",StringComparison.Ordinal)||!path.EndsWith(".lua",StringComparison.Ordinal)||path.Split('\\').Any(p=>p is "." or ".."))throw Bad("script_path");
            var accepts=new List<int>();var finishes=new List<int>();
            foreach(int id in allowed)
            {
                var d=tasks.Story.Definitions[id];
                var sourceRows=admission.Tables["main"].Where(r=>r.Id==id).ToArray();
                if(sourceRows.Length!=1||d.SourceOrigin!="original-gs-pinned"||sourceRows[0].Cells.Count<5)throw Bad("task_row");
                var row=sourceRows[0];
                if(d.FromKey==binding.NpcKey){if(row.Cells[3]!=plan.DisplayName)throw Bad("giver_name");accepts.Add(id);}
                if(d.ToKey==binding.NpcKey){if(row.Cells[4]!=plan.DisplayName)throw Bad("recipient_name");finishes.Add(id);}
            }
            if(accepts.Count+finishes.Count==0)throw Bad("role_without_tasks");
            caps.Add(new(binding.NpcKey,plan.DisplayName,plan.OriginIdentitySha256,plan.IdentitySha256,
                plan.Template.IdentitySha256,plan.ScriptRawHex,100,accepts.AsReadOnly(),finishes.AsReadOnly()));
            entries.Add(plan.OriginIdentitySha256,allocated);
        }
        var requiredRoles=allowed.SelectMany(id=>new[]{tasks.Story.Definitions[id].FromKey,tasks.Story.Definitions[id].ToKey}).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
        if(!keys.Order(StringComparer.Ordinal).SequenceEqual(requiredRoles))throw Bad("incomplete_contact_set");
        var ordered=caps.OrderBy(c=>c.OriginIdentitySha256,StringComparer.Ordinal).ToArray();
        string identity=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Profile,config.SourceInventorySha256,config.FixedPlanSha256,
            config.TaskCatalogIdentity,config.CoverageMode,MissingRegions=missing,TaskMapSource=TalkHash,Capabilities=ordered}));
        return new(identity,ordered,entries,config.CoverageMode,missing);
    }
    private static byte[] ReadTaskMapSource(string path)
    {
        const int expectedLength=2238;
        // One handle, bounded allocation/read, then EOF and content identity checks.
        // Never check a pathname and reopen it: replacement cannot change this handle.
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length!=expectedLength)throw Bad("task_map_source");
        byte[] bytes=new byte[expectedLength];
        int consumed=0;
        while(consumed<bytes.Length)
        {
            int count=stream.Read(bytes,consumed,bytes.Length-consumed);
            if(count==0)throw Bad("task_map_source");
            consumed+=count;
        }
        if(stream.ReadByte()!=-1)throw Bad("task_map_source");
        return bytes;
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Bad(string code)=>new("fixed_task_contact_"+code);
}
