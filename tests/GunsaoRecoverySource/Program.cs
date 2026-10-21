using System.Security.Cryptography;
using System.Text;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
if(args.Length!=1||args[0] is not ("reference-common28" or "candidate36"))throw new ArgumentException("reference-common28 or candidate36 required; source-only test, not network");
int expectedCatalog=args[0]=="candidate36"?36:28;
int n=0;
void Check(bool value,string label){if(!value)throw new InvalidDataException(label);n++;Console.WriteLine("PASS RECOVERY_GUNSAO "+label);}
void Reject(Action a,string label){try{a();throw new Exception("Expected rejection "+label);}catch(Exception e)when(e is InvalidDataException or NotSupportedException){Check(true,label);}}
var d=MobileGunsaoRootContract.Definition();
Check(d.DefinitionId=="gs2337-mobile11803-l1-root-primary-recovery-v2"&&d.SourceSkillId==2337&&d.DisplaySkillId==11803,"new recovery identity does not impersonate absent private29");
Check(MobileBladeRootCombatContract.ActionCatalogVersion==expectedCatalog,"explicit source-only reference catalog matches chosen mode");
Check(MobileGunsaoRootContract.PolicyId=="NEW-gunsao2337-single-NPC-primary-recovery-v2","explicit new recovery policy");
Check(MobileGunsaoRootContract.MatchesDefinition(d),"exact standard definition");
var e=d with{ConfigurationDigest=MobileGunsaoRootContract.EnduranceSha256};
Check(MobileGunsaoRootContract.MatchesDefinition(e),"exact endurance definition");
Check(MobileGunsaoRootContract.MatchesWorldDefinition(d,false)&&MobileGunsaoRootContract.MatchesWorldDefinition(e,true),"known digests bound to correct world");
Check(!MobileGunsaoRootContract.MatchesWorldDefinition(d,true)&&!MobileGunsaoRootContract.MatchesWorldDefinition(e,false),"two-way known world digest swaps rejected");
Check(!MobileGunsaoRootContract.MatchesDefinition(d with{ConfigurationDigest=new string('A',64)}),"well-shaped arbitrary digest rejected");
Check(!MobileGunsaoRootContract.MatchesDefinition(d with{ConfigurationDigest=d.ConfigurationDigest!.ToLowerInvariant()}),"noncanonical digest case rejected");
Check(d.ManaCost==1&&d.ChantMilliseconds==0&&d.ChannelMilliseconds==233&&d.CastMilliseconds==700&&d.NormalStopMilliseconds==934,"exact MP1 stage and full-tail stop");
foreach(var altered in new[]{d with{DefinitionId="gs2337-mobile11803-l1-root-primary-v1"},d with{SourceSkillId=2336},d with{DisplaySkillId=11802},d with{Level=2},d with{ManaCost=0},d with{ChantMilliseconds=1},d with{ChannelMilliseconds=234},d with{CastMilliseconds=699},d with{NormalStopMilliseconds=933},d with{Requirement=null!},d with{Cooldown=null!}})
 Check(!MobileGunsaoRootContract.MatchesDefinition(altered),"changed exact definition field rejected");
