using System.Text.Json;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using Jianxia2.Shared;
var golden=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog44-golden.json")))!;
var legacy=golden["BladeRootCombatDefinitions.Catalog44All"];var current=legacy.Select(MobileBladeManaV2Contract.Upgrade).ToArray();int checks=0;
void Check(bool ok,string reason){if(!ok)throw new Exception(reason);checks++;}
// Keep production shapes internal. This adapter invokes the actual loaded Shared
// assembly; it neither reimplements the shape logic nor compiles a source copy.
object? AdmissionShape(string method,string? id)
{
 var type=typeof(MobileBladeManaV2Contract).Assembly.GetType("Jianxia2.Shared.MobileBladeRootAdmissionShapes",throwOnError:true)!;
 var entry=type.GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic)??throw new MissingMethodException(type.FullName,method);
 try{return entry.Invoke(null,new object?[]{id});}
 catch(TargetInvocationException e)when(e.InnerException is not null){ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
}
Console.WriteLine("PRODUCTION_SHARED_SHA256 "+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(MobileBladeManaV2Contract).Assembly.Location))).ToLowerInvariant());
foreach(var old in legacy.Where(d=>new[]{2359,2360,24,27,25,28,31}.Contains(d.SourceSkillId)))
{
 var d=MobileBladeManaV2Contract.Upgrade(old);bool follow=d.SourceSkillId is 28 or 31;
 Check((bool)AdmissionShape("ContainsDefinitionId",d.DefinitionId)!,"exact generated v2 id recognized");
 Check((bool)AdmissionShape("HasFollowup",d.DefinitionId)! == follow,"exact followup plan");
 Check((MobileBladeCooldownPolicy?)AdmissionShape("CooldownFor",d.DefinitionId)==old.Cooldown,"unchanged cooldown");
 Check((MobileBladeCastRequirement?)AdmissionShape("RequirementFor",d.DefinitionId)==d.Requirement,"generated requirement not old cost alias");
 foreach(var id in new[]{old.DefinitionId,d.DefinitionId})
 {
  var w=new MobileBladeRootImpactWitness{DefinitionId=id,CastSerial=1,CastInstance=1,TargetUid=MobileBladeRootCombatContract.TargetUid,TargetCreationGeneration=1,Ordinal=1,AttackResult=2,Damage=2,HpBefore=144,HpAfter=142,MaximumHp=144};
  Check(MobileBladeRootCombatContract.IsWitnessShapeValid(w),"first nonlethal witness "+id);
  foreach(var pair in new (MobileBladeRootImpactWitness Value,Func<MobileBladeRootImpactWitness,bool> Valid)[]{
   (w with{TargetUid=MobileBladeRootFieldContract.TargetCatalog[0].SpawnId},MobileBladeRootFieldContract.IsWitnessShapeValid),
   (w with{MaximumHp=1440,HpBefore=1440,HpAfter=1438,TargetHealth=MobileBladeRootEnduranceContract.TargetHealth},MobileBladeRootEnduranceContract.IsWitnessShapeValid),
   (w with{TargetUid=MobileBladeEnduranceCampContract.TargetCatalog[0].SpawnId,MaximumHp=1440,HpBefore=1440,HpAfter=1438,TargetHealth=MobileBladeRootEnduranceContract.TargetHealth},MobileBladeEnduranceCampContract.IsWitnessShapeValid)})
  {
   Check(pair.Valid(pair.Value),"full field/endurance/camp witness");
   Check(pair.Valid(pair.Value with{Ordinal=2})==follow,"full domain second ordinal");
   Check(!pair.Valid(pair.Value with{Ordinal=3}),"full domain invalid ordinal");
   Check(pair.Valid(pair.Value with{HpBefore=2,HpAfter=0})==!follow,"full domain lethal first");
   Check(pair.Valid(pair.Value with{HpBefore=2,HpAfter=0,FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip})==follow,"full domain closed lethal skip");
   Check(!pair.Valid(pair.Value with{DefinitionId=d.DefinitionId+"-cost-v2"}),"full domain forged identity");
  }

  Check(MobileBladeRootCombatContract.IsWitnessShapeValid(w with{Ordinal=2})==follow,"second ordinal follows only closed plan");
  Check(!MobileBladeRootCombatContract.IsWitnessShapeValid(w with{Ordinal=0})&&!MobileBladeRootCombatContract.IsWitnessShapeValid(w with{Ordinal=3}),"invalid ordinal denied");
  Check(MobileBladeRootCombatContract.IsWitnessShapeValid(w with{HpBefore=2,HpAfter=0})==!follow,"lethal first must terminate followup plan");
  Check(MobileBladeRootCombatContract.IsWitnessShapeValid(w with{HpBefore=2,HpAfter=0,FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip})==follow,"explicit lethal skip exact followup domain");
  Check(!MobileBladeRootCombatContract.IsWitnessShapeValid(w with{Ordinal=2,HpBefore=2,HpAfter=0,FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip}),"second ordinal cannot skip first");
  foreach(var bad in new[]{d.DefinitionId+"-cost-v2",id+"junk","gs999-mobile1038-l1-root-combat-v1-cost-v2","gs35-mobile11069-l1-root-combat-v1-cost-v2"})
   Check(!MobileBladeRootCombatContract.IsWitnessShapeValid(w with{DefinitionId=bad}),"unmapped or malformed identity denied");
 }
 Check(!MobileBladeManaV2Contract.MatchesDefinition(d with{ManaCost=d.ManaCost+1}),"forged generated cost denied");
 Check(!MobileBladeManaV2Contract.MatchesDefinition(d with{SourceSkillId=d.SourceSkillId+100000}),"forged source identity denied");
 Check(!MobileBladeManaV2Contract.MatchesDefinition(d with{Requirement=old.Requirement}),"old requirement cannot mix into new definition");
}
Check(MobileBladeManaV2Contract.MatchesCatalogVersion(44,legacy)&&MobileBladeManaV2Contract.MatchesCatalogVersion(45,current),"exact version pairs accepted");
Check(!MobileBladeManaV2Contract.MatchesCatalogVersion(44,current)&&!MobileBladeManaV2Contract.MatchesCatalogVersion(45,legacy),"cross domain catalogs denied");
Console.WriteLine($"PASS {checks} production shared witness/ordinal/closed-ID checks. Wire witness has no source digest; exact digest authority remains server admission/receipt validation, not this shape test.");
