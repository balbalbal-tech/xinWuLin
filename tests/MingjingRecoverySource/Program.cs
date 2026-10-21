using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length!=1||args[0] is not ("reference36" or "candidate40"))throw new ArgumentException("reference36 or candidate40 required; no ordinary world created");
int expected=args[0]=="candidate40"?40:36,n=0;
void Check(bool value,string name){if(!value)throw new InvalidDataException(name);n++;Console.WriteLine("PASS MINGJING_SOURCE "+name);}
void Reject(Action a,string name){try{a();throw new Exception("Expected rejection "+name);}catch(Exception e)when(e is InvalidDataException or NotSupportedException){Check(true,name);}}
var d=MobileMingjingRootContract.Definition();var e=d with{ConfigurationDigest=MobileMingjingRootContract.EnduranceSha256};
Check(MobileBladeRootCombatContract.ActionCatalogVersion==expected,"explicit reference mode matches actual assembly");
Check(d.DefinitionId=="gs2367-mobile11049-l1-root-primary-recovery-v1"&&d.SourceSkillId==2367&&d.DisplaySkillId==11049,"distinct root source and client identity");
Check(d.ManaCost==10&&d.Requirement!.WeaponType==1010&&MobileMingjingRootContract.Spec.GsWeaponMask==256,"exact source MP10 and true1010 GSweapon256 not Unity512");
Check(d.ChantMilliseconds==0&&d.ChannelMilliseconds==501&&d.CastMilliseconds==466&&d.NormalStopMilliseconds==1334&&d.Cooldown!.DurationMs==2000,"declared stages preserve cleanup tail with NEW stop and CD");
Check(MobileMingjingRootContract.MatchesWorldDefinition(d,false)&&MobileMingjingRootContract.MatchesWorldDefinition(e,true),"two exact definition digests admitted only in correct mode");
Check(!MobileMingjingRootContract.MatchesWorldDefinition(d,true)&&!MobileMingjingRootContract.MatchesWorldDefinition(e,false),"both known world digest swaps rejected");
Check(!MobileMingjingRootContract.MatchesDefinition(d with{ConfigurationDigest=new string('A',64)}),"arbitrary64hex not authority");
Check(!MobileMingjingRootContract.MatchesDefinition(d with{ConfigurationDigest=d.ConfigurationDigest!.ToLowerInvariant()}),"noncanonical digest case rejected");
foreach(var x in new[]{d with{SourceSkillId=2337},d with{DisplaySkillId=11803},d with{DefinitionId=MobileGunsaoRootContract.DefinitionId},d with{Level=2},d with{ManaCost=1},d with{ChantMilliseconds=1},d with{ChannelMilliseconds=500},d with{CastMilliseconds=465},d with{NormalStopMilliseconds=1333},d with{Cooldown=null!},d with{Requirement=null!},d with{Followup=MobileBladeRootCombatContract.DamoFollowup},d with{AggregatedQiCost=new("unexpected",1,2)}})
 Check(!MobileMingjingRootContract.MatchesDefinition(x),"mutated closed definition rejected");
Check(MobileMingjingRootContract.ArithmeticRulesSha256.Equals(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(MingjingRootCombatArithmetic.CanonicalRules))),StringComparison.OrdinalIgnoreCase),"arithmetic canonical exact hash");
Check(MobileMingjingRootContract.CanonicalRules.Contains("three-runtime-modes-two-exact-definition-digests")&&MobileMingjingRootContract.ValueRules.Contains("actual-world48-standard49-field50-endurance-policy-hash"),"three real modes and actualField witness explicit");
Check(MobileMingjingRootContract.CanonicalRules.Contains("NEW-enforced1.2m")&&MobileMingjingRootContract.CanonicalRules.Contains("unlike-source-movable-and-noCancel")&&MobileMingjingRootContract.CanonicalRules.Contains("NEW-CD2000"),"NEW range motion cancellation cooldown departures not hidden");
Check(MobileMingjingRootContract.CanonicalRules.Contains("no-original-missile603-count3-wait20-Sub2372")&&MobileMingjingRootContract.CanonicalRules.Contains("source-five-MISSLE-records-retained-not-executed"),"unknown source subchain and all MISSLE fields not silently dropped");
var resources=Path.Combine(AppContext.BaseDirectory,"CombatSkills/Resources");byte[] funcs=File.ReadAllBytes(Path.Combine(resources,"native/skillfunctions.lua")),lua=File.ReadAllBytes(Path.Combine(resources,"mingjing/2367.lua"));
var source=MingjingSourceConfig.Read(2367,1,funcs,lua);Check(source.Records.Count==9&&source.ManaPointCost==10,"actual original Lua all9 distinct records and MP10");
var missile=source.Records.Where(x=>x.Category=="SKILL_LEVEL_MISSLE_ATTRIB").ToArray();Check(missile.Length==5&&missile.Select(x=>x.Value).SequenceEqual(new[]{"skill_param1,-66","skill_param2,66","missle_vanish_after_collide,1","missle_damage_interval,-1","missle_collide_npc_missle,0"}),"all five exact MISSLE records retained");
foreach(var x in source.Records){Reject(()=>MingjingSourceConfig.Validate(source with{Records=source.Records.Where(y=>y!=x).ToArray()}),"reject every omitted original record");Reject(()=>MingjingSourceConfig.Validate(source with{Records=source.Records.Select(y=>y==x?y with{Value=y.Value+",0"}:y).ToArray()}),"reject every changed original record");}
Reject(()=>MingjingSourceConfig.Validate(source with{Records=source.Records.Reverse().ToArray()}),"source record order authoritative");Reject(()=>MingjingSourceConfig.Validate(source with{ManaPointCost=1}),"MP10 not lowered");
Reject(()=>MingjingSourceConfig.Read(2337,1,funcs,lua),"wrong GS root");Reject(()=>MingjingSourceConfig.Read(2367,2,funcs,lua),"unknown source level");var bad=lua.ToArray();bad[0]^=1;Reject(()=>MingjingSourceConfig.Read(2367,1,funcs,bad),"source byte tamper");var f=funcs.ToArray();f[0]^=1;Reject(()=>MingjingSourceConfig.Read(2367,1,f,lua),"shared function byte tamper");
Check(MingjingSourceConfig.RawL1(new(10,10,10,10,10))==125,"independent integer five256 terms give125");
MingjingFixture.ValidateStaff(Check,Reject);MingjingFixture.ValidateActualArithmetic(Check,Reject);
Console.WriteLine("FINALPASS MINGJING_SOURCE "+n+"; actual bounded original Lua and synthetic Type1 only; no ordinary actor or TCP");
