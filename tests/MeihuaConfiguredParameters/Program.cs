using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
Exception? Failure(Action action){try{action();return null;}catch(Exception e){return e;}}
void Reject(Action action,string name){if(Failure(action) is not(InvalidDataException or NotSupportedException or ArgumentException))throw new Exception("not rejected: "+name);checks++;}
string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
byte[] source=File.ReadAllBytes(Path.Combine(root,"meihua","2374.lua"));
var records=OriginalManaBatch.ReadLevel(helper,source,1,SourceSkillConfiguration.Current.Require(2374).MaxLevel!.Value).Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
var p=MeihuaSource.ReadParameters(helper,source);
Check(records.Length==6&&records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").Value==MeihuaSource.DamageVector,"all actual source records; one monster damage");
Check(!records.Any(r=>r.Category is "SKILL_MAGIC_STATE_ATTRIB" or "SKILL_MAGIC_IMME_ATTRIB"),"root has no state/immediate");
Check(records.Single(r=>r.Category=="SKILL_LEVEL_BASE_ATTRIB").Value=="skill_gaslimit,-10"&&records.Single(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Value=="cost_mana_point,1","base/cost remain original");
Check(records.Where(r=>r.Category=="SKILL_LEVEL_MISSLE_ATTRIB").Select(r=>r.Value).SequenceEqual(new[]{"missle_vanish_after_collide,1","missle_damage_interval,-1","missle_collide_npc_missle,0"}),"all missile metadata retained, not executed");
Check(p==SourceDamageMonsterParameters.CompileSingle(records)&&p.Coefficients==new FactorCoefficients(200,200,200,200,200,0,0,0,0)&&p.PA==0&&p.PB==20&&p.PC==0&&p.PD==100&&p.PX==100,"all damage/probability fields");
byte[] Change(byte[] b,string old,string replacement)=>Encoding.Latin1.GetBytes(Encoding.Latin1.GetString(b).Replace(old,replacement,StringComparison.Ordinal));
var corrupt=helper.ToArray();corrupt[^1]^=1;Reject(()=>MeihuaSource.ReadParameters(corrupt,source),"helper identity");
Reject(()=>MeihuaSource.ReadParameters(helper,Change(source,"{1,200}","{1,201}")),"damage identity");
var variant=Change(source,"\"cost_mana_point\",{{1,1},{1,1}}","\"cost_mana_point\",{{1,2},{1,2}}");
Check(!variant.SequenceEqual(source),"cost-only variant changed bytes");
Reject(()=>MeihuaSource.ReadParameters(helper,variant),"cost-only variant cannot replace damage source");
var doc=JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath)))!.AsObject();doc["sourceProfile"]="NEW-test-variant";
var row=doc["rows"]!.AsArray().Single(n=>n!["sourceSkillId"]!.GetValue<int>()==2374)!;
row["cost"]!["amount"]=2;row["source"]!["bytes"]=variant.Length;row["source"]!["sha256"]=Convert.ToHexString(SHA256.HashData(variant)).ToLowerInvariant();row["source"]!["gitBlob"]=Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {variant.Length}\0").Concat(variant).ToArray())).ToLowerInvariant();
string variantPath=Path.Combine(AppContext.BaseDirectory,"isolated-meihua-mana-variant.json");File.WriteAllText(variantPath,doc.ToJsonString());MobileSkillRuntimeConfiguration.InitializeFromFile(variantPath);
string runtimePath=Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources/meihua/2374.lua");byte[] before=File.ReadAllBytes(runtimePath);
try
{
 File.WriteAllBytes(runtimePath,variant);
 Check(RuntimeSkillCostSource.ReadConfiguredLevel(2374,1).Single(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Value=="cost_mana_point,2","actual runtime mana variant consumed");
 Check(MeihuaSource.Parameters==p,"first original damage cache load under mana variant remains AtoE200");
}
finally{File.WriteAllBytes(runtimePath,before);File.Delete(variantPath);}
// Existing Parse remains closed to two exact identities and five ordered records.
foreach(int id in new[]{2336,2337})
{
 var bytes=File.ReadAllBytes(Path.Combine(root,id==2336?"qiongtu":"gunsao",id+".lua"));
 var config=id==2336?QiongtuSourceConfig.Read(id,1,helper,bytes):GunsaoSourceConfig.Read(id,1,helper,bytes);
 var actual=SourceDamageMonsterParameters.Parse(config);var legacy=LegacySourceDamageMonsterParameters.Parse(config);
 Check(actual.Coefficients==legacy.Coefficients&&(actual.PA,actual.PB,actual.PC,actual.PD,actual.PX)==(legacy.PA,legacy.PB,legacy.PC,legacy.PD,legacy.PX),"2336/2337 all parameters unchanged");
 Check(actual==SourceDamageMonsterParameters.CompileSingle(config.Records),"same lexical parser reusable after exact old gate");
 foreach(var bad in new[]{config with{SkillId=2374},config with{Level=2},config with{Records=config.Records.Take(4).ToArray()},config with{Records=config.Records.Reverse().ToArray()},config with{Records=config.Records.Append(new("SKILL_MAGIC_STATE_ATTRIB",1,"anything")).ToArray()}})
 {
  var a=Failure(()=>SourceDamageMonsterParameters.Parse(bad));var b=Failure(()=>LegacySourceDamageMonsterParameters.Parse(bad));Check(a is not null&&a.GetType()==b?.GetType()&&a.Message==b.Message,"old identity/count/order rejection unchanged");
 }
 foreach(string vector in new[]{config.Records[4].Value.Replace("damage_life_monster","damage_life"),"damage_life_monster,1,1,1,1,1,0,1,0,0,0,0,20,0,100,100","damage_life_monster,01,1,1,1,1,0,0,0,0,0,0,20,0,100,100"})
 {
  var bad=config with{Records=config.Records.Take(4).Append(new("SKILL_MAGIC_DAMAGE_ATTRIB",1,vector)).ToArray()};var a=Failure(()=>SourceDamageMonsterParameters.Parse(bad));var b=Failure(()=>LegacySourceDamageMonsterParameters.Parse(bad));Check(a is not null&&a.GetType()==b?.GetType()&&a.Message==b.Message,"old lexical/cap rejection unchanged");
 }
 foreach(int v in new[]{0,1,17,10050})Check(TrainingArithmetic.Factor(new(new(v,v,v,v,v),actual.Coefficients,0,0,1))==TrainingArithmetic.Factor(new(new(v,v,v,v,v),legacy.Coefficients,0,0,1)),"2336/2337 raw arithmetic unchanged");
}
foreach(string category in new[]{"SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB","UNKNOWN"})Reject(()=>SourceDamageMonsterParameters.CompileSingle(records.Append(new(category,2,"anything")).ToArray()),"no companion discarded");
Reject(()=>SourceDamageMonsterParameters.CompileSingle(Array.Empty<TumoSourceRecord>()),"empty damage");
Reject(()=>SourceDamageMonsterParameters.CompileSingle(records.Select(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"?r with{Index=2}:r).ToArray()),"wrong damage index");
const uint itemSeed=12345,creation=6789,character=1234;
var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.GloveTemplate,itemSeed,creation);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var health=MobileBladeRootEnduranceContract.TargetHealth;var grant=MobileDachengPassiveContract.Grant;int hits=0,misses=0,traces=0;
foreach(var values in new[]{new[]{0,0,0,0,0},new[]{10,10,10,10,10},new[]{17,23,5,37,11},new[]{10050,10050,10050,10050,10050}})
{
 var witness=new MeihuaAttributeWitness(1,MeihuaRootCombatArithmetic.ProducerId,MeihuaRootCombatArithmetic.ProducerHash,"isolated-pure-test",new string('a',64),character,1,1,0,1,1,1,values[0],values[1],values[2],values[3],values[4]);
 var attributes=MeihuaRootCombatArithmetic.RequireAttributes(witness);
 var projected=SourceAttack.Project(new(5,0,attributes,new(true,1,true,0,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
 uint guid=MobileLuohanWeaponCatalog.WireGuid(character);
 var glove=new LuohanMagicAttackSnapshot(1,1,guid,guid,2,1,itemSeed,creation,0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attributes,projected.Physical,projected.Magic);
 var snapshot=new MeihuaRootSnapshot(1,witness,glove);
 foreach(uint seed in Enumerable.Range(0,512).Select(x=>(uint)x).Append(uint.MaxValue))
 foreach(uint external in new uint[]{0,12345,uint.MaxValue})
 foreach(int hp in new[]{1,17,health.MaxHp})
 {
  var actual=MeihuaRootCombatArithmetic.Resolve(snapshot,true,hp,seed,external,health,grant);var legacy=LegacyMeihuaRootCombatArithmetic.Resolve(snapshot,true,hp,seed,external,health,grant);
  Check(actual==legacy,"whole Resolution and Combat equal original oracle");traces++;
  if(actual.Combat.Outcome=="hit")hits++;else if(actual.Combat.Outcome=="miss")misses++;
 }
 Reject(()=>MeihuaRootCombatArithmetic.Resolve(snapshot,false,1440,1,1,health,grant),"NPC only");
 Reject(()=>MeihuaRootCombatArithmetic.Resolve(snapshot with{Attributes=witness with{Strength=null}},true,1440,1,1,health,grant),"missing explicit attribute");
 Reject(()=>MeihuaRootCombatArithmetic.Resolve(snapshot with{Glove=glove with{SourceGeneration=2}},true,1440,1,1,health,grant),"glove identity");
}
Check(hits>0&&misses>0,"hit and miss covered");
Console.WriteLine($"PASS {checks} Meihua checks; {traces} complete Resolution/Combat traces; hits={hits}, misses={misses}; 2336/2337 closed parser preserved; no Store/game/listener.");
