using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.SourceItems;
var c = SourceItemConfiguration.Current;
var pet = c.PetSummon;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); }
Check(ReferenceEquals(pet,c.PetSummon),"cached_consumer");
Check(pet.Rows.Count == 29 && c.NumericDescriptorRows == 38339,"counts");
Check(pet.Rows.All(row => row.UnsupportedRuntime && row.Stages.Count == 4),"no_runtime");
var one = pet.RequireUnique(1);
Check(one.DefaultTemplate == "白貂" && one.Stages[0] == new SourcePetSummonStage(1,30,25,"白闪电貂"),"typed_pet_stage");
Check(one.Stages[1] == new SourcePetSummonStage(2,90,60,"白仙貂"),"second_stage");
Check(one.Stages[2] == new SourcePetSummonStage(3,null,null,null),"blank_stage");
var sword = pet.RequireUnique(100);
Check(sword.Stages[0] == new SourcePetSummonStage(1,40,null,"灵剑2"),"nullable_ability");
Check(sword.Stages[2] == new SourcePetSummonStage(3,80,null,"灵剑4"),"third_sword_stage");
Check(pet.RequireUnique(104).Stages.All(stage => stage.Level is null && stage.Ability is null && stage.Template is null),"terminal_row");
Check(pet.FindAll(999).Count==0 && pet.FindAll(-1).Count==0,"missing_lookup");
Check(one.Origin.PhysicalLine==2 && one.Origin.RawRowSha256=="26832803ec143165da9d6055fbfdc69e9c605542b3741e3c831502cb3049f43c","origin");
Check(one.RawConfiguration.GetRawText() == c.RequireOrigin(SourcePetSummonConfiguration.SourcePath,2).GetRawText(),"raw_origin_binding");
int rejected=0;
void Reject(Action action,string code) { try { action(); } catch(InvalidDataException e) when(e.Message==code) { rejected++; return; } throw new Exception("expected_"+code); }
Reject(()=>pet.RequireUnique(999),"pet_summon_particular_missing");
SourceItemConfiguration Mutate(Action<JsonObject,JsonObject> action) {
 var root=JsonNode.Parse(c.Document.GetRawText())!.AsObject();
 var table=root["tables"]!.AsArray().Select(x=>x!.AsObject()).Single(x=>x["sourcePath"]!.GetValue<string>()==SourcePetSummonConfiguration.SourcePath);
 action(root,table);var bytes=Encoding.UTF8.GetBytes(root.ToJsonString());
 return SourceItemConfiguration.Load(new MemoryStream(bytes),SHA256.HashData(bytes));
}
Reject(()=>{_=Mutate((r,t)=>r["commit"]="0000000000000000000000000000000000000000").PetSummon;},"pet_summon_source_authority");
Reject(()=>{_=Mutate((r,t)=>t["columns"]![0]="Wrong").PetSummon;},"pet_summon_source_schema");
Reject(()=>{_=Mutate((r,t)=>t["rows"]![1]!["cells"]![2]="-1").PetSummon;},"pet_summon_numeric_cell");
Reject(()=>{_=Mutate((r,t)=>t["rows"]![1]!["cells"]![3]="2147483648").PetSummon;},"pet_summon_numeric_cell");
Reject(()=>{_=Mutate((r,t)=>t["rows"]![1]!["cells"]![1]="").PetSummon;},"pet_summon_default_template");
var duplicate=Mutate((r,t)=>t["rows"]![2]!["cells"]![0]="1").PetSummon;
Check(duplicate.FindAll(1).Count==2,"duplicates_preserved");
Reject(()=>duplicate.RequireUnique(1),"pet_summon_particular_ambiguous");
var opaque=c.Document.GetProperty("tables").EnumerateArray().Single(t=>t.GetProperty("sourcePath").GetString()=="settings/item/item_use_add.ini");
Check(opaque.GetProperty("status").GetString()=="unsupported-text-encoding-bytes-retained" && opaque.GetProperty("rows").GetArrayLength()==0,"opaque_untouched");
Console.WriteLine(JsonSerializer.Serialize(new {status="PET_SUMMON_TYPED_CONFIGURATION_SCHEMA_PASS",rows=pet.Rows.Count,stageSlots=pet.Rows.Sum(r=>r.Stages.Count),populatedStages=pet.Rows.Sum(r=>r.Stages.Count(s=>s.Template!=null)),nullableAbilityStages=pet.Rows.Sum(r=>r.Stages.Count(s=>s.Template!=null&&s.Ability==null)),negativeSchemaCases=rejected,duplicatePreservation=true,coverage=c.Document.GetProperty("coverage"),runtimeAdmissionChanged=false,issuancePlanChanged=false,functionalRegressionExecuted=false}));
