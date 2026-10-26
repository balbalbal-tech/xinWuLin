using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;

// Managed assembly references are loaded from the existing immutable baseline;
// no DLL copy, original Lua execution, or native library load is needed.
if(args.Length!=2)throw new ArgumentException("usage: <source-repository-root> <baseline-host-directory>");
string repository=Path.GetFullPath(args[0]);
string baseline=Path.GetFullPath(args[1]);
System.Runtime.Loader.AssemblyLoadContext.Default.Resolving+=(context,name)=>
{
    string path=Path.Combine(baseline,name.Name+".dll");
    return File.Exists(path)?context.LoadFromAssemblyPath(path):null;
};
foreach(string name in new[]{"Jianxia2.BusinessHost","Jianxia2.BusinessScripts"})
{
    var assembly=System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(baseline,name+".dll"));
    System.Runtime.InteropServices.NativeLibrary.SetDllImportResolver(assembly,(library,owner,search)=>
    {
        NativeGuard.Calls++;
        throw new InvalidOperationException("test_native_import_forbidden:"+library);
    });
}
FocusedTest.Run(repository);
internal static class FocusedTest
{
internal static void Run(string repository)
{
int checks=0;
var failures=new List<object>();
void Must(bool condition,string name){if(!condition)throw new InvalidDataException("assertion:"+name);checks++;}
void Reject<T>(Action action,string expected,string name) where T:Exception
{
    try { action(); throw new InvalidDataException("accepted:"+name); }
    catch(T e) { Must(e.GetType()==typeof(T)&&e.Message==expected,"exact_error:"+name); failures.Add(new {name,type=e.GetType().Name,error=e.Message}); }
}
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
string resources=Path.Combine(repository,"server-business","Online","CombatSkills","Resources");
byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native","skillfunctions.lua"));
Must(helper.Length==7016&&Hash(helper)=="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818","original_helper_identity");
using var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(resources,"tumo","source-manifest.json")));
var configurations=new List<object>();
(string group,int id,int? cost,int count)[] cases=[("tumo",2359,1,5),("wubu",2360,1,5),("zhanmo",24,2,5),("ranmu",27,5,5),("fengmo",25,3,7),("wuchang",28,6,7),("wuchang",1910,null,2),("damo",31,14,2),("damo",172,null,7)];
foreach(var (group,id,cost,count) in cases)
{
    byte[] script=File.ReadAllBytes(Path.Combine(resources,group,id+".lua"));
    var identity=manifest.RootElement.GetProperty("scripts").EnumerateArray().Single(x=>x.GetProperty("group").GetString()==group&&x.GetProperty("sourceSkillId").GetInt32()==id);
    Must(script.Length==identity.GetProperty("bytes").GetInt32()&&Hash(script)==identity.GetProperty("sha256").GetString()!.ToLowerInvariant(),"original_script_identity_"+id);
    var configuration=TumoSourceConfig.ReadOriginalLiteral(group,id,1,helper,script);
    Must(configuration.SkillId==id&&configuration.Level==1&&configuration.ManaPointCost==cost,"configuration_identity_"+id);
    Must(configuration.Records.Count==count&&configuration.Records.SequenceEqual(Expected(id)),"complete_ordered_original_records_"+id);
    Validate(configuration);checks++;
    string domain=id is 2359 or 2360?"blade_factor_level_or_configuration_domain":$"{group}_{(id is 1910 or 172?"next":"factor")}_configuration_domain";
    Reject<NotSupportedException>(()=>Validate(configuration with{Level=2}),domain,"typed_level_"+id);
    Reject<NotSupportedException>(()=>Validate(configuration with{ManaPointCost=999}),domain,"typed_cost_"+id);
    string shape=id is 2359 or 2360?"blade_factor_damage_row_shape":$"{group}_{(id is 1910 or 172?"next":"factor")}_record_shape";
    Reject<InvalidDataException>(()=>Validate(configuration with{Records=configuration.Records.Where(r=>r.Category!="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray()}),shape,"typed_missing_damage_"+id);
    var mutated=configuration.Records.ToArray();
    int index=Array.FindIndex(mutated,r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB");
    mutated[index]=mutated[index] with{Value=mutated[index].Value+"0"};
    string changed=id is 2359 or 2360?"blade_factor_unproved_configuration":$"{group}_{(id is 1910 or 172?"next":"factor")}_unproved_configuration";
    Reject<NotSupportedException>(()=>Validate(configuration with{Records=mutated}),changed,"typed_unproved_vector_"+id);
    // Defaults are compared as complete original rows, including ignored sibling effects.
    foreach(var row in configuration.Records.Where(r=>r.Category.StartsWith("SKILL_MAGIC_",StringComparison.Ordinal)))
    {
        string[] fields=row.Value.Split(',');
        Must(fields.Length==16&&fields[7]=="0"&&fields[14]=="100","helper_M_and_PD_defaults_"+id+"_"+row.Index);
        if(!row.Value.StartsWith("state_vertigo,",StringComparison.Ordinal))Must(fields[15]=="100","helper_PX_default_or_explicit100_"+id+"_"+row.Index);
    }
    if(id is 1910 or 172)
    {
        var parameters=SourceDamageLifeParameters.Parse(configuration.Records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"&&r.Value.StartsWith("damage_life,",StringComparison.Ordinal)));
        Must(parameters.Maximum==0&&parameters.Coefficients.X==140&&parameters.PB==(id==1910?0:20)&&parameters.PD==100&&parameters.PX==100,"next_existing_parameter_parse_and_cap_"+id);
    }
    foreach(int level in new[]{0,2})Reject<NotSupportedException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,level,helper,script),group+"_configuration_level_domain","static_pinned_level_"+id+"_"+level);
    Reject<NotSupportedException>(()=>TumoSourceConfig.ReadOriginalLiteral("wrong",id,1,helper,script),"wrong_configuration_skill_domain","static_group_"+id);
    Reject<NotSupportedException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,999999,1,helper,script),group+"_configuration_skill_domain","static_skill_"+id);
    var altered=(byte[])script.Clone();altered[^1]^=1;
    Reject<InvalidDataException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,1,helper,altered),"tumo_configuration_source_identity","static_script_identity_"+id);
    var alteredHelper=(byte[])helper.Clone();alteredHelper[^1]^=1;
    Reject<InvalidDataException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,1,alteredHelper,script),"tumo_configuration_source_identity","static_helper_identity_"+id);
    var definition=SourceSkillConfiguration.Current.Require(id);
    Must(definition.LevelScript==identity.GetProperty("sourcePath").GetString(),"original_catalog_path_"+id);
    configurations.Add(new{group,sourceSkillId=id,level=1,originalScriptBytes=script.Length,originalScriptSha256=Hash(script),sourcePath=definition.LevelScript,definition.MaxLevel,definition.SourceLine,definition.RawRowSha256,configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(configuration)),configuration});
}
Must(NativeGuard.Calls==0,"zero_native_import_attempts");
Console.WriteLine(JsonSerializer.Serialize(new{nativeImportAttempts=NativeGuard.Calls,status="BLADE_PRIVATE_CONSUMER_STATIC_SOURCE_PASS",checks,configurationCount=configurations.Count,originalHelperSha256=Hash(helper),configurations,failures,legacyReadInvoked=false,luaGsCastRngDamageReceiptExecuted=false,scope="source-linked core + original literal parser + unchanged typed validators; exact consumer inverse-diff; full Host integration separate"},new JsonSerializerOptions{WriteIndented=true}));

}

