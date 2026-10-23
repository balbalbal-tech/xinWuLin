using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

int checks=0;
using var stream=typeof(SourceType1PrimaryParameters).Assembly.GetManifestResourceStream(SourceType1PrimaryParameters.ResourceName)
    ??throw new Exception("real embedded profile missing");
using var reader=new StreamReader(stream);string json=reader.ReadToEnd();
var configuration=MobileSkillRuntimeConfiguration.Current;
_=SourceType1PrimaryParameters.Parse(json,configuration);checks++;
void Reject(string text,string name)
{
    try{_=SourceType1PrimaryParameters.Parse(text,configuration);}
    catch(Exception error) when(error is InvalidDataException or NotSupportedException or JsonException or InvalidOperationException)
    {checks++;return;}
    throw new Exception("expected rejection: "+name);
}
void Mutate(Action<JsonObject> change,string name)
{var value=JsonNode.Parse(json)!.AsObject();change(value);Reject(value.ToJsonString(),name);}
JsonObject First(JsonObject root)=>root["entries"]!.AsArray()[0]!.AsObject();
JsonObject Daxumi(JsonObject root)=>root["entries"]!.AsArray().Single(v=>v!["sourceSkillId"]!.GetValue<int>()==41)!.AsObject();
Mutate(r=>r["schemaVersion"]=2,"unknown schema");
Mutate(r=>r["unknown"]=1,"unknown root field");
Reject(json.Replace("\"schemaVersion\": 1","\"schemaVersion\": 1,\"schemaVersion\": 1"),"duplicate root field");
Mutate(r=>First(r)["profileKind"]="all-effects","unknown effect profile");
Mutate(r=>First(r)["level"]=2,"unconfigured level");
Mutate(r=>First(r)["sourceSkillId"]=179,"unadmitted child");
Mutate(r=>r["entries"]!.AsArray()[1]=First(r).DeepClone(),"duplicate source tuple");
Mutate(r=>r["entries"]!.AsArray().RemoveAt(0),"missing existing entry");
Mutate(r=>First(r)["displaySkillId"]=1,"wrong display identity");
Mutate(r=>First(r)["source"]!["sha256"]=new string('0',64),"wrong source pin");
Mutate(r=>First(r)["tableLineSha256"]=new string('0',64),"wrong source row pin");
Mutate(r=>First(r)["damageRecords"]!.AsArray()[0]!["index"]=2,"wrong damage index");
Mutate(r=>First(r)["damageRecords"]!.AsArray()[0]!["value"]="damage_life,0,0,0,0,0,0,1,95,0,0,0,20,0,100,100","unsupported cap");
Mutate(r=>First(r)["damageRecords"]!.AsArray()[0]!["value"]="damage_life,1,0,0,0,0,0,0,95,0,0,0,20,0,100,100","unsupported non-XZ term");
Mutate(r=>First(r)["damageRecords"]!.AsArray()[0]!["value"]="damage_life,0,0,0,0,0,0,0,095,0,0,0,20,0,100,100","noncanonical source integer");
Mutate(r=>Daxumi(r)["damageRecords"]!.AsArray().RemoveAt(1),"41 missing companion");
Mutate(r=>Daxumi(r)["damageRecords"]!.AsArray().Add(Daxumi(r)["damageRecords"]!.AsArray()[1]!.DeepClone()),"41 extra companion");
Mutate(r=>Daxumi(r)["damageRecords"]!.AsArray()[1]!["value"]="damage_life,0,0,0,0,0,0,0,200,0,0,0,20,0,100,100","duplicate damage_life");
Mutate(r=>Daxumi(r)["damageRecords"]!.AsArray()[1]!["value"]="damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,3,0,0,0,100,100","41 changed companion");
Mutate(r=>Daxumi(r)["profileKind"]="type1-xz-primary-v1","41 cannot silently discard special proof");
// Parse alone creates bounded lazy entries; the following failures precede Lua access.
void RejectAction(Action action,string name)
{
    try{action();}catch(Exception error) when(error is InvalidDataException or NotSupportedException){checks++;return;}
    throw new Exception("expected rejection: "+name);
}
var registry=SourceType1PrimaryParameters.Parse(json,configuration);
RejectAction(()=>registry.Require(179,1),"unconfigured child at Require");
RejectAction(()=>registry.Require(35,2),"unconfigured level at Require");
var detachedConfiguration=MobileSkillRuntimeConfiguration.Load(configuration.ConfigurationPath);
var detached=SourceType1PrimaryParameters.Parse(json,detachedConfiguration);
RejectAction(()=>detached.Require(35,1),"same bytes but not Current configuration identity");
Reject(json.Replace("\"sourceSkillId\": 35","\"sourceSkillId\": 35,\"sourceSkillId\": 35"),"duplicate entry field");
Console.WriteLine($"PASS {checks} strict Type1 profile parser checks; no Lua or world execution requested.");