Check(MobileGunsaoRootContract.ArithmeticRulesSha256.Equals(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(GunsaoRootCombatArithmetic.CanonicalRules))),StringComparison.OrdinalIgnoreCase),"canonical arithmetic hash agrees with new module");
Check(MobileGunsaoRootContract.CanonicalRules.Contains("source-GsType1-DamageType0-Series0")&&MobileGunsaoRootContract.CanonicalRules.Contains("NEW-single-current-life-NPC-bounded-Type0-defense-ordering"),"sourceType1 versus NEW Type0 ordering explicit");
Check(MobileGunsaoRootContract.CanonicalRules.Contains("isCheckCastDist=false")&&MobileGunsaoRootContract.CanonicalRules.Contains("NEW-enforced1.2m")&&MobileGunsaoRootContract.CanonicalRules.Contains("unlike-source-movable-and-noCancel"),"NEW stationary cancellation and enforced range explicit");
Check(MobileGunsaoRootContract.CanonicalRules.Contains("six-Go-mesh-source-deadbeef-unresolved-no-placeholder-or-invisible-hook"),"missing visible effect remains disabled");
// No world/actor is created. A synthetic fixture rebuilds the pinned1009 template.
var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileWeaponInstancePolicy.Resolve(1009).Fields,123456,1000);
var a=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var projected=SourceAttack.Project(new(5,0,a,new(true,1,true,5,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
var s=new BladePhysicalAttackSnapshot(1,1,0x6B000001,0x6B000001,8,1,123456,1000,5,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,a,projected.Physical,projected.Magic);
GunsaoRootCombatArithmetic.ValidateSource();Check(true,"actual original2337 bounded Lua exact records and table pin");
var h=MobileBladeRootEnduranceContract.TargetHealth;
BladeRootCombatTrace? positive=null,miss=null;
for(uint seed=0;seed<10000&&(positive is null||miss is null);seed++)
{
 var t=GunsaoRootCombatArithmetic.Resolve(s,1440,seed,456,h,null);
 if(t.Outcome=="hit")positive??=t;else if(t.Outcome=="miss")miss??=t;
}
Check(positive is not null&&miss is not null,"source arithmetic both actual hit and miss branches");
var hit=positive!;
Check(hit.RawFactor==80&&hit.Damage==75&&hit.HpAfter==1365,"five162 individually truncate80 then NEW defense75");
Check(hit.DrawCount==3&&hit.PhysicalAttack is {ExternalDrawCount:0,ExternalSeedBefore:456,ExternalSeedAfter:456},"exact three probability draws zero external draws");
Check(hit.PhysicalAttack is {SampledAttack:null,SampledWeapon:null,AttackExternalDraw:null,WeaponExternalDraw:null,MaximumOverrideDraw:null,MidpointOverrideDraw:null},"no borrowed116 attack sample or sound dispatch");
Check(miss is {DrawCount:1,Damage:0,HpAfter:1440,Settlement:null},"natural miss no factor or critical draw");
Check(hit==GunsaoRootCombatArithmetic.Resolve(s,1440,hit.SeedBefore,456,h,null),"deterministic exact source replay");
var capped=GunsaoRootCombatArithmetic.Resolve(s,20,hit.SeedBefore,456,h,null);Check(capped.Damage==20&&capped.HpAfter==0,"damage capped to current life");
foreach(var bad in new[]{s with{Version=2},s with{InventoryRevision=0},s with{PlayerLevel=2},s with{PlayerRoute=1},s with{Detail=3},s with{Durability=69},s with{WeaponGuid=0x6C000001},s with{WeaponSerial=123},s with{SourceInstanceId=9},s with{SourceGeneration=2},s with{Attributes=a with{Strength18=11}},s with{PhysicalPacked=s.PhysicalPacked^1},s with{MagicPacked=s.MagicPacked^1},s with{WeaponSeries=5},s with{Physical=default},s with{Magic=default}})
 Reject(()=>GunsaoRootCombatArithmetic.Resolve(bad,1440,hit.SeedBefore,456,h,null),"forged source1009 snapshot rejected");
Reject(()=>GunsaoRootCombatArithmetic.Resolve(s,0,hit.SeedBefore,456,h,null),"dead target rejected");
Reject(()=>GunsaoRootCombatArithmetic.Resolve(s,1441,hit.SeedBefore,456,h,null),"HP above health bound rejected");
Reject(()=>GunsaoRootCombatArithmetic.Resolve(s,1440,hit.SeedBefore,456,h with{MaxHp=9999},null),"unknown health policy rejected");
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{SyntheticSourceFixtureOnly=true,OrdinaryAdmission=false,Definition=d,Endurance=e,Hit=hit,Miss=miss}));
Console.WriteLine("FINALPASS RECOVERY_GUNSAO "+n+"; no gameplay world or network; explicit reference="+args[0]);