static void Validate(TumoSourceConfiguration c)
{
    switch(c.SkillId)
    {
        case 2359: case 2360: _=BladeRootFactor.Parse(c);break;
        case 24: _=ZhanmoRootFactor.Parse(c);break;
        case 27: _=RanmuRootFactor.Parse(c);break;
        case 25: _=FengmoRootFactor.Parse(c);break;
        case 28: _=WuchangRootFactor.Parse(c);break;
        case 31: _=DamoRootFactor.Parse(c);break;
        case 1910: WuchangRootFactor.ValidateNextConfiguration(c);break;
        case 172: DamoRootFactor.ValidateNextConfiguration(c);break;
        default: throw new InvalidDataException("test_domain");
    }
}
// Independent explicit expectations transcribed from original literal L1 points
// and pinned skillfunctions.lua MAGIC_FACTORS order/defaults. No legacy VM oracle.
static TumoSourceRecord[] Expected(int id)
{
    const string b="SKILL_LEVEL_BASE_ATTRIB",c="SKILL_LEVEL_COST_ATTRIB",m="SKILL_LEVEL_MISSLE_ATTRIB",d="SKILL_MAGIC_DAMAGE_ATTRIB",s="SKILL_MAGIC_STATE_ATTRIB";
    TumoSourceRecord R(string category,int index,string value)=>new(category,index,value);
    string Damage(int x,int pb=20)=>$"damage_life,0,0,0,0,0,0,0,{x},0,0,0,{pb},0,100,100";
    string Enmity(int z)=>$"damage_add_enmity_p,0,0,0,0,0,0,0,0,0,{z},0,0,0,100,100";
    const string knock="damage_knockback,0,0,0,0,0,0,0,0,0,1,0,0,0,100,100";
    var rows=new List<TumoSourceRecord>();
    if(id is 2359 or 2360)
    {
        int coefficient=id==2359?400:320;
        return [R(b,1,"skill_sub_skill1_probability,30"),R(b,2,"skill_sub_skill1_factor,20"),R(c,1,"cost_mana_point,1"),R(m,1,"missle_collide_npc_missle,0"),R(d,1,$"damage_life_monster,{coefficient},{coefficient},{coefficient},{coefficient},{coefficient},0,0,0,0,0,0,20,0,100,100")];
    }
    if(id is 24 or 27 or 25 or 28 or 172){rows.Add(R(b,1,"skill_sub_skill1_probability,0"));rows.Add(R(b,2,"skill_sub_skill1_factor,0"));}
    if(id==172){rows.Add(R(b,3,"skill_sub_skill2_probability,0"));rows.Add(R(b,4,"skill_sub_skill2_factor,0"));rows.Add(R(b,5,"skill_effect_persist_time,2"));}
    int? cost=id switch{24=>2,27=>5,25=>3,28=>6,31=>14,_=>null};if(cost.HasValue)rows.Add(R(c,1,"cost_mana_point,"+cost));
    if(id is 25 or 28){rows.Add(R(m,1,"missle_vanish_after_collide,1"));rows.Add(R(m,2,"missle_damage_interval,-1"));}
    int x=id switch{24 or 25=>180,27=>200,28 or 1910 or 172=>140,31=>120,_=>throw new InvalidDataException("expected_domain")};
    rows.Add(R(d,1,Damage(x,id==1910?0:20)));
    if(id is 24 or 25 or 27)rows.Add(R(d,2,Enmity(id==27?200:100)));
    if(id is 28 or 1910)rows.Add(R(d,2,knock));
    if(id==172)rows.Add(R(s,1,"state_vertigo,0,0,0,0,0,0,0,0,0,0,0,0,0,100,15"));
    return rows.ToArray();
}

}

internal static class NativeGuard { internal static int Calls; }
