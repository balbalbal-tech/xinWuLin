using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using EA = GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
using System.Text;
int checks=0;
void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){bool no=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){no=true;}Check(no,name);}
byte[] ReplaceOnce(byte[] bytes,string before,string after)
{
 var source=Encoding.ASCII.GetBytes(before);var replacement=Encoding.ASCII.GetBytes(after);
 if(source.Length!=replacement.Length)throw new ArgumentException("same_length_replacement_required");
 int index=bytes.AsSpan().IndexOf(source);if(index<0)throw new InvalidDataException("fixture_source_text_missing");
 var result=bytes.ToArray();replacement.CopyTo(result.AsSpan(index));return result;
}
var root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
var f=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
var b=File.ReadAllBytes(Path.Combine(root,"qiongtu","2336.lua"));
var table=File.ReadAllBytes(Path.Combine(root,"native","skills.txt"));QiongtuRootCombatArithmetic.ValidateSourceTableBytes(table);
Check(true,"current source GS table is within the bounded asset budget");
Reject(()=>QiongtuRootCombatArithmetic.ValidateSourceTableBytes(new byte[1_048_577]),"oversized source GS table rejected");
var c=QiongtuSourceConfig.Read(2336,1,f,b);QiongtuRootCombatArithmetic.ValidateConfiguration(c);
Check(c.ManaPointCost==1&&c.Records.Count==5,"actual parsed source Lua five records and MP1");
Check(c.Records.Last().Value==QiongtuRootCombatArithmetic.DamageVector,"actual damage_life_monster432 coefficients not borrowed116");
Check(c.Records.Take(2).Select(x=>x.Value).SequenceEqual(new[]{"skill_sub_skill1_probability,30","skill_sub_skill1_factor,20"}),"original child proc parameters retained not falsely removed");
Reject(()=>QiongtuSourceConfig.Read(116,1,f,b),"wrong source root rejected");
Reject(()=>QiongtuSourceConfig.Read(2336,2,f,b),"unimplemented L2 rejected");
var bad=ReplaceOnce(b,"{{1,30},{1,30}}","{{1,31},{1,31}}");
Reject(()=>QiongtuRootCombatArithmetic.ValidateConfiguration(QiongtuSourceConfig.Read(2336,1,f,bad)),"changed Qiongtu source probability rejected by exact configuration contract");
var badf=ReplaceOnce(f,"function Line(","function Line!");
Reject(()=>QiongtuSourceConfig.Read(2336,1,badf,b),"malformed helper source rejected");
Reject(()=>QiongtuRootCombatArithmetic.ValidateConfiguration(c with{ManaPointCost=0}),"free cost forgery rejected");
Reject(()=>QiongtuRootCombatArithmetic.ValidateConfiguration(c with{Records=c.Records.Reverse().ToArray()}),"reordered records rejected");
Reject(()=>QiongtuRootCombatArithmetic.ValidateConfiguration(c with{Records=c.Records.Skip(1).ToArray()}),"omitted original proc record rejected");
var rows=c.Records.ToArray();rows[^1]=rows[^1]with{Value=rows[^1].Value.Replace("432","400")};
Reject(()=>QiongtuRootCombatArithmetic.ValidateConfiguration(c with{Records=rows}),"Tumo400 coefficient masquerade rejected");
var spec=RootWeaponCombatArithmetic.Specification(116);var built=EA.RebuildOrdinaryWeapon(MobileWeaponInstancePolicy.Resolve(1009).Fields,7354,1700000000);
var item=new StoredTumoWeaponInstance{Type=1009,Guid=spec.Prefix|1,Serial=spec.Prefix|1,SourceInstanceId=8,SourceGeneration=1,ItemSeed=7354,CreationTime=1700000000,MaximumDurability=70,CurrentDurability=70,PhysicalPacked=built.PhysicalPacked,MagicPacked=built.MagicPacked,Series=built.Series,SourceSha256=MobileIronSpearPolicy.SourceSha256,RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,Grant=new(){AcceptedMs=1700000000000}};
var s=RootWeaponCombatArithmetic.CapturePreparedSource(116,1,item,2);var health=MobileBladeRootEnduranceContract.TargetHealth;
BladeRootCombatTrace? hit=null,miss=null;
for(uint seed=1;seed<1000&&(hit is null||miss is null);seed++){var t=QiongtuRootCombatArithmetic.Resolve(s,health.MaxHp,seed,99,health,null);if(t.Outcome=="hit")hit=t;else if(t.Outcome=="miss")miss=t;}
Check(hit is not null&&miss is not null,"actual deterministic hit and miss paths");var h=hit!;var m=miss!;
Check(h.SourceSkillId==2336&&h.DisplaySkillId==11802&&h.Contract==QiongtuRootCombatArithmetic.Contract,"unique source2336 and client11802 identity");
Check(h.RawFactor==215&&h.FactorProbability==100,"five individually truncated432percent terms yield215 not216");
Check(h.Damage>0&&h.HpAfter==health.MaxHp-h.Damage,"positive source factor settles current monster HP");
Check(h.DrawCount==3&&h.PhysicalAttack!.ExternalDrawCount==0&&h.PhysicalAttack.ExternalSeedAfter==99,"factor-only hit consumes3 probability and zero external draws");
Check(h.PhysicalAttack!.SampledAttack is null&&h.PhysicalAttack.SampledWeapon is null,"no fabricated attack or weapon sample despite real1009 snapshot");
Check(m.Damage==0&&m.DrawCount==1&&m.PhysicalAttack!.ExternalDrawCount==0&&m.PhysicalAttack.ExternalSeedAfter==99,"miss consumes only1 probability draw and no HP or external RNG");
Check(QiongtuRootCombatArithmetic.Resolve(s,health.MaxHp,h.SeedBefore,99,health,null)==h,"exact replay determinism");
var dead=QiongtuRootCombatArithmetic.Resolve(s,1,h.SeedBefore,99,health,null);Check(dead.Damage==1&&dead.HpAfter==0,"lethal clamp to actual1HP");
Reject(()=>QiongtuRootCombatArithmetic.Resolve(s,0,1,99,health,null),"dead target rejected");
Reject(()=>QiongtuRootCombatArithmetic.Resolve(s,health.MaxHp+1,1,99,health,null),"overmax target rejected");
foreach(var forged in new[]{s with{SourceInstanceId=9},s with{Detail=3},s with{Durability=0},s with{WeaponSerial=1},s with{PhysicalPacked=s.PhysicalPacked+1},s with{Physical=new(99,100)},s with{PlayerLevel=60},s with{PlayerRoute=12},s with{InventoryRevision=0},s with{SourceGeneration=2}})
 Reject(()=>QiongtuRootCombatArithmetic.Resolve(forged,health.MaxHp,1,99,health,null),"forged source snapshot rejected"+checks);
foreach(var attributes in new[]{s.Attributes with{Strength18=11},s.Attributes with{Dexterity19=11},s.Attributes with{Energy20=11},s.Attributes with{Vitalty21=11},s.Attributes with{Observe22=11}})
 Reject(()=>QiongtuRootCombatArithmetic.Resolve(s with{Attributes=attributes},health.MaxHp,1,99,health,null),"unknown five-attribute modifier rejected"+checks);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(h));Console.WriteLine("FINALPASS QIONGTU_ARITHMETIC "+checks);
