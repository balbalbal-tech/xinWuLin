using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// QA admission only. This class cannot send requests, load code or choose a new
// policy from a manifest. All resources are explicit caller-bound local inputs.
internal sealed record CombatTestBatchInputIdentity(string Role,int Bytes,string Sha256);
internal sealed record CombatTestBatchRouteStep(int BeforeSkillId,string AnchorModel,string Kind);
internal sealed record CombatTestBatchWeapon(string Action,int Genre,int Detail,int Particular,int EquipmentSlot,int EffectiveWeaponType);
internal sealed record CombatTestBatchSkill(int SkillId,int Level,int SlotIndex,string TargetModel,string Presentation,
    string Name,int FactionId,int RouteId,int SourceMaxLevel,int WeaponMask,float Range,string IconStatus,string IconKey);
internal sealed class CombatTestSkillBatchManifest
{
    internal const string Schema="real-field-skill-batch-route-v2";
    internal const string RegisteredPolicy="new-source-monster-single-impact-five-models-v2";
    internal const string CoverageIndexIdentity="d9fe70bbc7abc334ae9e6f592259375140b948705df108e1deeffa6dffbc7d0d";
    internal const string WireCatalogIdentity="866cfb0c38432639aad28a1ed7afb10a82754fa82be2fba8e49312af5bb14f3e";
    internal const string RulesIdentity="0218a2498d1efd10d4fc62e2cc3baba8c1a710202c04d30a84481b9c3d8618cb";
    internal const string ItemCatalogIdentity="206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649";
    internal const int MaximumManifestBytes=32768;
    private static readonly int[] Limits=[MaximumManifestBytes,65536,8*1024*1024,65536];
    private static readonly string[] Roles=["batch-manifest","coverage-index","coverage-data","item-catalog"];
    private static readonly HashSet<string> TargetModels=new(StringComparer.Ordinal)
        {"monster_10025","monster_10026","monster_10027","monster_10019","monster_10023"};
    private readonly byte[][] _buffers;
    private readonly string[]? _paths;
    internal string ManifestSha256=>Inputs[0].Sha256;
    internal ReadOnlyCollection<CombatTestBatchInputIdentity> Inputs{get;}
    internal ReadOnlyCollection<CombatTestBatchSkill> Skills{get;}
    internal ReadOnlyCollection<string> OrderedActions{get;}
    internal ReadOnlyCollection<CombatTestBatchRouteStep> RouteSteps{get;}
    internal int ExpectedBusinessMutations=>OrderedActions.Count+RouteSteps.Count;
    internal CombatTestBatchWeapon Weapon{get;}
    internal int AdmittedCatalogSkillCount=>136;
    internal bool OneActualAttempt=>true;
    private CombatTestSkillBatchManifest(byte[][] buffers,string[]? paths,CombatTestBatchSkill[] skills,
        string[] actions,CombatTestBatchWeapon weapon,CombatTestBatchRouteStep[] routes)
    {
        _buffers=buffers;_paths=paths;Skills=Array.AsReadOnly(skills);OrderedActions=Array.AsReadOnly(actions);Weapon=weapon;RouteSteps=Array.AsReadOnly(routes);
        Inputs=Array.AsReadOnly(buffers.Select((b,i)=>new CombatTestBatchInputIdentity(Roles[i],b.Length,Digest(b))).ToArray());
    }
    internal static CombatTestSkillBatchManifest LoadFiles(string manifest,string coverageIndex,string coverage,string items)
    {
        string[] paths=[manifest,coverageIndex,coverage,items];
        byte[][] buffers=paths.Select((p,i)=>ReadOnce(p,Limits[i])).ToArray();
        return Parse(buffers,paths.Select(Path.GetFullPath).ToArray());
    }
    // Pure boundary tests call the identical parser with copied buffers. Neither
    // the caller nor a returned record can mutate the admitted manifest bytes.
    internal static CombatTestSkillBatchManifest LoadBuffers(byte[] manifest,byte[] coverageIndex,byte[] coverage,byte[] items)
    {
        byte[][] input=[manifest,coverageIndex,coverage,items];
        if(input.Where((b,i)=>b is null||b.Length==0||b.Length>Limits[i]).Any())throw Bad("input_size");
        return Parse(input.Select(b=>b.ToArray()).ToArray(),null);
    }
    internal void VerifyFrozenInputs()
    {
        for(int i=0;i<_buffers.Length;i++)
        {
            if(Digest(_buffers[i])!=Inputs[i].Sha256)throw Bad("admitted_buffer_changed");
            if(_paths is not null)
            {
                byte[] actual=ReadOnce(_paths[i],Limits[i]);
                if(actual.Length!=_buffers[i].Length||!actual.AsSpan().SequenceEqual(_buffers[i]))throw Bad("bound_input_changed");
            }
        }
    }
    private static byte[] ReadOnce(string path,int maximum)
    {
        if(string.IsNullOrWhiteSpace(path)||!Path.IsPathFullyQualified(Path.GetFullPath(path)))throw Bad("input_path");
        var info=new FileInfo(path);
        if(!info.Exists||info.LinkTarget is not null||info.Length<=0||info.Length>maximum)throw Bad("input_size_or_link");
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        int length=checked((int)stream.Length);if(length<=0||length>maximum)throw Bad("input_size");
        byte[] data=new byte[length];stream.ReadExactly(data);
        if(stream.ReadByte()!=-1||stream.Length!=length)throw Bad("input_changed_during_read");
        return data;
    }
    private static CombatTestSkillBatchManifest Parse(byte[][] bytes,string[]? paths)
    {
        if(Digest(bytes[1])!=CoverageIndexIdentity||Digest(bytes[3])!=ItemCatalogIdentity)throw Bad("compiled_source_identity");
        using var index=Document(bytes[1]);using var coverage=Document(bytes[2]);using var items=Document(bytes[3]);
        if(Text(index.RootElement,"schema",64)!="skill-batch-public-source-index-v1"||
            Text(index.RootElement,"skillCatalogSha256",64)!=WireCatalogIdentity||Text(index.RootElement,"rulesSha256",64)!=RulesIdentity)
            throw Bad("public_source_index_contract");
        var itemRows=index.RootElement.GetProperty("files").EnumerateArray().Where(x=>Text(x,"role",32)=="item-catalog").ToArray();
        if(itemRows.Length!=1||Text(itemRows[0],"sha256",64)!=Digest(bytes[3])||Number(itemRows[0],"bytes")!=bytes[3].Length)
            throw Bad("public_item_catalog_identity");
        var dataRows=index.RootElement.GetProperty("files").EnumerateArray().Where(x=>x.GetProperty("path").GetString()=="COVERAGE.json").ToArray();
        if(dataRows.Length!=1||Text(dataRows[0],"sha256",64)!=Digest(bytes[2])||Number(dataRows[0],"bytes")!=bytes[2].Length)throw Bad("coverage_data_identity");
        var catalog=coverage.RootElement;
        if(Text(catalog,"schema",64)!="all-gs-skills-coverage-v1"||Text(catalog.GetProperty("sourceProvenance"),"generatedCatalogContentDigest",64)!=WireCatalogIdentity)throw Bad("coverage_catalog_identity");
        var rows=catalog.GetProperty("rows").EnumerateArray().ToArray();
        if(rows.Length!=1245||rows.Select(x=>Number(x,"skillId")).Distinct().Count()!=1245)throw Bad("coverage_cohort");
        var admitted=new Dictionary<int,JsonElement>();
        foreach(var row in rows)
        {
            int type=Number(row,"sourceType"),target=Number(row,"sourceTargetType"),damage=Number(row,"sourceDamageType"),range=Number(row,"sourceUseRange");
            bool executable=Text(row,"classification",64)=="root-candidate"&&type==1&&target==2&&damage is 0 or 1 or 2&&range>0;
            var host=row.GetProperty("host");if(Boolean(host,"executableProxy")!=executable)throw Bad("coverage_policy_disagreement");
            if(!executable)continue;
            if(Text(host,"executionKind",64)!="NEW_single_impact_proxy"||Text(host,"unavailableCode",128)!=""||host.GetProperty("implementationBlockers").GetArrayLength()!=0)throw Bad("unregistered_source_policy");
            float expected=Math.Clamp(range/100f,.5f,12f),observed=host.GetProperty("range").GetSingle();
            if(!float.IsFinite(observed)||MathF.Abs(expected-observed)>0.00001f)throw Bad("source_range");
            int mask=Number(row,"weaponMask");int[] actual=host.GetProperty("allowedWeaponTypes").EnumerateArray().Select(Number).ToArray();
            int[] allowed=Enumerable.Range(0,15).Append(-1).Where(x=>WeaponAllowed(mask,x)).ToArray();
            if(!actual.SequenceEqual(allowed))throw Bad("source_weapon_mask");
            admitted.Add(Number(row,"skillId"),row);
        }
        if(admitted.Count!=136)throw Bad("registered_proxy_count");
        // Exact Saved grant identities come from the separately pinned real item
        // catalog; the manifest can select one registered item, never a path.
        var weapons=items.RootElement.GetProperty("items").EnumerateArray()
            .Where(x=>Number(x,"genre")==0&&Number(x,"equipmentSlot")==2).ToArray();
        if(weapons.Length!=15||weapons.Select(x=>Number(x,"detail")).Order().SequenceEqual(Enumerable.Range(0,15)) is false)throw Bad("registered_weapon_catalog");
        using var input=Document(bytes[0]);var root=input.RootElement;
        Exact(root,"schema","coverageIndexSha256","skillCatalogSha256","rulesSha256","policyId","skills","weaponTransition","orderedActions","oneActualAttempt","routeSteps");
        if(Text(root,"schema",64)!=Schema||Text(root,"coverageIndexSha256",64)!=CoverageIndexIdentity||Text(root,"skillCatalogSha256",64)!=WireCatalogIdentity||Text(root,"rulesSha256",64)!=RulesIdentity||Text(root,"policyId",128)!=RegisteredPolicy||!Boolean(root,"oneActualAttempt"))throw Bad("manifest_policy_identity");
        var w=root.GetProperty("weaponTransition");Exact(w,"action","genre","detail","particular","equipmentSlot");
        string action=Text(w,"action",16);int genre=Number(w,"genre"),detail=Number(w,"detail"),particular=Number(w,"particular"),slot=Number(w,"equipmentSlot");
        if(slot!=2||genre<0||detail<0||particular<0)throw Bad("weapon_transition_shape");
        int effective;
        if(action=="none")
        {if(genre!=0||detail!=0||particular!=0)throw Bad("none_transition_unused_fields");effective=2;}
        else if(action=="equip")
        {
            if(!weapons.Any(x=>Number(x,"genre")==genre&&Number(x,"detail")==detail&&Number(x,"particular")==particular))throw Bad("unregistered_equipment");
            if(detail==2)throw Bad("default_saved_sword_requires_none_transition");
            effective=detail;
        }
        else if(action=="unequip")
        {if(genre!=0||detail!=2||particular!=14219)throw Bad("unequip_must_name_default_saved_sword");effective=-1;}
        else throw Bad("unregistered_weapon_transition");
        var array=root.GetProperty("skills");if(array.ValueKind!=JsonValueKind.Array||array.GetArrayLength()is <1 or >3)throw Bad("skill_count");
        var skills=new List<CombatTestBatchSkill>();var ids=new HashSet<int>();var slots=new HashSet<int>();var models=new HashSet<string>(StringComparer.Ordinal);
        foreach(var requested in array.EnumerateArray())
        {
            Exact(requested,"skillId","level","slotIndex","targetModel","presentation");
            int id=Number(requested,"skillId"),level=Number(requested,"level"),s=Number(requested,"slotIndex");
            string model=Text(requested,"targetModel",64),presentation=Text(requested,"presentation",64);
            if(!ids.Add(id)||!slots.Add(s)||!models.Add(model))throw Bad("duplicate_skill_slot_or_target");
            if(level!=1||s is <0 or >2||!TargetModels.Contains(model)||!admitted.TryGetValue(id,out var source))throw Bad("unregistered_skill_level_slot_or_target");
            if(Number(source,"sourceMaxLevel")<level||Number(source,"learnAllGrantedLevel")!=1||Number(source,"requestedLevel")!=1||!WeaponAllowed(Number(source,"weaponMask"),effective))throw Bad("skill_weapon_or_level");
            string expectedPresentation=id==35?"original35-restricted":id==36?"original36-restricted":id==39?"original39-white-impact":"receipt-watermark-only";
            if(presentation!=expectedPresentation)throw Bad("unregistered_presentation_strategy");
            var icon=source.GetProperty("icon");string key=icon.TryGetProperty("iconKey",out var iconKey)&&iconKey.ValueKind==JsonValueKind.String?iconKey.GetString()!:"";
            skills.Add(new(id,level,s,model,presentation,Text(source,"name",128),Number(source,"factionId"),Number(source,"routeId"),Number(source,"sourceMaxLevel"),Number(source,"weaponMask"),source.GetProperty("host").GetProperty("range").GetSingle(),Text(icon,"status",128),key));
        }
        var wanted=new List<string>{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out"};
        if(action!="none")wanted.Add(action);wanted.AddRange(Enumerable.Repeat("cast-skill",skills.Count));wanted.Add("travel-return");
        var declared=root.GetProperty("orderedActions");if(declared.ValueKind!=JsonValueKind.Array||declared.GetArrayLength()!=wanted.Count)throw Bad("action_count");
        string[] actions=declared.EnumerateArray().Select(x=>Text(x,32)).ToArray();if(!actions.SequenceEqual(wanted))throw Bad("action_order");
        var routeArray=root.GetProperty("routeSteps");
        if(routeArray.ValueKind!=JsonValueKind.Array||routeArray.GetArrayLength()<skills.Count||routeArray.GetArrayLength()>skills.Count*2)throw Bad("route_count");
        var routes=new List<CombatTestBatchRouteStep>();int cursor=0;
        foreach(var skill in skills)
        {
            int group=0;bool approached=false;var usedAnchors=new HashSet<string>(StringComparer.Ordinal);
            while(cursor<routeArray.GetArrayLength())
            {
                var step=routeArray[cursor];Exact(step,"beforeSkillId","anchorModel","kind");
                int before=Number(step,"beforeSkillId");if(before!=skill.SkillId)break;
                string anchor=Text(step,"anchorModel",64),kind=Text(step,"kind",32);
                if(++group>2||approached||!TargetModels.Contains(anchor)||!usedAnchors.Add(anchor)||kind is not("transit" or "approach"))throw Bad("route_shape");
                if(kind=="approach"){if(anchor!=skill.TargetModel)throw Bad("route_approach_target");approached=true;}
                else if(anchor==skill.TargetModel)throw Bad("route_transit_is_not_approach");
                routes.Add(new(before,anchor,kind));cursor++;
            }
            if(!approached)throw Bad("route_missing_final_approach");
        }
        if(cursor!=routeArray.GetArrayLength())throw Bad("route_skill_order");
        return new(bytes,paths,skills.ToArray(),actions,new(action,genre,detail,particular,slot,effective),routes.ToArray());
    }
    private static bool WeaponAllowed(int mask,int type)=>mask==-1||type is >=0 and <=14&&(mask&(1<<type))!=0||type==-1&&(mask&(1<<15))!=0;
    private static JsonDocument Document(byte[] bytes)
    {
        try
        {
            _=new UTF8Encoding(false,true).GetString(bytes);
            var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{AllowTrailingCommas=false,CommentHandling=JsonCommentHandling.Disallow,MaxDepth=32});
            try{NoDuplicateProperties(doc.RootElement);return doc;}catch{doc.Dispose();throw;}
        }
        catch(JsonException e){throw Bad("invalid_json",e);}catch(DecoderFallbackException e){throw Bad("invalid_utf8",e);}
    }
    private static void NoDuplicateProperties(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {var seen=new HashSet<string>(StringComparer.Ordinal);foreach(var p in value.EnumerateObject()){if(!seen.Add(p.Name))throw Bad("duplicate_json_property");NoDuplicateProperties(p.Value);}}
        else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())NoDuplicateProperties(item);
    }
    private static void Exact(JsonElement value,params string[] keys)
    {if(value.ValueKind!=JsonValueKind.Object||!value.EnumerateObject().Select(x=>x.Name).ToHashSet(StringComparer.Ordinal).SetEquals(keys))throw Bad("unknown_or_missing_property");}
    private static int Number(JsonElement owner,string name)=>Number(owner.GetProperty(name));
    private static int Number(JsonElement value)
    {
        if(value.ValueKind!=JsonValueKind.Number)throw Bad("integer_required");string raw=value.GetRawText();
        if(raw.Length>11||raw.Any(c=>!(c is >= '0' and <= '9')&&c!='-')||!int.TryParse(raw,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int n))throw Bad("integer_required");
        return n;
    }
    private static string Text(JsonElement owner,string name,int maximum)=>Text(owner.GetProperty(name),maximum);
    private static string Text(JsonElement value,int maximum)
    {if(value.ValueKind!=JsonValueKind.String)throw Bad("string_required");string s=value.GetString()!;if(s.Length>maximum||s.Any(char.IsControl))throw Bad("string_domain");return s;}
    private static bool Boolean(JsonElement owner,string name)
    {var value=owner.GetProperty(name);if(value.ValueKind is not(JsonValueKind.True or JsonValueKind.False))throw Bad("boolean_required");return value.GetBoolean();}
    private static string Digest(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Bad(string code,Exception? inner=null)=>new("skill_batch_manifest_"+code,inner);
}
