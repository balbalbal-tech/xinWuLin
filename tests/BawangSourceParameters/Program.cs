using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){checks++;return;}throw new Exception(label);}
#if !BASELINE_ONLY
string Outcome(Func<int> f){try{return f().ToString();}catch(OverflowException){return "overflow";}}
#endif
int OldRaw(int attack)=>checked(180*attack)/100;
string resources=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
var source=BawangSource.ValidateSource(resources);
Check(source.SkillId==107&&source.Level==1&&source.Records.Count==6,"complete pinned source");
byte[] functions=File.ReadAllBytes(Path.Combine(resources,"native","skillfunctions.lua"));
byte[] script=File.ReadAllBytes(Path.Combine(resources,"bawang","107.lua"));
Reject(()=>BawangSourceConfig.Read(108,1,functions,script),"wrong source identity");
Reject(()=>BawangSourceConfig.Read(107,2,functions,script),"unsupported level");
var bad=script.ToArray();bad[0]^=1;Reject(()=>BawangSourceConfig.Read(107,1,functions,bad),"changed source bytes");
Reject(()=>BawangSourceConfig.Read(107,1,functions,script[..^1]),"missing source byte");
#if !BASELINE_ONLY
var p=BawangSource.Parameters;
Check(p==SourceDamageLifeParameters.Parse(source.Records[4]),"parameters only from validated source record");
Check(p.Coefficients==new FactorCoefficients(0,0,0,0,0,0,180,0,0)&&p.Maximum==0,"source X180 not flat damage or cap");
Check((p.PA,p.PB,p.PC,p.PD,p.PX)==(0,20,0,100,100),"probability source positions");
var cached=new SourceDamageLifeParameters[32];Parallel.For(0,cached.Length,i=>cached[i]=BawangSource.Parameters);Check(cached.All(x=>ReferenceEquals(x,p)),"thread-safe lazy single parameter object");
foreach(int attack in new[]{int.MinValue,-11930465,-11930464,-101,-100,-99,-1,0,1,99,100,101,11930464,11930465,int.MaxValue})
foreach(int weapon in new[]{int.MinValue,-1,0,1,int.MaxValue})
{
 Check(Outcome(()=>TrainingArithmetic.Factor(new(new(int.MinValue,1,int.MaxValue,-1,0),p.Coefficients,attack,weapon,1)))==Outcome(()=>OldRaw(attack)),"independent old checked multiply/truncate including overflow");
 Check(TrainingArithmetic.Probability(new(p.PA,p.PB,p.PC,p.PD,p.PX,attack,0,1))==100,"old probability attack boundary");
}
#endif
var health=MobileBladeRootEnduranceContract.TargetHealth;
var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.GloveTemplate,123456,1000);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);int traces=0;
foreach(int n in new[]{0,10,10050})
{
 var witness=new BawangAttributeWitness(1,BawangRootCombatArithmetic.ProducerId,BawangRootCombatArithmetic.ProducerHash,"pure-test-witness",new string('a',64),1,1,1,0,1,1,1,n,n,n,n,n);
 var attributes=BawangRootCombatArithmetic.RequireAttributes(witness);
 var projected=SourceAttack.Project(new(5,0,attributes,new(true,1,true,0,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
 uint guid=MobileLuohanWeaponCatalog.WireGuid(1);
 var glove=new BladePhysicalAttackSnapshot(1,1,guid,guid,2,1,123456,1000,0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attributes,projected.Physical,projected.Magic);
 var snapshot=new BawangRootSnapshot(1,witness,glove);
 foreach(int hp in new[]{1,20,health.MaxHp})foreach(uint seed in Enumerable.Range(0,256).Select(i=>(uint)i).Concat([uint.MaxValue,0x80000000u]))foreach(uint external in new[]{0u,uint.MaxValue})
 {
  var r=BawangRootCombatArithmetic.Resolve(snapshot,true,hp,seed,external,health,null);var t=r.Combat;
  uint next=unchecked(seed*3877u+29573u);bool hit=next%100u<(uint)t.HitRate;
  if(hit)for(int i=0;i<4;i++)next=unchecked(next*3877u+29573u);
  Check(t.SeedAfter==next&&t.DrawCount==(hit?5:1),"independent old hit/two-override/factor/critical LCG order");
  int extDraws=hit?(projected.Physical.Minimum==projected.Physical.Maximum?1:2):0;
  uint ext=external;for(int i=0;i<extDraws;i++)ext=unchecked(ext*1664525u+1013904223u);
  Check(r.ExternalDrawCount==extDraws&&r.ExternalSeedAfter==ext,"independent old external consumption");
  Check(t.FactorProbability==100&&(!hit||t.RawFactor==OldRaw(t.PhysicalAttack!.SampledAttack!.Value)),"production raw against old formula");
  digest.AppendData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(r)+"\n"));traces++;
 }
}
string traceSha=Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant();
#if !BASELINE_ONLY
string expected=args.Length==1?args[0]:"e2f254945545067808e09e44aea7769c70c010c6372dae97d20cf280a735c163";
Check(traceSha==expected,"separately executed original Host complete trace golden");
#endif
Console.WriteLine($"PASS {checks} checks; {traces} complete production traces; traceSha256={traceSha}; no world/network/game execution");
