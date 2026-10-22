using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action work,string label){try{work();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or TypeInitializationException){Check(true,label);return;}throw new Exception("accepted "+label);}
var configuration=MobileSkillRuntimeConfiguration.Current;
RuntimeSkillCostSource.ValidateStartup();
BladeRootCombatDefinitions.ValidateOriginalSources(Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources"));
Check(true,"startup validates all original sources with three closed resource owners");
Check(configuration.Rows.Count==26,"26 explicit source verified startup entries");
foreach(var definition in BladeRootCombatDefinitions.All.Where(d=>MobileSkillCostDomains.IsConfigured(d.DefinitionId)))
{
 var row=configuration.Rows.Single(r=>r.SourceSkillId==definition.SourceSkillId);
 var old=BladeRootCombatDefinitions.Catalog45All.Single(d=>d.SourceSkillId==definition.SourceSkillId);
 Check((definition with{DefinitionId=old.DefinitionId,ConfigurationDigest=old.ConfigurationDigest,ManaCost=old.ManaCost,Requirement=old.Requirement,AggregatedQiCost=old.AggregatedQiCost})==old,"all non cost fields exact "+row.SourceSkillId);
 Check(definition.ManaCost==row.ManaCost&&definition.Requirement!.Amount==row.Cost.Amount&&definition.DefinitionId.EndsWith(configuration.Identity),"full content identity cost "+row.SourceSkillId);
 Check(MobileSkillCostDomains.MatchesDefinition(definition)&&MobileBladeRootCombatContract.IsDefinitionShapeValid(definition),"complete definition accepted "+row.SourceSkillId);
 var resource=ConfiguredSkillResourceCost.Require(definition);
 Check(resource.Amount==row.Cost.Amount&&resource.Kind==row.Cost.ConsumerKind,"closed exact resource owner "+row.SourceSkillId);
 if(row.Cost.ConsumerKind=="mp")
 {
  var debit=ConfiguredSkillManaDebit.RequireDomain(MobileSkillCostDomains.NewDomain,configuration.Identity,definition.SourceSkillId,definition.DisplaySkillId,1,definition.ManaCost);
  Check(debit.Cost==row.Cost.Amount,"sealed runtime MP cost "+row.SourceSkillId);
 }
 else Reject(()=>ConfiguredSkillManaDebit.RequireDomain(MobileSkillCostDomains.NewDomain,configuration.Identity,definition.SourceSkillId,definition.DisplaySkillId,1,0),"no zero-MP capability "+row.SourceSkillId);
 foreach(var bad in new[]{definition with{ManaCost=definition.ManaCost+1},definition with{ConfigurationDigest=new string('A',64)},definition with{DefinitionId=definition.DefinitionId+"x"},definition with{CastMilliseconds=definition.CastMilliseconds+1},definition with{Followup=new(236,1,1,"unauthorized")}})
  Check(!MobileSkillCostDomains.MatchesDefinition(bad),"forged shape denied "+row.SourceSkillId);
 Check(MobileBladeRootCombatContract.ExpectedImpactCount(definition)==(row.SourceSkillId==42?3:row.SourceSkillId is 28 or 31 or 1056?2:1),"unchanged impact plan "+row.SourceSkillId);
 Reject(()=>ConfiguredSkillManaDebit.RequireDomain(MobileSkillCostDomains.NewDomain,new string('A',64),definition.SourceSkillId,definition.DisplaySkillId,1,definition.ManaCost),"wrong content cannot mint token");
}
Check(MobileSkillCostDomains.MatchesCatalogVersion(46,BladeRootCombatDefinitions.All)&&MobileSkillCostDomains.MatchesCatalogVersion(46,BladeRootEnduranceDefinitions.All),"both full catalogs exact");
foreach(var standard in BladeRootCombatDefinitions.All.Where(d=>MobileSkillCostDomains.IsConfigured(d.DefinitionId)))
{
 var endurance=BladeRootEnduranceDefinitions.All.Single(d=>d.SourceSkillId==standard.SourceSkillId);
 foreach(var (mode,d,other) in new[]{(MobileBladeRootCombatContract.RuntimeMode,standard,endurance),(MobileBladeRootFieldContract.RuntimeMode,standard,endurance),(MobileBladeRootEnduranceContract.RuntimeMode,endurance,standard)})
 {
  bool high=mode==MobileBladeRootEnduranceContract.RuntimeMode;
  Check(MobileSkillCostDomains.MatchesWorldDefinition(d,mode)&&!MobileSkillCostDomains.MatchesWorldDefinition(other,mode),"exact configured world-mode definition "+d.SourceSkillId+" "+mode);
  var start=new MobileBladeObserverStart{PolicyId=MobileBladeObserverContract.PolicyIdFor(d),PolicyVersion=MobileBladeObserverContract.VersionFor(d),PublicationId=new('a',32),ObserverCharacterId=2,ObserverGeneration=1,ObserverMovementSession=new('b',32),MapId=8,RuntimeMode=mode,CasterUid=1,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetSessionEpoch=new('c',32),TargetUid=28732,TargetCreationGeneration=1,CastSerial=1,CastInstance=(1UL<<32)|1,Definition=d,TargetHealth=high?MobileBladeRootEnduranceContract.TargetHealth:null,MaximumHp=high?1440:144};
  Check(MobileBladeObserverContract.IsStartValid(start),"observer full configured parent "+d.SourceSkillId);
  Check(!MobileBladeObserverContract.IsStartValid(start with{Definition=other})&&!MobileBladeObserverContract.IsStartValid(start with{Definition=d with{ManaCost=d.ManaCost+1}})&&!MobileBladeObserverContract.IsStartValid(start with{Definition=d with{DefinitionId=d.DefinitionId+"x"}}),"observer wrong mode amount identity rejected "+d.SourceSkillId);
  if(MobileAggregatedQiRecoveryContract.IsGainDefinition(d.DefinitionId))
  {
   Check(MobileAggregatedQiRecoveryContract.MatchesDefinition(d)&&MobileAggregatedQiRecoveryWireContract.MatchesDefinition(d,mode)&&MobileAggregatedQiRecoveryWireContract.MatchesObserver(start),"MP-only configuration retains exact recovery gain-parent "+d.SourceSkillId);
   Check(d.AggregatedQiCost is null&&!MobileAggregatedQiRecoveryWireContract.MatchesDefinition(d with{AggregatedQiCost=new(MobileAggregatedQiRecoveryContract.PolicyId,1,1)},mode),"MP configuration cannot mint Qi cost or child capability "+d.SourceSkillId);
  }
 }
}
var wuying=BladeRootCombatDefinitions.All.Single(d=>d.SourceSkillId==42);
var wf=new WuyingThreeScheduleFence(wuying.DefinitionId,wuying.ConfigurationDigest,"op",1,1,1,1,"scope",8,28732,1,"epoch");
var wc=new WuyingThreeScheduleCurrent(wf,true,true,100);
Check(WuyingThreeSchedulePolicy.Decide(wf,2,299,wc,null).Kind==WuyingThreeScheduleDecisionKind.Wait,"configured Wuying keeps 300ms wait gate");
Check(WuyingThreeSchedulePolicy.Decide(wf,2,300,wc,null) is{Kind:WuyingThreeScheduleDecisionKind.DueOrdinal,Ordinal:2,SourceSkillId:188},"configured Wuying exact second ordinal");
Check(WuyingThreeSchedulePolicy.Decide(wf,3,600,wc,null) is{Kind:WuyingThreeScheduleDecisionKind.DueOrdinal,Ordinal:3,SourceSkillId:189},"configured Wuying exact third ordinal");
Check(WuyingThreeSchedulePolicy.Decide(wf,2,300,wc,wf).Kind==WuyingThreeScheduleDecisionKind.Stop&&WuyingThreeSchedulePolicy.Decide(wf,2,300,wc with{TargetAlive=false},null).Kind==WuyingThreeScheduleDecisionKind.Stop,"Wuying cancellation and death gates remain");
Check(WuyingThreeSchedulePolicy.Decide(wf,2,300,wc with{Fence=wf with{ScopeEpoch="other"}},null).Kind==WuyingThreeScheduleDecisionKind.Stop,"Wuying ownership fence remains");
Reject(()=>WuyingThreeSchedulePolicy.Decide(wf with{DefinitionId=wf.DefinitionId+"x"},2,300,wc,null),"Wuying fake configuration identity rejected");
var bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath));
void Invalid(Action<JsonObject> change,string label){var doc=JsonNode.Parse(bytes)!.AsObject();change(doc);Reject(()=>MobileSkillRuntimeConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(doc)),label);}
Invalid(d=>d["rows"]![0]!["sourceSkillId"]=999999,"unknown execution capability");
Invalid(d=>d["rows"]![0]!["mechanism"]="arbitrary-lua","unknown mechanism");
Invalid(d=>d["rows"]![0]!["source"]!["localPath"]="../../bad","path escape");
Invalid(d=>d["rows"]![0]!["tableLineSha256"]=new string('a',64),"table row mismatch");
Invalid(d=>d["rows"]![0]!["cost"]!["amount"]=0,"zero cost");
Invalid(d=>d["rows"]![0]!["cost"]!["amount"]=1000001,"cost upper bound");
Invalid(d=>{d["sourceProfile"]="original-gs";d["rows"]![0]!["source"]!["sha256"]=new string('a',64);},"original provenance misclaim");
Invalid(d=>d["rows"]!.AsArray().Add(d["rows"]![0]!.DeepClone()),"duplicate capability");
Invalid(d=>d["damage"]=123,"unknown config field");
Reject(()=>MobileSkillRuntimeConfiguration.Parse("{\"schemaVersion\":1,\"schemaVersion\":1}"u8.ToArray()),"duplicate JSON key");
Reject(()=>MobileSkillRuntimeConfiguration.Parse(new byte[65537]),"bounded JSON bytes");
Reject(()=>MobileSkillRuntimeConfiguration.Load(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))),"no compiled fallback");
var altered=JsonNode.Parse(bytes)!.AsObject();altered["sourceProfile"]="NEW-test-variant";altered["description"]="NEW negative mismatched data only";altered["rows"]![0]!["cost"]!["amount"]=999;
var mismatched=MobileSkillRuntimeConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(altered));Reject(()=>RuntimeSkillCostSource.Validate(mismatched,Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources")),"source cost mismatch");

using(var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true))
{
 object? Invoke(string name,params object?[] args){try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(client,args);}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
 object? Field(string name)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client);
 AuthResult Good()=>new(){Success=true,RuntimeMode=MobileBladeRootCombatContract.RuntimeMode,BladeRootCombatAccepted=true,MultiCornerPathAccepted=true,PlayerRootCatalogVersion=46,SkillCostConfigurationSha256=configuration.Identity,BladeRootMedicineAccepted=true,RootMedicineSelectedVersion=2,ConfiguredEquipmentSha256=ConfiguredEquipmentManifest.Sha256};
 var decision=Invoke("PreflightAuthentication",Good());Check(Field("_acceptedSkillCostIdentity") is null,"preflight no session mutation");Invoke("CommitAuthentication",decision);Check((string?)Field("_acceptedSkillCostIdentity")==configuration.Identity,"commit accepted exact content");
 Reject(()=>Invoke("PreflightAuthentication",Good() with{SkillCostConfigurationSha256=new string('A',64)}),"auth mismatched config");Check((string?)Field("_acceptedSkillCostIdentity")==configuration.Identity,"failed preflight preserves prior state");
 Reject(()=>Invoke("PreflightAuthentication",Good() with{ConfiguredEquipmentSha256=new string('A',64)}),"later unrelated domain failure");Check((string?)Field("_acceptedSkillCostIdentity")==configuration.Identity,"late failure does not replace config");
 Invoke("RetireScope");Check((string?)Field("_acceptedSkillCostIdentity")==configuration.Identity,"map retirement retains config");Invoke("ResetAuthenticationCapabilities");Check(Field("_acceptedSkillCostIdentity") is null,"reset clears config");
}
Console.WriteLine("FINALPASS RuntimeSkillConfiguration "+checks+" identity="+configuration.Identity+" profile="+configuration.SourceProfile);
