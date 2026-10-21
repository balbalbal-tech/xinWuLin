using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using C=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
int checks=0;
void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks++;Console.WriteLine("PASS43 "+label);}
StoredMobileTumoCast Receipt(MobileBladeActionDefinition d,long sequence=1)=>new()
{Sequence=sequence,DefinitionId=d.DefinitionId,ConfigurationDigest=d.ConfigurationDigest,SourceSkillId=d.SourceSkillId,DisplaySkillId=d.DisplaySkillId,SkillLevel=d.Level,ManaCost=d.ManaCost,AcceptedMs=1000,Cooldown=d.Cooldown,CooldownReadyAtMs=1000+d.Cooldown!.DurationMs};
Check(MobileBladeRootCombatContract.ActionCatalogVersion==43,"new current43 handshake independent from private34/41 and formal254 catalog40");
foreach(int old in new[]{0,19,20,21,22,23,24,28,34,36,38,39,40,41,42})Check(!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,old),"old root client rejected "+old);
Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,43)&&MobilePlayerRootExtensionContract.AcceptsClientCatalog(false,0),"only43 current root and unrelated zero unaffected");
var old20=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog20-definitions.json")))??throw new InvalidDataException("old20_fixture_missing");
foreach(var (name,definitions) in old20)foreach(var d in definitions)Check((name.Contains("ndurance")?BladeRootEnduranceDefinitions.Find(d.DefinitionId):BladeRootCombatDefinitions.Find(d.DefinitionId))==d,"frozen20 bytes exact "+name+"/"+d.SourceSkillId);
foreach(string mode in new[]{MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootEnduranceContract.RuntimeMode})
{
 bool endurance=mode==MobileBladeRootEnduranceContract.RuntimeMode,field=mode==MobileBladeRootFieldContract.RuntimeMode;
 var current=endurance?BladeRootEnduranceDefinitions.All:BladeRootCombatDefinitions.All;
 var c40=endurance?BladeRootEnduranceDefinitions.Catalog40All:BladeRootCombatDefinitions.Catalog40All;
 var c36=endurance?BladeRootEnduranceDefinitions.Catalog36All:BladeRootCombatDefinitions.Catalog36All;
 var c28=endurance?BladeRootEnduranceDefinitions.Catalog28All:BladeRootCombatDefinitions.Catalog28All;
 var history=new[]{endurance?BladeRootEnduranceDefinitions.Catalog19All:BladeRootCombatDefinitions.Catalog19All,endurance?BladeRootEnduranceDefinitions.Catalog20All:BladeRootCombatDefinitions.Catalog20All,endurance?BladeRootEnduranceDefinitions.Catalog21All:BladeRootCombatDefinitions.Catalog21All,endurance?BladeRootEnduranceDefinitions.Catalog22All:BladeRootCombatDefinitions.Catalog22All,endurance?BladeRootEnduranceDefinitions.Catalog23All:BladeRootCombatDefinitions.Catalog23All,c28,c36,c40};
 var world=new OnlineState{MobileTumoWorld=new(){Version=endurance?50:field?49:48,Policy=mode,Sha256=endurance?MobileBladeRootCombatPolicy.EnduranceHash:field?MobileBladeRootCombatPolicy.FieldHash:MobileBladeRootCombatPolicy.Hash}};
 Check(current.Count==25&&c40.Count==25&&c36.Count==24&&c28.Count==22,"exact25 current and formal40 preserve36 history without append duplicates "+mode);
 Check(current.Select(x=>x.DisplaySkillId).Distinct().Count()==25&&current.Select(x=>x.DefinitionId).Distinct().Count()==25,"unique current display and identity "+mode);
 Check(MobileBladeRootCombatContract.IsCatalogShapeValid(current)&&!MobileBladeRootCombatContract.IsCatalogShapeValid(c36)&&!MobileBladeRootCombatContract.IsCatalogShapeValid(c40),"old36 history not current43 wire "+mode);
 Check(c36.Take(22).SequenceEqual(c28)&&c36[^2].SourceSkillId==2337&&c36[^1].SourceSkillId==107,"published36 exact28 prefix and two independent sources "+mode);
 Check(current.Where(x=>!C.IsResourceDefinition(x.DefinitionId)).SequenceEqual(c40.Where(x=>!MobileAggregatedQiExtensionContract.IsResourceDefinition(x.DefinitionId))),"all21 unrelated published roots exact "+mode);
 Check(current.Count(x=>C.IsResourceDefinition(x.DefinitionId))==4,"only four current v5 parents "+mode);
 Check(c40.Take(24).SequenceEqual(c36)&&c40[^1].SourceSkillId==2367&&current[^1]==c40[^1],"formal40 exact36 prefix and unchanged Mingjing25th tail "+mode);
 Check(!current.Any(d=>d.SourceSkillId==110),"foreign39/42 Liuhe not current43 even though both count25 "+mode);
 var mingjing=current.Single(d=>d.SourceSkillId==2367);var mingjingRequirement=mingjing.Requirement??throw new InvalidDataException("mingjing_requirement_missing");
 Check(MobileMingjingRootContract.MatchesWorldDefinition(mingjing,endurance)&&mingjing.ManaCost==10&&mingjingRequirement.WeaponType==1010&&mingjingRequirement.CostKind=="mp"&&mingjing.AggregatedQiCost is null,"formal254 Mingjing exact world and independent1010 MP10 "+mode);
 Check(MobileBladeRootCombatContract.ExpectedImpactCount(mingjing)==1&&mingjing.ChannelMilliseconds==501&&mingjing.NormalStopMilliseconds==1334,"Mingjing source primary independent of slow two-stage plan "+mode);
 foreach(var d in history.SelectMany(x=>x).Distinct())Check(MobileTumoDemoPolicy.DefinitionFor(world,Receipt(d))==d,"exact historical receipt lookup "+mode+"/"+d.DefinitionId);
 foreach(var d in current)
 {
  Check(MobileTumoDemoPolicy.DefinitionFor(world,Receipt(d))==d,"exact current provider "+mode+"/"+d.SourceSkillId);
  Check(MobileBladeObserverContract.IsDefinitionValid(d),"published plus recovery observer whitelist "+mode+"/"+d.SourceSkillId);
  if(C.IsResourceDefinition(d.DefinitionId))Check(MobileAggregatedQiRecoveryWireContract.MatchesDefinition(d,mode),"new four exact-world digest "+mode+"/"+d.SourceSkillId);
 }
 foreach(int source in new[]{2458,1056,2374,2376})
 {
  var prior=c36.Single(d=>d.SourceSkillId==source);var next=current.Single(d=>d.SourceSkillId==source);
  Check(prior.DefinitionId!=next.DefinitionId&&prior.ConfigurationDigest!=next.ConfigurationDigest,"new highest epoch retains old identity "+mode+"/"+source);
  world.MobileTumoCasts=new(){{1,new(){Character=1,Casts=[Receipt(prior)],NextSequence=2}}};
  Check(MobileTumoDemoPolicy.ReadyAt(world,1,next)==1000+prior.Cooldown!.DurationMs,"old to current family cooldown "+mode+"/"+source);
  world.MobileTumoCasts[1]=world.MobileTumoCasts[1] with{Casts=[Receipt(next)]};
  Check(MobileTumoDemoPolicy.ReadyAt(world,1,prior)==1000+next.Cooldown!.DurationMs,"current to old family cooldown "+mode+"/"+source);
 }
 foreach(int source in new[]{107,2337})
 {
  var d=current.Single(x=>x.SourceSkillId==source);
  Check(d.AggregatedQiCost is null&&d.Requirement!.CostKind=="mp"&&d.ManaCost==(source==107?4:1),"published source retains own MP and no Qi authority "+mode+"/"+source);
 }
 Check(MobileBladeRootCombatContract.ExpectedImpactCount(current.Single(x=>x.SourceSkillId==1056))==2&&MobileBladeRootCombatContract.ExpectedImpactCount(current.Single(x=>x.SourceSkillId==42))==3,"Lieyang2 and Wuying3 remain independent "+mode);
}
Check(MobileChanyuanContract.GsSkillId==45&&MobileChanyuanContract.WeaponType==1010&&MobileChanyuanContract.ManaPerWindow==40&&MobileChanyuanContract.WindowMs==10000,"published45 original temporary resource policy untouched");
Check(MobileChanyuanLearningContract.Capability(MobileChanyuanContract.PolicyId,1,MobileChanyuanLearningContract.CapabilitySha256)&&!MobileChanyuanLearningContract.Capability(C.PolicyId,1,C.PolicySha256),"45 capability distinct from recovery-v5 owner");
Console.WriteLine("RECOVERY43_COMPOSITION_POLICY_PASS "+checks+"; typed source/provider only, no ordinaryTCP or saved-state mutation claim");
