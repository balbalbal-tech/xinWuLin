using System.Text.Json;using Jianxia2.Shared;
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
var old=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog44-golden.json")))!;
foreach(var array in old.Where(p=>p.Key.EndsWith("Catalog44All",StringComparison.Ordinal)).Select(p=>p.Value))
{
 var current45=array.Select(MobileBladeManaV2Contract.Upgrade).ToArray();var current46=current45.Select(MobileSkillCostDomains.Upgrade).ToArray();
 Check(MobileSkillCostDomains.MatchesCatalogVersion(44,array),"44 old catalog");Check(MobileSkillCostDomains.MatchesCatalogVersion(45,current45),"45 old catalog");Check(MobileSkillCostDomains.MatchesCatalogVersion(46,current46),"46 new catalog");
 Check(!MobileSkillCostDomains.MatchesCatalogVersion(45,current46)&&!MobileSkillCostDomains.MatchesCatalogVersion(46,current45),"no cross catalog");
 foreach(var d in current46)
 {
  var before=current45.Single(v=>v.SourceSkillId==d.SourceSkillId);
  if(!MobileSkillCostDomains.IsConfigured(d.DefinitionId)){Check(d==before,"24 untouched");continue;}
  Check(MobileSkillCostDomains.MatchesDefinition(d)&&MobileLuohanRootContract.IsRequirementValid(d),"full wrapper and resource");
  foreach(var forged in new[]{d with{ManaCost=d.ManaCost+1},d with{SourceSkillId=9999},d with{ConfigurationDigest=new string('A',64)},d with{ChannelMilliseconds=d.ChannelMilliseconds+1},d with{DefinitionId=d.DefinitionId+"-cost-domain-v3"},d with{Requirement=before.Requirement},d with{Cooldown=before.Cooldown! with{DurationMs=1}}})
   Check(!MobileSkillCostDomains.MatchesDefinition(forged),"forged whole wrapper");
  Check(MobileBawangRootContract.MatchesExecutionDefinition(d)||MobileLiuheRootContract.MatchesExecutionDefinition(d),"trusted execution wrapper");
  Check(!MobileBawangRootContract.MatchesExecutionDefinition(d with{ManaCost=d.ManaCost+1})&&!MobileLiuheRootContract.MatchesExecutionDefinition(d with{ManaCost=d.ManaCost+1}),"execution wrapper forged amount denied");
  Check(!MobileBawangRootContract.MatchesDefinition(d)&&!MobileLiuheRootContract.MatchesDefinition(d),"legacy matcher unchanged");
  Check(MobileLuohanRootContract.RequirementForDefinitionId(before.DefinitionId)!.Amount==before.ManaCost&&MobileLuohanRootContract.RequirementForDefinitionId(d.DefinitionId)!.Amount==d.ManaCost,"receipt own exact identity cost lookup");
  Check(MobileBawangRootContract.MatchesWorldDefinition(d,MobileBladeRootCombatContract.RuntimeMode)||MobileLiuheRootContract.MatchesWorldDefinition(d,MobileBladeRootCombatContract.RuntimeMode)||MobileBawangRootContract.MatchesWorldDefinition(d,MobileBladeRootEnduranceContract.RuntimeMode)||MobileLiuheRootContract.MatchesWorldDefinition(d,MobileBladeRootEnduranceContract.RuntimeMode),"world wrapper consumers");
  bool endurance=d==MobileSkillCostDomains.Upgrade(MobileBawangRootContract.Definition(true))||d==MobileSkillCostDomains.Upgrade(MobileLiuheRootContract.Definition(true));
  var start=new MobileBladeObserverStart{PolicyId=MobileBladeObserverContract.CompletePolicyId,PolicyVersion=3,PublicationId=new('a',32),ObserverCharacterId=1,ObserverGeneration=1,ObserverMovementSession=new('b',32),MapId=8,RuntimeMode=endurance?MobileBladeRootEnduranceContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode,CasterUid=2,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetSessionEpoch=new('c',32),TargetUid=28732,TargetCreationGeneration=1,CastSerial=1,CastInstance=((ulong)2<<32)|1,Definition=d,TargetHealth=endurance?MobileBladeRootEnduranceContract.TargetHealth:null,MaximumHp=endurance?1440:144};
  Check(MobileBladeObserverContract.IsStartValid(start),"observer accepts whole trusted wrapper");
  foreach(var forged in new[]{d with{ManaCost=d.ManaCost+1},d with{ConfigurationDigest=new('A',64)},d with{DefinitionId=d.DefinitionId+"-cost-domain-v3"}})Check(!MobileBladeObserverContract.IsStartValid(start with{Definition=forged}),"observer rejects forged full identity");
  var witness=new MobileBladeRootImpactWitness{DefinitionId=d.DefinitionId,CastSerial=1,CastInstance=1,TargetUid=MobileBladeRootCombatContract.TargetUid,TargetCreationGeneration=1,Ordinal=1,AttackResult=2,Damage=2,HpBefore=144,HpAfter=142,MaximumHp=144};
  Check(MobileBladeRootCombatContract.IsWitnessShapeValid(witness),"full new witness");Check(!MobileBladeRootCombatContract.IsWitnessShapeValid(witness with{Ordinal=2}),"no invented fist followup");
 }
}
foreach(int world in new[]{44,45,46})foreach(int client in new[]{44,45,46})Check(MobileSkillCostDomains.AcceptsClientCatalog(true,world,client)==(client>=world),"controlled catalog negotiation");
Check(!MobileSkillCostDomains.AcceptsClientCatalog(true,46,47)&&!MobileSkillCostDomains.AcceptsServerCatalog(true,47),"unknown future not authorized");
Console.WriteLine("PASS cost-domain whole shape/negotiation "+checks);
