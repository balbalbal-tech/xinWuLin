using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException or ArgumentException){checks++;return;}throw new Exception("not rejected: "+name);}
string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
byte[] source=File.ReadAllBytes(Path.Combine(root,"indra","51.lua"));
var p=IndraRootCombatArithmetic.ReadParameters(helper,source);
var records=OriginalManaBatch.ReadLevel(helper,source,1,SourceSkillConfiguration.Current.Require(51).MaxLevel!.Value);
Check(records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").Value==IndraRootCombatArithmetic.DamageVector,"actual complete Lua damage record");
Check(p==SourceSingleXzDamageParameters.Compile(records),"same reusable compiler processes original source");
Check(p.Coefficients==new FactorCoefficients(0,0,0,0,0,0,180,0,100)&&p.Maximum==0&&p.PA==0&&p.PB==20&&p.PC==0&&p.PD==100&&p.PX==100,"all source damage/probability fields");
Check(!records.Any(r=>r.Category is "SKILL_MAGIC_STATE_ATTRIB" or "SKILL_MAGIC_IMME_ATTRIB"),"no state or immediate dropped");
Check(records.Where(r=>r.Category=="SKILL_LEVEL_BASE_ATTRIB").Select(r=>r.Value).SequenceEqual(new[]{"skill_sub_skill1_probability,0","skill_sub_skill1_factor,0"}),"L1 child201 remains zero probability and factor");
Check(records.Single(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Value=="cost_mana_point,65","original mana65");
byte[] Change(byte[] b,string old,string replacement)=>Encoding.Latin1.GetBytes(Encoding.Latin1.GetString(b).Replace(old,replacement,StringComparison.Ordinal));
var badHelper=helper.ToArray();badHelper[^1]^=1;
Reject(()=>IndraRootCombatArithmetic.ReadParameters(badHelper,source),"helper identity");
Reject(()=>IndraRootCombatArithmetic.ReadParameters(helper,Change(source,"{1,180}","{1,181}")),"damage byte variant rejected");
Reject(()=>IndraRootCombatArithmetic.ReadParameters(helper,Change(source,"{1,65}","{1,66}")),"cost-only variant cannot become original damage source");
// This is an isolated test-output configuration, never a live save or deployment.
// Existing cost configuration can accept a new cost script; damage stays on its
// separate immutable original source bytes and has no widened variant authority.
var variant=Change(source,"{1,65}","{1,66}");
var configPath=Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath);
var doc=JsonNode.Parse(File.ReadAllText(configPath))!.AsObject();doc["sourceProfile"]="NEW-test-variant";
var row=doc["rows"]!.AsArray().Single(n=>n!["sourceSkillId"]!.GetValue<int>()==51)!;
row["cost"]!["amount"]=66;row["source"]!["bytes"]=variant.Length;
row["source"]!["sha256"]=Convert.ToHexString(SHA256.HashData(variant)).ToLowerInvariant();
row["source"]!["gitBlob"]=Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {variant.Length}\0").Concat(variant).ToArray())).ToLowerInvariant();
string variantPath=Path.Combine(AppContext.BaseDirectory,"isolated-indra-mana-variant.json");File.WriteAllText(variantPath,doc.ToJsonString());
MobileSkillRuntimeConfiguration.InitializeFromFile(variantPath);
string runtimePath=Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources/indra/51.lua");byte[] before=File.ReadAllBytes(runtimePath);
try
{
    File.WriteAllBytes(runtimePath,variant);
    var costRecords=RuntimeSkillCostSource.ReadConfiguredLevel(51,1);
    Check(costRecords.Single(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Value=="cost_mana_point,66"&&MobileSkillRuntimeConfiguration.Current.Rows.Single(r=>r.SourceSkillId==51).ManaCost==66,"actual configured cost variant still readable");
    Check(IndraRootCombatArithmetic.Parameters==p,"first production cache load under active mana variant keeps original damage");
}
finally{File.WriteAllBytes(runtimePath,before);File.Delete(variantPath);}
const uint itemSeed=12345,creation=6789;
var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.StaffTemplate,itemSeed,creation);
var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var projected=SourceAttack.Project(new(5,0,attributes,new(true,1,true,8,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
var snapshot=new LuohanMagicAttackSnapshot(1,1,23456,23456,3,1,itemSeed,creation,8,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attributes,projected.Physical,projected.Magic);
var health=MobileBladeRootEnduranceContract.TargetHealth;var grant=MobileDachengPassiveContract.Grant;
int hits=0,misses=0;
foreach(uint seed in Enumerable.Range(0,1024).Select(x=>(uint)x).Append(uint.MaxValue))
foreach(uint external in new uint[]{0,12345,uint.MaxValue})
foreach(int hp in new[]{1,17,health.MaxHp})
{
    var actual=IndraRootCombatArithmetic.Resolve(snapshot,hp,seed,external,health,grant);
    var legacy=LegacyIndraRootCombatArithmetic.Resolve(snapshot,hp,seed,external,health,grant);
    Check(actual==legacy,"whole Indra trace equals frozen main oracle under mana variant");
    if(actual.Outcome=="hit")hits++;else if(actual.Outcome=="miss")misses++;
}
Check(hits>0&&misses>0,"hit and miss paths");
foreach(var bad in new[]{snapshot with{Detail=0},snapshot with{PlayerLevel=2},snapshot with{SourceGeneration=2},snapshot with{SourceInstanceId=2},snapshot with{InventoryRevision=0},snapshot with{WeaponSerial=0},snapshot with{MagicPacked=snapshot.MagicPacked+1}})
    Reject(()=>IndraRootCombatArithmetic.Resolve(bad,health.MaxHp,1,1,health,grant),"staff finite guard");
foreach(int hp in new[]{0,health.MaxHp+1})Reject(()=>IndraRootCombatArithmetic.Resolve(snapshot,hp,1,1,health,grant),"health domain");
foreach(int attack in new[]{1,17,101,9999})
    Check(ActiveSkillArithmetic.ResolveFactor(attack,1440,42,p.Coefficients.X,4,3,10,sourceZ:p.Coefficients.Z)==ActiveSkillArithmetic.ResolveFactor(attack,1440,42,180,4,3,10,sourceZ:100),"truncate X then Z unchanged");
Console.WriteLine($"PASS {checks} Indra configured checks; 9225 whole arithmetic traces; hits={hits}, misses={misses}; mana variant isolated; no Store/game/listener.");
